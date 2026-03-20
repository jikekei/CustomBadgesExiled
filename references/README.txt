Place your EXILED and SCPSL reference DLL files in this folder before building.

Required:
- CommandSystem.dll
- Exiled.API.dll
- Exiled.Events.dll
- Exiled.Permissions.Extensions.dll
- MEC.dll

Build example:
dotnet build -c Release

Or use a custom path:
dotnet build -c Release -p:ExiledReferencesDir="D:\SCPSL\References"
