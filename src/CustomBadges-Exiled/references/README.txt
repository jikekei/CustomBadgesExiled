Place the EXILED assemblies this project compiles against in this folder.

Required:
- Exiled.API.dll
- Exiled.Events.dll
- Exiled.Permissions.dll

They ship in the ExMod.Exiled NuGet package, one folder per version:
  %USERPROFILE%\.nuget\packages\exmod.exiled\<version>\lib\net48\

Use the version that matches the EXILED build your server runs. To check it,
open the file properties of the Exiled.API.dll inside your server's EXILED
folder and read the version on the Details tab.

Example (EXILED 9.14.2):
  copy %USERPROFILE%\.nuget\packages\exmod.exiled\9.14.2\lib\net48\Exiled.API.dll .
  copy %USERPROFILE%\.nuget\packages\exmod.exiled\9.14.2\lib\net48\Exiled.Events.dll .
  copy %USERPROFILE%\.nuget\packages\exmod.exiled\9.14.2\lib\net48\Exiled.Permissions.dll .

You do NOT need to copy the game or engine assemblies here. Assembly-CSharp,
Assembly-CSharp-firstpass (MEC), CommandSystem.Core, LabApi, Mirror, NorthwoodLib,
YamlDotNet and the UnityEngine modules are read straight from your SCP:SL server
through the ScpslManagedDir property in CustomBadges-Exiled.csproj.

Build (from the repository root):
dotnet build CustomBadges.sln -c Release
# or just this project:
dotnet build src/CustomBadges-Exiled/CustomBadges-Exiled.csproj -c Release

Override the paths if your layout differs:
dotnet build -c Release -p:ExiledReferencesDir="D:\SCPSL\ExiledDlls" -p:ScpslManagedDir="D:\SCPSL\SCPSL_Data\Managed"

The *.dll files in this folder are git-ignored on purpose - do not commit them.
