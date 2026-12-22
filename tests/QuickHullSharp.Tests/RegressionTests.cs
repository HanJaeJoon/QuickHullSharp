using System.Numerics;

namespace QuickHullSharp.Tests;

public class RegressionTests
{
    // A triangular prism: 2 triangles + 3 quads = 8 triangles on 6 vertices.
    private static readonly Vector3[] Prism = [new(0, 1, 1), new(0, 0, 0), new(0, 0, 1), new(1, 1, 1), new(1, 0, 1), new(1, 0, 0)];

    [Theory]
    [InlineData(1f)]
    [InlineData(1e-2f)]
    [InlineData(1e-3f)]
    [InlineData(1e-5f)]
    public void Should_KeepEveryVertex_When_SolidCloudIsSmall(float scale)
    {
        // Before the planarity test was made relative to the normal length, small clouds were treated as planar and lost a vertex.
        Vector3[] points = Prism.Select(p => p * scale).ToArray();

        ConvexHull<Vector3> hull = QuickHull.ComputeHull(points);

        AssertPrism(hull.Vertices.Count, hull.Indices);
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(1e-5)]
    [InlineData(1e-9)]
    public void Should_KeepEveryVertex_When_SolidCoordinatesAreSmall(double scale)
    {
        double[] coordinates = Prism.SelectMany(p => new double[] { p.X * scale, p.Y * scale, p.Z * scale }).ToArray();

        ConvexHull<Vector3D> hull = QuickHull.ComputeHullFromCoordinates(coordinates);

        AssertPrism(hull.Vertices.Count, hull.Indices);
    }

    [Fact]
    public void Should_KeepEveryCorner_When_LargeCloudIsNearlyPlanar()
    {
        // Before the fix this cloud was treated as solid and corner 0 was dropped.
        // No triangle count check: a planar hull legitimately has zero-area triangles that repeat a vertex.
        Vector3[] v = [new(0, 0, 0), new(100, 0, 1e-4f), new(0, 100, -1e-4f), new(100, 100, 1e-4f), new(60, 15, -1e-4f)];

        ConvexHull<Vector3> hull = QuickHull.ComputeHull(v, ccw: false, useOriginalIndices: true);

        Assert.All(new[] { 0, 1, 2, 3 }, corner => Assert.Contains(corner, hull.Indices));
    }

    [Fact]
    public void Should_WindFacesOutward_When_FollowingHalfEdgeNext()
    {
        var points = new List<Vector3>();
        for (int i = 0; i < 8; i++)
        {
            points.Add(new Vector3((i & 1) != 0 ? -1 : 1, (i & 2) != 0 ? -1 : 1, (i & 4) != 0 ? -1 : 1));
        }

        HalfEdgeMesh<Vector3> mesh = QuickHull.ComputeHullAsMesh(points.ToArray());

        Assert.Equal(12, mesh.Faces.Count);
        Assert.All(mesh.Faces, face =>
        {
            HalfEdge first = mesh.HalfEdges[face.HalfEdgeIndex];
            HalfEdge second = mesh.HalfEdges[first.Next];
            HalfEdge third = mesh.HalfEdges[second.Next];
            Vector3 a = mesh.Vertices[first.EndVertex];
            Vector3 b = mesh.Vertices[second.EndVertex];
            Vector3 c = mesh.Vertices[third.EndVertex];

            // The cube is centered on the origin, so an outward normal has a positive dot with any vertex of the face.
            Assert.True(Vector3.Dot(Vector3.Cross(b - a, c - a), a) > 0);
        });
    }

    [Fact]
    public void Should_ReturnEmptyResult_When_InputIsEmpty()
    {
        ConvexHull<Vector3> hull = QuickHull.ComputeHull(ReadOnlySpan<Vector3>.Empty);
        ConvexHull<Vector3D> doubleHull = QuickHull.ComputeHullFromCoordinates(ReadOnlySpan<double>.Empty);
        HalfEdgeMesh<Vector3> mesh = QuickHull.ComputeHullAsMesh(ReadOnlySpan<Vector3>.Empty);
        HalfEdgeMesh<Vector3D> doubleMesh = QuickHull.ComputeHullAsMeshFromCoordinates(ReadOnlySpan<double>.Empty);

        Assert.Empty(hull.Vertices);
        Assert.Empty(hull.Indices);
        Assert.Empty(doubleHull.Vertices);
        Assert.Empty(doubleHull.Indices);
        Assert.Empty(mesh.Vertices);
        Assert.Empty(mesh.Faces);
        Assert.Empty(mesh.HalfEdges);
        Assert.Empty(doubleMesh.Vertices);
        Assert.Empty(doubleMesh.Faces);
        Assert.Empty(doubleMesh.HalfEdges);
    }

    private static void AssertPrism(int vertexCount, IReadOnlyList<int> indices)
    {
        Assert.Equal(6, vertexCount);
        Assert.Equal(3 * 8, indices.Count);
        for (int i = 0; i < indices.Count; i += 3)
        {
            Assert.True(indices[i] != indices[i + 1] && indices[i + 1] != indices[i + 2] && indices[i] != indices[i + 2], $"Triangle {i / 3} repeats an index.");
        }
    }
}
