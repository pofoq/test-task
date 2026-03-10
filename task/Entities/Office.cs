namespace task.Entities;

public sealed class Office
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public int CityCode { get; set; }
    public string? Uuid { get; set; }
    public OfficeType? Type { get; set; }
    public string CountryCode { get; set; } = "ru";
    public Coordinates Coordinates { get; set; }
    public Address Address { get; set; }
    public string? WorkTime { get; set; }
    public List<Phone> Phones { get; set; } = new List<Phone>();
    public Office() { }
}
