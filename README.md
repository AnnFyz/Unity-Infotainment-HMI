# Unity Infotainment HMI

Automotive infotainment prototype. The HMI demonstrates serial communication, decoupled input handling and data-driven UI navigation.

**Unity:** 6.6 (`6000.7.0f1`) · **Platform:** Windows Standalone (x86-64)  
**Technologies:** C#, .NET Framework, UI Toolkit (UXML/USS), Unity Input System (1.20.1).

## Getting Started

**Windows build:** 

1. Download the Windows Standalone build from
   [GitHub Releases](https://github.com/AnnFyz/Unity-Infotainment-HMI/releases/latest).
2. Extract the ZIP archive.
3. Launch the executable.

**Unity project:**

```bash
git clone https://github.com/AnnFyz/Unity-Infotainment-HMI.git
```

1. Open the project using **Unity 6.7 LTS (6000.7.0f1)**.
2. Open the main demo scene: `Assets/Scenes/Infotainment_HMI.unity`.
3. Select Windows x86-64 and verify **Player Settings > API Compatibility Level > .NET Framework**.
4. Open the main demo scene: Assets/Scenes/Infotainment_HMI.unity
5. Enter Play Mode or build the application.

## Architecture

The navigation follows the [Model–View–Presenter (MVP) pattern](https://learn.unity.com/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns). `IInputSource` decouples serial input from the UI; a custom virtual device maps hardware events to the same Input System actions used by the keyboard. `NavigationPresenter` manages navigation state and delegates visual updates to the views.

![Architecture Diagram](Documentation/ArchitectureDiagram.svg)

## UI Architecture
The UI uses a modular, data-driven architecture with reusable UXML templates, ScriptableObjects for content, USS for styling, and C# for navigation and state management.

![Architecture Diagram](Documentation/UIArchitectureDiagram.svg)

## HMI & Input Mapping

Inspired by the modular, data-driven app
ach of the [Unity Industry HMI template](https://unity.com/blog/unity-industry-hmi-template-for-embedded-systems), the project separates feature content from presentation. `FeatureData` and `FeaturePageData` ScriptableObjects supply content to reusable UXML templates through [UI Toolkit runtime data binding](https://docs.unity.com/en-us/engine/6000.7/manual/best-practice-guides/bpg-uiad-index/data-binding). New page content can be configured independently of the navigation logic and of reusable UXML templates
Five tabs (Home, Map, Music, Vehicle, Settings) share a four-cell layout. Focus and expanded-cell styling provide visual feedback.

| Rotary board | Keyboard | Action | Function |
| --- | --- | --- | --- |
| `up` | W / ↑ | MoveUp | Previous tab |
| `down` | S / ↓ | MoveDown | Next tab |
| `left` | A / ← | MoveLeft | Previous cell |
| `right` | D / → | MoveRight | Next cell |
| `rotary ccw` | Q | Previous | Previous cell |
| `rotary cw` | E | Next | Next cell |
| `push` | Enter | Submit | Enter grid / expand or collapse cell |

Up/Down control the vertical menu;

Left/Right and rotary steps navigate the active page;

Both tabs and cells wrap around. From the menu, forward/backward navigation enters the first/last cell respectively; push enters the first cell. In detail view, left/right and rotary steps have no effect.

Both `pressed` and `released` update virtual button state. Only the `performed` phase triggers navigation, avoiding duplicate actions on release. Rotary steps generate a virtual press/release pair. Push also acts as back in detail view.


## Serial Communication

**Defaults:** 115200 baud, 8N1, no handshake, CRLF (`\r\n`) delimiter. All connection parameters are configurable in the runtime settings.
A background thread reads CRLF-delimited messages with [`SerialPort.ReadLine()`](https://learn.microsoft.com/en-us/dotnet/api/system.io.ports.serialport.readline) and queues them for main-thread processing. Invalid JSON and missing fields are skipped

```jsonl
{"button":"up","event":"pressed"}
{"button":"up","event":"released"}
{"button":"rotary","event":"cw"}
```

A background thread reads CRLF-delimited messages with `SerialPort.ReadLine()` and queues them for main-thread processing. Invalid JSON and missing fields are skipped; unsupported button/event combinations are ignored by the adapter. Explicit disconnection clears pending messages and resets virtual input state. The collapsible log retains the last 50 received messages.

## Testing Without Hardware

1. Create a virtual COM pair with [com0com](https://com0com.sourceforge.net/) (e.g. COM10 and COM11).
2. Connect [Docklight](https://docklight.de/) to COM10 and the HMI to COM11 using matching serial settings.
3. Send ASCII JSON messages terminated with actual CRLF bytes (`0D 0A`). Observe the focus, detail view and log.

Suggested checks: all seven input actions, wraparound, multiple messages, fragmented or invalid JSON, and manual disconnect/reconnect.

## Assumptions & What I Would Do With More Time

The physical rotary board was unavailable; development used the supplied protocol and virtual COM ports. Feature content demonstrates UI navigation and detail presentation rather than live vehicle, media or map services.

- Validate with real hardware and add automatic reconnection and connection-loss handling.
- Add a dedicated rotary-board simulator.
- Interactive feature controls.
