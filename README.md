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
3. Select the icon groups to update. All five are selected by default.
4. Click **Create Icon**. Check the previews in **Edit → Project Settings → Player**.

Keep your master artwork outside the output directory. The tool overwrites matching numeric files in `Assets/Sprites/Icon` while preserving existing asset GUIDs. The default uses `512.png`. Legacy and round share numeric files, so changing either updates artwork used by both. The tool reads sizes from Unity. The mobile slots in the tested Editor use 26 unique PNGs in total, including iOS marketing artwork. Square outputs use RGB and Lanczos3 resampling. Existing texture import settings are preserved. New sprite imports enable Alpha Is Transparency.

Selecting Android adaptive always generates and reads back `1024.png`, even with iOS disabled. Keep the master artwork outside this output folder. Android adaptive exports go in `Assets/Sprites/Icon/Adaptive`. The artwork fills the central 72/108 of each dimension. Mirrored edges extend to the canvas boundary. Both layers use the same opaque texture. The launcher applies its own mask.

## Development

The Editor-only assembly is `Noname.OneUp.GameIcon.Editor`. The public entry point is `GameIconGenerator.Create(readableTexture, GameIconSettings.All)`. The window loads PNG and JPEG files directly to avoid altering source import settings.

## 1.0.0

First release with the Editor window and default, legacy, round, adaptive and iOS icon generation.

## 1.0.2 Unity 6000.7 compatibility

Unity 6000.7 removed the Android Legacy and Round icon kinds; only Adaptive remains. From 6000.7 on, the window hides the legacy and round toggles and the generator skips them. Older Unity versions keep all options, so one package version works on both.
