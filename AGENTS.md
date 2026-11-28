# AllaganMarket Taiwan API 13 branch

`api13` keeps Critical-Impact/AllaganMarket at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep `<Version>1.0.0.0</Version>` in `AllaganMarket/AllaganMarket.csproj`; upstream tags releases (`1.2.0.5`) without bumping the project file, so release builds pass `Version`, `AssemblyVersion`, and `FileVersion` via MSBuild properties.
- Keep upstream `1.2.0.5`'s `48 8B D7 41 8B CE` signature in `AllaganMarket/Services/MarketPriceUpdaterService.cs`; the older `48 8B D7 8B CE` pattern from `cycleapple/AllaganMarket` commit `9c7a9c8` has zero matches in the current Taiwan executable (`2026.11.05.0000.0000`).
