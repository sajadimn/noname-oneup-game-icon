# Game Icon Unity Package

Create and assign launcher icons from one square image. The package adds **OneUp → Game Icon** to the Unity Editor. It ships no game artwork or runtime code.

## Install

Use Unity 6 with Android and iOS Build Support. Tested in 6000.2.13f1. In Window → Package Manager, choose **Install package from tarball** and select the [v1.0.0 archive](https://github.com/sajadimn/noname-oneup-game-icon/releases/download/v1.0.0/noname-oneup-game-icon-1.0.0.tgz). Alternatively, use **Install package from git URL** with this address.

```
https://github.com/sajadimn/noname-oneup-game-icon.git#v1.0.0
```

## Create icons

1. Open **OneUp → Game Icon**.
2. Drop a square PNG or JPEG texture into **Source icon**, use the object picker, or click **Browse…** for an external file. An opaque image at least 1024 × 1024 gives the best results. Read/Write can stay off.
3. Select the icon groups to update. All three (default, Android adaptive, iOS) are selected by default.
4. Click **Create Icon**. Check the previews in **Edit → Project Settings → Player**.

Keep your master artwork outside the output directory. The tool overwrites matching numeric files in `Assets/Sprites/Icon` while preserving existing asset GUIDs. The default uses `512.png`. The tool reads sizes from Unity. Square outputs use RGB and Lanczos3 resampling. Existing texture import settings are preserved. New sprite imports enable Alpha Is Transparency.

Selecting Android adaptive always generates and reads back `1024.png`, even with iOS disabled. Keep the master artwork outside this output folder. Android adaptive exports go in `Assets/Sprites/Icon/Adaptive`. The artwork fills the central 72/108 of each dimension. Mirrored edges extend to the canvas boundary. The background and foreground layers use the same opaque texture; the monochrome (themed icon) layer Unity 6.7 adds is left empty. The launcher applies its own mask.

## 2.0.0 Unity 6.7: Android adaptive only

Unity 6.7 removed the Android legacy and round icon kinds; Android icons are adaptive only. The legacy and round options are removed from the window and from `GameIconSettings` (the remaining flag values are unchanged). On an older Unity, the legacy and round slots in Player Settings are left as they are. Unity 6.7 also adds a third, monochrome layer to each adaptive icon; the tool fills only the background and foreground layers and clears the monochrome one, so the full-color art never becomes a themed icon.

## Development

The Editor-only assembly is `Noname.OneUp.GameIcon.Editor`. The public entry point is `GameIconGenerator.Create(readableTexture, GameIconSettings.All)`. The window loads PNG and JPEG files directly to avoid altering source import settings.

## 1.0.0

First release with the Editor window and default, legacy, round, adaptive and iOS icon generation.
