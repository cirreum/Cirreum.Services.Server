# Cirreum.Services.Server 2.0.0-preview.1 — server services on .NET 11

The first preview of Cirreum.Services.Server 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`,** on `Cirreum.Domain` 6.0.0-preview.1. `net10.0` applications stay on 1.x.

**A duplicate record no longer shows its inner exception's text.** The 409 for an `AlreadyExistsException` listed
that message as `failures`, in every environment, so whatever raised the inner exception reached the client. The
response now carries only the exception's own message.

**Everything in 1.8.0 is included.**

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
