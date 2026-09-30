# Changelog

## 1.1.0

- The repository now ships **two builds side by side**: an EXILED plugin and a
  LabAPI plugin. Both share the same command, config surface and badge file format.
- Projects moved under `src/` and a `CustomBadges.sln` added:
  - `src/CustomBadges-Exiled/` → `CustomBadges-Exiled.dll` (net48, EXILED)
  - `src/CustomBadges-LabAPI/` → `CustomBadges-LabAPI.dll` (net481, LabAPI)
- Added the LabAPI port. API mappings used:
  `OnEnabled/OnDisabled` → `Enable/Disable`, `RankName/RankColor` →
  `GroupName/GroupColor`, `Verified` → `PlayerEvents.Joined`,
  `Destroying` → `PlayerEvents.Left`, `CheckPermission` → `HasPermission`.
  (See README for the full table.)
- Fixed `.gitignore`: the `references/*.dll` rule contained a separator, so it was
  anchored to the repository root and no longer matched the nested
  `src/CustomBadges-Exiled/references/` folder. Changed to `**/references/*.dll`.
- EXILED plugin: `Author` is now `jikekei` instead of the `YourName` template
  placeholder, and `Name` is `CustomBadges-Exiled`.
- C# namespaces stay `CustomBadgesExiled` / `CustomBadgesLabAPI` on purpose -- a
  namespace ending in `.Exiled` shadows the EXILED root namespace and produces
  `CS0234`. Rationale is documented in the README.

## 1.0.1

- Badge storage now defaults to `badges.txt` next to the plugin config file
  (`EXILED/Configs`) instead of a `Configs/CustomBadges` folder resolved against
  the server's working directory. Relative paths in `badge_file_path` are resolved
  against the plugin config directory; absolute paths are still honoured.
- Fixed a crash when the badge file did not exist yet: the storage directory and
  file are created on plugin startup, and read/write failures are now logged
  instead of throwing (a missing or unreadable file no longer breaks a round).
- Fixed the build configuration: the project referenced three assemblies that do
  not exist (`CommandSystem`, `Exiled.Permissions.Extensions`, `MEC`) and was
  missing `Assembly-CSharp`, `Assembly-CSharp-firstpass`, `LabApi`, `Mirror`,
  `NorthwoodLib`, `YamlDotNet` and the `UnityEngine` modules, so it could not be
  compiled at all.

## 1.0.0

- Initial GitHub-ready project structure.
- Added configurable custom badge storage and rainbow badge support.
- Added `cb` RemoteAdmin command with permission checks.
