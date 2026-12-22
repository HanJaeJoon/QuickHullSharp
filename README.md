# QuickHullSharp

[![NuGet](https://img.shields.io/nuget/v/QuickHullSharp)](https://www.nuget.org/packages/QuickHullSharp)
[![NuGet Downloads](https://img.shields.io/nuget/dt/QuickHullSharp)](https://www.nuget.org/packages/QuickHullSharp)
[![Build](https://github.com/HanJaeJoon/QuickHullSharp/actions/workflows/nuget-publish.yml/badge.svg)](https://github.com/HanJaeJoon/QuickHullSharp/actions/workflows/nuget-publish.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

QuickHullSharp computes the 3D convex hull of a point cloud with the QuickHull algorithm.
It is a pure C# port of [akuukka/quickhull](https://github.com/akuukka/quickhull) by Antti Kuukka,
which is public domain. The port is released under the MIT license.

Targets `netstandard2.0`, `netstandard2.1`, `net8.0`, and `net10.0`, so it can be used from .NET Framework 4.6.2+, .NET Core 2.0+, .NET 5+, Unity 2021.2+, and Mono.

## Installation

``` bash
dotnet add package QuickHullSharp
```

## Usage

``` c#
using System.Numerics;
using QuickHullSharp;

Vector3[] points = /* your point cloud */;

ConvexHull<Vector3> hull = QuickHull.ComputeHull(points);
IReadOnlyList<Vector3> vertices = hull.Vertices; // only the hull vertices
IReadOnlyList<int> indices = hull.Indices;       // three indices per triangle
```

- `ccw` (default `true`): whether the triangles are counter-clockwise seen from outside the hull in a
  left-handed coordinate system. Pass `false` to get triangles whose
  right-hand-rule normal `(b - a) x (c - a)` points out of the hull.
- `useOriginalIndices` (default `false`): when `true`, the indices refer to the input points and
  `Vertices` is a copy of them; otherwise `Vertices` holds only the points on the hull.
- `epsilon`: minimum distance to a face plane for a point to count as outside it, relative to the
  scale of the point cloud (default `1e-4` for `Vector3` input, `1e-7` for double input). The scale is the
  largest absolute coordinate, so a point cloud far from the origin keeps less detail: translate it
  near the origin first. A negative or non-finite value throws `ArgumentOutOfRangeException`.
  Values below about `1e-15`, including `0`, are accepted but let rounding noise count as outside
  and can yield a hull that folds over itself.

Degenerate input (one to three points, or coincident, collinear or coplanar points) still
yields a closed triangle mesh, which is then flat and can contain zero-area triangles that repeat
a vertex index. An empty point cloud yields an empty hull.

### Double-precision input

Coordinates can also be given as consecutive (x, y, z) triples of `double`. The vertices are then
returned as `Vector3D`. The hull is always computed in double precision.

``` c#
double[] coordinates = [0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1];
ConvexHull<Vector3D> hull = QuickHull.ComputeHullFromCoordinates(coordinates);
```

`ComputeHullAsMeshFromCoordinates` is the half edge mesh counterpart. The default `epsilon` of the
double path (`1e-7`) is 1000x tighter than the `Vector3` default (`1e-4`), so switching paths changes
the hull size and speed on dense point clouds: pass the same `epsilon` to both to get comparable results.

The hull is only reliable while the largest absolute coordinate is roughly between `1e-50` and `1e50`.
Beyond that, intermediate products overflow or underflow and the hull silently collapses to four
vertices, so rescale such input first. `Vector3` input cannot reach that range.

### Half edge mesh

`ComputeHullAsMesh` returns the hull as a half edge mesh, which gives quick access to adjacent faces:

``` c#
HalfEdgeMesh<Vector3> mesh = QuickHull.ComputeHullAsMesh(points);
foreach (Face face in mesh.Faces)
{
    HalfEdge edge = mesh.HalfEdges[face.HalfEdgeIndex];
    int neighborFace = mesh.HalfEdges[edge.Opp].Face;
}
```

Following `Next` around a face visits its vertices so that the right-hand-rule normal points out of
the hull, the same orientation as `ComputeHull` with `ccw: false`.

## Credits

Algorithm and original implementation: [akuukka/quickhull](https://github.com/akuukka/quickhull)
(public domain).
