namespace task;

public sealed class AppSettings
{
    public TimeSpan StartupTime { get; set; }
    public TimeSpan DelayTime { get; set; }
    public string ImportFileName { get; set; }
    public int BatchSize { get; set; }
}
