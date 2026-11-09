namespace CVRPTW;

public class RoadNetwork
{
    public const double CoordinateScale = 1e7;
    public const double MetersPerDegree = 111_320;

    public required int[] NodeLatitudes { get; init; }

    public required int[] NodeLongitudes { get; init; }

    public required int[] EdgeFrom { get; init; }

    public required int[] EdgeTo { get; init; }

    public required float[] EdgeLength { get; init; }

    public required byte[] EdgeRank { get; init; }

    public required int[] EdgeReverse { get; init; }

    public required int[] EdgeGeometryStart { get; init; }

    public required int[] GeometryLatitudes { get; init; }

    public required int[] GeometryLongitudes { get; init; }

    public required long[] ForbiddenTurns { get; init; }

    public int RestrictionsApplied { get; init; }

    public int RestrictionsUnsupported { get; init; }

    public int NodeCount => NodeLatitudes.Length;

    public int EdgeCount => EdgeFrom.Length;

    public (double MinLatitude, double MinLongitude, double MaxLatitude, double MaxLongitude) GetBounds() =>
        (NodeLatitudes.Min() / CoordinateScale, NodeLongitudes.Min() / CoordinateScale,
            NodeLatitudes.Max() / CoordinateScale, NodeLongitudes.Max() / CoordinateScale);

    public double GetSegmentLength(int i)
    {
        var metersPerLon = MetersPerDegree * Math.Cos(GeometryLatitudes[i] / CoordinateScale * Math.PI / 180);
        var dx = (GeometryLongitudes[i + 1] - GeometryLongitudes[i]) / CoordinateScale * metersPerLon;
        var dy = (GeometryLatitudes[i + 1] - GeometryLatitudes[i]) / CoordinateScale * MetersPerDegree;

        return Math.Sqrt(dx * dx + dy * dy);
    }

    public static long GetTurnKey(int fromEdge, int toEdge) => ((long)fromEdge << 32) | (uint)toEdge;

    public bool IsTurnForbidden(int fromEdge, int toEdge) =>
        Array.BinarySearch(ForbiddenTurns, GetTurnKey(fromEdge, toEdge)) >= 0;
}
