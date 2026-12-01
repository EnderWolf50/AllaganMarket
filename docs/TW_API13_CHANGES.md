# AllaganMarket Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Critical-Impact/AllaganMarket> (remote `upstream`, default branch `main`). Fork: <https://github.com/EnderWolf50/AllaganMarket> (remote `origin`, default branch `api13`).
- Base: `334b5036bc58c3266848c93ed33be01889b05647` ("1.2.0.5", 2025-10-17, tag `1.2.0.5`). At this commit `AllaganMarket/AllaganMarket.csproj` uses `Dalamud.NET.Sdk/13.1.0`, targets `net9.0-windows`, uses lockfile restore (`AllaganMarket/packages.lock.json`), consumes `AllaganLib.*` `1.3.7` via NuGet, and leaves `<Version>1.0.0.0</Version>` unchanged (matching upstream's initial commit `7a37ec0e`; the release version `1.2.0.5` comes from the git tag and `AllaganMarket/CHANGELOG.md`).
- Evidence: the next upstream commit moving off API 13 is `b03a6a54050fa22b4212455fa3d30c95cc3de103` ("1.3.0.0", 2025-12-22), whose first parent is the base. It moves `Dalamud.NET.Sdk` from `13.1.0` to `14.0.1` and updates `AllaganLib.*` to `2.0.0`, `DalaMock.*` to `4.0.0`, and `Microsoft.Extensions.Hosting` to `10.0.1`.
- Submodules: none.
- Other remotes compared: `reference` (<https://github.com/cycleapple/AllaganMarket>, branch `api13-tw`, tip `9c7a9c84b91db423ca48fd14e3ad908c8fee2739`, merge base `334b5036bc58c3266848c93ed33be01889b05647`, identical to our base). Its four commits since the base were audited and none were ported:
  - `b969a07` ("Build Allagan Market 1.2.0.6 for Taiwan API13"): version bump (`1.0.0.0` -> `1.2.0.6`), fork URLs in `AllaganMarket/AllaganMarket.csproj` and `AllaganMarket/AllaganMarket.json`, and `SOURCE_AUDIT.md`. Skipped (metadata/versioning).
  - `dbc241c` ("Localize Allagan Market for Traditional Chinese") and `88ec170` ("Fix localized table column identifiers"): Traditional Chinese UI localization across 65 files plus a fix for column `Name` vs `RenderName` identifiers broken by its own localization, and version bumps to `1.2.0.7`/`1.2.0.8`. Skipped (interface localization).
  - `9c7a9c8` ("fix: restore Taiwan 7.3 market price signature", 2026-07-30): reverted `AllaganMarket/Services/MarketPriceUpdaterService.cs` line 24 from `48 8B D7 41 8B CE` (upstream `1.2.0.5`) back to `48 8B D7 8B CE` (upstream `1.2.0.4`) and bumped version to `1.2.0.9`. Skipped because scanning the current Taiwan `ffxiv_dx11.exe` (`ffxivgame.ver` `2026.11.05.0000.0000`) shows `48 8B D7 8B CE` has 0 matches whereas upstream `1.2.0.5`'s `48 8B D7 41 8B CE` has 1 exact match.

## Changes

- Localize sales table headers through RenderName and the settings sidebar through the existing category formatter. AllaganLib.Interface 1.3.7 uses RenderName in both drawing and its CSV export. Sales exports use the existing CSV writer with each column’s English Name and current filtered or unfiltered rows.
- Traditional Chinese (Taiwan) interface localization: added `AllaganMarket/Loc.cs`, embedded `AllaganMarket/Localization/zh-TW.json` (254 catalog entries) in `AllaganMarket/AllaganMarket.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the player-facing strings of the windows, overlays, menus, settings, features, column help texts, chat and server info bar notifications and command help in `Loc.T`/`Loc.F` (active only while Dalamud's `UiLanguage` is `tw`, English otherwise). `AllaganMarketPlugin` calls `Loc.Init` in its constructor and re-implements `IDisposable` (`public new void Dispose()`, since `HostedPlugin.Dispose` is not virtual) to call `Loc.Dispose`. Hard-coded `Punchline` and `Description` in `AllaganMarket/AllaganMarket.json`. Left in English on purpose: the plugin and window names, table column names (AllaganLib uses a column's `Name` as its filter ImGui ID and as the CSV export header, `RenderTable.cs:145` in AllaganLib 1.3.7), table cell values (`true`/`false`, `N/A`, `HQ`/`NQ`), CSV headers, the English time units the search parser reads (`Extensions/StringExtensions.cs`), and every string drawn by AllaganLib itself.
- Kept-English decisions (the user's sheet): the three retainer overlay window names show 僱員列表覆蓋層, 僱員販售列表覆蓋層 and 僱員販售覆蓋層 through `Loc.Label` (added to `AllaganMarket/Loc.cs`; the English stays the ImGui ID), and every World in a translation now says 伺服器 (the World column header and help, the sale summary grouping, 找不到伺服器, 所有僱員／伺服器, 未知伺服器). The IsHQ column's `true`/`false` stay English: AllaganLib.Interface 1.3.7 `BooleanColumn` draws them as the choices of its `ChoiceColumnFilter` and compares the chosen value against `CurrentValue`, so they cannot change without a logic change.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. Pass it explicitly as `DalamudLibPath`. Because upstream keeps `<Version>1.0.0.0</Version>` in `AllaganMarket/AllaganMarket.csproj` and versions releases from git tags (`1.2.0.5` at the base), pass `Version`, `AssemblyVersion`, and `FileVersion` when building a release package.

Build command, run from the repository root:

```powershell
$lib = "$env:DALAMUD_HOME\"
dotnet restore AllaganMarket/AllaganMarket.csproj --locked-mode "-p:DalamudLibPath=$lib" -p:Configuration=Release --nologo
dotnet build AllaganMarket/AllaganMarket.csproj -c Release --no-restore "-p:DalamudLibPath=$lib" --nologo
```

Last verified build: 2026-11-29, commit `334b5036bc58c3266848c93ed33be01889b05647` (via the home repo's `scripts/build_plugins.py`; source is identical to `HEAD`, with only `AGENTS.md` and `docs/TW_API13_CHANGES.md` added on top):

- Project: `AllaganMarket/AllaganMarket.csproj` (`net9.0-windows`, `Dalamud.NET.Sdk/13.1.0`, locked restore).
- `DalamudApiLevel`: 13.
- DLL `AssemblyVersion`: `1.0.0.0` (from csproj without `buildProperties`; `1.2.0.5` when built with `Version=1.2.0.5`, `AssemblyVersion=1.2.0.5`, `FileVersion=1.2.0.5`).
- Published manifest `AssemblyVersion` (home repo `scripts/build_plugins.py` with `twPatch` 1): `1.0.0.1` as currently built without `buildProperties`; `1.2.0.501` once `buildProperties` passes `1.2.0.5`.
- Unstamped package: `AllaganMarket/bin/Release/AllaganMarket/latest.zip` (SHA-256 `fc611ab496a9b59097470154a0a3d93e59fe3b4018c2f6789cc28d70d9dcd487`).
- Staged package (home repo `.local/packages/AllaganMarket/latest.zip`): SHA-256 `7961fb96e309e347b1653c3794e48053b3ee098e5985dd0e7313d0f2854c757b`.

## Runtime verification

Confirmed in game: none.

Offline mechanical checks verified against the Taiwan 7.3 client installation (`ffxivgame.ver` `2026.11.05.0000.0000`) on 2026-11-29:

- Signature scan: 3 patterns (3 distinct), 0 missing (`0` missing outside FFXIVClientStructs):
  - `AllaganMarket/Services/InventoryService.cs:26` (`ContainerInfoDetour`): 1 match.
  - `AllaganMarket/Services/MarketPriceUpdaterService.cs:24` (`ItemMarketBoardInfoDetour`, `48 8B D7 41 8B CE`): 1 match.
  - `AllaganMarket/Services/MarketPriceUpdaterService.cs:29` (`ItemRequestStartPacketDetour`): 1 match.
- Codebase audit: no `ClientLanguage` switches, no explicit `ClientLanguage.English` / `Language.English` Lumina sheet reads, no `World.IsPublic` filtering, and no chat-log or game-dialog text matchers in `AllaganMarket` source. All Lumina sheets (`Item`, `Recipe`, `World`, `ClassJob`) use the default client language.

Pending in the Taiwan client:

- With Dalamud language set to `tw`, open `/allaganmarket`, `/amconfig`, the configuration wizard and the three retainer overlays, trigger an undercut and a sale chat message and the server info bar entry, and verify they show Traditional Chinese; then switch Dalamud to English and verify they revert to English.
- Load and reload AllaganMarket, verify `/allaganmarket`, `/amarket`, `/amconfig`, DTR bar entry, title menu button, and first-run wizard.
- Open retainers and market board listings to verify all three hooked packet handlers (`ContainerInfoDetour`, `ItemMarketBoardInfoDetour`, `ItemRequestStartPacketDetour`) and wire packet layouts (`GameInterop/ContainerInfo.cs`, `GameInterop/RetainerMarketItemPrice.cs`, `GameInterop/MarketBoardItemRequest.cs`).
- Add, update, and remove a retainer market listing to verify custom fixed offsets in `AllaganMarket/Agents/AgentRetainer.cs` (`Size = 0x4B84`, `SelectedSlot` `+0x5C`, `CurrentPrice` `+0x4B7C`, `AdjustingPrice` `+0x4B80`) and `RetainerMarketService.RetainerItemCommandDetour`.
- Verify `RetainerList`, `RetainerSellList`, and `RetainerSell` overlays, highlighting (`HighlightingService` component/text node IDs `27`/`11` and `11`/`3`), "Copy to Game" price fill (`AddonRetainerSell->AskingPrice->SetValue`), and `AtkOrderService` (`RetainerSellList` `AtkValues` index 15, stride 13).
- Verify local market-board price caching and undercut/sale chat notifications, and observe whether Universalis API/websocket queries return data or degrade cleanly for Taiwan world IDs.

- Pending in game: In tw, check the settings sidebar and the current sales, sale history and sale summary headers, including 是否為優質？. Export filtered and unfiltered CSVs and check the English headers. Switch to English and reload to verify the original header and category wording.
- Pending in game (kept-English decisions): with Dalamud language `tw`, open the retainer list, sell list and sell windows with the overlays shown and check they still attach and open; check the World column header and the World texts in the main window say 伺服器; switch to English and check the overlays and World texts are English again.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `b03a6a54050fa22b4212455fa3d30c95cc3de103`; the base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually only after confirming API 13 compatibility, `AllaganLib.*` compatibility, and Taiwan binary signature/offset compatibility. Keep the base above when rebuilding or distributing this branch.
