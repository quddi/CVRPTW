using CVRPTW;

namespace Benchmarks.Common;

public static class RoadBenchmarkData
{
    private const double MaxSnapMeters = 300;

    private static readonly Dictionary<string, (double MinLat, double MinLon, double MaxLat, double MaxLon)> Areas = new()
    {
        ["Kyiv"] = (50.2, 30.2, 50.7, 30.9),
        ["Ukraine"] = (44.4, 22.1, 52.4, 40.2)
    };

    private static readonly Lazy<(RoadLineGraph Graph, RoadSpatialIndex ComponentIndex, RoadSpatialIndex FullIndex)> Data = new(() =>
    {
        var dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CVRPTW");
        var pbfPath = Path.Combine(dataDirectory, "osm", "ukraine-latest.osm.pbf");

        var network = RoadNetworkCache.LoadOrBuild(pbfPath, dataDirectory);
        var graph = RoadLineGraph.Build(network);

        return (graph, new RoadSpatialIndex(network, edgeMask: graph.GetLargestStronglyConnectedComponent()), new RoadSpatialIndex(network));
    });

    public static RoadLineGraph Graph => Data.Value.Graph;

    public static RoadSpatialIndex ComponentIndex => Data.Value.ComponentIndex;

    public static RoadSpatialIndex FullIndex => Data.Value.FullIndex;

    public static RoadMatrixPoint[] GeneratePoints(string area, int count)
    {
        var bounds = Areas[area];
        var random = new Random(42);
        var points = new List<RoadMatrixPoint>(count);

        while (points.Count < count)
        {
            var latitude = bounds.MinLat + random.NextDouble() * (bounds.MaxLat - bounds.MinLat);
            var longitude = bounds.MinLon + random.NextDouble() * (bounds.MaxLon - bounds.MinLon);

            if (ComponentIndex.TryFindNearest(latitude, longitude, out var snap) && snap.DistanceMeters <= MaxSnapMeters)
                points.Add(new RoadMatrixPoint(points.Count, latitude, longitude));
        }

        return points.ToArray();
    }

    public static void PrintComparison(string name, RoadDistanceMatrix expected, RoadDistanceMatrix actual)
    {
        var count = expected.PointIds.Length;
        var nullMismatches = 0;
        var maxAbsolute = 0.0;
        var maxRelative = 0.0;

        for (var i = 0; i < count; i++)
        for (var j = 0; j < count; j++)
        {
            var a = expected.Values[i, j];
            var b = actual.Values[i, j];

            if (a.HasValue != b.HasValue)
            {
                nullMismatches++;
                continue;
            }

            if (a is not { } x || b is not { } y) continue;

            maxAbsolute = Math.Max(maxAbsolute, Math.Abs(x - y));
            if (x > 1) maxRelative = Math.Max(maxRelative, Math.Abs(x - y) / x);
        }

        Console.WriteLine($"// {name}: null mismatches {nullMismatches}, max abs error {maxAbsolute:F3} m, max rel error {maxRelative:E2}");
    }
}
