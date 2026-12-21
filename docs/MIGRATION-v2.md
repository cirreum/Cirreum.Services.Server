# Cirreum.Services.Server v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11, on `Cirreum.Domain` 6.0.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `UserProfile` as the type of `IUserState.Profile` | `IReadOnlyUserProfile` (from `Cirreum.Kernel` 3.0) |
| A 409 for a duplicate record with `failures` | `detail` only |

## New Capabilities

None.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Follow the `Cirreum.Domain` v6 migration guide.** Most of its changes reach a server through this package:
   every operation needs a check of its own, and profiles are read as `IReadOnlyUserProfile`.
3. **If a client reads `failures` from a 409 for a duplicate record,** read `detail` instead. The failures held
   text of the inner exception.

## What Didn't Change

- The registration methods, the middleware and the problem-details shape.

## Downstream Package Impact

A package built on this one moves to `net11.0` with a major of its own.
