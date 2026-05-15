# HomeSketch3D

HomeSketch3D is a Unity-based prototype for turning an apartment floor plan image into an interactive 3D walkthrough scene.

The current project uses a single JPG floor plan as the source reference, reconstructs a rough apartment layout, adds a modern Chinese-style furniture layout, and provides a first-person walkthrough with door interaction.

## Current Status

- Reconstructs the rough wall layout from the detected floor-plan wall mask.
- Uses the plan dimension `3335 + 2876 + 3319 = 9530mm` as the horizontal scale reference.
- Builds a Unity scene at `Assets/Scenes/HuangHome3D.unity`.
- Adds clipped floor slabs inside the apartment footprint, rather than a full rectangular image plane.
- Adds semantic doors, windows, walls, floor zones, and basic large furniture.
- Provides first-person walking, mouse look, door interaction, fullscreen toggle, and quit controls.

This is not a CAD-accurate reconstruction. The source image is a raster floor-plan screenshot, so wall positions, door openings, window widths, and furniture placement are approximations.

## Environment

Tested project environment:

- OS: Ubuntu 22.04 LTS
- Unity Hub: installed locally
- Unity Editor: `2022.3.62f2c1`
- Unity revision: `2022.3.62f2c1 (92e6e6be66dc)`
- Render pipeline: built-in Unity 3D template

Unity version is recorded in:

```text
ProjectSettings/ProjectVersion.txt
```

## Unity Packages

Main packages currently listed in `Packages/manifest.json`:

- `com.unity.feature.development`
- `com.unity.textmeshpro`
- `com.unity.timeline`
- `com.unity.visualscripting`
- `com.unity.ugui`
- Unity built-in modules such as physics, UI, terrain, animation, video, XR, and others

No third-party Asset Store package is required for the current prototype.

## Project Structure

```text
Assets/
  Editor/
    HuangHomeGenerator.cs          # Editor generator for the 3D scene
  Scenes/
    HuangHome3D.unity              # Generated walkthrough scene
    SampleScene.unity              # Default Unity sample scene
  Scripts/
    FirstPersonHomeController.cs   # Walking, mouse look, fullscreen, quit, interaction
    DoorInteractable.cs            # Door open/close behavior
  generated_3d/
    source_floorplan.jpg           # Original source floor plan reference
    wall_mask.png                  # Detected wall mask used for reconstruction
    floorplan_crop.jpg             # Cropped reference image
    generator_top_view_unity_oriented.png
    CleanMaterials/                # Materials used by the generated scene
    Materials/                     # Legacy/generated materials
    README.md                      # Notes specific to generated assets

Packages/
  manifest.json
  packages-lock.json

ProjectSettings/
  ProjectVersion.txt
  *.asset
```

## Regenerating the Scene

Open the project in Unity, then run:

```text
Tools > Huang Home > Rebuild Clean 3D Scene
```

This regenerates:

```text
Assets/Scenes/HuangHome3D.unity
```

The generator also places `HuangHome3D.unity` into Unity Build Settings as the enabled scene.

If the scene does not update automatically, wait for Unity script compilation to finish and run the menu item again.

## Running the Walkthrough

Open:

```text
Assets/Scenes/HuangHome3D.unity
```

Press Play in Unity, or use Build & Run.

Controls:

- `WASD`: move
- Mouse: look around
- `F`: open / close doors
- `Esc`: open menu and unlock mouse
- Left mouse button: lock mouse again / resume control
- `F11`: toggle fullscreen
- `Q`: quit application
- Menu button `Quit`: quit application

## Build & Run

In Unity:

```text
File > Build Settings...
```

Confirm `Assets/Scenes/HuangHome3D.unity` is listed and enabled, then use:

```text
Build And Run
```

If fullscreen makes it hard to exit, use:

- `Esc` to open the in-game menu
- `F11` to leave fullscreen
- `Q` or the menu `Quit` button to exit

## GitHub Remote

Target repository:

```text
https://github.com/shecannotsee/home-sketch-3d.git
```

After local commits are ready, push with:

```bash
git push -u origin main
```

If the remote repository already has commits, pull or rebase first before pushing.

## Known Limitations

- The reconstruction is based on a JPG floor plan, not CAD/DWG data.
- Wall and door coordinates are approximated from image processing and manual semantic correction.
- Furniture is represented by simple geometry, not final production-quality assets.
- Door swing and furniture placement are functional prototypes.
- The floor plan orientation has been adjusted for Unity top view so the living room appears at the bottom and the right-side entry/kitchen relation matches the source plan.

## Next Steps

- Replace rough wall reconstruction with CAD/DWG input when available.
- Add better room labels and measurement overlays.
- Replace block furniture with real models or modular prefab sets.
- Add lighting presets and material variants for different interior styles.
- Add screenshot or minimap export for top-view validation.
