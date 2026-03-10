namespace task.Entities;

public sealed class Phone
{
    public int Id { get; set; }
    public int OfficeId { get; set; }
    public string Number { get; set; }
    public string Type { get; set; }
    public string Comment { get; set; }
    public bool Primary { get; set; }

    public Office Office { get; set; }
}
