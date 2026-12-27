# Icon Generator

English | [한국어](README_KO.md) | [日本語](README_JA.md)

> A Unity editor tool for creating icons of VRChat avatars and accessories.

## Features

- Generates combined and individual icons at once
- Captures only the items checked or selected in the source tree
- Camera movement, rotation and zoom with the mouse in the preview
- Per-item camera settings
- Framing based on visible parts, crop prevention, background color and outline
- File name templates and duplicate file handling
- Reflects Modular Avatar Shape Changer, Material Setter, Material Swap and Mesh Cutter
- Assigns saved icons to MA menus

## Requirements

- Unity 2022.3.22f1
- [Modular Avatar](https://modular-avatar.nadena.dev/) (optional)

## Installation

Click "Add to VCC" on the [VPM listing](https://koz39.github.io/vpm-listing/) to add the repository, then open your project's Manage page in VCC or ALCOM and add the Icon Generator package.

## How to Use

1. Open Tools > Icon Generator from the top menu.
2. Drag and drop an avatar or accessory into Sources.
3. Adjust the camera and icon settings while checking the preview.
4. Click "Generate Icon".
5. If any MA menus control the saved items, a window opens. Confirm the checked menus to assign the icons.

## Updating from v1

- The menu has moved from Tools > 3D Obj to Icon to Tools > Icon Generator.
- Output folder, icon size, zoom, camera angle and language settings are carried over automatically on first launch.
- The default file name is now `{name}.png`, so icons made with v1 are not overwritten.
