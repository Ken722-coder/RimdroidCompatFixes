# Changelog

## [1.1.0] - 2026-12-31
### Changed
- Updated mod author name to **Kiana** in `About/About.xml`.

### Added
- Added `CHANGELOG.md` to track mod updates and compatibility fixes.

---

## [1.0.0] - Initial Release
### Added
- Initial RimWorld mod structure (`About/About.xml`, `Assemblies/`, `Source/`).
- Harmony finalizer (`SafeTypeLoader.cs`) to catch `ReflectionTypeLoadException` in `Assembly.GetTypes()` when `MeleeAnim` or other mods scan `RimWorldWaylith.PrepatcherCompat`.
- `RimdroidCompatFixes.csproj` project file ready for .NET compilation.
- Load order rules (`loadAfter` Harmony and Core; `loadBefore` Hospitality and Melee Animation).
- `README.md` with build, installation, and load order instructions.
