<p align="center">
  <img src="assets/logo.svg" alt="OpenDS4 logo: a white controller under a cyan light bar" width="128"/>
</p>

<h1 align="center">OpenDS4</h1>

<p align="center">
  PS4 controller battery level, light bar color and turn off for Windows, in one tiny tray app.
</p>

<p align="center">
  <a href="https://github.com/azevedo1z/OpenDS4/actions/workflows/ci.yml"><img src="https://github.com/azevedo1z/OpenDS4/actions/workflows/ci.yml/badge.svg" alt="CI"/></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 and 11"/>
  <img src="https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white" alt=".NET 11"/>
  <img src="https://img.shields.io/badge/App-~350_KB-informational" alt="App size: about 350 KB"/>
  <img src="https://img.shields.io/badge/License-MIT-yellow" alt="License: MIT"/>
</p>

<p align="center">
  <img src="docs/window-dark.png" alt="OpenDS4 window in the dark theme, with a DualShock 4 at 75% battery over Bluetooth" width="400"/>
  <img src="docs/window-light.png" alt="OpenDS4 window in the light theme" width="400"/>
</p>

---

OpenDS4 is a **lightweight DualShock 4 manager for Windows**. It shows the battery level of your PS4 controller, changes the color and brightness of the light bar, and turns the controller off over Bluetooth. Then it gets out of the way.

There is **no emulation, no button remapping and no driver to install**. Games keep seeing your controller exactly as before. If you installed a full controller mapper just to see a battery percentage, this is the small alternative.

## Features

- **Battery level in the tray**: a small bar under the controller icon, and the percentage one click away
- **Light bar color**: 8 presets and a hue bar, applied every time the controller connects
- **Light bar brightness**: dim it for a dark room, or switch it off
- **Turn off the controller**: one click ends the Bluetooth connection, with no need to hold the PS button
- **Low battery warning**: under 20%, the light blinks red for 10 seconds and a message appears, even over borderless games
- **PS button opens the app**: except while a full-screen game is running
- **Works without a mouse**: use the D-pad, Cross and Circle, or the keyboard
- **Dark and light themes**: follow Windows or choose one
- **English and Portuguese**: follows the language of Windows
- **Private by design**: no account, no telemetry, no network access and no administrator rights

<p align="center">
  <img src="docs/colors.png" alt="Changing the PS4 controller light bar color on a PC with OpenDS4" width="400"/>
  <img src="docs/settings.png" alt="OpenDS4 settings: theme, start with Windows, low battery warning, connection messages and PS button" width="400"/>
</p>

## Download

Get the latest version from the [Releases page](https://github.com/azevedo1z/OpenDS4/releases/latest). There is no installer: put the file anywhere and run it.

| File | Size | Needs |
| --- | --- | --- |
| `OpenDS4.exe` | about 350 KB | [.NET 11 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/11.0) (x64) |
| `OpenDS4-self-contained.exe` | about 50 MB | Nothing |

To start it with Windows, open the settings with the gear button and turn on **Start with Windows**.

## Usage

| Action | Result |
| --- | --- |
| Left click on the tray icon | Opens the window |
| Right click on the tray icon | Quick menu: color, brightness, turn off |
| Press the PS button | Opens the window, except in full-screen games |
| D-pad or left stick, Cross, Circle | Move, select and go back in the window |
| Arrows, Enter, Esc | The same with the keyboard |

Opening the window also sends your color and brightness again, in case a game or Steam changed them.

<p align="center">
  <img src="docs/menu.png" alt="OpenDS4 tray menu: PS4 controller battery level, light color presets, brightness and turn off" width="380"/>
</p>

## How light is it?

Measured on a laptop with a Core i5-13420H and Windows 11:

| | |
| --- | --- |
| App size | 362 KB |
| Memory in the tray | 11 to 14 MB, and about 21 MB after using the window (54 MB at the start for the self-contained file) |
| CPU with no controller connected | None measurable |
| CPU in 8 hours, listening to the PS button | About 18 seconds |
| CPU in 8 hours, with the PS button setting off | A few seconds |
| Time to open the window | Under 50 ms |

OpenDS4 does not poll for controllers: Windows tells it when one connects. While it listens to the PS button, it reads the reports in groups about 10 times per second, instead of waking up for each of the 235 reports that the controller sends.

## FAQ

### How do I check the PS4 controller battery level on Windows 11 or Windows 10?

Run OpenDS4 and connect the controller. The tray icon shows the level as a bar. Hover over it, or click it, to see the percentage.

### How do I change the PS4 controller light bar color on PC?

Click the tray icon, then **Color**. Pick a preset or drag the hue bar. OpenDS4 remembers the color and applies it on every connection.

### Can I dim or turn off the light bar?

Yes. Use **Brightness** in the window, or **Light color > Off** in the tray menu.

### How do I turn off a PS4 controller connected to a PC by Bluetooth?

Click **Turn off** in the window or in the tray menu. Press the PS button to connect again. On a USB cable the button is disabled, because the cable keeps the controller on.

### Is OpenDS4 an alternative to DS4Windows?

Only for the light bar, the battery and turning the controller off. It does **not** remap buttons or emulate an Xbox controller, so it will not make a game accept a controller that it does not support.

| | OpenDS4 | A mapper such as [DS4Windows](https://github.com/hbashton/DS4Windows) |
| --- | --- | --- |
| Battery level, light bar, turn off | Yes | Yes |
| Button remapping and game profiles | No | Yes |
| Xbox controller emulation | No | Yes |
| Installs drivers | No | Yes |

### Does it work with Steam?

Steam can change the light bar too, and the last one to write wins. Open the OpenDS4 window to bring your color back.

### Why does the battery move in big steps?

The controller only reports about ten levels, and OpenDS4 does not invent a more precise number. A controller that was just fully charged reports level 8 without the cable, so OpenDS4 counts 8 as 100%, as DS4Windows does.

### What happens when I plug in the cable during Bluetooth use?

OpenDS4 moves to the cable and sends your color again, because the controller turns its light off when it gets a cable. When you unplug it, OpenDS4 goes back to Bluetooth.

### A game stopped seeing the controller. Why?

Over Bluetooth, a DualShock 4 sends its battery level only in its full report mode. Older games that use only DirectInput may not understand that mode. Exit OpenDS4 and turn the controller off and on again, or use the cable.

### Something does not work. Where do I look?

When OpenDS4 cannot talk to the controller, it writes the reason to `%LOCALAPPDATA%\OpenDS4\errors.log`. Turning the controller off or unplugging it can leave a line there too. The file stays on your PC and is safe to attach to an [issue](https://github.com/azevedo1z/OpenDS4/issues): it has no address or name of your controller.

### Windows warns me about the download. Is that expected?

Yes. The app is not signed with a paid certificate, so SmartScreen may warn about a new version. The source is here, and you can [build it yourself](#building).

## Compatibility

| Controller | Bluetooth | USB |
| --- | --- | --- |
| DualShock 4, first version (CUH-ZCT1) | Tested | Tested |
| DualShock 4, second version (CUH-ZCT2) | Supported, not tested yet | Supported, not tested yet |
| DualSense (PS5) | Not supported | Not supported |

It needs 64-bit Windows 10 or 11, and it is tested on Windows 11. With several controllers connected, OpenDS4 manages the first one.

## How it works

<p align="center">
  <img src="docs/how-it-works.svg" alt="Windows announces a controller to the session. The session sends the color, brightness and blink to the DualShock 4 in a HID report, reads its battery and buttons, and updates the tray icon, the window and the messages." width="820"/>
</p>

```
src/
├── OpenDS4.Core/        # No Windows code: reports, battery, light, warnings, navigation, settings, error log
│   ├── Controllers/     # DualShock 4 input and output reports
│   ├── Diagnostics/     # The error log
│   ├── Lighting/        # Colors, brightness and blinking
│   ├── Navigation/      # From buttons to moves in the window
│   ├── Session/         # What the app does with the controller in use
│   └── Settings/        # Settings and their file
└── OpenDS4/             # The Windows app
    ├── Devices/         # Finds, reads and controls the controller
    ├── Native/          # Windows functions
    ├── Platform/        # Startup, theme, single instance and desktop
    ├── Localization/    # Texts in English and Portuguese
    └── UI/              # Tray icon, menu, window and messages, drawn in code
tests/OpenDS4.Tests/     # Unit tests and tests of the real window
```

- **Protocol**: every byte that OpenDS4 reads or sends, with its source, is in [docs/protocol.md](docs/protocol.md).
- **Battery**: one report every 5 minutes, and when the window or the menu opens.
- **Light**: the controller has no brightness setting, so OpenDS4 sends a darker color. White goes with less red, because equal parts look salmon on the light. The controller blinks by itself, after a single command.
- **Turn off**: Windows is asked to end the Bluetooth connection, which turns the controller off.

Settings are stored in `%LOCALAPPDATA%\OpenDS4\settings.json`.

## Building

You need Windows and the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```powershell
git clone https://github.com/azevedo1z/OpenDS4.git
cd OpenDS4
dotnet test --project tests/OpenDS4.Tests
dotnet run --project src/OpenDS4
```

To create the same files as a release, use `dotnet publish src/OpenDS4 -p:PublishProfile=Small` or `SelfContained`.

Releases are automatic: [auto-release](https://github.com/azevedo1z/auto-release) reads the [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) and chooses the version.

## License

[MIT](LICENSE)

OpenDS4 is an independent project. It is not affiliated with, endorsed by or sponsored by Sony Interactive Entertainment. DualShock, DualSense, PlayStation and PS4 are trademarks of Sony Interactive Entertainment.
