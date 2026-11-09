namespace CVRPTW;

public class RoadDistanceMatrix
{
    public required int[] PointIds { get; init; }

    public required double?[,] Values { get; init; }

    public required RoadDistanceMetadata Metadata { get; init; }
}
