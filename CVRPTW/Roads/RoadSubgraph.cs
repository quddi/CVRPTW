namespace CVRPTW;

public sealed class RoadSubgraph
{
    public required int VertexCount { get; init; }

    public required int[] Offsets { get; init; }

    public required int[] Targets { get; init; }

    public required float[] Weights { get; init; }

    public int[]? GlobalToLocal { get; init; }

    public int TransitionCount => Targets.Length;

    public int ToLocal(int vertex) => GlobalToLocal == null ? vertex : GlobalToLocal[vertex];

    public static RoadSubgraph Full(RoadLineGraph graph) => new()
    {
        VertexCount = graph.VertexCount,
        Offsets = graph.Offsets,
        Targets = graph.Targets,
        Weights = graph.Network.EdgeLength
    };

    public static RoadSubgraph Restrict(RoadLineGraph graph, IReadOnlyList<RoadMatrixPoint> points, IEnumerable<int> requiredVertices,
        double marginFraction, double minMarginMeters)
    {
        var network = graph.Network;

        var minLat = points.Min(point => point.Latitude);
        var maxLat = points.Max(point => point.Latitude);
        var minLon = points.Min(point => point.Longitude);
        var maxLon = points.Max(point => point.Longitude);

        var metersPerLon = RoadNetwork.MetersPerDegree * Math.Cos((minLat + maxLat) / 2 * Math.PI / 180);
        var marginLat = Math.Max((maxLat - minLat) * marginFraction, minMarginMeters / RoadNetwork.MetersPerDegree);
        var marginLon = Math.Max((maxLon - minLon) * marginFraction, minMarginMeters / metersPerLon);

        var latLow = (int)Math.Floor((minLat - marginLat) * RoadNetwork.CoordinateScale);
        var latHigh = (int)Math.Ceiling((maxLat + marginLat) * RoadNetwork.CoordinateScale);
        var lonLow = (int)Math.Floor((minLon - marginLon) * RoadNetwork.CoordinateScale);
        var lonHigh = (int)Math.Ceiling((maxLon + marginLon) * RoadNetwork.CoordinateScale);

        bool Inside(int node) =>
            network.NodeLatitudes[node] >= latLow && network.NodeLatitudes[node] <= latHigh &&
            network.NodeLongitudes[node] >= lonLow && network.NodeLongitudes[node] <= lonHigh;

        var included = new bool[graph.VertexCount];
        foreach (var vertex in requiredVertices) included[vertex] = true;

        var globalToLocal = new int[graph.VertexCount];
        var count = 0;

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            if (included[vertex] || Inside(network.EdgeFrom[vertex]) && Inside(network.EdgeTo[vertex])) globalToLocal[vertex] = count++;
            else globalToLocal[vertex] = -1;
        }

        var offsets = new int[count + 1];
        var weights = new float[count];
        var targets = new List<int>(count * 3);

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            var local = globalToLocal[vertex];
            if (local < 0) continue;

            weights[local] = network.EdgeLength[vertex];

            for (var i = graph.Offsets[vertex]; i < graph.Offsets[vertex + 1]; i++)
                if (globalToLocal[graph.Targets[i]] is var next and >= 0) targets.Add(next);

            offsets[local + 1] = targets.Count;
        }

        return new RoadSubgraph
        {
            VertexCount = count,
            Offsets = offsets,
            Targets = targets.ToArray(),
            Weights = weights,
            GlobalToLocal = globalToLocal
        };
    }
}
