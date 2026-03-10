using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Runtime.CompilerServices;
using task.Entities;
using System.Globalization;
using System.Data;

namespace task.Services;

public interface ITerminalImportService
{
    public IAsyncEnumerable<Office> ReadFromFile(CancellationToken cancellationToken);
}

public sealed class TerminalImportService : ITerminalImportService
{
    private readonly AppSettings _appSettings;
    private readonly ILogger<TerminalImportService> _logger;
    public TerminalImportService(IOptions<AppSettings> options, ILogger<TerminalImportService> logger)
    {
        _appSettings = options.Value;
        _logger = logger;
    }

    public async IAsyncEnumerable<Office> ReadFromFile([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "files", _appSettings.ImportFileName);
        if(!File.Exists(path))
            throw new FileNotFoundException("Файл импорта '{path}' не найден", path);

        await using var stream = File.OpenRead(path);

        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        foreach (var city in document.RootElement.GetProperty("city").EnumerateArray())
        {
            Office? office;
            var code = TryGetValue<string>(city, "code");
            var cityId = TryGetValue<int?>(city, "cityID");

            if (string.IsNullOrEmpty(code) || !cityId.HasValue)
                continue;

            foreach (var terminal in city.GetProperty("terminals").GetProperty("terminal").EnumerateArray())
            {
                office = new Office
                {
                    Code = code,
                    CityCode = cityId.Value,
                    Uuid = Guid.NewGuid().ToString(),
                    CountryCode = "ru",
                    Id = TryGetValue<int>(terminal, "id"),
                    Type = GetOfficeType(terminal),
                };
                office.Address = new Address
                {
                    Office = office,
                    OfficeId = office.Id,
                    FullAddress = terminal.TryGetProperty("fullAddress", out var fullAddress) ? fullAddress.GetString() : string.Empty,
                    MainPhone = terminal.TryGetProperty("mainPhone", out var mainPhone) ? mainPhone.GetString() : string.Empty,
                };
                office.Phones = terminal
                    .GetProperty("phones")
                    .EnumerateArray()
                    .Select(phone => new Phone()
                    {
                        Office = office,
                        OfficeId = office.Id,
                        Number = phone.GetProperty("number").GetString(),
                        Type = phone.GetProperty("type").GetString(),
                        Comment = phone.GetProperty("comment").GetString(),
                        Primary = phone.GetProperty("primary").GetBoolean(),
                    })
                    .ToList();
                office.Coordinates = new Coordinates
                {
                    Office = office,
                    OfficeId = office.Id,
                    Latitude = double.Parse(terminal.GetProperty("latitude").GetString(), CultureInfo.InvariantCulture),
                    Longitude = double.Parse(terminal.GetProperty("longitude").GetString(), CultureInfo.InvariantCulture),
                };
                yield return office;
            }
        }
    }

    private static OfficeType GetOfficeType(JsonElement element)
    {
        if (element.TryGetProperty("isPVZ", out var newElement) && newElement.GetBoolean())
            return OfficeType.PVZ;
        if (element.TryGetProperty("storage", out newElement) && newElement.GetBoolean())
            return OfficeType.Storage;
        if (element.TryGetProperty("isOffice", out newElement) && newElement.GetBoolean())
            return OfficeType.Office;
        return OfficeType.None;
    }

    private T? TryGetValue<T>(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var newElement))
        {
            _logger.LogError("Не удалось получить свойство {propertyName}", propertyName);
            return default;
        }

        if (newElement.ValueKind == JsonValueKind.Null || newElement.ValueKind == JsonValueKind.Undefined)
            return default;

        var type = typeof(T);
        var underlyingType = Nullable.GetUnderlyingType(type);
        if (underlyingType != null)
            type = underlyingType;
        var typeCode = Type.GetTypeCode(type);
        try
        {
            switch (typeCode)
            {
                case TypeCode.String:
                    return (T)(object)newElement.GetString();
                case TypeCode.Boolean:
                    if (newElement.ValueKind == JsonValueKind.True || newElement.ValueKind == JsonValueKind.False)
                        return (T)(object)newElement.GetBoolean();
                    else 
                        return (T)(object)bool.Parse(newElement.GetString());
                case TypeCode.Int32:
                    if (newElement.ValueKind == JsonValueKind.Number)
                        return (T)(object)newElement.GetInt32();
                    else 
                        return (T)(object)int.Parse(newElement.GetString());
                default:
                    _logger.LogWarning("Не удалось распознать тип значения для свойства {propertyName}", propertyName);
                    return default;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось преобразовать свойство {propertyName} к типу {typeCode}", propertyName, typeCode);
            return default;
        }
    }
}
