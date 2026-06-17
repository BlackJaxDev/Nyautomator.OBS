# Nyautomator OBS Module

OBS Studio integration module for Nyautomator. It owns the OBS WebSocket client, discovery, runtime connection participant, automation nodes, event ingestion, dashboard card, settings card, and module packaging.

## Source Layout

- `src/Nyautomator.OBS`: OBS WebSocket protocol client, discovery, event manager, and request helpers.
- `src/Nyautomator.Automation.OBS`: OBS automation events, reactions, option providers, and event source registration.
- `src/Nyautomator.Runtime.Integrations.OBS`: Runtime participant that connects configured OBS WebSocket endpoints.
- `src/Nyautomator.Module.OBS`: Module entrypoint and HTTP API handler.
- `module/module.json`: Nyautomator module contribution manifest.
- `module/assets`: OBS icon, settings UI, and graph template assets.

## Build

From this module directory:

```powershell
dotnet build .\Nyautomator.OBS.slnx
```

Standalone binary-reference build:

```powershell
dotnet restore .\Nyautomator.OBS.slnx -p:UseNyautomatorProjectReferences=false -p:NyautomatorReferencePath=C:\Path\To\NyautomatorDlls\
dotnet build .\Nyautomator.OBS.slnx --no-restore -p:UseNyautomatorProjectReferences=false -p:NyautomatorReferencePath=C:\Path\To\NyautomatorDlls\
```

## Packaging

```powershell
.\scripts\pack-module.ps1 -Configuration Release -UseNyautomatorProjectReferences false -NyautomatorReferencePath C:\Path\To\NyautomatorDlls\
```

The package contains only OBS-owned assemblies, required third-party dependencies, `module.json`, and `module/assets/**`. Host SDK assemblies remain compile-time references and are intentionally excluded.
