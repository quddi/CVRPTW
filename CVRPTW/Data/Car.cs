namespace CVRPTW;


public class Car
{
    public int Id { get; set; }
    
    public List<int> Capacities { get; set; } = [];
    
    public TimeWindow TimeWindow { get; set; } = new();
    
    public int OverloadPenalty { get; set; }
    
    public List<PointVisitData> PointsDatas { get; set; } = [];
    
    public double DriverOvertimePenalty { get; set; }
    
    public long MaxCapacity { get; set; }
    
    public int MaxCapacityPenalty { get; set; }
    
    public int Tariff { get; set; }
    
    public int MaxTripsCount { get; set; }
    
    public int WaitBetweenTrips { get; set; }

    public int Capacity => Capacities[0];
}