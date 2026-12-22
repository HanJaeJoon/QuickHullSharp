# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Package icon.

## [0.1.1] - 2026-12-22

### Fixed

- The check for a planar point cloud compared a distance scaled by the length of the base
  triangle's normal with the bare epsilon, so the result depended on the unit of the coordinates.
  A solid point cloud smaller than about `1e-2` (`Vector3` input, default `epsilon`) or `3e-4`
  (double input) was treated as planar and could lose a hull vertex or repeat a vertex index in a
  triangle, and a nearly flat point cloud larger than 1 could be treated as solid and lose a
  corner. The check is now relative to the length of the normal. This is a deliberate difference
  from upstream, which has the same defect; hulls of point clouds near these limits change.
- The iteration counter and the point list pool size check no longer overflow on very large point
  clouds (about a billion hull faces, or more than 16 million points outside one face).

### Changed

- Documentation: the half edge mesh winding, the unreliability of `epsilon` below about `1e-15`
  (including `0`), the usable coordinate range of the double-precision overloads (about `1e-50`
  to `1e50`), and that only one to three points (not zero) give a degenerate hull.
- Package tags are separated properly (`Convex Hull` was published as two tags).

## [0.1.0] - 2026-11-01

### Added

- Initial C# port of [akuukka/quickhull](https://github.com/akuukka/quickhull):
  `QuickHull.ComputeHull` returns the 3D convex hull of a point cloud as a triangle mesh
  (`ConvexHull<TVertex>` with `Vertices` and `Indices`), with the `ccw`, `useOriginalIndices`
  and `epsilon` options, and `QuickHull.ComputeHullAsMesh` returns it as a half edge mesh
  (`HalfEdgeMesh<TVertex>`). Both take `Vector3` points; `QuickHull.ComputeHullFromCoordinates`
  and `QuickHull.ComputeHullAsMeshFromCoordinates` take double-precision (x, y, z) coordinates
  and return `Vector3D` vertices. The double overloads have their own names so that collection
  expressions such as `QuickHull.ComputeHull([new(0, 0, 0), ...])` and `QuickHull.ComputeHull([])`
  are not ambiguous.
- `epsilon` must be finite and non-negative: other values throw `ArgumentOutOfRangeException`
  instead of failing with `IndexOutOfRangeException` (NaN) or returning a hull that does not
  contain the points (negative or infinite).

[Unreleased]: https://github.com/HanJaeJoon/QuickHullSharp/compare/v0.1.1...HEAD
[0.1.1]: https://github.com/HanJaeJoon/QuickHullSharp/compare/v0.1.0...v0.1.1
[0.1.0]: https://github.com/HanJaeJoon/QuickHullSharp/releases/tag/v0.1.0
