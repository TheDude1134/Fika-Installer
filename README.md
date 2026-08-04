# IH Fika Installer (SPT 4.0.13 freeze)

This fork branch (`community-4.0.13`) builds **IH Fika Installer** for the Ironheart / community **SPT 4.0.13** stack.

It downloads **only** from TheDude1134 pinned Releases (never `project-fika` `/latest`):

| Component | Pin |
|-----------|-----|
| Plugin | [v2.3.9](https://github.com/TheDude1134/Fika-Plugin/releases/tag/v2.3.9) |
| Server | [v2.3.5](https://github.com/TheDude1134/Fika-Server-CSharp/releases/tag/v2.3.5) |
| Headless | [v1.4.15](https://github.com/TheDude1134/Fika-Headless/releases/tag/v1.4.15) |
| Headless Manager | [v1.4.0](https://github.com/TheDude1134/Fika-Headless-Manager/releases/tag/v1.4.0) |

## Download

https://github.com/TheDude1134/Fika-Installer/releases/tag/v1.1.7-community-4013

Do **not** use upstream Fika 2.4.x / Installer 1.2.0 with SPT 4.0.13.

## Build

```bash
dotnet publish -c Release -r win-x64 --self-contained true -o .\Build
```

Output: `IH Fika Installer.exe`

Upstream Project Fika is CC BY-NC-SA 4.0.
