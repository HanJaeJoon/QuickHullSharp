---
title: "Planarity test is scaled by the normal length, a deliberate difference from upstream"
author: Jaejoon
date: 2026-12-22
branch: HanJaeJoon/release-prep
cost: { minutes: 1, tokens: 2467 }
id: l-45302caf
scope: repo
status: active
src: agent
touches:
  - src/QuickHullSharp/QuickHullBuilder.cs
---

## Decided
QuickHullBuilder.SetupInitialTetrahedron compares the distance to the base triangle plane with _epsilon * sqrt(plane.SqrNLength), not with the bare _epsilon as upstream akuukka/quickhull does. GetSignedDistanceToPlane is relative to the unnormalized normal, so upstream's comparison depends on the coordinate unit: with default epsilon a solid cloud smaller than about 1e-2 (Vector3) or 3e-4 (double) took the planar path and lost a hull vertex (prism scaled by 1e-5), and a near-planar cloud larger than 1 was treated as solid and lost a corner. Found by fuzzing in the 0.1.1 maintenance pass; round 1's 'pure scaling does not change the hull' only compared volume and missed it. RegressionTests covers both directions.

## Ruled out
epsilon = 0 and double coordinates beyond about 1e-50..1e50 also give wrong hulls silently (rounding noise passes AddPointToFace; d*d and SqrNLength overflow or underflow). These were documented only, not changed: rejecting 0 or throwing on magnitude would be a behavior change that needs the maintainer's approval.

## Watch out
When comparing against upstream output, hulls of clouds near those size limits differ on purpose.
