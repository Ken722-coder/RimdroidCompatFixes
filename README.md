# Rimdroid Compatibility Fixes

This mod package fixes the `MeleeAnim` `ReflectionTypeLoadException` caused by `RimWorldWaylith.PrepatcherCompat` and sets up the proper `About.xml` load order before `Hospitality` and `MeleeAnim`.

## Folder Structure
- `About/About.xml` — Mod metadata and load order rules (`loadAfter` Harmony/Core, `loadBefore` Hospitality/MeleeAnim).
- `CHANGELOG.md` — Version history and changes.
- `Source/RimdroidCompatFixes/SafeTypeLoader.cs` — Harmony finalizer that catches `ReflectionTypeLoadException` in `Assembly.GetTypes()` and returns only valid loaded types.
- `Source/RimdroidCompatFixes/RimdroidCompatFixes.csproj` — C# project file to build the `.dll`.
- `Assemblies/` — Place the compiled `RimdroidCompatFixes.dll` here.

## How to Build & Install
1. **Compile (Required for C# patches to run):**
   Open a terminal in `Source/RimdroidCompatFixes/` and run `dotnet build -c Release` (after updating the `HintPath` entries in the `.csproj` to point to your RimWorld `Assembly-CSharp.dll` and Harmony `0Harmony.dll`). The output `.dll` will be placed directly into `Assemblies/`.
2. **Install into RimWorld:**
   Copy the `RimdroidCompatFixes` folder into your RimWorld `Mods/` directory.
3. **Load Order:**
   - Harmony (`brrainz.harmony`) at the very top
   - Core & DLCs
   - `Rimdroid Compatibility Fixes`
   - `Hospitality` (update to a 1.7-compatible version if `MissingMethodException` persists on `Pawn_HealthTracker::MakeDowned`)
   - `Melee Animation`
