namespace task.Entities;

public sealed class Address
{
    public int Id { get; set; }
    public int OfficeId { get; set; }
    public string FullAddress { get; set; }
    public string MainPhone { get; set; }

    public Office Office { get; set; }
}
