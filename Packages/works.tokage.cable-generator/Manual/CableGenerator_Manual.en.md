# Procedural Cable Generator manual

A Unity tool that makes cables lying on floors and desks with two clicks. The cables you place sag with gravity and follow the floor or desk.

<!-- md -->
A version with more figures is `CableGenerator_Manual.en.html` in the same folder (open it in a browser). The content is the same.

**Contents**

- Part 1: Getting started
  - [Quick start](#quick-start): install and make your first cable
  - [1. The window and the workflow](#1-the-window-and-the-workflow)
- Part 2: Making cables
  - [2. Placing the ends](#2-placing-the-ends)
  - [3. Setting the route](#3-setting-the-route)
  - [4. Length, lay style and settling](#4-length-lay-style-and-settling)
  - [5. Saving and editing](#5-saving-and-editing)
- Part 3: Choosing
  - [6. Choosing a cable](#6-choosing-a-cable)
  - [7. Connectors](#7-connectors)
- Part 4: Connecting to equipment and making your own
  - [8. Connecting to equipment](#8-connecting-to-equipment)
  - [9. Making your own](#9-making-your-own)
- Part 5: Reference
  - [10. Troubleshooting](#10-troubleshooting)
  - [Updating from the previous version 1.0.0](#updating-from-the-previous-version-100)
  - [Appendix](#appendix): list of detailed settings, Colliders and layers, material types, creating cables from scripts, folders, behavior details, test scene
<!-- /md -->

**Find by what you want to do**

<!-- tasks -->
- [Make your first cable](#quick-start): from installing to saving
- [Run cables along floors and walls](#run-cables-along-floors-and-walls-with-tape-or-clips): fasten with tape or clips and run them straight
- [Route from a desk leg up to the desktop](#tip-for-routing-neatly-from-a-desk-leg-up-to-the-desktop): fasten to the leg and the edge, and bring the cable onto the desk
- [Change the tape color or the number of fastenings](#adjust-the-count-color-and-position-of-fastenings): adjust after fastening
- [Go around a desk](#waypoints): place waypoints along the way without fastening
- [Wrap around a stand](#wrap-around-a-pole): wrap around a pole such as a light stand
- [Run several cables together](#bundle-several-cables-together): fasten a cable side by side with a fastened cable
- [Change the slack or lay style](#length-and-slack): length, lay style and how the cable settles
- [Choose the kind of cable](#presets): presets, thickness and stiffness
- [Change the color or make it coiled](#color): color, coiled, triple cord
- [Choose connectors](#7-connectors): 27 connectors, including right-angle ones
- [Connect an AC adapter](#connect-an-ac-adapter): the type whose body plugs into the outlet, and the type with a box in the middle of the cord
- [Make a red and a white audio cable](#example-with-a-red-and-a-white-rca-cable): change the band color and make them one at a time
- [Plug into equipment or a power strip](#8-connecting-to-equipment): connect to ports
- [Re-fit after moving equipment](#re-fit-after-moving-equipment): bring back ends that were left behind
- [Connect to equipment without sockets](#create-ports-on-your-own-equipment): create sockets (ports) on your own equipment
- [Use your own mesh as a connector](#register-your-own-connector): register a connector
- [Include cables in assets you distribute](#include-cables-in-assets-you-distribute): put them in equipment or booth prefabs and distribute them
- [Edit a saved cable](#edit-a-saved-cable): open it, edit it and save over it
- [A red mark appeared](#when-a-cable-passes-through-something): when a cable passes through a desk or equipment
- [Run a cable over a desk or equipment without a Collider](#run-cables-over-objects-without-a-collider-using-cable-collider): add a cable collider
- [Something does not work](#10-troubleshooting): find a fix by symptom
- [What happens to cables made with the previous version](#updating-from-the-previous-version-100): updating from 1.0.0
<!-- /tasks -->

**New in 1.2.0**

Headings for new parts have a "New in 1.2.0" badge. Cables saved with the previous version open as they are, and their shape does not change.

- Waypoints get "Pull". Choose from three: "Guide | Pull | Pin": [Waypoints](#waypoints)
- AC adapters: a connector and preset for the type whose body plugs into the outlet, and a prop for the box in the middle of the cord: [Connect an AC adapter](#connect-an-ac-adapter)
- The window and log can be shown in English: choose "Auto", "日本語" (Japanese) or "English" in "Language / 言語" at the bottom of the first screen. "Auto" uses Japanese when Unity is set to Japanese, and English otherwise. In English, port names that the tool writes get an alphanumeric name inside [ ] only where the name is Japanese (`Port [phone]`. Names that are already alphanumeric, such as `RCA` or `HDMI`, stay as they are. Both forms are read correctly in either language). This manual is also available in Japanese (`CableGenerator_Manual.html` / `.md`)
- From scripts, you can set wrapping around a pole, the fastening interval, the tape color and bundling. A guide for asking an AI to wire cables is also included: [Appendix D](#d-creating-cables-from-scripts)

**New in 1.1.0**

Headings for new parts have a "New in 1.1.0" badge. If you are updating from 1.0.0, also read [Updating from the previous version 1.0.0](#updating-from-the-previous-version-100).

- Fasten cables to floors and walls and run them along: [Run cables along floors and walls](#run-cables-along-floors-and-walls-with-tape-or-clips)
- A cable you make later rests on top of earlier cables: [Resting on other cables](#resting-on-other-cables)
- Run several cables together: [Bundle several cables together](#bundle-several-cables-together)
- Where a cable passes through a desk or equipment, a red mark and how to fix it appear: [When a cable passes through something](#when-a-cable-passes-through-something)
- You can place cables on desks and equipment without a Collider, and cables rest on them: [Cable collider](#run-cables-over-objects-without-a-collider-using-cable-collider)
- There are now 28 presets, and you choose them by category: [Presets](#presets)
- Color, coiled, triple cord: [Color](#color), [Coiled](#coiled-for-spiral-cords), [Triple cord](#triple-cord-for-yellow-white-and-red-av-cables)
- There are now 26 connectors, including two right-angle ones: [Chapter 7](#7-connectors), [Right-angle connectors](#right-angle-connectors-for-dc-plugs-and-mini-plugs)
- When you place an end, ports on equipment appear as light blue circles: [Light blue circles](#light-blue-circles-for-ports)
- Create ports on your own equipment, set the matching connector, and register your own mesh as a connector: [Chapter 9](#9-making-your-own)

<details>
<summary>Terms used in this manual</summary>

| Term | Meaning |
|---|---|
| Start, End | The two ends of a cable. The one you click first is the start |
| Connector | The plug at the end of a cable (RCA, power plug, and so on). Part of the cable mesh |
| Port | An empty object placed at an equipment socket. A cable end is linked to it (Chapter 8). Shown as a light blue circle in the Scene view |
| Fastening point | A spot where tape or a clip holds the cable to a floor or wall. It does not move, and the cable is nearly taut between fastening points (Chapter 3) |
| Settle | To make a cable follow the floor or desk with gravity and collisions |
| Simple / Detailed | Switches what the window shows. Fields marked "(Detailed)" appear only when you choose "Detailed" |
| Cable Generator window | The window where you make cables. Its menu name and title are Cable Generator |
| Customize window | The window where you create ports and register connectors (Chapter 9). Its menu name is Ports and Custom Connectors, and its title is Ports & Connectors |
| Connector definition | An asset that stores the mesh, direction and position of a connector you registered (Chapter 9) |

</details>

---

<!-- part: Part 1: Getting started -->

## Quick start

This chapter covers everything from installing to saving your first cable.

![A single RCA cable lying on the floor](Images~/quick_result.jpg)

The cable you make in this chapter. The green mark is the start, the red mark is the end. The floor tiles are 50 cm.

### Step 1: Install

**Requirements**: A Unity 2022.3 project using the Built-in Render Pipeline. No other packages are needed. Floors and desks you place cables on need Colliders. For objects without one, you can add a "Cable collider", used only while you make cables, with a button ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).

**How to install**: Use one of these.

| Method | Steps |
|---|---|
| VCC (VRChat Creator Companion, ALCOM) | Add the listing `https://tokage-works.github.io/vpm/index.json` to VCC, then add "Procedural Cable Generator" on the project's manage screen |
| unitypackage | Get the `.unitypackage` from Booth or [GitHub Releases](https://github.com/tokage-works/unity-cable-generator/releases), and drag it into the Unity window |
| Unity Package Manager | Enter `https://github.com/tokage-works/unity-cable-generator.git?path=/Packages/works.tokage.cable-generator` in "Add package from git URL" |

### Step 2: Open the window

From the menu at the top of Unity, choose `Tools > TokageWorks > Cable Generator`.
A window named "Cable Generator" opens. It is easier to work with it placed next to the Scene view.

In the menu, `Ports and Custom Connectors` also appears below Cable Generator, after a separator line. This window is for preparing sockets on your own equipment and your own connectors. You do not need it if you only make cables ([Chapter 9](#9-making-your-own)).

<!-- fig:menu -->

### Step 3: Make your first cable

Place one RCA cable on the floor. You click in the Scene view only twice.

**Before you start**: Open a scene whose floor has a Collider. Cables can only be placed on, and rest on, objects that have a Collider. If you click a floor without a Collider, the point is placed on a plane at height 0. If you click a desk or equipment without a Collider, the point is placed on the floor behind it, and a button appears there to add a cable collider ([Appendix B](#b-colliders-and-layers)).

Press "+ New cable" in the window to begin.

#### 3-1 Choose a preset

Click the "Preset" field at the top. The categories "Audio", "Video and PC", "Power" and "Other" appear. Move the cursor to "Audio" and choose **RCA cable (connectors on both ends)** from the list.
Thickness, stiffness and the connectors on both ends are set all at once. Leave the other fields as they are. The length is set automatically.

![Choosing RCA cable in the Preset field](Images~/en/quick_type.png)

#### 3-2 Place the start

The start button is already blue and shows "Waiting for click (Esc to cancel)". Just **click the floor** in the Scene view. That spot becomes the start.

![The start's "Waiting for click (Esc to cancel)"](Images~/en/quick_start.png)

Press Esc to stop waiting for a click. To place it again, press "Click in Scene to place" in the Start panel.

#### 3-3 Place the end

After you place the start, the end button turns blue and shows "Waiting for click". Just **click another spot on the floor**. The cable shape appears right away.

![The end's "Waiting for click (Esc to cancel)"](Images~/en/quick_end.png)

![The two spots to click in the Scene view](Images~/quick_points.jpg)

The green mark on the left is the first click (the start), and the red mark on the right is the second click (the end). While you are placing points by clicking, a hint such as "Cable: Click to place the Start (Esc to finish)" appears at the top left of the Scene view.

#### 3-4 Settle with gravity

Press "Settle with gravity" in the "Finish" panel. The cable settles onto the floor with gravity.
You are done when "Settled. Nothing passes through a desk or equipment" (or "Finished (reached the step limit; the shape can be used as is). ...") appears below the button. In either case, you can save as is. A long cable can take several tens of seconds.

![Settle with gravity](Images~/en/quick_settle.png)

#### 3-5 Save

Press "Save".

- An object named `Cable` is created at the top level of the scene.
- The mesh is saved to `Assets/CableGenerator/Cables/Cable.asset`.
- The window returns to the first screen.

You can change the name in the "Name" field above "Save", and the save location in "Save folder" (Detailed) ([Chapter 5](#save)). The scene file is not saved, so save it with Ctrl + S as usual.

![Save](Images~/en/quick_bake.png)

![An end of the finished cable](Images~/quick_closeup.jpg)

An end of the finished cable. An end placed on the floor lies flat, connector included.

### What you get

A saved cable is an object with only a MeshFilter and a MeshRenderer. No custom components or scripts stay in the world.
The settings and the shape are stored in the same asset (`.asset`) as the mesh, so you can open and edit the cable later ([Chapter 5](#edit-a-saved-cable)).

### What to do next

| What you want to do | Where to read |
|---|---|
| Fasten to floors and walls and run cables straight. Go around a desk, wrap around a stand, run alongside other cables | [Chapter 3](#3-setting-the-route) |
| Add or reduce slack, change the lay style, adjust only part of the cable | [Chapter 4](#4-length-lay-style-and-settling) |
| Edit a saved cable | [Chapter 5](#5-saving-and-editing) |
| Choose the kind of cable, its color and connectors | [Chapter 6](#6-choosing-a-cable), [Chapter 7](#7-connectors) |
| Plug into your own equipment or a power strip. Re-fit cable ends with one button after moving equipment | [Chapter 8](#8-connecting-to-equipment) |
| Create sockets on your own equipment, register your own connectors | [Chapter 9](#9-making-your-own) |
| Include cables you made in your own assets and distribute them | [Chapter 9](#include-cables-in-assets-you-distribute) |
| Something does not work | [Chapter 10](#10-troubleshooting) |

---

## 1. The window and the workflow

Every cable is made with the same four steps. The panels in the window are in the same order from top to bottom.

<!-- fig:steps -->

| Step | Panel | What you do |
|---|---|---|
| 1 | Preset | Choose the kind of cable. This sets thickness, stiffness and connectors |
| 2 | Ends and route | Click twice in the Scene view to place both ends |
| 3 | Lay style | (Optional) choose how the extra length lies |
| 4 | Finish | Settle with gravity and save |

The numbers in the panel headings ("1 Preset" to "4 Finish") are the order of the steps. They are not the chapter numbers of this manual.

### Parts of the window

<!-- fig:window -->
<!-- md -->
![The Cable Generator window (Simple)](Images~/en/win_simple.png)
<!-- /md -->

| Area | Role |
|---|---|
| Top bar | Current state (New cable / Editing: name), Simple / Detailed, Cancel |
| Preset | What kind of cable it is. If you choose a preset, you do not need to touch anything else |
| Ends and route | Where the cable goes from and to. The start and the end have one panel each |
| Lay style | How the extra length lies |
| Finish | Settle and save |
| Bottom | Notices. Shows what to do next and warnings |

### The first screen and the editing screen

| First screen | Editing |
|---|---|
| ![The first screen](Images~/en/win_home.png) | ![The editing screen](Images~/en/win_edit.png) |

- **The first screen** (when you are not editing anything): shows "+ New cable" and the "Cables in scene" list. Click a name in the list to select that cable in the Scene, and press "Edit" to open it. Hover over a name to see its preset and the connectors on both ends. It also shows "Re-fit misaligned cables" ([Chapter 8](#re-fit-after-moving-equipment)), "Material" ([Appendix C](#c-material-types-and-shaders)), "Place props" ([Chapter 8](#try-it-with-the-bundled-props)) and "Revert" for the last save ([Chapter 5](#revert-the-last-save)).

- **While you make a cable**: the top bar shows "New cable" or "Editing: name". Below it are the panels from "1 Preset" to "4 Finish".

<details>
<summary>More: what is on the first screen, Cancel, refreshing the list</summary>

- "Create ports and custom connectors" in the "Customize" row at the bottom of the first screen opens a separate window. There you can create sockets (ports) on your own equipment and register your own mesh as a connector ([Chapter 9](#the-customize-window)). You do not need it if you only make cables.
- Press "Cancel" at the top right to return to the first screen without saving. If there are changes, you are asked to confirm. Saved cables do not change. While you have not changed anything, this button shows "Close".
- The list is refreshed when you press "Refresh" or click the window.

</details>

### Simple and Detailed

Use "Simple | Detailed" at the top of the window to switch how many fields are shown. "Simple" is enough at first.
In "Detailed", each panel gets more fields, and the "4 Physics and collision" and "5 Mesh" panels are added (these two are collapsed, so click the heading to open them). The heading of the Finish panel is "4 Finish" in Simple and "6 Finish" in Detailed. This manual calls it the "Finish" panel, without the number.

| Detailed (upper half) | Detailed (lower half) |
|---|---|
| ![Upper half of the Detailed window](Images~/en/win_detail_1.png) | ![Lower half of the Detailed window](Images~/en/win_detail_2.png) |

<details>
<summary>More: fields shown in Simple, hidden fields</summary>

- Fields hidden in Simple still use the values you set.
- Simple shows the preset, slack and color, both ends, "Along floor / wall" and waypoints, and the Finish panel. Diameter, coiled, and the numbers of vertices and polygons are shown in Detailed.
- In Simple, "Wrap around a pole" is folded into "Other routing options". Click the heading to open it (for a cable that uses it, it is open from the start).
- Even in Simple, you can move the ends, waypoints and wrap positions with the handles in the Scene view.
- The window remembers which view you used and opens with it next time.
- The list of fields added in Detailed is in [Appendix A](#a-list-of-detailed-settings).

</details>

### Good to know

- The shape you are working on is not kept in the scene or in assets until you save. It disappears when you close the window.
- When you change settings or points, the shape is rebuilt from the shape before settling. The settled shape and any shape you adjusted by grabbing points are not kept, so press "Settle with gravity" again (the button gets a color, and a notice with a warning mark appears below). When you change only the look, such as the color or material, the shape is kept ([Chapter 5](#edit-a-saved-cable)).
- If you make a mistake, undo it with Undo (Ctrl + Z). Only saving over a cable and re-fitting cannot be undone with Undo. For those, use "Revert" on the first screen ([Chapter 5](#revert-the-last-save)).

---

<!-- part: Part 2: Making cables -->

## 2. Placing the ends

### Click to place

Press the button in the Start or End panel, then click a surface in the Scene view. The end is placed there.

| Button text | State |
|---|---|
| "Click in Scene to place" | Not placed yet. Press it to wait for a click |
| "Waiting for click (Esc to cancel)" | Blue. Click in the Scene view to place the end. Press Esc to cancel |
| "Re-place" | Already placed. Press it to place the end again with a click |

<details>
<summary>More: what you see while placing, and which surfaces you can use</summary>

- After you place the start, if the end is not placed yet, it is the end's turn next.
- Before you place, hover the mouse to see the distance from the other end (on a wall, you also see the height from the floor).
- In Simple mode, once both ends are placed, each end panel folds into one line that shows only the connector and the port, such as "RCA → Port_Mixer". To change the port or the connector, press "Change port / connector" on that line to open it. An end that has a notice (for example, it is away from its port, or the connector does not match) stays open instead of folding. An end with a custom connector or a right-angle connector also stays open, because it has fields for fixing the direction.
- While waiting for a click, you can still orbit the view (Alt + drag and so on).
- You can place an end only on a surface with a Collider (not a Trigger). If the click does not hit a Collider, the end is placed on a plane at height 0. If the object you see has no Collider and the end lands on something behind it, the window shows "Object 'Top of Desk' has nothing for the cable to hit: No Collider. Placed on 'Floor' behind, not where you clicked." You can then add a cable collider with the button above the notice ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).
- For a preset with connectors, the guide at the top left of the Scene view shows the connector of the end you are placing (for example, "Click to place the Start: Power plug, 2-pin (Type A) (outlet side)"). For a preset with a connector on one end only, when you place the end without a connector, it shows something like ": no connector (DC plug (right-angle) goes on the End)".

</details>

### The clicked surface and the connector direction

An end with a connector is placed differently depending on which way the clicked surface faces.

<!-- fig:click -->

| Clicked surface | End with a connector | End without a connector |
|---|---|---|
| A wall or the side of equipment | The connector plugs into the surface, and the cable comes straight out of it | Placed just above the surface |
| A floor or desk top (an upward-facing surface) | Laid flat, connector and all | Same |
| Inside a port's light blue circle | Plugs in along the port's direction (stands up even on an upward-facing surface) | Placed at the port's position |

<details>
<summary>More: standing a connector up or laying it down on an upward-facing surface</summary>

- To plug a connector in standing up on an upward-facing surface, press "Perpendicular to surface" (Detailed) after placing it. If the socket has a port, just click inside its circle and the connector stands up and plugs in ([chapter 8](#8-connecting-to-equipment)).
- To lay a standing connector down again, turn "Set direction" (Detailed) OFF.
- If you placed the end first and changed the connector afterwards, press "Perpendicular to surface" and the connector moves to where it plugs into the surface.

| Right after placing on an upward-facing surface (the plug lies flat) | After pressing "Perpendicular to surface" (it stands and plugs into the surface) |
|---|---|
| ![A power plug lying on the floor](Images~/end_lay.jpg) | ![A power plug standing on the floor](Images~/end_stand.jpg) |

</details>

### Light blue circles for ports <!-- new -->

While you place an end, the ports in the scene (objects whose names start with `Port`) appear as faint **light blue circles** with dots. When you hover over a piece of equipment, the circles of its ports get darker and show their names.

- Faint circles appear only for ports facing you (ports on the back of equipment appear when you move around to that side). Ports whose names do not start with `Port` appear when you hover over the equipment.
- Among the faint circles, sockets that fit the connector you are placing (the name in `[ ]` matches the connector) are drawn thick and dark. Sockets that do not fit are drawn thin and faint. The guide at the top left of the Scene view also says "(the darker circles fit this connector)". Ports without `[ ]`, and all ports when the connector is "None" or "Custom", are drawn at the same darkness. You can still connect to a socket that does not fit (after connecting, a notice says the connector does not match).

- Click inside a circle to connect the end to that port. When you move close to a circle you can connect to, it turns green and shows something like "Click to connect: Port_Outlet1".
- A port that another saved cable is connected to is gray and shows (in use by "Cable RCA").
- If you click outside the circles, the end is placed on the surface without connecting. A notice at the bottom of the window says the end is not connected. To connect it, press "Re-place" for that end and click inside the circle.

For what a port is, see [chapter 8](#8-connecting-to-equipment). To make ports on your own equipment, see [chapter 9](#create-ports-on-your-own-equipment).

### Swap start and end <!-- new -->

Press "Swap start and end" below the End panel to swap the start and the end. You can press it after both ends are placed.

<details>
<summary>More: what stays after swapping</summary>

- Settings such as connectors stay in the Start and End panels, so they do not swap. For a preset with a connector on one end only, the connector moves to the other end.
- Waypoints, wraps and ports are kept, with their order reversed.
- The shape is rebuilt, so press "Settle with gravity" again.

</details>

### The Start and End panels

All settings for an end are in its panel.

<details>
<summary>More: list of fields in the panel</summary>

| Field | What it does |
|---|---|
| "Click in Scene to place" | See "Click to place" above |
| "Port" | The port this end is connected to (chapter 8). Press "Reconnect" on the right, then click another port in the Scene view to plug into that one instead. Press "Detach" to disconnect |
| "Connector" | The connector on this end (chapter 7) |
| "Cable exit direction (°)" | Shown only for right-angle connectors (chapter 7) |
| "Position" (Detailed) | The position of the end (world coordinates). In Simple mode, move it with the handle in the Scene view. For an end connected to a port, this field is named "Port position" |
| "Set direction" (Detailed) | When ON, you can set the direction the cable leaves this end. For an end placed by clicking a surface, ON makes it perpendicular to the surface and OFF lays it on the surface |
| "Perpendicular to surface" (Detailed) | Makes the cable come straight out of the surface you clicked. For an end with a connector, the end moves to where the connector plugs into the surface. You can press it only for an end placed by clicking a surface (it becomes unavailable if you move the point after placing). If the end already stands perpendicular, nothing changes and the window says it "is already perpendicular to the surface" |
| "Direction" (Detailed) | The direction the cable leaves (world coordinates). Shown when "Set direction" is ON |
| "Connector rotation (°)" (Detailed) | Sets which way is up for square connectors (USB, power plug and so on) |

For an end connected to a port, the panel shows only "Port", "Port position" (Detailed) and "Connector" (and "Cable exit direction (°)" for a right-angle connector). The port decides the direction and rotation.

</details>

### Handles in the Scene view

When you select a point (click a point in the Scene view, or press the "Start" or "End" button in the panel), its handles appear. Right after you place an end, no point is selected, so the handles do not hide the equipment or the socket.

![Handles when the end is selected: move arrows and a yellow rotation ring](Images~/en/scene_handles.jpg)

| Handle | What it does |
|---|---|
| Move arrows | Moves the point. If you move an end connected to a port, only the cable end moves, and it comes away from the port |
| Direction arrow (an end with "Set direction" ON) | Drag the ball at the tip of the line from the point to change the direction the cable leaves |
| Rotation ring (an end with a connector and a set direction) | Turn the yellow ring to rotate the connector around its axis. The yellow line inside the ring marks the top of the connector |

<!-- fig:dir -->

<details>
<summary>More: length at an end with a set direction, and the arrow for right-angle connectors</summary>

- At an end with a set direction, a short part at the base is straight (plus the length of the connector, if there is one). If the length is automatic, that extra length is added automatically.
- If you entered the length by hand and it is not enough, the set direction is not used and the window says "Make the length at least X m longer."
- At an end with a right-angle connector, a yellow arrow shows the direction the cable leaves, even when the point is not selected.

</details>

---

## 3. Setting the route

After placing both ends, you can set the path the cable takes. The points in the Scene view have these colors.

| Color | Point | Meaning |
|---|---|---|
| Green | Start | An end of the cable |
| Red | End | An end of the cable |
| Orange | Fastening point | A place fastened to a surface with tape or a clip. The cable always passes here, in a set direction |
| Yellow | Pinned waypoint | The cable always passes here |
| Purple | Pull waypoint | Pulls the cable toward it, also while settling. The cable moves away if its weight or a desk wins |
| Blue | Guide waypoint | Only pulls the route closer. The cable may not pass through it |
| Pink | Wrap | Where a section wrapped around a pole starts |

### Run cables along floors and walls with tape or clips <!-- new -->

To run a cable straight along a floor or wall, fasten it at points along the way, as you would with real wiring.
Fastened points do not move. Between two fastening points the cable is nearly taut, and when settled it sags just a little under its weight. Unfastened parts (from an end to the first fastening point) loosen by the amount of slack.

![A cable taped to the floor and a cable clipped to a wall. On the wall, the cable sags a little between fastenings](Images~/fasten_overview.jpg)

1. Place the start and the end.
2. Under "Along floor / wall", press "Fasten with tape" or "Fasten with clip" (tape for sticking to a floor, clips for fixing to a wall).
3. In the Scene view, click where the run along the surface starts. Then click each corner and the end of the run, in order.
4. When you are done, press "Finish fastening" or press Esc.
5. Press "Settle with gravity".

![The window while fastening. Under Finish fastening are Fastener, Spacing (cm), Count and Tape color. The list below shows the fastened places as rows of Section 1, the name of the fastened object, 4 points and Length (m)](Images~/en/win_fasten.png)

While you place points, three things happen automatically.

- **Fastening the span in between**: when you click two points far apart, the span between them is also fastened every "Spacing (cm)" (50 cm at first).
- **Fastening corners at two points**: at a corner that bends more than 30 degrees, the cable is fastened before and after the corner, and it curves smoothly in between.
- **Aligning straight and at right angles**: each point lines up straight or at a right angle from the previous point. To place a point at a slant, hold Shift while clicking.

Where the cable moves from the floor to a wall, the span in between is not fastened automatically. Click once on the floor side and once on the wall side.

> **Tip** If points and labels (the names shown on points) make the tape or clips hard to see, press "Hide points to preview" in the "Finish" section. Press it again, or start placing something, to bring them back. Fastening point labels appear only while you are placing points and on the selected point.

> **Caution** Fastening points stay where you placed them. If you later move the desk or equipment, they do not follow. If you move them, open the cable with Edit and place the fastening points again.

<details>
<summary>More: spacing and count, corners, alignment, and setting lengths with numbers</summary>

**Spacing and count**

- If you click farther than "Spacing (cm)" (50 cm at first) from the previous fastening point, the span between is fastened at the same spacing. If you set it to 0 (or less than 5 cm), only the places you click are fastened.
- If you change "Spacing (cm)" after placing, the straight fastened parts are re-fastened at the new spacing (the points at both ends and at corners are kept).
- To fasten at fewer points, increase the spacing, or enter the number you want in "Count" next to it. The spacing is reset to the value that gives the closest count. The fastening points at both ends and at corners are kept, so the count cannot go below them.
- "Spacing" and "Count" are linked. When you change one, the other field changes too.
- After a change, the reason appears at the bottom of the window. When you change "Spacing", it says something like "Because 'Spacing' changed, the fastening points went from 8 to 5". When you enter a "Count", it says something like "To get 3 fastening points: Changed 'Spacing' from 50 cm to 90 cm." If the count you entered is not possible, the nearest count is used and the notice says so.

**Corners, and where the surface changes**

- When the cable bends more than 30 degrees after a straight fastened run, it is fastened at two points, before and after the corner, and curves naturally in between. The same happens when you fasten along a wall and then click the floor to bring the cable down.

  ![A cable turning a corner on the floor. It is taped before and after the corner, and curves in between](Images~/fasten_corner.jpg)

- If you move a fastening point so that the cable bends at a single point, it goes around the corner in a curve at that point. The parts before and after stay straight, and the fastener sits on the curve.
- Where the surface changes, for example when you fasten to a desk leg and then to the desktop, the cable goes around the edge of the object. Under a desktop that sticks out past the leg, the cable stays off the surface by the size of the step (2 to 3 cm).
- If, after settling, the cable between fastening points is more than 4 cm away from the surface, the window says "Between fastening points, the cable floats 5 cm off the surface (at the orange marks in the Scene view). Fasten it to the surface in between and it will follow the surface." Add a fastening point on the surface near the orange marks (usually the face of the desktop edge you skipped).

- If you place both ends on the floor and fasten only along the wall, the cable drops naturally from each end to the wall.

**Alignment and length**

- When you hover, a line and the distance from the previous point appear (on a wall, the height from the floor too). Each point lines up straight or at a right angle from the previous point, and "Aligned" appears. On a wall, it lines up vertically and horizontally. On a floor, it lines up along the previous section and at right angles to it (or along the world X and Z). While you place points, the length of each straight fastened part is also shown.
- When you place fastening points, the "Section 1" row in the list gets a "Length (m)" field (not for sections shorter than 30 cm; in Detailed, it appears below "Spacing" as "Length of Fastening 1-5 (m)"). Enter a number to make that section that length. The first point stays put, and the last point and the fastening points after it shift by the same amount (the end does not move). If there is no surface where they would shift to, nothing changes and a notice tells you.
- The "Length" row also shows the fastened length, as in "5.12 m (of which 3.00 m is fastened, Slack +0.21 m)". The length grows by the parts from each end to the fastened part. "Slack" is the length added by "Slack (%)". The length added by bends where the cable crosses surfaces and by "Excess between fastenings (%)" is shown separately as "Between fastenings +0.28 m" (this does not change when you lower "Slack (%)").

</details>

<details>
<summary>More: fasteners and tape color, where you can fasten, continuing a run, and ends left short</summary>

- **Fasteners.** You choose one with the button you press to start placing. After placing, you can change it with "Fastener". If you change it after placing, all fastening points of that cable change (in Detailed, it applies only to points you place from now on, and you change placed points row by row).
- **Tape color.** "Tape color" (White, Black or Silver; Black at first, and the color you choose is used for the next cable too) changes all the tape on that cable.
- **Where you can fasten.** Fastening points go on surfaces with a Collider (floors, walls, desks and so on). If you click where there is no Collider, the window says "There is no Collider here." If the desk or equipment you see has no Collider, the point is not fastened to the surface behind it. Instead the window says "Object 'Top of Desk' has nothing for the cable to hit: No Collider. Cannot fasten here." and you can add a cable collider with the button above the notice ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).
- **Continuing a run.** The next point goes after the selected fastening point (toward the end). If none is selected, it goes after the last fastening point. The first one goes into the section of the current route closest to where you click. Later, if you click right next to the current route (within 25 cm), the point also goes into the middle of that section. A normal waypoint at the same place as a fastening point (within 15 cm) is removed, because the fastening point takes its place.
- **Ends left short.** If the start or end is short of the fastened part, the cable overshoots and comes back. If the window says "The End is short of the fastened part...", press "Move End ahead" on the right to move it ahead along the fastened path (by 30 cm).

</details>

### Tip for routing neatly from a desk leg up to the desktop <!-- new -->

The basics of fastening are in [Run cables along floors and walls](#run-cables-along-floors-and-walls-with-tape-or-clips) above. To run several cables together, fasten the first one this way and save it, then go on to [Bundle several cables together](#bundle-several-cables-together).

Here the cable climbs a desk leg, goes around the edge of the desktop that sticks out past the leg, and comes out on top of the desk. The surface changes three times, so **click once on each surface**. That is four clicks in all. Keep fastening points **about 10 cm apart**.

![A cable from a power strip on the floor climbs a desk leg with clips, goes around the desktop edge, and heads to equipment on the desk. There is a clip on the edge face and tape on top of the desktop](Images~/fasten_desk.jpg)

1. Place the start (on the floor side) and the end (on the equipment on the desk). If the equipment has a light blue circle (port), click it.
2. Press "Fasten with clip" and click **low on the leg, then high on the leg**. Click the high point about 10 cm below the underside of the desktop. The span in between is fastened automatically and lined up vertically (the leg in the photo has three, but the number depends on the leg length and "Spacing").
3. Next, click the **face of the desktop edge** (the face showing the desktop's thickness) once, straight above the leg points.
4. Press "Finish fastening", press "Fasten with tape", and click **on top of the desktop** once, about 10 cm in from the edge and straight above the leg points. Press "Finish fastening" again.
5. Press "Settle with gravity". Check the result with "Hide points to preview", then press "Save".

On the leg and the edge face, the height from the floor (such as "Height 74 cm") appears next to the point before you place it. Use this number to check that you are on the surface you meant.

| If this happens | Do this |
|---|---|
| "Too close to another fastening point" appears | The fastening points are too close together. Click farther away than the number shown (such as 8 cm). If the top point on the leg is too close to the desktop, select it and move it down |
| The cable crosses at a slant | You skipped a surface. Add a fastening point on the skipped surface (usually the face of the desktop edge) |
| The cable bulges out where it goes around | Move the point on the desktop closer to the edge. If it bulges away from the leg, add a fastening point high on the leg |
| The tape sticks out past the surface | Use clips on narrow surfaces such as the desktop edge |
| The cable overshoots and comes back | An end is short of the fastened part (see "Ends left short" under "More" above) |
| Too much extra cable on the floor | Lower "Slack (%)". The shape of the fastened part does not change |

### Bundle several cables together <!-- new -->

Use this to fasten several cables at the same places and run them together. The new cable is fastened next to the fastened places of a cable you already fastened and saved, offset by the cable thickness. The cables stay side by side even where they go around the edge of a desk.

![Four cables come together on a desk, go around the desktop edge side by side, and run down the leg to the floor. Each tape and clip spans all four cables](Images~/fasten_bundle.jpg)

1. Fasten the first cable with tape or clips and save it. You can bundle only with a cable that was fastened and saved (not with a cable that has no fastenings).
2. Place the start and end of the second cable.
3. Under "Bundle cables", press "Click a cable in Scene" and click the first cable in the Scene view. When you move the mouse close, a cable you can bundle with is traced with a thick green line (a gray line means the cable has no fastenings and cannot be bundled).
4. Press "Settle with gravity" and save.

The third and later cables work the same way. Whichever cable in the bundle you click, the new cable lines up on the outside.

- The cable lines up on the side where its start and end are. On a narrow surface such as a leg, if there is no room on that side, it lines up on the other side. If there is no room on either side, the window tells you which point, as in "There is no room to line up beside the other cable's 'Section 2' ('Fastening 4' in Detailed)". Move that point of the other cable inward on the surface and save it again, or fasten the cables one by one without bundling.
- All fastening points of the other cable are copied. If your cable leaves the bundle partway, select the points you do not need and delete them ([Adjust after fastening](#adjust-the-count-color-and-position-of-fastenings)).
- Existing waypoints, fastening points and wraps are replaced (you are asked first).
- Bundling happens only when you place the cable. If you edit the first cable later, the others do not follow. In that case, bundle them again.
- Each tape or clip becomes a single fastener spanning the whole bundle. The fastener of the cable bundled later is made wide enough to cover the cables fastened before it. The earlier cables' fasteners are hidden under it. When you bundle, the tape color and width match the other cable (you can change them later with "Tape color").
- A spanning fastener belongs to the cable bundled later. If you delete that cable, its spanning fasteners go too, and the earlier cables' fasteners show again.

### Adjust the count, color and position of fastenings

- In the Simple list, fastening points are grouped into one row per section, such as "Section 1  Top of Desk  3 points". A section is a group of fastening points that continue straight on the same surface. Sections are split at corners and where the surface changes. They are numbered 1, 2, ... from the start side.

  | In the row | What it does |
  |---|---|
  | Section 1 | Press it to select the fastening points of that section in the Scene view. The selected point's label also shows "Section 1" |
  | Top of Desk, etc. | The name of the object the section is fastened to. If the object is not found, the direction of the surface ("Top surface" or "Side surface") appears |
  | 5 points | The number of fastening points in the section. To change it, use "Spacing (cm)" or "Count" |
  | Length (m) | The length of the section. Enter a number to shift the far end without moving the start of the section (shown for sections of 30 cm or more) |
  | × | Deletes all fastening points of the section |

- To delete a single point, click that point (orange) in the Scene view to select it, then press "Delete selected fastening point", which appears below the row of its section.
- Change the tape color with "Tape color" (White, Black or Silver). Clips are Silver only.
- To fix a saved cable, open it with "Edit" in the list, make the changes, and save over it with "Overwrite". If you changed the count or positions, settle it again. If you changed only the color, you can save it as is.
- To move a single point, click that point (orange) in the Scene view to select it and move it with the arrows. It snaps back onto the surface where you move it.
- Turn the orange ring around the selected point to change the direction the cable passes through it.

<details>
<summary>More: changing points one by one in Detailed, and how loose the cable is between fastenings</summary>

- In Detailed, each point has its own row. Set "Fastener" on the row to "None" to turn the point back into a normal waypoint. Set a normal waypoint to "Tape" or "Clip" to make it a fastening point on the nearest surface.
- To change how loose the cable is between fastenings, use "Excess between fastenings (%)" in Detailed (0.03 % at first). At 0.03 %, the cable sags about 6 mm between fastenings 50 cm apart, and about 1.2 cm between fastenings 1 m apart. At 0, it is pulled nearly straight. "Slack (%)" has no effect between fastenings.

</details>

### Waypoints <!-- new:1.2.0 -->

When a straight route would pass through furniture, as when you connect something on a desk to something under it, place waypoints outside the furniture.

1. Under "Waypoints", press "Click in Scene to add".
2. Click where you want the route to go (you can place as many as you like). Each point goes into the nearest section of the route.
3. When you are done, press "Finish adding" or press Esc.

<!-- fig:pts -->

- A new waypoint is a Guide (blue). On its row in the list, choose "Guide | Pull | Pin" to set how strongly the cable is held to the point.

  | Button | Behavior when settling | Scene view |
  |---|---|---|
  | Guide | Only pulls the initial shape toward the point. When settled, the cable moves and may not pass through the point | Blue "Waypoint 1" |
  | Pull | Keeps pulling the cable toward the point while settling. If the cable's weight or a desk or floor wins, it moves a little away from the point. It does not pull the cable into a desk or floor | Purple "Pull 1" |
  | Pin | The cable always passes through the point | Yellow "Pin 1" |

- Use "Pull" when you want the cable to pass roughly through an area, without the unnatural tension of a pin. In Detailed, "Strength (%)" appears next to the buttons (default 50). Higher values make the cable pass closer to the point. After changing the strength, press "Settle with gravity" to see it in the shape. In Simple mode, the current strength appears in the description below the point.
- Delete a waypoint with "×" in the list. In Detailed, you can enter coordinates directly.

### Wrap around a pole

You can wrap a cable around a pole, such as the post of a lamp stand.

![A power cable wrapped around the post of a lamp stand. It climbs the post from the floor and connects to the lamp at the top](Images~/wrap_example.jpg)

1. Place the start and the end.
2. Under "Wrap around a pole", press "Click 2 spots on a pole to add" (in Simple mode, open "Other routing options" first).
3. Click the pole twice in the Scene view. The two spots you click are the two ends of the wrapped range. You can click either one first (the one nearer the side the cable comes from automatically becomes the wrap start).

A "Wrap 1" row appears in the list.

- Change the number of turns with "Turns" on that row (at first, one turn per 15 cm). To wrap the other way, turn "Reverse" ON.
- To change the wrapped range, press "Wrap 1" on the row, then move the wrap start and wrap end with the arrows in the Scene view.
- After the wrapped part, the cable leaves the pole and heads to the next point. When the cable goes down to the floor, put the lower end of the wrapped range near the base of the pole to shorten the part lying on the floor.

> **Caution** The wrapped part does not move when settled. No slack is added to it either ([chapter 4](#length-and-slack)). If you move the pole, the wrap does not follow. After moving the pole, use "Edit" to place the wrap start and wrap end again.

<details>
<summary>More: poles you can wrap around, and the wrap fields</summary>

- You can wrap around a straight pole, round or square. You can click a pole without a Collider too, as long as its mesh is visible. The pole thickness is measured at the spot you click.
- If you click something that cannot be measured as a pole (such as a wall), the same spot as the first click, or a spot where the thickness is very different, the reason appears for a few seconds at the top left of the Scene view.
- In Simple mode, a wrap row shows only the number of turns and Reverse. In Detailed, it shows all the fields in the table below.

![A wrap row in Simple mode: Turns and Reverse](Images~/en/win_wrap.png)

![A wrap row in Detailed mode: Wrap start position, Wrap end position, Turns, Wrap irregularity, Pole radius and Wrap start angle](Images~/en/win_wrap_detail.png)

| Field | Meaning |
|---|---|
| "Turns" | How many times the cable goes around the pole. At first, it is set to one turn per 15 cm |
| "Reverse" | Wraps the other way |
| "Wrap start position", "Wrap end position" (Detailed) | Positions on the pole's axis |
| "Wrap irregularity" (Detailed) | 0 gives an evenly spaced spiral. Higher values make the spacing uneven, and the cable lifts slightly off the pole in places. "Try another shape" changes how this comes out |
| "Pole radius (mm)" (Detailed) | Measured at the spot you clicked. Adjust it if the wrap sinks into the pole or floats off it |
| "Wrap start angle (°)" (Detailed) | The angle around the pole where the wrap starts. At first, it faces the previous point |

</details>

---

## 4. Length, lay style and settling

### Length and slack

The length is set automatically. The total length is the length of the line through the points in order, plus "Slack (%)" (20 % at first).
Example: 1.2 m through the points + 20 % slack (0.24 m) = 1.44 m total. The slack becomes curves and loops.

<!-- fig:len -->

"Slack (%)" is in the "Preset" panel and also shows in Simple. The "Length" row just below shows it like "1.44 m (Slack +0.24 m)". To change the slack, move "Slack (%)".

| Slack 2 % (almost straight) | Slack 20 % (default) | Slack 60 % (large curves) | Slack 150 % (several loops) |
|---|---|---|---|
| ![Slack 2 %](Images~/slack_0.svg) | ![Slack 20 %](Images~/slack_20.svg) | ![Slack 60 %](Images~/slack_60.svg) | ![Slack 150 %](Images~/slack_150.svg) |

Line drawings of shapes the tool made, seen from above (the lines are thicker than the real cable). An RCA cable placed between 2 points 1.2 m apart. The grid is 50 cm.

<details>
<summary>More: where slack is not added, setting the length as a number</summary>

- No slack is added where the cable is wrapped around a pole, or between fastening points.
- When the total length is set by the length needed to bring the connectors out straight, changing the slack does not change the total length.
- To set the length as a number, switch to Detailed, turn "Auto length" OFF, and enter "Length (m)". On a cable with this OFF, the "Length (m)" field shows instead of "Slack (%)" (even in Simple). Cables made with older versions of this tool have it OFF. Change the length directly, or turn it back ON in Detailed.
- To shorten only part of the cable, use "Grab a point to adjust" below.

</details>

### Lay style

The 3 buttons in the "Lay style" panel choose how the slack is laid out. The button that matches the current setting looks pressed in. To get a different shape with the same lay style, press "Try another shape" (it changes each time you press it).

| Neat (gentle curves) | Casual (scattered loops and curves) | Coil (slack in one place) |
|---|---|---|
| ![Neat](Images~/style_neat.svg) | ![Casual](Images~/style_casual.svg) | ![Coil](Images~/style_coil.svg) |

Each is an RCA cable with 150 % slack, seen from above. With less slack, the 3 styles look more alike. You can change the detailed values in "3 Lay style" in Detailed ([Appendix A](#a-list-of-detailed-settings)).

### Settle with gravity

Press "Settle with gravity" in the "Finish" panel. Physics (gravity and collision) gives the cable a natural shape that follows the floor and desk.

- While settling, the button becomes "Stop". Press it to stop with the shape at that moment.
- When it stops, the result shows below the button (for example "Settled. Nothing passes through a desk or equipment").
- Right after you place both ends, a notice like "The shape before settling (1.50 m) is longer than the cable length (1.44 m)." may show. Settling fits the cable to the length, so you can go on.
- While settling, the number of steps done shows below the button, like "Settling... (120 / 900)". When it ends at the step limit, it shows "Finished (reached the step limit; the shape can be used as is)". When you stop it yourself, it shows "Stopped". In every case, you can save as is.

If the cable passes through a desk or equipment and a red mark shows, see [When a cable passes through something](#when-a-cable-passes-through-something) just below.

### Resting on other cables <!-- new -->

When you settle a cable you made later, it rests on top of saved cables in the scene. Where they cross, it does not pass through them.

![A cable made later crosses over and rests on a cable saved earlier](Images~/stack_example.jpg)

- The cables already there do not move. Only the cable you are making changes shape.
- A saved cable keeps its shape until you open it and settle it again, or re-fit it.

<details>
<summary>More: parts that do not rest on cables, letting cables pass through</summary>

- Fastened parts, wrapped parts and connectors are not pushed out.
- If passing through is fine, turn "Cable-to-cable collision" OFF in "4 Physics and collision" in Detailed. This also turns off the check that keeps a cable from overlapping itself.
- Saved cables get no Collider. The tool checks from the cable shapes whether one rests on another.

</details>

### When a cable passes through something <!-- new -->

When the shape is made, and when settling ends, the tool checks whether the cable passes through a desk or equipment. If it does, a red mark shows at that place in the Scene view, with the name of the object, like "Passes through "Top of Desk"" (for a part of equipment, the parent's name is added too).

1. If the shape is the one right after placing, press "Settle with gravity" first. This usually clears it.
2. If it remains after settling, press "Add a waypoint" below the notice, and click outside the red mark (outside the object it passes through, in front of or above it). When you are done adding, press the same button (now "Finish adding waypoints").
3. Press "Settle with gravity" again.
4. If an added waypoint moves while settling and the cable still passes through, choose "Pull" or "Pin" in that waypoint's row.

Only objects with a Collider are checked. When the cable passes through a desk or equipment without a Collider, there is no red mark. Instead, when the shape is made, it shows "The current shape passes through "Top of Desk", which has no Collider. Settling as is will still slip through.", and after settling, it shows "The cable is slipping through "Top of Desk", which has no Collider." When you add a cable collider with the button above the notice, the shape is rebuilt, so press "Settle with gravity" again ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).

### Grab a point to adjust

This fixes only part of the shape. Use it after you have set the settings and points, just before saving.

![Grab a point to adjust. Click a white point on the cable to grab it](Images~/scene_grab.jpg)

<!-- fig:grab -->

1. Press "Grab a point to adjust". White points line up on the cable.
2. In the Scene view, click a point to grab it, and move it with the arrows. "Move range (m)" changes how much length moves with it.
3. After moving, press "Settle with gravity" to settle again from that shape.
4. When you are done, press "Grab a point to adjust" again, or press Esc.

<details>
<summary>More: pinning, parts that do not move, when your adjusted shape is lost</summary>

- "Pin grabbed point" keeps that point from moving, even while settling (it turns yellow). Press it again to unpin. "Unpin all" unpins them all at once.
- The start point, end point, pinned waypoints and wrapped parts never move. An end connected to a port does not move either, even if you grab and move a point near it.
- "Reset to initial shape" (Detailed) returns to the shape before settling.
- When you change settings or points, the shape is rebuilt and your adjusted shape is lost. To keep it, turn "Rebuild the shape automatically when settings or points change" (Detailed) OFF before changing. Color, connector band color, connector rotation, material, tape color, gravity, friction and damping, and the "5 Mesh" settings can be changed without rebuilding the shape.

</details>

---

## 5. Saving and editing

<!-- fig:save -->

### Save

Set a name in "Finish" and press "Save".

```
Assets/CableGenerator/Cables/  ← default save folder (change it with "Save folder" in Detailed)
  Cable.asset             ← settings, points and shape. The mesh is stored in here too

Scene
  Cable                   ← created at the top level of the scene. Its origin is at the start point
    MeshFilter
    MeshRenderer          ← materials: the cable (and the connectors, if any)
```

- If an asset with the same name exists, a number is added, like "Cable 1". Existing assets are not overwritten. The name it will get shows below the "Name" field before you save.
- If you try to save while the cable still passes through something, it asks "Save with the cable passing through?".
- The scene file is not saved, so save it as usual with Ctrl + S.

<details>
<summary>More: save folder, selection and moving after saving</summary>

- The save folder must be inside Assets. If the folder does not exist, it is created.
- After saving, the window returns to the first screen. The saved cable is not selected (so the orange selection outline does not hide the result). In the Hierarchy, the saved object flashes once so you can see where it is.
- You can move and rotate the saved object in the scene.

</details>

### Edit a saved cable

1. In the list on the first screen, press "Edit" on the cable you want to change. The saved settings and shape are loaded.
2. Change it on the same screen you use to make cables. For example, to reduce the slack, lower "Slack (%)" ([Chapter 4](#length-and-slack)) and press "Settle with gravity".
3. Press "Overwrite". The asset and mesh are updated, and the window returns to the first screen.

If you change only the look, such as color, connector band color or material, the settled shape stays. You can press "Overwrite" without settling again. If you change something that affects the shape, such as slack or points, the shape is rebuilt, so settle it again.

<details>
<summary>More: what Overwrite does not change, Save as</summary>

- While a cable is loaded, the original object is hidden only in the Scene view (so you do not see it twice. The scene does not change).
- Overwrite does not change the asset name or the object's position.
- Undo cannot revert Overwrite. Use "Revert" on the first screen ("Revert the last save" just below).
- To keep it as a separate cable, set a name and press "Save as".
- To fit both ends after moving equipment, you do not need to open each cable with "Edit". "Re-fit misaligned cables" on the first screen does them all at once ([Chapter 8](#re-fit-after-moving-equipment)).

</details>

### Revert the last save

Re-fitting and Overwrite rewrite the asset in place. Undo (Ctrl + Z) cannot revert them.

- "Revert" in "Last save: ..." on the first screen reverts the last save (if you re-fitted several cables at once, all of them).
- Only the last save can be reverted. The backup is kept in the project's `Library/TokageWorks/CableBackup`.
- Only the cable assets are reverted. Equipment and ports you moved are not.

### Make another cable

Press "+ New cable" to start a new cable with the previous cable's settings. This is handy when you make several cables of the same preset in a row.

- Cleared: points, shape and ports. The name goes back to "Cable", and "Auto length" goes back to ON.
- Kept: settings such as preset, diameter, stiffness, connectors and lay style, plus slack, color, material and save folder.

### Lightmaps

Turn "Generate lightmap UVs" ON in "5 Mesh" in Detailed. Saving then creates UV2 and sets the object to Contribute GI. When it is OFF (default), the cable is lit by Light Probes or Light Volumes.

If you later turn it OFF and overwrite, the object's Contribute GI is not cleared. To clear it, remove it from Static in the Inspector.

---

<!-- part: Part 3: Choosing -->

## 6. Choosing a cable

### Presets

When you select a "Preset", it fills in the diameter, stiffness, connectors and lay style all at once.

- Right below the field, you see what goes on each end, for example "Start: Power plug, 2-pin (Type A) (outlet side)" and "End: IEC C13 (plugs into equipment power inlet)".
- The end you click first is the start. To put the connectors on the opposite ends, press ["Swap start and end"](#swap-start-and-end).
- **A preset only fills in values when you select it.** A saved cable keeps the values, not the preset name. If a tool update changes what a preset contains, your saved cables do not change.

<details>
<summary>More: categories, what changes when you select again, and "Custom"</summary>

- The list is split into "Audio", "Video and PC", "Power" and "Other". Hover over a category to see its presets. When the name does not tell you the connectors, they are added after it, as in "Power cable (standard) — Grounded 3-pin (Type B) → IEC C13".
- When you select a preset again, the connectors and the coil setting change to that preset's values. The color does not change.
- If you change the diameter, stiffness or particle spacing yourself, the field shows "Custom". The same happens when you change the connectors, "Coiled" or "Triple cord" so that they no longer match the preset. When this happens, a message below the field tells you which preset the values differ from. You can keep using the cable as it is.

</details>

<details>
<summary>More: the list of presets (28) and the connectors on each end</summary>

The connector names here are short. In the window they appear with a description, such as "IEC C13 (plugs into equipment power inlet)".

| Category | Preset | Start | End |
|---|---|---|---|
| Audio | RCA cable (connectors on both ends) | RCA | RCA |
| Audio | XLR cable (female → male) | XLR female | XLR male |
| Audio | Mic and audio cable (XLR) | XLR female | Phone 6.3mm |
| Audio | Phone cable (6.3mm both ends) | Phone 6.3mm | Phone 6.3mm |
| Audio | Mini plug cable (3.5mm both ends) | Mini plug 3.5mm | Mini plug 3.5mm |
| Audio | Speaker cable (speakON both ends) | speakON | speakON |
| Audio | Thick multicore cable | speakON | speakON |
| Audio | Headphone coiled cord (mini plug) | None | Mini plug 3.5mm (coiled) |
| Audio | Guitar coiled cord (phone) | Phone 6.3mm | Phone 6.3mm (coiled) |
| Video and PC | HDMI cable (connectors on both ends) | HDMI | HDMI |
| Video and PC | USB cable (Type-A → Type-B) | USB Type-A | USB Type-B |
| Video and PC | USB Type-C cable (connectors on both ends) | USB Type-C | USB Type-C |
| Video and PC | Thin cable (USB, RCA) | USB Type-A | USB Type-C |
| Video and PC | LAN cable (RJ45 both ends) | LAN (RJ45) | LAN (RJ45) |
| Video and PC | VGA cable (D-sub 15-pin both ends) | VGA | VGA |
| Video and PC | DVI cable (DVI-D both ends) | DVI-D | DVI-D |
| Video and PC | Printer cable (D-sub 25 → Centronics 36) | D-sub 25-pin | Centronics 36-pin |
| Video and PC | BNC cable (coaxial, connectors on both ends) | BNC | BNC |
| Video and PC | AV cable (3-color RCA) | RCA (triple cord) | RCA (triple cord) |
| Power | Power cable (standard) | Power plug, grounded 3-pin (Type B) | IEC C13 |
| Power | Power cable (thick, stiff) | Power plug, grounded 3-pin (Type B) | IEC C13 |
| Power | Equipment power cable (2-pin Type A → IEC C13) | Power plug, 2-pin (Type A) | IEC C13 |
| Power | Extension cord or reel (grounded 3-pin plug) | Power plug, grounded 3-pin (Type B) | None |
| Power | Mains feeder (C-type 30A, thick) | C-type 30A | None |
| Power | Power extension cable (IEC C14 → C13) | IEC C14 | IEC C13 |
| Power | AC adapter cord (DC plug) | None | DC plug |
| Power | AC adapter cord (right-angle DC plug) | None | DC plug (right-angle) |
| Power | AC adapter (body plugs into the outlet) | AC adapter (body that plugs into the outlet) | DC plug |
| Other | DMX cable (5-pin female → male) | DMX (5-pin XLR) female | DMX (5-pin XLR) male |

</details>

When you open a new window, the preset is "Power cable (standard)". For a plain wire with no connectors, set "Connector" to "None" in both the Start and End panels.

### Thickness and stiffness

How a cable bends depends on its diameter and on "Stiffness" (Detailed). Selecting a preset fills in both.

- Thicker cables bend less. At the same stiffness, resistance to bending grows with the square of the diameter.
- Stiffness ranges from 0 to 1. Values near 0 are soft, and values near 1 are stiff.

![Four cables running from a desk down to the floor](Images~/stiffness_compare.jpg)

Four cables running from a desk down to the floor. From front to back: diameter 4 mm with stiffness 0.25, 8 mm with 0.5, 11 mm with 0.75, and 18 mm with 0.9. The thin, soft cable drops straight down just past the desk edge and makes small loops on the floor. The thick, stiff cable comes down in an arc and makes large waves on the floor.

<details>
<summary>More: self-supporting length, diameter and stiffness of each preset, and when thick cables spread out</summary>

**Self-supporting length**: In Detailed, "Self-supporting length" and "Minimum bend radius" appear below the "Preset" box. If the cable sticks out past a desk edge by about this length, it starts to droop under its own weight. Use it as a guide when you choose the stiffness.

<!-- fig:cant -->

| Preset | Diameter | Stiffness | Self-supporting length | Minimum bend radius |
|---|---|---|---|---|
| Thin cable (USB, RCA), USB cable (Type-A → Type-B) | 4 mm | 0.25 | About 5 cm | 1.8 cm |
| RCA cable (connectors on both ends) | 5 mm | 0.3 | About 6 cm | 2.3 cm |
| Mic and audio cable (XLR), XLR cable (female → male), Phone cable (6.3mm both ends) | 6 mm | 0.4 | About 9 cm | 3.0 cm |
| Equipment power cable (2-pin Type A → IEC C13) | 7 mm | 0.5 | About 11 cm | 3.9 cm |
| Power cable (standard) | 8 mm | 0.5 | About 12 cm | 4.3 cm |
| Power cable (thick, stiff) | 9 mm | 0.75 | About 20 cm | 6.9 cm |
| Extension cord or reel (grounded 3-pin plug) | 10 mm | 0.7 | About 20 cm | 6.8 cm |
| Thick multicore cable | 15 mm | 0.9 | About 35 cm | 12.4 cm |
| Mains feeder (C-type 30A, thick) | 18 mm | 0.9 | About 40 cm | 14.0 cm |

**When thick cables spread out**: A thick, stiff cable cannot coil tightly. If you put a long one in a small space, it spreads out beyond the points. To keep it inside, set the route with waypoints or lower the stiffness. In Detailed, the loop radius and meander scale that are actually used appear below the self-supporting length.

![Comparison of a 5 m cable placed between points 1 m apart](Images~/spread_compare.jpg)

Seen from above: a 5 m cable placed between points 1 m apart. Left: an 18 mm mains feeder. Right: a 4 mm thin cable.

</details>

### Color <!-- new -->

Use "Color" in the "Preset" box to choose the color of the cable and of the connector bodies (the plastic part). There are 7 colors: Black (default), White, Gray, Red, Blue, Yellow and Green.

![HDMI cables in 7 colors](Images~/colors.jpg)

From left: Black, White, Gray, Red, Blue, Yellow, Green. The metal parts of the connectors do not change. Changing the color keeps the settled shape.

<details>
<summary>More: how it relates to materials, and finer color changes</summary>

- When you choose a color, the "Material" field (Detailed) also changes to the material for that color (`CableRubber_White` and so on). If you have assigned your own material, the cable keeps it and the color applies only to the connectors.
- Selecting a preset again does not change the color.
- It is separate from "Connector band color" ([Chapter 7](#connector-settings)). Even if you set the color to White, the red band on an RCA connector stays.
- For finer color changes, duplicate and edit the materials and textures created in `Assets/CableGenerator`, then assign them to "Material" and "Connector material" (Detailed).

</details>

### Coiled for spiral cords <!-- new -->

You can make a cable look wound into a spiral, like a headphone or guitar coiled cord. Selecting the preset "Headphone coiled cord (mini plug)" or "Guitar coiled cord (phone)" turns "Coiled" ON. With any other preset, switch to Detailed and turn ON "Coiled" right below "Diameter (mm)". The fields below appear in Detailed. You cannot use it together with "Triple cord". You choose the connectors separately from the coil ([Chapter 7](#7-connectors)).

![Guitar coiled cord](Images~/coil_phone.jpg)

<details>
<summary>More: coil fields and polygon count</summary>

| Field | Description |
|---|---|
| Coiled | ON makes the cable a spiral. When ON, "Diameter (mm)" is the outer thickness of the coil |
| Wire diameter (mm) | The thickness of the wire that is wound. Up to 0.8 times the diameter |
| Coil pitch (mm) | How far one turn advances. Wider values give a stretched coil. Make it larger than the wire diameter |

- The coil is only visual. When settling, the cable moves as a single cable as thick as the outside of the coil.
- The winding adds polygons (about 11,000 for a headphone coiled cord that looks 1 m long). In Detailed, the count appears below "Finish".
- Diameter, wire diameter and coil pitch take effect when you press Enter or leave the field.
- Change the straight length at each end, the number of points per turn and the number of segments around the wire in "5 Mesh" in Detailed ([Appendix A](#a-list-of-detailed-settings)).

</details>

### Triple cord for yellow, white and red AV cables <!-- new -->

You can make three wires lie flat side by side, like an AV cable that combines video and left and right audio in one cable. Near each end it splits into three and plugs into three sockets in a row. Selecting the preset "AV cable (3-color RCA)" turns it ON (the preset is in the "Video and PC" category). With any other preset, switch to Detailed and turn ON "Triple cord" below "Coiled".

![Triple cord AV cable. A flat black cable splits at each end into three connectors: yellow, white and red](Images~/triple_rca.jpg)

In Simple, when you select a triple cord preset, the connector line below the preset field says "A cable with three wires side by side: yellow, white and red".

You cannot use it together with "Coiled", right-angle connectors or custom connectors.

<details>
<summary>More: how the three wires are arranged, and what cannot be combined</summary>

- "Diameter (mm)" is the thickness of one wire. All three wires use the color chosen in "Color". The connectors are fixed to yellow, white and red (so "Connector band color" does not appear).
- Where you place an end is the position of the middle (white) connector. Yellow and red sit on its left and right, apart by "Socket spacing" ("5 Mesh" in Detailed, default 16 mm).
- "Connector rotation" sets the direction in which the three line up. At 0 they line up horizontally. Rotating by 180 degrees swaps yellow and red.
- The three wires are only visual. When settling, they move as one cable, so near walls or furniture the two side wires may sink in a little.
- If you turn it ON together with "Coiled", right-angle connectors or custom connectors, the cable is built as a single wire, and the window tells you so.
- The polygon count is about three times that of a single wire.

</details>

---

## 7. Connectors

Use "Connector" in the Start and End panels to put a connector on each end. Presets fill in common combinations ([Chapter 6](#presets)).

<!-- fig:connectors -->
<!-- md -->
| Connector | Look | Typical use |
|---|---|---|
| RCA | ![RCA](Images~/conn_rca.jpg) | DJ mixers, decks |
| USB Type-A | ![USB Type-A](Images~/conn_usb_a.jpg) | Laptop side |
| USB Type-B | ![USB Type-B](Images~/conn_usb_b.jpg) | DJ controller side |
| XLR male | ![XLR male](Images~/conn_xlr_male.jpg) | Into speaker or mixer inputs |
| XLR female | ![XLR female](Images~/conn_xlr_female.jpg) | From microphones or a DJ controller's master output |
| Phone 6.3mm | ![Phone 6.3mm](Images~/conn_phone.jpg) | Instruments, headphones, mixer outputs |
| Power plug, 2-pin (Type A) | ![Power plug, 2-pin (Type A)](Images~/conn_plug_2p.jpg) | Power strips, AC adapters |
| Power plug, grounded 3-pin (Type B) | ![Power plug, grounded 3-pin (Type B)](Images~/conn_plug_2pe.jpg) | Professional power strips, cable reels |
| IEC C13 (plugs into equipment power inlet) | ![IEC C13](Images~/conn_iec_c13.jpg) | Power inlets of speakers and equipment |
| C-type 30A (distribution board) | ![C-type 30A](Images~/conn_c30a.jpg) | Distribution boards, temporary distribution boards |
| HDMI | ![HDMI connector](Images~/conn_hdmi.jpg) | Monitors, projectors, video equipment |
| USB Type-C | ![USB Type-C connector](Images~/conn_usb_c.jpg) | Laptops, smartphones, small equipment |
| LAN (RJ45) | ![LAN (RJ45) connector](Images~/conn_rj45.jpg) | Routers, network equipment |
| Mini plug 3.5mm | ![Mini plug 3.5mm](Images~/conn_mini_phone.jpg) | Audio outputs of smartphones and laptops |
| speakON | ![speakON](Images~/conn_speakon.jpg) | Between power amplifiers and speakers |
| DMX (5-pin XLR) male | ![DMX (5-pin XLR) male](Images~/conn_xlr5_male.jpg) | The end that plugs into a lighting console's DMX output |
| DMX (5-pin XLR) female | ![DMX (5-pin XLR) female](Images~/conn_xlr5_female.jpg) | The end that plugs into a lighting fixture's DMX input |
| BNC | ![BNC connector](Images~/conn_bnc.jpg) | Video equipment (SDI), coaxial cables |
| IEC C14 (plugs into equipment outlet) | ![IEC C14 plug](Images~/conn_iec_c14.jpg) | Power extensions, the end that plugs into a C13 socket |
| DC plug (AC adapter) | ![DC plug](Images~/conn_dc_plug.jpg) | From an AC adapter to equipment |
| DC plug (right-angle) | ![DC plug (right-angle)](Images~/conn_dc_plug_l.jpg) | Equipment with a wall close behind it. Sends the cable off to the side |
| Mini plug 3.5mm (right-angle) | ![Mini plug 3.5mm (right-angle)](Images~/conn_mini_phone_l.jpg) | Smartphones and headphones. Sends the cable off to the side |
| AC adapter (body that plugs into the outlet) | ![AC adapter (body that plugs into the outlet)](Images~/conn_ac_adapter.jpg) | AC adapters whose body plugs straight into an outlet or power strip ([Connect an AC adapter](#connect-an-ac-adapter)) |
| VGA (D-sub 15-pin) | ![VGA](Images~/conn_vga.jpg) | Older monitors, projectors |
| DVI-D | ![DVI-D](Images~/conn_dvi.jpg) | Monitors, PCs |
| D-sub 25-pin (parallel) | ![D-sub 25-pin](Images~/conn_dsub25.jpg) | Parallel port on the PC side |
| Centronics 36-pin (printer) | ![Centronics 36-pin](Images~/conn_centronics36.jpg) | Printer side |
<!-- /md -->

You can also use your own mesh with "Custom connector" ([Chapter 9](#register-your-own-connector)).

### End position and connectors

The position of a cable end is **where the connector meets the surface of the equipment**. If you place the end on the surface of the equipment, the tip of the connector (pins or blades) goes into the surface and looks plugged in.

<!-- fig:endpoint -->

![Example connecting a laptop's USB-A to a DJ controller's USB-B](Images~/usb_example.jpg)

Example connecting the USB-A on a laptop (left) to the USB-B on a DJ controller (right). Both ends were placed by clicking the side of the equipment.

<details>
<summary>More: plugging into an upward-facing surface, and when connectors do not appear</summary>

- If you place the end by clicking the side of the equipment, both the position and the direction match ([Chapter 2](#the-clicked-surface-and-the-connector-direction)).
- To plug into an upward-facing surface, press "Perpendicular to surface" (Detailed) after placing, or place the end by clicking inside the port's light blue circle.
- If the cable is shorter than the two connectors together, neither end gets a connector.
- Connectors have no collider of their own. When settling, the connector parts are treated as part of the cable.

</details>

### Right-angle connectors for DC plugs and mini plugs <!-- new -->

These connectors bend at a right angle at the base. Use them when a wall is close behind the equipment and the cable cannot go straight back.

- The direction of the end is the plug-in direction, the same as other connectors. If you place it on the surface of the equipment, it plugs into the surface.
- Set the direction the cable comes out with "Cable exit direction (°)" in the panel. Looking straight at the socket, choose with the "Up", "Down", "Left" and "Right" buttons. For finer control, enter an angle in degrees or turn the yellow ring in the Scene view. The cable comes out in the direction of the yellow arrow.

<details>
<summary>More: sockets facing up or down, and ends connected to a port</summary>

- When the socket faces up or down (for example the top of a power strip on the floor), the buttons do not appear. Set the direction with the angle or the yellow ring.
- Even when the end is connected to a port, the cable exit direction stays as you set it. Re-fitting does not change it either.
- At an end lying on the floor, the plug head lies flat. Use "Cable exit direction (°)" to rotate the direction of the head. The Up, Down, Left and Right buttons appear for ends plugged into a wall or equipment socket.

</details>

### Example with a red and a white RCA cable

For the red and white cables that carry left and right audio, change the connector band color and make them one at a time.

1. Select the preset "RCA cable (connectors on both ends)" and set "Connector band color" to "Red".
2. Place both ends. If two light blue circles sit side by side on the equipment, connect one circle on each device.
3. Press "Settle with gravity", then save.
4. Press "+ New cable". The previous settings remain, so change only "Connector band color" to "White".
5. Connect the remaining circles, settle and save. Where the cables cross, the cable made later rests on the earlier one.

"Connector band color" is the color of the band on the connectors. It is separate from the cable color (["Color" in Chapter 6](#color)). It does not matter which circle is red. On the two devices, connect the circles on the same side. To make an AV cable that combines yellow, white and red in one cable, use ["Triple cord" in Chapter 6](#triple-cord-for-yellow-white-and-red-av-cables).

### Connector settings

| Field | Location | Description |
|---|---|---|
| Connector rotation (°) (Detailed) | Start and End panels | Aligns the top and bottom of square connectors (-180 to 180). At 0, the top of the connector faces world up. When the connector points straight up or down, world +X is the reference. You can also turn it with the rotation ring in the Scene view |
| Connector band color | Below the panels | The colored band on the connectors (Red, White, Yellow, Black). Same on both ends. For a red and white pair (left and right audio), change the color and make the cables one at a time (for an AV cable that combines yellow, white and red in one cable, see ["Triple cord" in Chapter 6](#triple-cord-for-yellow-white-and-red-av-cables)). Appears only for RCA, XLR, DMX and phone connectors, which have a band |
| Connector scale (Detailed) | Below the panels | Connector size (0.5 to 3). Enlarged automatically when the cable is too thick to fit the opening |
| Connector material (Detailed) | Below the panels | Replaces the connector material. When empty, it follows the band color and "Color" |

- The connector textures and materials are in `Connectors` in the tool's folder.
- The connectors are the second submesh of the same mesh as the cable, so there are two materials: cable and connector.

### Use a connector that is not in the list

You can register your own mesh as a connector. You register it in the Customize window, which is separate from the cable generator window ([Chapter 9, "Register your own connector"](#register-your-own-connector)).

---

<!-- part: Part 4: Connecting to equipment and making your own -->

## 8. Connecting to equipment

**Ports** are empty objects placed at the sockets of equipment. If you connect a cable end to a port, then after you move the equipment, one button re-fits the cable end to the equipment's new position.

- A port is a child of the equipment, so it moves with the equipment.
- **Cables do not follow automatically.** After you move equipment, press "Re-fit misaligned cables" on the first screen.
- If you do not move the equipment, you can make cables without ports. Click the side of the equipment, and the connector plugs into that surface (the equipment needs a Collider; see [Appendix B](#b-colliders-and-layers)).
- If your own equipment has no sockets, you can create ports as described in [Chapter 9](#create-ports-on-your-own-equipment).

> **Tip** If you moved equipment and a cable was left behind, see [Re-fit after moving equipment](#re-fit-after-moving-equipment). For a cable that is not connected to a port, open it with "Edit", press "Re-place" for that end, and click the equipment's new position.

<details>
<summary>More: What a port is, and how it looks in the Scene view</summary>

- A port is simply "an empty object with only a Transform and no children". There is no special component. Besides the bundled props, you can also make your own equipment with sockets (objects that have ports as children) ([Chapter 9](#create-ports-on-your-own-equipment)).
- In the Scene view, ports show as light blue circles while you place an end.

</details>

<!-- fig:regen -->

### Try it with the bundled props

Four props with ports are included. On the first screen, in the "Place props" row, press "Power strip", "Household power strip", "Cable reel" or "AC adapter". The prop is placed on the surface (floor or desk) directly below where you are looking in the Scene view. Then move it where you want with Unity's Move and Rotate tools. When you place "AC adapter", the bottom of the window shows the types of the two cables to connect and the port each one connects to.

![The bundled power strip, household power strip and cable reel](Images~/props.jpg)

| Prop | Ports |
| --- | --- |
| Power strip (6 outlets) | Sockets `Port_Outlet1` to `Port_Outlet6` (facing up), cord base `Port_Cord` |
| Household power strip (5 outlets + 1 on the end) | Sockets `Port_Outlet1` to `Port_Outlet5` (facing up) and `Port_Outlet6` (on the end face, facing sideways), cord base `Port_Cord` |
| Cable reel | Sockets `Port_Outlet1` to `Port_Outlet4` (on the disc face), tip of the pulled-out cord `Port_Cord` |
| AC adapter (a box partway along the cord) | Inlet for the power cable `Port_AC [IEC C13]`, point where the DC cord comes out `Port_DC` ([Connect an AC adapter](#connect-an-ac-adapter)) |

<details>
<summary>More: Running the cord, names from the second prop on, collision, materials</summary>

- Only the base of the strip and reel cords is part of the model. Run the rest from `Port_Cord` as a cable with the preset "Extension cord or reel (grounded 3-pin plug)". The household power strip cord is thin (8 mm diameter), so use the preset "Power cable (standard)", set the wall-side connector to "Power plug, 2-pin (Type A)", and set the strip-side connector to "None".
- From the second prop on, props are placed with different names such as `PowerStrip (1)`. Cables remember ports by hierarchy path, so do not put props with the same name under the same parent.
- Props placed with "Place props" get a collider for cables (the child "Cable Collider"). Cables rest on the prop, and you can place ends and fastening points on its surfaces. Its tag is EditorOnly, so it is not included in the uploaded world. To remove it, use "Cable collider" in the Customize window ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).
- The prefabs themselves have no Collider. Props placed with an earlier version and props dragged in from the Project window do not get one, so add one in the same tab when you need it.
- The material is the type selected under "Material" on the first screen when you place the prop. The prefabs are in `Props` in the tool's folder, and you can also drag them in from the Project window (the material is then Standard).

</details>

### Connect an AC adapter <!-- new:1.2.0 -->

There are two kinds of AC adapter. Both have a DC plug on the equipment side.

| Kind | What to use |
| --- | --- |
| The body plugs into the outlet (small equipment, effects pedals, routers, etc.) | One cable with the preset "AC adapter (body plugs into the outlet)" |
| A box partway along the cord (laptops, monitors, mixers, etc.) | The "AC adapter" prop (the box) and two cables |

**The body plugs into the outlet**

![AC adapter (the body that plugs into the outlet)](Images~/conn_ac_adapter.jpg)

1. Press "+ New cable" and choose "AC adapter (body plugs into the outlet)" from the "Power" category of presets. The body goes on the start and a DC plug goes on the end.
2. Start: click a port on a power strip or wall outlet. The body's prongs plug in and the body stands upright.
3. End: click the DC input of the equipment.
4. Press "Settle with gravity", then save.

- The cord comes out of the bottom of the body (the downward direction of the outlet). To have it come out of the top, turn on "Plug in reversed (180°)" in the Start box (like a real one, the prongs go in turned 180°). The yellow arrow in the Scene view shows where the cord comes out. The port itself is not rotated, so other cables plugged into the same port do not change.
- On an end placed on a wall or surface without a port, you can choose the "Cable exit direction (°)" with "Up", "Down", "Left" and "Right" (the default is down).
- On an end placed on the floor, the body lies with its prongs facing up.
- The body is 40 mm wide, so on a power strip it covers the next outlet (just like the real thing).

**A box partway along the cord**

![The AC adapter prop (the box). The inlet for the power cable is on the left end, and the DC cord comes out of the right end](Images~/prop_ac_adapter.jpg)

1. On the first screen, press "AC adapter" under "Place props", and move the box onto the floor or a desk.
2. From the outlet to the box: with the preset "Power cable (standard)" or "Equipment power cable (2-pin Type A → IEC C13)", place the start on the outlet and the end on `Port_AC` of the box.
3. From the box to the equipment: with the preset "AC adapter cord (DC plug)", place the start on `Port_DC` of the box (the tip of the bushing) and the end on the DC input of the equipment.

- When you choose an AC adapter preset, how it relates to the box (where to put the box, which port to connect the start to) appears below the preset field.

- The box and the two cables are separate objects. After you move the box, "Re-fit misaligned cables" on the first screen re-fits both cables to the box ([Re-fit after moving equipment](#re-fit-after-moving-equipment)).

### Example from a power strip to equipment on a desk

Connect a power cable from a power strip on the floor to equipment on a desk.

1. On the first screen, place a power strip with "Place props" and move it to the floor.
2. Press "+ New cable" and choose the preset "Equipment power cable (2-pin Type A → IEC C13)". A power plug goes on the start and the equipment-side connector goes on the end.
3. Start: hover over the power strip and click inside the light blue circle of a socket. The plug stands up and plugs in.
4. End: click the side of the equipment on the desk. A connector placed on a side plugs into the surface without any extra steps.
5. Press "Settle with gravity". When it stops, press "Save".

| Right after placing both ends | After settling |
|---|---|
| ![The shape right after placing both ends](Images~/en/scene_overview.jpg) | ![The shape after settling](Images~/en/scene_settled.jpg) |

### Connect to your own equipment

You can also create ports on equipment you made yourself. You do this in the Customize window, which is separate from the Cable Generator window ([Chapter 9, "Create ports on your own equipment"](#create-ports-on-your-own-equipment)).

### How connected ends behave

- A connected end sits at the same position as its port and leaves in the port's +Z direction. If the cable is too short to leave in that direction, its total length grows automatically by as much as needed.

<details>
<summary>More: Behavior while editing, what is saved, detaching</summary>

- While editing, if you select a connected end and move it with the handle, only the cable end moves. The port (socket) does not move. The end's panel shows "It is N cm away from the port.", so either move it back with "Move cable to port", or move the port instead with "Move port to cable".
- If you move a port or the equipment in the Hierarchy, the cable you are editing follows right away.
- While you are editing, the arrows of Unity's Move and Rotate tools are hidden (they would appear at the same spot as the cable end, and you could move the equipment or port by mistake). To move equipment or ports, close the editor or change the numbers in the Inspector.
- When you save, the location of the port (its hierarchy path in the scene) is recorded in the cable asset. If the equipment and the cable are grouped under the same parent, the cable still finds the port inside that group even after you move the parent under another parent, rename it, or duplicate it.
- When you select a cable or a port in the Scene view, the port shows a light blue ring and its name. If the port is away from the cable end, the ring turns orange and shows the distance.
- To move the plug to the next socket, press "Reconnect" to the right of "Port" in the panel, and click the new port (light blue circle) in the Scene view. In Simple mode, if the panel is collapsed, open it first with "Change port / connector".
- If you do not want the end connected, press "Detach" to the right of "Port" in the panel. The cable keeps its shape, and it is no longer re-fitted.

</details>

### Re-fit after moving equipment

Cables do not follow automatically when you move equipment. How to fix them depends on how the cable was made.

| Before the move | How to fix |
|---|---|
| The end was connected to a port (light blue circle) | Re-fit them all at once with the steps below |
| The end was placed by clicking the equipment surface (not connected) | "Re-fit misaligned cables" does not appear. Open the cable with "Edit" in the list, press "Re-place" for that end, and click the equipment's new position |
| Points fastened to a desk or equipment, waypoints, wraps around a pole | They stay where they were placed. Open the cable with "Edit" and place them again |

1. Go to the first screen of the window (if you are in the middle of making a cable, save it, or go back with "Cancel" or "Close" at the top right). For a cable whose end does not match its port, its row in the list shows a message in orange, such as "End is 4 cm away" or "Connector rotation is off by 180 deg".
2. Press "Re-fit misaligned cables (N)". Every misaligned cable in the scene is re-fitted. This button appears only when there are misaligned cables.
3. If any cable end would move 1 cm or more, a list appears, such as "FloodL: End (Port_FloodL) moves 136 cm". Check it and press "Overwrite" (with "Cancel", nothing changes).
4. If a rebuilt shape passes through a desk or equipment, this is shown at the bottom of the window. That cable's row in the list shows "Passing through". Open it with "Edit to fix", add a waypoint outside the red mark ([Chapter 4](#when-a-cable-passes-through-something)), settle it, and save over it.

Only the two ends are re-fitted. Waypoints, fastening points and wraps around a pole stay where they were placed. If you moved a whole desk, open the cable with "Edit" and place them again.

<details>
<summary>More: How re-fitting works (it depends on how far the port moved), what is kept</summary>

How a cable is re-fitted depends, for each cable, on how far its port moved.

| Port movement | What happens |
| --- | --- |
| Did not move (less than 1 mm, and less than 1 degree of rotation) | Nothing |
| Within 5 cm, and a change of direction within 10 degrees | Only the part near the end is pulled to the new position. Shape adjustments you made by grabbing points and pinned points are kept |
| Same position and direction, only turned about +Z (the blue arrow) | Only the connector is turned to match the port's up (+Y). The shape stays. For an AC adapter body, the place where the cord comes out moves, so the shape is rebuilt. The dialog before overwriting lists such cables, such as "End connector turns by 180 degrees" <!-- new:1.2.0 --> |
| More than that | The shape is rebuilt from the saved settings and waypoints, settled, and saved over. Shape adjustments made by grabbing points and pinned points are not kept (the dialog says so) |

- For a cable with automatic length, the length is decided again when it is rebuilt. A cable whose total length you entered by hand keeps that length.
- Wraps around a pole are kept. However, wraps do not follow when you move the pole ([Chapter 3](#wrap-around-a-pole)).
- If the list says an end you did not mean to move "moves", only the port moved. Cancel, open that cable with "Edit", and press "Move port to cable" in the end's panel ("When an end and its port are apart" below).

</details>

### When an end and its port are apart

A saved cable's end should be at the same position and facing the same direction as its port. They come apart when you moved equipment and have not re-fitted yet, or when you moved only the port.

When you open a cable that has come apart with "Edit", its end panel shows the notice "It is N cm away from the port.". Two buttons appear with the notice. You cannot save until you choose one of them.

| Button | What moves | When to use it |
| --- | --- | --- |
| Move port to cable | Only the port (the empty object) moves to the cable end. The equipment does not move (you can undo it) | The cable is right, and you moved the port by mistake |
| Move cable to port | The cable end moves to the port (the shape is rebuilt) | The equipment is right, and you want the cable to fit it |

<details>
<summary>More: When a port cannot be found</summary>

- If you rename a port in the Hierarchy or move it under another parent, it can no longer be found (re-fitting shows "Start port not found"). Open that cable with "Edit". The end panel shows "Port not found", so set "Port" again and save over the cable. If you do not need the port, press "Delete" to the right of the notice.
- When several objects with the same name are under the same parent, the cable tells them apart by their order. If you change the order, set the port again too.

</details>

---

## 9. Making your own <!-- new -->

This chapter covers how to use sockets on your own equipment, connectors that are not in the list, and your own materials, plus the rules for including cables you made in assets you distribute. If you only make cables, you do not need this chapter.

### The Customize window

You prepare ports and connectors in the **Customize window**, which is separate from the Cable Generator window. The window title is "Ports & Connectors".

- To open it: in Unity's menu, `Tools > TokageWorks > Ports and Custom Connectors`. In the menu, it appears below Cable Generator, after a separator line.
- You can also open it from "Create ports and custom connectors" in the "Customize" row on the first screen of the Cable Generator window.
- Switch between "Port (socket)", "Custom connector" and "Cable collider" with the tabs at the top. Use "Cable collider" when you run cables over desks or equipment that have no Collider ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)).

![The "Port (socket)" tab of the Customize window. Three tabs at the top. Below them, the fields for creating new ports, the list of ports in the scene, and the panel for the selected port](Images~/en/custom_ports.png)

### Create ports on your own equipment

You can also place ports on models of equipment you made yourself. You can make cables without ports. With ports, ends snap to them when you click, and you can re-fit cables after moving the equipment.

<!-- fig:term -->

1. Open the Customize window and switch to the "Port (socket)" tab.
2. If you know which connector will plug in, press "Matching connector" and choose one from the categories "Audio", "Video and PC", "Power" and "Lighting" (you can create a port without choosing, and change it later).
3. Press "Click in Scene to create".
4. In the Scene view, click where the socket of the equipment is. When you hover, a light blue circle and "Create on (equipment name)" appear at the position where the port will be created. While you are placing ports, the top left of the Scene view shows "Port: Click an equipment socket to create a port (keep clicking for more; Esc to finish)".
5. An empty object named `Port_<equipment name>` is created as a child of the object you clicked. The side with the light blue arrow ("Plug side") is the side where the connector plugs in. Keep clicking to create as many as you want.
6. To finish, press the same button again or press Esc.

![After pressing "Click in Scene to create", the mouse is over the face of a speaker. A light blue circle and "Create on Speaker" appear, and the guide is shown at the top left](Images~/en/custom_placing.jpg)

The ports you create show as light blue circles when you make a cable. Click inside a circle to connect the end ([Chapter 2, "Light blue circles"](#light-blue-circles-for-ports)).

> **Tip** If a port was attached to the wrong object, remove it with Undo (Ctrl + Z). While you are placing ports, the Cable Generator window shows "...You are creating ports in the "Ports and Custom Connectors" window.", and you cannot place cable points.

#### Change the name or direction, or delete

Select a port in the "Ports in the scene" list, and edit it in the "Selected port" panel below. Selecting it in the Hierarchy selects the same port.

| To do this | Do this |
|---|---|
| Rename | Type in "Name" and press Enter. Use a name that tells what the socket is for, such as `Port_Power`. This name is shown in the Scene view when you make a cable |
| Set the matching connector | Choose it in "Matching connector" ("Set the matching connector" below) |
| Check the direction | It is right if the light blue arrow ("Plug side") in the Scene view points out of the equipment |
| Align the top of the connector | Turn the yellow ring in the Scene view so that the "Up" line matches the top of the socket. Use this for connectors that have a top and bottom, such as HDMI and USB |
| Move it | Move it with Unity's normal Move tool |
| Find it | "View in Scene" |
| Delete | "Delete". If a cable is connected, a dialog asks you to confirm. You can undo it |

> **Caution** Rename ports in this window. Cables remember ports by name (hierarchy path), so if you rename a port in the Hierarchy, connected cables can no longer find it. When you rename it in this window, the records of connected cables are updated too, and they stay connected.

![The Scene view with a port selected. A yellow ring with the "Up" line and the light blue "Plug side" arrow appear](Images~/en/custom_port_scene.jpg)

<details>
<summary>More: Direction of new ports, height to place them at, what the list shows, when ports are found, prefab equipment, triple cords</summary>

The direction of a new socket depends on the surface you click.

| Surface you click | Direction the cable leaves (+Z) | Top of the connector (+Y) |
|---|---|---|
| Side or front (a wall-like surface) | Straight out from the surface | Up |
| Top or bottom (up to about 45 degrees from horizontal; power strips, etc.) | Straight out from the surface | Away from you as seen in the Scene view |

- You can move the position with Unity's normal Move tool. Put it at the center of the socket hole, at the height of the equipment's surface (not at the bottom of the hole). The connector goes into the equipment from this position and looks plugged in.
- You can create ports even if the equipment has no Collider, by clicking a visible mesh surface.
- The list shows "active objects whose name starts with Port, with only a Transform and no children" in the scene. Ports on the bundled props are listed too (their name and matching connector cannot be changed).
- "Connected cables" shows the names of saved cables that use that port.
- If you delete a port, cables that were connected to it stay and keep their shape. However, they can no longer be re-fitted after you move the equipment.
- When you make a cable, the tool looks for ports under the object under the mouse and up to 3 levels of its parents. If the equipment's hierarchy is deep, put the port near the model that has the socket (under the same parent, for example). Ports created in the Customize window are children of the object you clicked, so they are found from the start.
- Even if the equipment has no Collider, hovering over its visible mesh shows a light blue circle, and clicking inside the circle connects (there must be something with a Collider, such as the floor, behind the equipment). To make cables rest on the equipment, or to check whether cables pass through it, add a Collider ([Appendix B](#b-colliders-and-layers)).
- If the equipment is a prefab, open the prefab (Prefab Mode) and place the port inside it. The port is then added to every instance of that prefab. You can also add it only to the equipment in the scene.
- For a triple cord ([Chapter 6](#triple-cord-for-yellow-white-and-red-av-cables)), place the port at the middle socket and point +Y to the top of the equipment. The three connectors line up along the port's X axis.
- On a connected end, the port's +Y decides which way up the connector is (the window shows no rotation field). To change it, rotate the port around its +Z axis (the blue arrow), then press "Re-fit misaligned cables" on the first screen. Other cables plugged into the same port turn too. For the AC adapter body, use "Plug in reversed (180°)" on that end instead, without rotating the port ([Chapter 8](#connect-an-ac-adapter)).

</details>

<details>
<summary>More: Making ports by hand (placing an empty object in the Hierarchy), connecting by dragging</summary>

You can also make ports by hand. The result is the same.

1. In the Hierarchy, right-click the equipment object and use `Create Empty` to make an empty child object. Any name works (for example, `Port_Power`). To have it listed in the Customize window, start the name with `Port`.
2. **Position**: put it at the center of the socket hole, at the height of the equipment's surface.
3. **Direction**: point +Z (the blue arrow) out of the equipment, in the direction the cable leaves. For square connectors, point +Y (the green arrow) to the top of the connector. Switching "Global" to "Local" in the toolbar at the top of the Scene view makes the move arrows follow the object's direction, which makes this easier to check.
4. Do not add components to this object, and do not give it children. The tool looks for "objects with only a Transform and no children" as ports.
5. When you place a cable end, hovering over the equipment shows a light blue circle. If the circle looks flat against the equipment's surface, the direction is right. Click inside the circle to connect.

You can also connect by dragging a port from the Hierarchy into the "Port" field of the Start or End panel. If you set ports on both ends, the shape is made without clicking to place. Only objects in the scene can be set (not prefab assets).

</details>

### Set the matching connector <!-- new -->

If you write a connector in a port's name, like `[HDMI]`, you get a notice when you connect a cable with a different connector.

- When you choose one in "Matching connector" in the Customize window, it is added to the name. The choices are grouped into the categories "Audio", "Video and PC", "Power" and "Lighting". If you choose before creating ports, new sockets get it from the start. You can also select a port in the list and change it later.
- When you write the name yourself, you can put an alphanumeric name inside the [ ] (`Port_Out [hdmi]`). Case does not matter. You can write `rca` (RCA), `usb-a` (USB-A), `usb-b` (USB-B), `usb-c` (USB-C), `xlr-male` (XLR male), `xlr-female` (XLR female), `phone` (Phone), `mini-plug` (Mini plug), `ac-plug` (Power plug), `iec-c13` (IEC C13), `iec-c14` (IEC C14), `c-type-30a` (C-type 30A), `dc-plug` (DC plug), `hdmi` (HDMI), `lan` (LAN), `speakon` (speakON), `dmx-male` (DMX male), `dmx-female` (DMX female), `bnc` (BNC), `vga` (VGA), `dvi` (DVI), `dsub25` (D-sub 25) and `centronics` (Centronics). In the names the tool writes, names that are already alphanumeric stay as they are, like `[HDMI]`. Other names are written as the alphanumeric name, like `[phone]`. With the Japanese UI, the tool writes Japanese names as before, like `[フォーン]`. Both forms match.
- Choose the connector of the cable that plugs in here. If you are not sure, you can leave it at "Not set". Cables with any connector can connect to a port that is not set.
- If you change the matching connector of a port that has cables connected, the tool checks whether those cables' connectors match. If a cable has a different connector, the "Selected port" panel shows a notice and an Edit "(cable name)" button. Press it to open that cable in the Cable Generator window.
- Changing the matching connector does not change the cable's connector. Match them with "Change connector", which appears in the end panel of the opened cable.
- For a port whose name has no [connector name] like `[HDMI]`, nothing is shown whatever connector you connect. The tool does not guess from the name (writing `Port_HDMI` does not set it).
- If you connect a different connector, the label in the Scene view shows "(for HDMI; differs from the current connector)", and after you connect, the end panel shows "This port is for HDMI. The current connector is RCA.". "Change connector" on the right changes that end's connector to one that matches. You can still save while it stays connected. If you connect an end with no connector (such as the start of a preset that has a connector on only one end), the panel shows "This end has no connector.". If the other end's connector matches, press "Swap start and end" below the End panel.

<details>
<summary>More: Names you can write, writing several, bundled props</summary>

- You can add it to the name yourself (for example, `Port_In [RCA]`). Separate several with commas (`[RCA, phone]`).
- Names you can write: RCA, USB-A, USB-B, USB-C, XLR male, XLR female, Phone, Mini plug, Power plug, IEC C13, IEC C14, C-type 30A, DC plug, HDMI, LAN, speakON, DMX male, DMX female, BNC, VGA, DVI, D-sub 25 and Centronics (or the alphanumeric names above). Write the connector of the cable that plugs in. Case and spaces do not matter.
- "Power plug" matches both 2-pin (Type A) and grounded 3-pin (Type B). "Mini plug" and "DC plug" match both straight and right-angle.
- The sockets of the bundled props (`Port_Outlet1` and so on) are for power plugs.
- If you rename a port that already has cables connected in the Hierarchy, those cables can no longer find it ([Chapter 8, "When an end and its port are apart"](#when-an-end-and-its-port-are-apart)). If you change it with "Matching connector" and "Name" in the Customize window, the records of connected cables are updated too, so they stay connected.

</details>

### Register your own connector <!-- new -->

For a connector that is not in the list, you can register a mesh you made and use it. It is merged into the cable mesh when you save, so the scene still holds only a MeshFilter and a MeshRenderer.

1. Open the Customize window and switch to the "Custom connector" tab.
2. Press "+ Register a new connector". A connector definition (an asset that stores the mesh, direction and position) is created right away in `Assets/CableGenerator/CustomConnectors` (you can find it with "View in Project" in the list).
3. In the fields that appear below, set the mesh and materials.
4. While watching the preview, adjust "Direction toward equipment", "Cable entry position" and "Insertion length (mm)" (see "More: Definition fields" below for what each field means).
5. In the Start or End panel of the Cable Generator window, set "Connector" to "Custom connector", and set the definition from step 2 in "Connector definition" just below.

![The "Custom connector" tab of the Customize window. From the top: the button to register a new connector, the list of registered connectors, the fields for the selected connector, and the preview](Images~/en/custom_connectors.png)

- You can register only one mesh. For a model made of several meshes, combine them into one before registering.
- Custom connectors cannot be used for triple cords.
- Definitions in the project are listed in this tab. Select one to edit it in the same fields.
- You can also create a definition by right-clicking in the Project window and choosing `Create > TokageWorks > Cable Connector`. When you select it, the Inspector shows the same fields and preview.

![Preview of a connector definition](Images~/conn_custom_preview.jpg)

The preview below the definition fields (an example with a speakON-shaped mesh registered). The gray rod is the cable, the blue plate is the equipment surface, and the green rod is up. Drag to rotate it.

<details>
<summary>More: Definition fields</summary>

| Field | Description |
|---|---|
| Name | The name shown in "Start: ..." and in guides. If empty, the asset name is used |
| Mesh | The connector mesh (one). The model's Read/Write can stay OFF |
| Material | A material for each submesh of the mesh. Empty slots use the bundled connector material |
| Mesh scale | Fixes it when the model's units do not match (0.01 for a model made in cm). Check the result in "Size with these settings" just below |
| Direction toward equipment | The axis in the mesh that points from the side the cable enters toward where it plugs in (±X, ±Y, ±Z) |
| Up direction | The axis in the mesh that is the top of the connector. When "Connector rotation (°)" is 0, this axis faces world up |
| Cable entry position | The point where the cable's center enters the connector (mesh coordinates, before scaling) |
| Insertion length (mm) | The length from the cable entry position to where it meets the equipment surface. Beyond this, the connector goes into the equipment |
| Cable thickness that fits (mm) | For cables thicker than this, the connector is enlarged automatically. 0 means it is never enlarged |

</details>

<details>
<summary>More: Number of materials, empty definitions, later changes</summary>

- Each material of a custom connector adds one material (one draw call) to the cable. When both ends use the same definition, they share it.
- When "Connector definition" is empty, or the definition has no mesh, the end has no connector.
- Changing the definition or the mesh later does not change saved cables. Open a cable and save it again to get the new shape.
- "Connector rotation (°)" and "Connector scale" work the same as for the bundled connectors. There is no band color.

</details>

### Use your own materials

You can replace the cable and connector materials with your own.

- Cable: set it in "Material" under "1  Preset" in Detailed. While your own material is set, "Color" applies only to the connectors ([Chapter 6, "Color"](#color)).
- Connectors: set it in "Connector material" in Detailed ([Chapter 7, "Connector settings"](#connector-settings)).
- To choose the shader type (Standard, Light Volumes, Mochie Standard) for everything at once, use "Material" on the first screen ([Appendix C](#c-material-types-and-shaders)).

### Include cables in assets you distribute <!-- new -->

You may include cables made with this tool in your own assets (equipment or booth prefabs, etc.) and distribute or sell them. You do not need to contact us.

**Users of your asset also need this tool (free) in their project.** Write "Install Procedural Cable Generator first" in your asset's description, and point them to the install steps ([Quick start](#step-1-install)). What users can do depends on whether the tool is installed.

| | Tool installed | Not installed |
|---|---|---|
| Cable shape | Shown | Shown |
| Look of cables and connectors | Shown | Some parts lose their material and turn pink (the black cable material and the connector materials and textures are inside the tool) |
| Edit length, color and route, reconnect | Yes | No (the cable data cannot be opened) |
| Re-fit after moving equipment | Yes | No |
| Add cables | Yes | No |

With the tool installed, users can adjust the cables they received to fit their own world. For example, they can move the equipment and re-fit, change lengths, reconnect to their own equipment, or add a missing cable.

**What to do when you make the asset**

1. **Create ports (sockets) on the equipment** ([Create ports on your own equipment](#create-ports-on-your-own-equipment)). Then, when users reattach or add cables, they only click a light blue circle, and the connector's position and direction match. If you also set the matching connector ([Set the matching connector](#set-the-matching-connector)), the connector type is chosen automatically too.
2. **Make the cable ends connected to ports.** Connected cables can be re-fitted with one button after the equipment moves ([Chapter 8](#re-fit-after-moving-equipment)). Ends placed by clicking a surface are not re-fitted.
3. **Set the save location to your asset's folder.** Change it with "Save folder" in Detailed ([Chapter 5](#save)). If you leave the default `Assets/CableGenerator/Cables`, your cables get mixed with the cables users make themselves in the same folder.
4. **Put the equipment and cables in one prefab.** Cables remember the ports of the equipment under the same parent, so they stay connected wherever users place the prefab.

**When you export (Export Package)**

- With "Include dependencies" turned on, the cable assets (`.asset`, which also contain the meshes) and the materials the tool created when you set colors (`Assets/CableGenerator/Materials` and `Connectors`) are included.
- If files under `Packages/works.tokage.cable-generator` appear in the list, uncheck them. Otherwise the package contains only part of the tool, and it overlaps with the tool the user installed. Users should install the tool separately.

<details>
<summary>More: What happens on the user's side</summary>

- Users can place the prefab anywhere in the scene, make it a child of another object, or rename it. Cables look for the ports of the equipment in the same group (under the same parent), so re-fitting and editing work as is.
- If the same prefab is placed twice, each cable connects to the equipment on its own side. However, the cable data is shared between the two. If you edit one, the shape of the other changes too. To edit them separately, make the cables again.
- Users can switch the material type ([Appendix C](#c-material-types-and-shaders)) to suit their own project.

</details>

---

<!-- part: Part 5: Reference -->

## 10. Troubleshooting

Look up the fix by symptom. In the HTML version, you can also type words shown on screen into the search box at the top.

### A point cannot be placed or lands in the wrong place

| Symptom | Fix |
|---|---|
| Clicking does not place a point | Check that the button is blue and shows "Waiting for click (Esc to cancel)" (a guide appears at the top left of the Scene view). Clicking where the view faces the sky places nothing |
| The point lands at floor height or on an object behind, not where you clicked | One of these: the object you clicked has no Collider, its Collider is a Trigger, its layer is not in "Collision layers", or "Collision with scene" is OFF. Press "Add a cable collider to ..." above the notice, then place the point again ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)) |

### Connector direction and how it plugs in

| Symptom | Fix |
|---|---|
| The connector does not plug into a power strip on the floor or the top of equipment (it lies flat) | An end placed on an upward-facing surface lies flat. Press "Perpendicular to surface" (Detailed), or click inside the port's circle to place it |
| The connector stands perpendicular to the surface | Turn OFF "Set direction" (Detailed) |
| The connector does not look plugged into the equipment | Press "Perpendicular to surface" for that end. If you cannot press it, click the equipment's surface to place the end again |
| You cannot press "Perpendicular to surface" | It works only for an end you placed by clicking a Collider's surface. If you moved the point after placing it, place it again |
| A square connector faces the wrong way | Turn it with "Connector rotation (°)" for that end, or with the rotation ring in the Scene view |
| No connector appears | The cable is shorter than the two connectors together. Make the length longer |

### Ports and the light blue circles

| Symptom | Fix |
|---|---|
| No light blue circle appears when you hover over equipment | The port has components or children, or it is more than 3 parent levels away from the equipment ([Chapter 9](#create-ports-on-your-own-equipment)) |
| A port does not appear in the list of the Customize window | Only active objects whose name starts with Port and that have only a Transform and no children are listed. Press "Refresh" ([Chapter 9](#create-ports-on-your-own-equipment)) |
| "This port is for HDMI. The current connector is RCA." appears | The cable's connector differs from the matching connector set on the port. Press "Change connector" on the right to match it. You can also save as is ([Chapter 9](#set-the-matching-connector)) |

### Running cables along floors and walls

| Symptom | Fix |
|---|---|
| Clicking a wall or desk does not place a fastening point | The object has no Collider ("There is no Collider here." or "Cannot fasten here." appears). Add a cable collider with the button above the notice, or place the point on a surface that has a Collider ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)) |
| "Between fastening points, the cable floats ... cm off the surface" appears | Add a fastening point on the surface near the orange mark. When the cable goes from a desk leg up to the desktop, also fasten it once on the edge of the desktop |
| The spans between fastenings are too loose or too tight | Change "Excess between fastenings (%)" in Detailed. "Slack (%)" only affects the parts that are not fastened |
| After moving a desk, only the tape stayed where it was | Fastening points stay where you placed them. Open the cable with "Edit" and place the fastening points again |

### Length and shape

| Symptom | Fix |
|---|---|
| "The cable is too short." appears and no shape is made | The length is shorter than the path that connects the pinned points in order. Turn ON "Auto length" (Detailed), or make the length longer |
| "The shape before settling (...) is longer than the cable length (...)" appears | Press "Settle with gravity" as is, and the shape fits the length |
| "The shape before settling (...) is shorter than the cable length (...)" appears | First press "Settle with gravity". If it still falls short, reduce the slack, or widen "Spread range" in Detailed |
| The direction from "Set direction" is not used | The cable is not long enough. Turn ON "Auto length", or make the length longer by the amount shown |
| A thick cable bulges out between points | Lower the stiffness, or set the route with waypoints ([Chapter 6](#thickness-and-stiffness)) |
| There is no "Slack (%)" field, and "Length (m)" is shown instead | "Auto length" is OFF (for example, a cable made with an older version). Change the length directly, or turn it ON in Detailed |
| Changing the slack does not change the length | Both ends are close together, so the length is set by what the connectors need to come straight out. In this case, changing the slack does not change the length |
| The shape you adjusted by hand disappeared | Changing settings or points rebuilds the shape. Adjust the shape last, or turn OFF "Rebuild the shape automatically when settings or points change" (Detailed) |

### Settling and passing through

| Symptom | Fix |
|---|---|
| The cable passes through a desk or equipment (red marks appear) | First press "Settle with gravity". If it remains, use "Add a waypoint" to place a waypoint outside the red mark, then settle again. If the waypoint moves and the cable passes through again, choose "Pull" or "Pin" in the waypoint's row ([Chapter 4](#when-a-cable-passes-through-something)) |
| The cable passes through furniture, but no warning appears | Only objects with a Collider on the collision layers are checked. The area around the connectors is not checked, because the connectors are meant to be plugged in. Add a Collider to the furniture ([Appendix B](#b-colliders-and-layers)), or place a waypoint outside the furniture |
| The cable slips through a floor or furniture without a Collider | For desks and equipment, add one with the button above the notice, or with "Cable collider" in the Customize window. For a flat floor, you can also turn ON "Use stand-in floor" (Detailed) and enter its height ([Appendix B](#run-cables-over-objects-without-a-collider-using-cable-collider)) |
| Settling takes a long time to stop | If you stop it with "Stop", the shape is kept. Raise "Damping", or lower "Max steps" |

### Mesh looks angular or has too many polygons

| Symptom | Fix |
|---|---|
| Bends look angular | Raise "Radial segments", or lower "Max bend (°)" ([Appendix A](#a-list-of-detailed-settings)) |
| Too many polygons | Lower "Radial segments", raise "Max bend (°)", or raise "Simplify tolerance (m)" |

### Saving and re-fitting

| Symptom | Fix |
|---|---|
| After moving equipment, the cable was left behind | For a cable connected to ports, press "Re-fit misaligned cables" on the first screen ([Chapter 8](#re-fit-after-moving-equipment)). For a cable not connected to ports, open it with "Edit", press "Re-place" for that end, and click the equipment's new position |
| A cable does not appear in the list | Only cables saved with this tool are listed. Press "Refresh" |
| "Re-fit misaligned cables" does not appear | No cable is misaligned with its port. Cables not connected to ports are not included (see the row above) |
| When re-fitting, an end you did not move shows "... moves ..." | Only the port has moved. Stop, open the cable with "Edit", and press "Move port to cable" ([Chapter 8](#when-an-end-and-its-port-are-apart)) |
| "An end is away from its port." appears and you cannot save | In that end's panel, choose "Move port to cable" or "Move cable to port" ([Chapter 8](#when-an-end-and-its-port-are-apart)) |
| "Port not found" appears | The port's name or parent has changed. Assign it to "Port" again and overwrite the save. If you no longer use it, press "Delete" to the right of the notice |
| "The port had moved, so the shape was re-fitted." appears and the cable is not saved | The port moved just before saving. Check the shape and save again |
| You want to turn a connector upside down by turning its port | Turn the port about +Z (the blue arrow), then press "Re-fit misaligned cables" on the first screen. The cable's row says the connector rotation is off by 180 degrees. Other cables plugged into the same port turn too <!-- new:1.2.0 --> |
| You want to undo an overwrite or a re-fit | Undo does not revert it. Press "Revert" on the first screen. Only the last save can be reverted ([Chapter 5](#revert-the-last-save)) |

---

## Updating from the previous version 1.0.0 <!-- new -->

Cables saved with 1.0.0 open as they are. Their shape, thickness and material do not change. You do not need to redo anything after updating.

After updating, you will notice these 3 differences:

- The save folder moves automatically from `Assets/GeneratedCables` to `Assets/CableGenerator/Cables`. References from the scene stay as they are.
- When you open a cable made with 1.0.0, "Length (m)" is shown instead of "Slack (%)".
- For a cable wrapped around a pole, the length becomes shorter than before when you open it and change a setting. Only opening it changes nothing.

<details>
<summary>More: the moved save folder, preset connectors and thickness, wrapped cable length, renamed buttons</summary>

- **Save folder**: Everything the tool creates is now kept in `Assets/CableGenerator`. Cables in the 1.0.0 folder `Assets/GeneratedCables` move to `Assets/CableGenerator/Cables` when you open the window. References from the scene stay as they are. If the destination already has a file with the same name, that cable is not moved and stays where it is.
- **Preset connectors**: "Power cable (standard)", "Power cable (thick, stiff)", "Mic and audio cable (XLR)", "Thin cable (USB, RCA)" and "Thick multicore cable" had no connectors in 1.0.0 and now have connectors. This only applies when you choose a preset from now on. Saved cables do not get connectors. For a plain cable with no connectors, set "Connector" to "None" for each end.
- **Preset diameters**: To fit the connectors, "Power cable (thick, stiff)" changed from 11 mm to 9 mm, and "Thick multicore cable" from 16 mm to 15 mm. The thickness of saved cables does not change.
- **Length of wrapped cables**: Slack is no longer added to the length of the spiral wrapped around a pole. A wrapped cable saved with 1.0.0 does not change when you only open it. When you open it and change a setting, the length becomes shorter than before.
- **Length**: Cables made with 1.0.0 have "Auto length" OFF. "Length (m)" is shown instead of "Slack (%)" ([Chapter 4, "Length and slack"](#length-and-slack)).
- **Renamed buttons and fields**: 1.0.0 had only a Japanese UI, so the old names are shown in Japanese. 種類 is now "Preset", なじませる is now "Settle with gravity", つまんで修正 is now "Grab a point to adjust", 余り (%) is now "Slack (%)", 巻きつけ is now "Wrap around a pole", and やめる is now "Cancel".
- **Scripts**: The field names of `CableConnection` and the preset names have not changed. If you set `preset` to one of the presets above, the cable gets connectors.

</details>

---

## Appendix

### A. List of Detailed settings

These fields appear when you switch to "Detailed". In "Simple", the preset and lay style buttons set them together.

#### 1 Preset

| Field | Default | Description |
|---|---|---|
| Auto length | ON | ON: adds slack to the length of the route through the points in order (it also passes through guide waypoints), and rounds it up to 1 cm. No slack is added to wrapped sections. It never goes below the length needed for the end directions. OFF: you enter the length as a number. When you open a cable that has this OFF, "Length (m)" appears even in "Simple" |
| Slack (%) | 20 | Ratio added when the length is automatic (0 to 200) |
| Length (m) | 5 | Total length when the length is not automatic (0.05 to 200) |
| Diameter (mm) | 8 | 1 to 200. With Coiled, the outer thickness of the coil. With Triple cord, the thickness of one wire |
| Coiled | OFF | Chapter 6 |
| Triple cord | OFF | Chapter 6 |
| Stiffness | 0.5 | 0 to 1. Chapter 6 |
| Particle spacing (m) | 0.02 | Spacing of the particles used for settling. Smaller values bend more finely but are slower. Changing it does not change the stiffness |
| Color | Black | Chapter 6 |
| Material | CableRubber_Black | The cable's material. When you choose a color, it changes to the material of that color |

#### 2 Ends and route

End positions and directions; connector rotation, scale and material; waypoint coordinates; wrap position, irregularity, pole radius and start angle. These are covered in Chapters 2, 3 and 7. When the cable has fastening points, the following fields also appear.

| Field | Default | Description |
|---|---|---|
| Tape width (cm) | 5 | Length of the tape along the cable. It is also the length kept straight at a fastened spot |
| Excess between fastenings (%) | 0.03 | Ratio added to the length between two fastened points. At 0 the cable is pulled tight; larger values make it looser between fastenings (on a wall, it sags) |
| Fastener (on a waypoint row) | None | The fastener at that point: None, Tape or Clip |

#### 3 Lay style

| Field | Default | Description |
|---|---|---|
| Random seed | 12345 | The same value gives the same shape. "Try another shape" changes it |
| Meander strength | 0.55 | Upper limit of the meander strength. Low values send the extra length into loops; high values use it up in waves |
| Meander scale (m) | 0.9 | Rough length of one wave |
| Loop amount | 0.3 | Rough share of the extra length that goes into loops |
| Loop radius (m) | 0.12 | Size of the loops |
| Coil loops in one place | OFF | ON: gathers the loops in one place, all turning the same way. OFF: spreads them over the whole cable |
| Curl strength | 0.25 | Higher values keep the cable curling in the same direction |
| Spread range (m) | 0.6 | Chooses a shape that stays within this distance of the route through the points in order |

"Neat", "Casual" and "Coil" change these fields together: Meander strength, Loop amount, Coil loops in one place, Curl strength and Spread range.

#### 4 Physics and collision

| Field | Default | Description |
|---|---|---|
| Shape retention | 0.6 | How strongly the initial bends (meander, loops, curl) are kept after settling. At 0, gravity undoes them |
| Gravity (m/s²) | 9.81 | Gravity |
| Friction | 0.6 | Friction with floors, furniture and other cables (0 to 1.5) |
| Damping | 0.5 | Higher values come to rest sooner |
| Cable-to-cable collision | ON | Keeps the cable from passing through itself and through other saved cables in the scene. A cable made later rests on top of cables that are already there. Existing cables do not move. Fastened and wrapped spots, and connectors, are not pushed out |
| Collision with scene | ON | Collides with Colliders in the scene. When OFF, you also cannot click to place points on Collider surfaces |
| Collision layers | Default / Environment / Walkthrough | Layers of the Colliders to collide with. These layers also decide which surfaces you can click to place points on |
| Use stand-in floor | OFF | Places a level floor where there are no Colliders |
| Height of the stand-in floor (m) | 0 | Height of the stand-in floor |
| Substeps | 8 | Number of parts one step is split into when solving (1 to 32). More is more stable |
| Max steps | 900 | The simulation stops here |

The default collision layers are for VRChat worlds (Environment is 11, Walkthrough is 17). If your project has floors or furniture on other layers, add those layers here.

#### 5 Mesh

| Radial segments 8, no max bend: 480 polygons | Radial segments 12, max bend 8° (default): 888 polygons |
|---|---|
| ![Cable with angular bends](Images~/mesh_coarse.jpg) | ![Cable with smooth bends](Images~/mesh_default.jpg) |

| Field | Default | Description |
|---|---|---|
| Radial segments | 12 | 3 to 24 |
| Simplify tolerance (m) | 0.0004 | Removes points in straight sections, up to this deviation. 0 for no simplifying |
| Max bend (°) | 8 | After simplifying, the angle allowed at a single bend. Smaller is smoother but adds polygons. 0 to turn it off |
| Sample spacing (m) | 0.01 | Spacing at which the centerline is resampled for the mesh. When Max bend is used, it is not coarser than the cable radius |
| End rounding steps | 2 | Number of rounding steps on an end without a connector (0 to 6). 0 is flat |
| End rounding height | 0.5 | How far the end bulges out (ratio to the radius) |
| Generate lightmap UVs | OFF | Chapter 5 |
| Straight length at ends (m) (Coiled) | | Length at each end that stays straight, without coiling. Up to 15 % of the total length on each side |
| Points per turn (Coiled) | | 4 to 16. Fewer is lighter but more angular |
| Wire radial segments (Coiled) | | 3 to 12 |
| Split length (m) (Triple cord) | 0.12 | Length of the section before the connectors where the three wires separate |
| Socket spacing (m) (Triple cord) | 0.016 | Spacing of the three connectors. Match it to the socket spacing of the equipment you plug into |

In "Detailed", the vertex and polygon counts appear under "Finish". To reduce them, lower Radial segments to 8, or raise Max bend.

#### Finish

| Field | Description |
|---|---|
| Rebuild shape | Rebuilds the initial shape (the shape before settling) |
| Reset to initial shape | Goes back to the shape before settling or grabbing |
| Rebuild the shape automatically when settings or points change | ON by default. When OFF, the shape is not rebuilt until you press "Rebuild shape" |
| Save folder | Default is `Assets/CableGenerator/Cables`. Use "…" to choose a folder (inside Assets only) |

### B. Colliders and layers

Both the surfaces where a click places points and the floors and furniture that cables rest on when settling are decided by Colliders on the layers in "Collision layers" ("4 Physics and collision" in "Detailed"). Objects without a Collider, and Trigger Colliders, are used for neither.

| Action | What it uses |
|---|---|
| Placing the start, end and waypoints by clicking | Colliders on the collision layers |
| "Settle with gravity" | Colliders on the collision layers, and the stand-in floor |
| Pass-through warning | Colliders on the collision layers (checked even when "Collision with scene" is OFF) |
| Light blue circles on ports | Visible meshes (no Collider needed) |
| "Wrap around a pole" | Visible meshes (no Collider needed) |

With objects that have no Collider, the following happens.

- The click passes through, and the point is placed on a Collider behind the object, or on a plane at height 0 (at the stand-in floor's height if "Use stand-in floor" is ON). "Perpendicular to surface" cannot be used either. When the click passes through a visible object, the object's name and the reason are shown.
- Fastening points are not placed behind a visible object that the click passed through.
- When you settle, the cable passes through and falls. The name of the object it passed through is shown.

For an object you want cables to rest on, do one of the following.

- Add a cable collider (next section). The object itself does not change, and the collider is not included in the uploaded world.
- Add a Collider. For complex shapes, a Mesh Collider is fine (it does not need to be Convex).
- Add the object's layer to "Collision layers".
- For a flat floor with no Collider, turn "Use stand-in floor" ON and enter its height.

#### Run cables over objects without a Collider using Cable collider <!-- new -->

In VRChat worlds, desks and small equipment often have no Collider, so that players do not climb onto them. Add a **cable collider** to such objects.

- It creates a child object named "Cable Collider" under the object. It holds a Mesh Collider of the same shape. The object's own components and layer do not change.
- Its tag is EditorOnly. Unity leaves objects with this tag out of builds, so it does not stay in the uploaded world.
- Its layer is Walkthrough (the layer players walk through). Players do not climb onto it even when you press Play in the editor. If you removed Walkthrough from "Collision layers" (in "Detailed"), another layer from the collision layers is used.
- It stays in the scene, so it keeps working when you edit later and when you move equipment and re-fit cables.

There are two ways to add one.

1. **Add it on the spot.** When you click an object without a Collider, or when a settled cable falls through one, a button such as "Add a cable collider to "Top of Desk"" appears above the notice. After pressing it, click again to place the end. If the cable already has a shape, it is rebuilt, so press "Settle with gravity".
2. **Add several at once.** Open the "Cable collider" tab in the Customize window (`Tools > TokageWorks > Ports and Custom Connectors`). Select desks or equipment in the Hierarchy (selecting a parent also covers the meshes of its children), and press "Add cable collider". Meshes that already have a Collider, and cables, are skipped.

To remove one, select the object in the same tab and press "Remove", or press "×" in the list. "Remove all" removes all of them in the scene at once. Adding and removing can both be undone with Ctrl+Z.

> **Caution** If you press "Settle with gravity" after removing a cable collider, the cable passes through that object. A saved cable does not change shape just by being opened.

When "Collision with scene" is OFF, Colliders are not used at all. Clicked points are always placed on the plane, and the only thing cables rest on when settling is the stand-in floor.

### C. Material types and shaders

On the first screen, "Material" chooses the type of material used for new cables.

| Type | Shader | Available when |
|---|---|---|
| Auto (default) | Picks one of the three below that is in the project, in this order: Mochie Standard, Light Volumes, Standard | Always |
| Standard | Unity's Standard | Always |
| Light Volumes | The VRC Light Volumes sample `Light Volume Samples/Light Volume PBR` | VRC Light Volumes is installed |
| Mochie Standard | `Mochie/Standard` (with Light Volumes specular turned on) | Mochie's shaders are installed |

- Types that are not in the project are grayed out and cannot be selected.
- Materials other than Standard, and materials for colors other than black, are created in `Assets/CableGenerator` the first time they are used, by copying the values of the bundled material (`CableRubber_Black_Mochie.mat`, `CableRubber_White.mat` and so on).
- The chosen type is remembered per project.
- Saved cables do not change just because you choose a different type. If there are cables whose material type differs from the chosen one, "Switch materials of cables in scene (N)" appears ("Switch materials of cables and props in scene (N / M)" when there are bundled props too). Pressing it replaces the materials only on cables and bundled props that use the tool's materials. Materials you set yourself are not changed. You can undo it.

### D. Creating cables from scripts

With `CableAutoRouter` (`Editor/CableAutoRouter.cs`), a script can connect ports to each other. Use it to wire many pieces of equipment at once. It is Editor-only, so put the calling script in an `Editor` folder.

```csharp
// Parent for the new cables (with null, they are created at the top of the scene)
Transform parent = GameObject.Find("Booth/Cables").transform;

string result = TokageWorks.CableAutoRouter.ConnectAll(new[] {
    new TokageWorks.CableConnection {
        name = "Pwr_Strip_Mixer",
        fromPath = "Booth/PowerStrip/Port_Outlet1",   // hierarchy path of the port
        toPath = "Booth/Mixer/Port_Power",
        preset = "power-2p-iec",                 // preset's alphanumeric name
        slack = 0.2f },                          // slack. Set length to fix the total length
}, "Assets/CableGenerator/Cables", parent, true);
Debug.Log(result);
```

`ConnectAll` builds, settles and saves each cable in order, and returns the results as a string with one line per cable. If the last argument is true, each cable rests on top of the cables made before it (it also hits the connector bodies). If false, cables made in the same call pass through each other. Either way, cables rest on cables that were already in the scene.

`CableConnection` fields:

| Field | Description |
|---|---|
| `name` | Name of the cable |
| `fromPath`, `toPath` | Hierarchy paths of the start and end ports |
| `preset` | The preset's alphanumeric name (table below; the whole name must match), or the start of its name as shown in the window, in English (`"Power cable (standard)"`; upper and lower case are treated the same) or Japanese. English names work whatever language the window is set to. You can also give a lay style, such as `gathered` ("Lay style: Excess bundled up"; its old Japanese name `置き方: 余りを巻いて置いた` also works). Empty gives the default settings (8 mm diameter, stiffness 0.5) |
| `slack` | Slack (0.2 means 20 %) |
| `length` | Total length (m). When set, it takes priority over `slack`. If it is too short for the route or the end directions, it is raised to a length that is long enough |
| `waypoints`, `waypointPinned` | Waypoints (world coordinates). Setting `waypointPinned` to true makes that waypoint a pinned point |
| `waypointPull` | Optional. Pull strength for each waypoint (0 to 1). Waypoints with a value above 0 become "Pull" points ([Chapter 3](#waypoints); 50 % in the window is 0.5). Not used for points whose `waypointPinned` is true |
| `waypointFastener`, `waypointNormal` | Optional. A waypoint whose `waypointFastener` is `"Tape"` or `"Clip"` becomes a fastening point ([Chapter 3](#run-cables-along-floors-and-walls-with-tape-or-clips)). For that point, put a point on the surface in `waypoints`. `waypointNormal` is the normal of the surface it is fastened to; if you leave it out, an upward-facing surface (floor) is used. To fasten to a wall, give the direction pointing out from the wall toward you |
| `startConnector`, `endConnector` | Override the connector type. `Rca`, `UsbA`, `UsbB`, `XlrMale`, `XlrFemale`, `Phone`, `AcPlug2P`, `AcPlug2PE`, `IecC13`, `CType30A`, `Hdmi`, `UsbC`, `Rj45`, `MiniPhone`, `Speakon`, `Xlr5Male`, `Xlr5Female`, `Bnc`, `IecC14`, `DcPlug`, `Vga`, `Dvi`, `DSub25`, `Centronics36`, `DcPlugL`, `MiniPhoneL`, `AcAdapter`, `None` |
| `startCustomConnector`, `endCustomConnector` | Definition of a custom connector: an asset path (`Assets/…/MyConnector.asset`) or a GUID. When set, that end becomes "Custom connector" |
| `connectorColor` | Override the color of the connector's band. `Red`, `White`, `Yellow`, `Black` |
| `color` | Color of the cable and the connector bodies. `Black`, `White`, `Gray`, `Red`, `Blue`, `Yellow`, `Green`. Empty gives black (when a cable made earlier is rebuilt, it keeps its color). Unknown names are ignored with a warning |
| `tripleCord` | `true` makes it a triple cord. With `false`, the preset's value is kept |
| `tripleJackPitch` | Spacing of the connectors of a triple cord (m). With 0, the preset's value is kept |
| `wraps` | Optional. Wraps around poles (posts or stand legs). See "Wrap around a pole from a script" below |
| `fastenInterval` | If above 0, adds fastenings at this spacing (m) between fastening points that lie in a straight line. None are added where the surface ends |
| `fastenTapeColor` | Tape color. `White`, `Black`, `Silver`. If empty, the preset's value is kept |
| `bundleWithPath` | Optional. Hierarchy path of the saved cable to bundle with. The cable is fastened beside the other cable's fastening points, offset by the thickness ([Bundle several cables together](#bundle-several-cables-together)). When set, `waypoints` is not used. The tape gets the same color and width as the other cable's |
| `startPlugReversed`, `endPlugReversed` | Optional. `true` plugs that end's connector into the port turned 180° (the cord comes out above the socket). Works only on an end with the AC adapter body (`AcAdapter`); with other connectors it is not used and you get a warning. Used only when the cable is made; a rebuild keeps the saved value <!-- new:1.2.0 --> |
| `useFromDirection`, `useToDirection` | Whether to use the port's direction (default true) |
| `diameter`, `seed` | Override the diameter (m) and the random seed |

Alphanumeric names you can use in `preset`:

| Alphanumeric name | Preset |
|---|---|
| `power-standard` | Power cable (standard) |
| `power-heavy` | Power cable (thick, stiff) |
| `mic-xlr-phone` | Mic and audio cable (XLR) |
| `thin-usb-a-c` | Thin cable (USB, RCA) |
| `rca` | RCA cable (connectors on both ends) |
| `usb-a-b` | USB cable (Type-A → Type-B) |
| `xlr` | XLR cable (female → male) |
| `phone` | Phone cable (6.3mm both ends) |
| `power-2p-iec` | Equipment power cable (2-pin Type A → IEC C13) |
| `extension-reel` | Extension cord or reel (grounded 3-pin plug) |
| `mains-c30` | Mains feeder (C-type 30A, thick) |
| `multicore` | Thick multicore cable |
| `hdmi` | HDMI cable (connectors on both ends) |
| `usb-c` | USB Type-C cable (connectors on both ends) |
| `lan` | LAN cable (RJ45 both ends) |
| `mini-plug` | Mini plug cable (3.5mm both ends) |
| `speakon` | Speaker cable (speakON both ends) |
| `dmx` | DMX cable (5-pin female → male) |
| `bnc` | BNC cable (coaxial, connectors on both ends) |
| `iec-extension` | Power extension cable (IEC C14 → C13) |
| `dc-adapter` | AC adapter cord (DC plug) |
| `vga` | VGA cable (D-sub 15-pin both ends) |
| `dvi` | DVI cable (DVI-D both ends) |
| `printer` | Printer cable (D-sub 25 → Centronics 36) |
| `headphone-curl` | Headphone coiled cord (mini plug) |
| `guitar-curl` | Guitar coiled cord (phone) |
| `dc-adapter-angled` | AC adapter cord (right-angle DC plug) |
| `av-rca` | AV cable (3-color RCA) |
| `neat` | Lay style: Neat (gentle meander) |
| `casual` | Lay style: Casual |
| `gathered` | Lay style: Excess bundled up |
| `ac-adapter-wall` | AC adapter (body plugs into the outlet) |

The alphanumeric names stay the same whatever language the tool is used in. The Japanese names also still work, as before.

Other functions:

| Function | Description |
|---|---|
| `Connect(connection, folder, parent, out message)` | Makes a single cable |
| `RegenerateUnder(parent)` | Rebuilds all cables under the parent to fit their ports |
| `Describe(cable)`, `DescribeUnder(parent)` | Returns what a saved cable contains (connectors and whether they are plugged in reversed, length, ports, end gap, number of fasteners and wraps, waypoints). It only reads and changes nothing <!-- new:1.2.0 --> |
| `ListPorts(parent)` | Lists the ports in the scene (hierarchy path, matching connectors, position and direction, connected cables). Leave out the parent to list the whole scene <!-- new:1.2.0 --> |
| `ChangeReport(cable, change)` | Changes the connectors, preset, thickness or color of a saved cable (write only the fields to change in a `CableChange`). Waypoints, fastening points and wraps are kept and the shape is settled again. A color-only change keeps the shape. A backup is taken before overwriting ("Revert" on the first screen undoes it) <!-- new:1.2.0 --> |
| `RemeshReport(cable)`, `RemeshUnderReport(parent)` | Rebuilds only the mesh with the current version, keeping points, shape and settings (to get new connector shapes after updating the tool). Takes a backup <!-- new:1.2.0 --> |
| `RewritePaths(cable, oldPrefix, newPrefix, exact)` | After you move ports under another parent, rewrites the recorded paths (the shape is not rebuilt). The fourth argument `exact` is optional. With `true`, only ends whose whole path matches are rewritten (for renaming a single port: changing `Port_In` does not change `Port_In2`) |

- Cables made this way can also be rebuilt with [Re-fit after moving equipment in Chapter 8](#re-fit-after-moving-equipment). Rebuilding decides only the route again (ports, waypoints, slack, length). Thickness, stiffness, connectors and color stay as they were when the cable was made (they do not change even if a tool update changes the preset's contents).
- If you open such a cable in the window and save over it, it is rebuilt from the settings and waypoints saved in the window from then on.
- To change only the connectors or preset, use `ChangeReport` instead of deleting and making the cable again. For a cable made by a script, the preset and connectors in the record written when it was made change too, so later rebuilds keep the new connectors. If a value cannot be read, or the port of an end is not found, nothing changes and `Failed` is returned. <!-- new:1.2.0 -->
- A cable bundled with `bundleWithPath` re-fits to the other cable's current fastening points each time it is rebuilt (a cable bundled in the window keeps the shape it had when placed, and does not follow when the other cable moves). If you delete the other cable, or change its name or parent, rebuilding returns a failure.

#### Wrap around a pole from a script <!-- new:1.2.0 -->

In `wraps`, give two points on the pole's axis and the pole's radius. The wrap is inserted at the same place as when you add one in the window: the route segment closest to the middle of the wrap. Whichever of the two points you write first, the wrap starts from the side the cable comes from.

```csharp
new TokageWorks.CableConnection {
    name = "Mic_Stand",
    fromPath = "Stage/MicStand/Port_Mic",   // xlr is female → male. The female end (start) plugs into the mic
    toPath = "Stage/Mixer/Port_Mic1",
    preset = "xlr",
    wraps = new[] {
        new TokageWorks.CableWrapSpec {
            axisStart = new Vector3(2f, 0.2f, 1f),   // point on the pole's axis (world coordinates)
            axisEnd = new Vector3(2f, 1.3f, 1f),
            rodRadius = 0.012f } },                  // pole radius (m)
}
```

| Field | Description |
|---|---|
| `axisStart`, `axisEnd` | Two points on the pole's axis (world coordinates). The cable wraps between them |
| `rodRadius` | Pole radius (m) |
| `turns` | Number of turns. With 0, it is decided from the wrapped length. A negative number wraps the other way |
| `jitter` | Irregularity of the wrap (0 to 1). 0.3 if you leave it out. With 0, the cable wraps tightly at even spacing |

#### Check whether it worked <!-- new:1.2.0 -->

To tell whether it worked, check the type returned by the functions whose names end in `…Report`, not the words in the returned text.

```csharp
var report = TokageWorks.CableAutoRouter.ConnectAllReport(list, "Assets/CableGenerator/Cables", parent, true);
foreach (var r in report.results) {
    if (r.Failed) Debug.LogError(r.line);                             // failed. Nothing was made
    else if (!string.IsNullOrEmpty(r.message)) Debug.LogWarning(r.line); // made, but with a notice
}
```

| What to check | Meaning |
|---|---|
| `report.Ok` | Not cancelled, and no failures |
| `report.results` | The result for each cable (in the order you passed them) |
| `result.kind` | `Made`, `Rebuilt`, `Nudged` (only the ends were moved), `Rewritten` (paths were rewritten), `Unchanged`, `Skipped`, `Failed`, `Held` (stopped because confirmation is needed), `Remeshed` (only the mesh and color were rebuilt; the shape is kept) |
| `result.cable` | The cable that was made. null when it failed |
| `result.line`, `result.message` | A one-line text, and the reason or warning (null if there is none) |

A failure is returned when, for example, a port, preset or cable to bundle with is not found, or the two points of a pole's axis are at the same place. Unknown color or connector names give a warning, and only that field is not used.

#### Ask an AI to wire cables <!-- new:1.2.0 -->

The package's `AI/SKILL.en.md` is a guide for AI agents (such as Claude Code) to read. The Japanese version is `AI/SKILL.md`. It covers the fields described here, the names of presets and connectors, how to run scripts in Unity, and common mistakes.

To let an AI find this guide on its own, install "AI Integration". Open the dialog with the button on the "AI Integration" row of the window's first screen (or the menu `Tools > TokageWorks > Install AI Integration...`), then press "Install" on the row of the AI you use. One short file is created where the AI reads.

| Dialog row | File created (from the project folder) |
|---|---|
| Claude Code | `.claude/skills/procedural-cable-generator/SKILL.md` |
| Codex, Antigravity, Cursor | `.agents/skills/procedural-cable-generator/SKILL.md` |
| Other AI ("Choose folder and install…") | `procedural-cable-generator/SKILL.md` in the folder you choose |

- The file it creates is a short one that says where the guide is. The AI reads the guide itself from the package, so it does not go out of date when you update the tool.
- An installed row shows "Installed", and its button changes to "Uninstall". Pressing it deletes the file. Only files this tool created are deleted.
- After installing, start a new conversation with your AI and ask something like "Wire the cables in this project". The AI reads the guide through this file and does the work.
- It installs only inside this project. Nothing is written to other projects or to the whole PC.
- For an AI that does not read folders (such as a chat in a browser), press "Copy text for AI" in the dialog, paste the copied text (one sentence that tells where the guide is) into your conversation with the AI, and then write the wiring you want.

### E. Folders and save locations

| Folder (package) | Contents |
|---|---|
| `Editor` | The tool itself (Editor-only; not included in builds) |
| `Materials` | The cable's default material `CableRubber_Black` |
| `Connectors` | Connector textures and materials |
| `Props` | Prefabs of the bundled props |
| `Manual` | This manual |

- The package goes into the project's `Packages/works.tokage.cable-generator`. The tool does not write anything inside `Packages`.
- Saved cables and the materials the tool creates go into `Assets/CableGenerator` (cables in `Cables`, materials in `Materials`, `Connectors` and `Props`).
- Cables saved to `Assets/GeneratedCables` with 1.0.0 are moved to `Assets/CableGenerator/Cables` when you open the window. References from scenes stay as they are.

### F. Behavior details

- **Fastening points**: Each fastened spot stays straight and fixed over the tape width (or 4 times the diameter, if the tape width is shorter). It is never longer than 40% of the distance to the next point. Its direction is toward the neighboring fastening point (if both neighbors are fastening points, the farther one). The length between two fastened points depends on the number of particles used for settling (a whole multiple of the particle spacing). Left as is, the looseness would vary from section to section, so the straight part at each fastened spot is extended slightly, by up to one particle, to match "Excess between fastenings". Fastenings are added automatically in between only when the surface direction differs from the previous point's by 30 degrees or less. When the cable is fastened at two points at a corner, each point is placed 1.5 times the minimum bend radius away from the corner. Fastener meshes go into the same material slot as connectors, so fastening adds one material even on a cable without connectors.

- **Upward-facing surfaces**: Decided by the tilt of the surface. Up to about 45 degrees from horizontal counts as upward-facing.
- **How ports are found**: From the object under the mouse (a visible mesh), the tool goes up to 3 parent levels and looks below that for "objects that have only a Transform and no children". Light blue circles appear on those within 60 cm of the mouse. A click connects to the nearest one within 3 cm of the mouse ray (inside its circle). Ports behind the clicked surface (such as on the back of equipment) are not chosen.
- **How pass-throughs are counted**: The area around the connectors at both ends (connector length plus the diameter) is not checked, because it is correct for them to be inside the equipment. Where the centerline goes into an object by less than 3/4 of the radius, such as where the cable hangs over the edge of a desk, it is not counted.
- **Number of particles**: Settling uses at most 5,000 particles.
- **What the Preset field shows**: When you open a saved cable whose values are still as the preset set them (color and connector rotation may have been changed), that preset is shown. If you changed values, it shows "Custom".

### G. Test scene and tests

The test scene and tests are not included in the distributed package. To use them, clone the [GitHub repository](https://github.com/tokage-works/unity-cable-generator) and open it in Unity.

- Scene: `Assets/CableGeneratorDev/TestScenes/CableTestCases.unity` (a floor, a desk, a step, a light stand, and 4 saved cables). Use it to try out operations.
- Tests: the assembly `TokageWorks.CableGenerator.Editor.Tests` under EditMode in the Test Runner.
