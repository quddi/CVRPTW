namespace CVRPTW;

public class ScenarioCar
{
    public int Id { get; set; }

    public int Capacity { get; set; } = Constants.MissingCarCapacity;

    public double TimeWindowStart { get; set; }

    public double TimeWindowEnd { get; set; } = Constants.MinutesInDay;

    public int DriverOvertimePenalty { get; set; } = Constants.DefaultDriverOvertimePenalty;
}
