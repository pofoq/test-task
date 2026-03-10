namespace task.Entities;

public sealed class Coordinates
{
    public int OfficeId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public Office Office { get; set; }
}
