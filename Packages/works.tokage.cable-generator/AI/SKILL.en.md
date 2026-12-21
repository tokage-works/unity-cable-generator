---
name: procedural-cable-generator
description: Make cable meshes from C# scripts with the Unity editor extension "Procedural Cable Generator" (TokageWorks). Use it when asked to connect equipment with cables, run a power cable along the floor, or wrap a cable around a mic stand in a VRChat world or any Unity scene; when writing code that uses CableAutoRouter or CableConnection; when rebuilding cables after equipment has moved; when changing the connectors or preset of existing cables; and when rebuilding meshes after updating the tool.
---

# Using Procedural Cable Generator from scripts

A Unity editor extension that makes meshes of cables resting on floors and desks (Unity 2022.3, editor only). People use its window (`Tools > TokageWorks > Cable Generator`), and the same work can be asked for from C#. The entry points are `TokageWorks.CableAutoRouter` and `TokageWorks.CableConnection`.

One cable is one `CableConnection`: where it starts, where it ends, and which preset. Hand it over and the tool shapes the cable, settles it with gravity, saves the mesh as an asset and puts it in the scene. When the call returns, settling is already done (there is nothing else to call afterwards).

This is the English version of `SKILL.md`. The window and its log lines are in English when "Language / 言語" (bottom of the window's first screen) is English, or is Auto and Unity itself is not in Japanese; the manual is `Manual/CableGenerator_Manual.en.md`.

## Steps

When making new cables, start here. To fix cables that already exist, read "Fixing existing cables"; after updating the tool, read "After updating the tool".

1. Look at the scene. Collect the hierarchy paths of the equipment and of the ports (markers placed at sockets); `CableAutoRouter.ListPorts()` lists them.
2. Write an array of `CableConnection` and pass it to `CableAutoRouter.ConnectAllReport`.
3. Read the failures and notices in the returned `Report`, fix the cause, and pass the array again. `CableAutoRouter.Describe(cable)` lets you check what a finished cable contains.
4. Save the scene.

## Running code in Unity

Put the script in a folder named `Editor` (for example `Assets/Editor/WireBooth.cs`). It is editor-only code, so it breaks the build anywhere else.

| Situation | How to run |
|---|---|
| A person has the project open in Unity | Make it a static method with `[MenuItem("Tools/Wire Booth")]` and ask the person to click the menu. If you have a tool that runs code in Unity (MCP and the like), call it with that |
| The project is not open | `Unity.exe -batchmode -quit -projectPath <project> -executeMethod WireBooth.Run -logFile <log>`. Open the scene in the method and save at the end (example below). Write the results to the log with `Debug.Log` |

Batch mode cannot run while the same project is open in Unity. Never close a Unity that a person has open without asking.

## Ports and hierarchy paths

A port is an empty object (a Transform only, no children) placed at a socket of the equipment. Its position is the center of the socket hole at the height of the equipment's surface, +Z is the direction the cable leaves the equipment, and +Y is the top of the connector.

- `fromPath` and `toPath` are hierarchy paths from the scene root (`Booth/Mixer/Port_Power`). When siblings share a name, add a 0-based number like `Name[1]`. Build paths with `CableAutoRouter.GetPath(transform)` instead of typing them.
- When a port's name carries a matching connector like `[rca]`, write the path with that name as it is (`Booth/Mixer/Port_In1 [rca]`; the space and `[rca]` are part of the name, and are not the sibling number `[1]`).
- If the equipment has no port, make one first: `new GameObject("Port_Power")` as a child of the equipment, positioned and oriented as above. A name that starts with `Port` also shows up in the window's list.
- Writing the matching connector in the name, like `Port_Out [hdmi]`, lets the tool warn people when a cable with a different connector is plugged in. Wall outlets and power strip sockets are `ac-plug`, which fits 2-pin (Type A) and grounded 3-pin (Type B) plugs and the body of an AC adapter. Names you can write: `rca`, `usb-a`, `usb-b`, `usb-c`, `xlr-male`, `xlr-female`, `phone`, `mini-plug`, `ac-plug`, `iec-c13`, `iec-c14`, `c-type-30a`, `dc-plug`, `hdmi`, `lan`, `speakon`, `dmx-male`, `dmx-female`, `bnc`, `vga`, `dvi`, `dsub25`, `centronics`.
- A cable remembers its ports by hierarchy path. Renaming or re-parenting a port, or any object above it, afterwards breaks rebuilding (use `CableAutoRouter.RewritePathsReport` to rewrite the paths).

### Ports without a connector mark

A port whose name has no mark like `[rca]` accepts anything. Choose the usual connector from the kind of equipment, and say in your report when you guessed.

| Port | Usual cable | Preset and direction |
|---|---|---|
| Microphone → mixer mic input | XLR | `xlr`, from is the microphone |
| Mixer main out → powered speaker or amplifier | XLR (sometimes phone) | `xlr`, from is the mixer |
| Amplifier → passive speaker | speakON | `speakon` |
| Player, CDJ, turntable → DJ mixer | RCA, two cables for left and right | two `rca` (right `Red`, left `White`) |
| Guitar, keyboard → amplifier or mixer | Phone | `phone`, `guitar-curl` |
| Headphones | Mini plug or phone | `headphone-curl` |
| Lighting console → fixture, fixture → next fixture | DMX | `dmx`, from is the receiving side (the fixture's input) |
| PC, playback device → monitor or projector | HDMI | `hdmi` |
| PC → audio interface or controller | USB | `usb-a-b`, from is the PC |
| PC, equipment → hub or router | LAN | `lan` |
| Outlet, power strip → power inlet of larger equipment | Power cable | `power-standard`, from is the outlet |
| Outlet, power strip → small equipment or a laptop | AC adapter | `ac-adapter-wall`, from is the outlet |

With XLR, the female plug goes into the side that sends the signal (microphone, mixer output). `xlr` has the female plug at the start, so make `from` the sending side. DMX is the opposite: the female plug goes into the receiving side. Treat a speaker as powered when it has a power inlet (or a power cable), passive when it has none. When you cannot tell, ask the person or say in your report which one you chose.

## Smallest example: connect two pieces of equipment

```csharp
using TokageWorks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WireBooth
{
    [MenuItem("Tools/Wire Booth")]
    public static void ConnectDevices()
    {
        var list = new[]
        {
            new CableConnection
            {
                name = "Rca_Player_Mixer",
                fromPath = "Booth/Player/Port_Out",
                toPath = "Booth/Mixer/Port_In1",
                preset = "rca",
                slack = 0.2f,
            },
            new CableConnection
            {
                name = "Pwr_Mixer",
                fromPath = "Booth/PowerStrip/Port_Outlet1",
                toPath = "Booth/Mixer/Port_Power",
                preset = "power-2p-iec",
            },
        };
        // Parent for the new cables (null puts them at the scene root)
        GameObject parent = GameObject.Find("Booth/Cables");
        CableAutoRouter.Report report = CableAutoRouter.ConnectAllReport(
            list, "Assets/CableGenerator/Cables", parent != null ? parent.transform : null, true);
        Log(report);
    }

    // Tell success from failure by the type, not by words in the text
    static bool Log(CableAutoRouter.Report report)
    {
        foreach (CableAutoRouter.Result r in report.results)
        {
            if (r.Failed) Debug.LogError(r.line);                               // nothing was made
            else if (r.kind == CableAutoRouter.ResultKind.Unchanged) Debug.Log(r.line); // its ports did not move, so it was left unchanged
            else if (!string.IsNullOrEmpty(r.message)) Debug.LogWarning(r.line); // made, with a notice
            else Debug.Log(r.line);
        }
        return report.Ok;
    }
}
```

The save folder is created if it does not exist. When the last argument of `ConnectAllReport` is `true`, each cable rests on the cables made before it. The preset's start connector goes to `fromPath` and its end connector to `toPath` (with `power-2p-iec`, `fromPath` is the outlet and `toPath` is the equipment).

In batch mode, open the scene first and save at the end.

```csharp
    public static void RunInBatch()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Booth.unity");
        ConnectDevices();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
    }
```

## Fields of CableConnection

| Field | Meaning |
|---|---|
| `name` | Name of the cable (object and asset) |
| `fromPath`, `toPath` | Hierarchy paths of the start and end ports |
| `preset` | Preset id (table below). Empty gives an 8 mm cable without connectors |
| `slack` | Slack. 0.2 makes it 20% longer than the route (default 0.2) |
| `length` | Length in meters. Wins over `slack`. Raised if too short, with a notice |
| `waypoints` | Points to pass through (world space), in order from the `fromPath` side to the `toPath` side. No point is needed where the cable turns around an edge, such as going from a desk down to the floor (settling makes it follow the edge) |
| `waypointPinned` | `true` makes the cable always pass through that point (Pin). Otherwise the point only guides the initial shape (Guide) |
| `waypointPull` | 0 to 1. Above 0, the cable is pulled toward the point while settling (it lets go if weight or a desk wins) |
| `waypointFastener`, `waypointNormal` | `"Tape"` or `"Clip"` fastens the cable to a surface at that point. Give a point on the surface in `waypoints`. `waypointNormal` is the surface normal; if omitted, the surface is taken to face up (floor or desk) |
| `fastenInterval` | Above 0, fastens at this interval (m) between fastening points that lie in a straight line |
| `fastenTapeColor` | Tape color: `White`, `Black`, `Silver` |
| `wraps` | Wraps around poles (array of `CableWrapSpec`): `axisStart`, `axisEnd` (two points on the pole's axis, in world space; either order works, the wrap starts from the side the cable comes from; the two ends of the stretch to wrap are enough, not the whole pole), `rodRadius` (pole radius), `turns` (number of turns; 0 decides it from the length; negative winds the other way), `jitter` (unevenness 0 to 1, default 0.3) |
| `bundleWithPath` | Hierarchy path of a saved cable to bundle with. Fastens next to that cable's fastening points. `waypoints` are not used |
| `startConnector`, `endConnector` | Connector overrides (list below) |
| `startPlugReversed`, `endPlugReversed` | `true` plugs the AC adapter body (`AcAdapter`) into the outlet turned 180°. The cord comes out of the top of the body (by default, the bottom). Not for other connectors |
| `connectorColor` | Connector band color: `Red`, `White`, `Yellow`, `Black` |
| `color` | Cable color: `Black`, `White`, `Gray`, `Red`, `Blue`, `Yellow`, `Green` |
| `tripleCord` | `true` makes a triple cord (yellow, white and red AV cable) |
| `useFromDirection`, `useToDirection` | Whether the cable leaves the port straight along its +Z (default true) |
| `diameter`, `seed` | Diameter override (m) and random seed (same seed, same shape) |

### Presets

For presets with an arrow (→), the connector on the left goes on the start (the from side) and the one on the right on the end (the to side). For equipment power: if the equipment has an IEC C13 inlet, use a power cable (grounded 3-pin Type B, or 2-pin Type A); if it has a DC inlet, use an AC adapter.

| Id | What it is |
|---|---|
| `power-standard`, `power-heavy` | Power cable (grounded 3-pin Type B plug → IEC C13; standard / thick and stiff) |
| `power-2p-iec` | Equipment power cable (2-pin Type A plug → IEC C13) |
| `iec-extension` | Power extension (IEC C14 → C13) |
| `extension-reel` | Extension cord (grounded 3-pin plug) |
| `mains-c30` | Mains feeder (C-type 30A, thick) |
| `dc-adapter`, `dc-adapter-angled` | AC adapter cord (DC plug on one end; straight / right-angle) |
| `ac-adapter-wall` | AC adapter (body that plugs into the outlet → DC plug) |
| `rca`, `av-rca` | RCA (single / three-color triple cord) |
| `xlr`, `mic-xlr-phone` | XLR (female → male) / microphone cable (XLR → phone) |
| `phone`, `mini-plug`, `speakon` | 6.3 mm phone / 3.5 mm mini plug / speakON (both ends) |
| `headphone-curl`, `guitar-curl` | Coiled cords (mini plug / phone) |
| `dmx`, `bnc` | DMX (5-pin) / BNC (coaxial) |
| `hdmi`, `vga`, `dvi` | Video cables (both ends) |
| `usb-a-b`, `usb-c`, `thin-usb-a-c`, `lan`, `printer` | USB, LAN, printer |
| `multicore` | Thick multicore cable (speakON on both ends) |
| `neat`, `casual`, `gathered` | Lay styles only (Neat / Casual / excess bundled up) |

### Connectors

`Rca`, `UsbA`, `UsbB`, `UsbC`, `XlrMale`, `XlrFemale`, `Xlr5Male`, `Xlr5Female`, `Phone`, `MiniPhone`, `MiniPhoneL`, `Speakon`, `Bnc`, `Hdmi`, `Vga`, `Dvi`, `DSub25`, `Centronics36`, `Rj45`, `AcPlug2P`, `AcPlug2PE`, `AcAdapter`, `IecC13`, `IecC14`, `CType30A`, `DcPlug`, `DcPlugL`, `None`

## Example: run power along the floor and fasten it

For fastening points, give points on the surface. `Physics.Raycast` downward gives the floor height reliably.

```csharp
    [MenuItem("Tools/Wire Floor Power")]
    public static void FloorPower()
    {
        var c = new CableConnection
        {
            name = "Pwr_Floor",
            fromPath = "Room/WallOutlet/Port_Outlet1",
            toPath = "Booth/PowerStrip/Port_Cord",
            preset = "extension-reel",
            // Down by the wall, then straight across the floor
            waypoints = new[] { OnFloor(0.2f, 3.0f), OnFloor(2.6f, 3.0f), OnFloor(2.6f, 1.2f) },
            waypointFastener = new[] { "Tape", "Tape", "Tape" },
            fastenInterval = 0.6f,
            fastenTapeColor = "Black",
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }

    // The point on the floor right below (x, z)
    static Vector3 OnFloor(float x, float z)
    {
        RaycastHit hit;
        if (Physics.Raycast(new Vector3(x, 3f, z), Vector3.down, out hit, 10f)) return hit.point;
        return new Vector3(x, 0f, z);
    }
```

## Example: wrap around a mic stand

```csharp
    [MenuItem("Tools/Wire Mic Stand")]
    public static void MicStand()
    {
        Transform stand = GameObject.Find("Stage/MicStand/Pole").transform;
        var c = new CableConnection
        {
            name = "Mic_1",
            // xlr is female → male. The female end (start) goes into the mic, the male end into the mixer input
            fromPath = "Stage/MicStand/Port_Mic",
            toPath = "Stage/Mixer/Port_Mic1",
            preset = "xlr",
            wraps = new[]
            {
                new CableWrapSpec
                {
                    // Two points on the pole's axis (its center, not its surface)
                    axisStart = stand.position + Vector3.up * 0.2f,
                    axisEnd = stand.position + Vector3.up * 1.3f,
                    rodRadius = 0.012f,
                },
            },
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }
```

## Example: make a port on equipment that has none, then connect

The center of a face is taken from the visible box of the equipment (`Renderer.bounds`). If the equipment is rotated at an angle the position will be off, so adjust it afterwards.

```csharp
    [MenuItem("Tools/Wire Speaker")]
    public static void Speaker()
    {
        Transform speaker = GameObject.Find("Stage/Speaker").transform;
        // Make it at the center of the back face (the speaker's -Z face)
        Transform port = AddPort(speaker, "Port_In [speakon]", -speaker.forward);
        var c = new CableConnection
        {
            name = "Spk_1",
            fromPath = "Stage/Mixer/Port_Main_Out",
            toPath = CableAutoRouter.GetPath(port),
            preset = "speakon",
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }

    // Make a port at the center of the equipment's face that points in the outward direction (world space). +Z points out of the equipment
    static Transform AddPort(Transform device, string name, Vector3 outward)
    {
        outward = outward.normalized;
        Renderer[] renderers = device.GetComponentsInChildren<Renderer>();
        Bounds b = renderers[0].bounds;
        foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
        float half = Mathf.Abs(outward.x) * b.extents.x + Mathf.Abs(outward.y) * b.extents.y + Mathf.Abs(outward.z) * b.extents.z;
        var port = new GameObject(name).transform;
        port.SetParent(device, true);
        port.position = b.center + outward * half;
        port.rotation = Quaternion.LookRotation(outward, Mathf.Abs(outward.y) > 0.9f ? Vector3.forward : Vector3.up);
        return port;
    }
```

## Example: look at the scene and check finished cables

Both only read; nothing is changed. Use them to collect ports before wiring, and to check after making or rebuilding cables.

```csharp
    [MenuItem("Tools/Inspect Cables")]
    public static void Inspect()
    {
        // ports: hierarchy path, connector mark, position and outward direction, cables plugged in
        foreach (CablePortInfo p in CableAutoRouter.ListPorts())
        {
            Debug.Log(p.path + " tag=" + p.tag + " position=" + p.position + " outward=" + p.outward + " inUse=" + p.InUse);
        }
        // cables: connectors, length, number of fasteners and wraps, whether the ends sit on their ports
        GameObject parent = GameObject.Find("Booth/Cables");
        foreach (CableInfo c in CableAutoRouter.DescribeUnder(parent != null ? parent.transform : null))
        {
            if (c.EndsMatch) Debug.Log(c.line);
            else Debug.LogWarning(c.line); // an end is off its port (for example after equipment was moved)
        }
    }
```

| `CablePortInfo` | Meaning |
|---|---|
| `path` | Hierarchy path; can be written as is into `fromPath` / `toPath` |
| `tag`, `connectors` | The text inside [ ] in the name, and the connectors that fit (empty without a mark) |
| `position`, `outward` | Position and outward direction (world space) |
| `cables`, `InUse` | Cables plugged in, and whether there is at least one |

`ListPorts(device.transform)` returns only the ports under it. Only empty objects that have no children and whose names start with `Port` count as ports.

| `CableInfo` | Meaning |
|---|---|
| `fromPath`, `toPath`, `from`, `to` | Recorded ports, and the Transforms found now (null when not found) |
| `startConnector`, `endConnector` | Connectors at both ends |
| `startPlugReversed`, `endPlugReversed` | Whether the connector is plugged in turned 180° (AC adapter body only) |
| `preset` | Id of the preset that the current settings match. Empty when none matches ("Custom" in the window) |
| `color`, `connectorColor` | Cable color, and connector band color |
| `scripted` | Whether the cable was made by a script. It is rebuilt from the record written when it was made (false once a person opens and saves it in the window) |
| `length`, `diameter` | Length and thickness (m) |
| `fasteners`, `wraps` | Number of fastened points and of wraps around poles |
| `waypoints` | Waypoints between the ends (world space) |
| `startWorld`, `endWorld` | Positions of both ends (world space) |
| `startGap`, `endGap`, `EndsMatch` | Distance between each end and its port (m; -1 when not found), and whether both ends sit on their ports |

`CableAutoRouter.Describe(cable)` returns one cable (null when it is not a saved cable).

## Fixing existing cables

Fix cables that already exist with the functions below instead of deleting and making them again. Deleting also loses the shape and fasteners a person arranged in the window.

1. List them with `CableAutoRouter.DescribeUnder(parent)` (read only). It also shows `preset`, `scripted`, `color` and `connectorColor` (table above).
2. Before changing a connector, check the real equipment's sockets and the project's notes, such as its README. A cable whose connector does not fit its socket may be an adapter cable on purpose. The table in "Ports without a connector mark" is a guide for new cables, not a reason to change the connectors of existing ones. If unsure, ask a person.
3. Pick a function from the table below.

| To do | Call |
|---|---|
| Change connectors, preset, thickness or color | `CableAutoRouter.ChangeReport(cable, new CableChange { ... })`. Only the fields written are changed. Waypoints, fastening points and wraps are kept and the shape is settled again (hand-adjusted shape and pins are cleared). A color-only change keeps the shape |
| Equipment moved, or a port was turned | `CableAutoRouter.RegenerateUnderReport(parent, confirm function)` (see "Afterwards") |
| A port's name or parent changed | `CableAutoRouter.RewritePathsReport(cable, old path prefix, new path prefix)` |
| Change where the cable passes | Delete that cable and make it again with new waypoints |

The fields of `CableChange` are `preset`, `startConnector` / `endConnector`, `startCustomConnector` / `endCustomConnector`, `connectorColor`, `color`, `diameter` and `startPlugReversed` / `endPlugReversed`, written the same way as in `CableConnection`. The preset is applied first, then the other fields override it (the same as choosing a preset again in the window). If a value cannot be read, or the port of an end is not found, nothing is changed and `Failed` is returned. For a cable made by a script, the record written when it was made is changed too, so later rebuilds keep the new connectors. A backup is taken before overwriting, so a person can undo it with "Revert" on the window's first screen.

```csharp
    [MenuItem("Tools/Fix Cables")]
    public static void FixExistingCables()
    {
        GameObject parent = GameObject.Find("Booth/Cables");
        if (parent == null) return;
        // List existing cables (read only)
        foreach (CableInfo c in CableAutoRouter.DescribeUnder(parent.transform))
        {
            Debug.Log(c.line + " preset=" + c.preset + " scripted=" + c.scripted + " color=" + c.color);
        }
        // Change the connectors of one cable (after checking the real equipment)
        GameObject laptop = GameObject.Find("Booth/Cables/Pwr_Laptop");
        if (laptop != null)
        {
            CableAutoRouter.Result r = CableAutoRouter.ChangeReport(laptop,
                new CableChange { preset = "ac-adapter-wall", endConnector = "UsbC" });
            if (r.Failed) Debug.LogError(r.line);
            else Debug.Log(r.line);
        }
    }
```

Do not call `internal` functions through reflection. If you need something not listed here, tell a person.

Settling again can take about 10 to 20 seconds per cable, and Unity is blocked meanwhile (`ChangeReport`, and `RegenerateUnderReport` when it rebuilds the shape). When calling from MCP or similar, split the cables into small batches or allow a long time for the result.

## After updating the tool

Saved cables keep their shape and look after the tool is updated. Nothing needs to be done. Only to get the connector shapes of the new version, call `CableAutoRouter.RemeshUnderReport(parent)`. Points, shape and settings stay as they are; only the mesh is rebuilt with the current version (the result is `Remeshed`).

## Reading the result

| Look at | Meaning |
|---|---|
| `report.Ok` | No failures and not cancelled |
| `report.cancelled` | Nothing was changed because confirmation was not given (the reason is in `report.text`); for example, rebuilding with null as the confirm function |
| `report.text` | The lines of all cables (`result.line`) joined with line breaks, for showing to a person |
| `report.Count(kind)` | Number of results of that kind (for example `report.Count(CableAutoRouter.ResultKind.Rebuilt)`) |
| `report.results[i]` | Result per cable, in the order given |
| `result.kind` | `Made`, `Rebuilt`, `Nudged` (only the ends moved), `Rewritten`, `Unchanged`, `Skipped`, `Failed`, `Held` (stopped because it needs confirmation), `Remeshed` (only the mesh and color were rebuilt; the shape is kept) |
| `result.cable` | GameObject of the cable. null on failure |
| `result.line`, `result.message` | One-line text, and the reason or notice |
| `result.startMoved`, `result.endMoved` | On a rebuild, how far each end was from its port (m). 0 otherwise |

## Common failures

| What happens | Why, and the fix |
|---|---|
| "Port not found" | The hierarchy path is wrong (the notice says how far the path was found). Build it with `CableAutoRouter.GetPath(transform)`. Also check for an inactive parent |
| "Port not found", saying the last part is missing | The `[rca]` or similar in the port's name was left out. Write the name with the space and brackets, like `Port_In1 [rca]` |
| "Preset not found" | Use an id from the table above |
| The cable falls through a desk or equipment (the notice names the object) | That object has no Collider. Add a cable collider (not included in builds) with `CableProxyCollider.Add(the object's GameObject, new CableSettings().collisionMask)`, then make the cable again. If you already know an object has no Collider, you may add one before making cables |
| No fastening points are added | `fastenInterval` only fills between fastening points in a straight line on the same surface. The surface needs a Collider |
| A connector faces backwards or sinks into the equipment | The port's +Z does not point out of the equipment |
| A notice says the length was raised | `length` is shorter than the route. Remove `length` and let `slack` decide |
| "Cable to bundle with not found" | `bundleWithPath` takes the hierarchy path of a saved cable (one made with this tool) |

## Afterwards

- After moving equipment, `CableAutoRouter.RegenerateUnderReport(parent, text => { Debug.Log(text); return true; })` rebuilds the cables under the parent to fit their ports. Thickness, connectors and color stay as made; only the route and length are decided again. Cables that did not move come back as `Unchanged`. Waypoints (`waypoints`) and wrap axes stay at the world positions written when the cable was made; they do not follow the equipment. To change where a cable passes, delete that cable and make it again with new waypoints. To change only the connectors or preset, use `ChangeReport` instead of deleting it ("Fixing existing cables").
- The second argument is a confirm function. When an end of some cable moves 1 cm or more, or a connector turns (a port was turned about its +Z axis), it is called once with a text saying which cables move and how far (all cables in one text, joined with line breaks); return true to rebuild. With null there is no way to confirm, so nothing is changed and `report.cancelled` is true (`results` is empty). When a person asked for the rebuild, log the text and return true.
- Making a cable again with the same `name` makes a second cable, and its asset gets a number like `Name 1.asset` (the earlier asset is not overwritten). To redo, delete the earlier object and asset first.
- Only a `MeshFilter` and a `MeshRenderer` stay in the scene. Port paths and waypoints are kept in the saved asset (`CableData`). `CableAutoRouter.Describe(cable)` tells what is in it (example above). For more detail, use `CableAssetBaker.TryFindAsset(cable, out CableData data)` and read `data.controlPoints` (fastening points have `fastener` other than `CableFastenerType.None`; wrap points have `wrap` true; `position` is relative to the cable's GameObject, so use `cable.transform.TransformPoint` for world space), `data.settings.cableLength` (length) and `data.settings.startConnector` / `endConnector` (connectors).
- Where there are two sockets each, like left and right RCA, make two cables (`av-rca` is one cable with three connectors). Set the connector band color with `connectorColor` (`Red` for right, `White` for left).
- From then on, a cable that a person opened and saved in the window is rebuilt from the shape saved in the window.
- Details are in appendix D of `Manual/CableGenerator_Manual.en.md` in the package.
