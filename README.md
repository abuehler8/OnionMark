# OnionMark

OnionMark lets animators draw notes, arcs, poses, and timing ideas directly over the screen.

Version 1.0.0 is a lightweight Windows-only overlay inspired by Maya's Blue Pencil.

## Toolbar

![OnionMark toolbar](docs/images/toolbar.png)

## Features

- Transparent always-on-top drawing overlay.
- Pressure-sensitive brush strokes through WPF `InkCanvas`.
- Pass-through mode for interacting with apps underneath.
- Ink visibility toggle.
- Undo and redo for strokes.
- Clear all ink.
- Quick brush color swatches.
- Global hotkeys for mode switching.

## Requirements

- Windows 10 or later.
- .NET 10 SDK to build or publish from source.

End users do not need the .NET runtime when using the self-contained published build.

## Run From Source

```powershell
dotnet run --project .\OnionMark.App\OnionMark.App.csproj
```

## Build

```powershell
.\scripts\build.cmd
```

Equivalent direct command:

```powershell
dotnet build .\OnionMark.slnx -c Release
```

## Publish A Windows EXE

```powershell
.\scripts\publish-win-x64.cmd
```

The self-contained executable is written to:

```text
artifacts\publish\win-x64\OnionMark.exe
```

That folder can be zipped and shared with Windows users.

## Controls

- `Pass`: clicks go to apps underneath.
- `Brush`: draw on the overlay. Brush also forces ink visibility on.
- `Ink ON/OFF`: show or hide existing ink.
- `Clear`: remove all ink.
- `Undo` / `Redo`: stroke history.
- Color swatches: change brush color.

## Hotkeys

- `Ctrl+Alt+P`: Pass mode.
- `Ctrl+Alt+B`: Brush mode.
- `Ctrl+Alt+I`: toggle ink visibility.
- `Ctrl+Alt+C`: clear ink.

Undo and redo intentionally use toolbar buttons only.
