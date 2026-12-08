# MUD Clamped Content Size Fitter

**English** | [简体中文](README.zh-CN.md)

`ClampedContentSizeFitter` extends Unity UI's `ContentSizeFitter` with optional min/max width and height clamping. It keeps the familiar ContentSizeFitter workflow while preventing content-driven layouts from becoming too small or too large.

[![Unity 2022.3 LTS](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity)](https://unity.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![UPM Git URL](https://img.shields.io/badge/UPM-Git%20URL-blue)](https://github.com/MUDV587/com.mud.modules.clampedcontentsizefitter)

### H / Max Width

![H / Max Width](Documentation~/docs/images/demo-h-max-width.gif)

### H / Min + Max Width

![H / Min + Max Width](Documentation~/docs/images/demo-h-min-max-width.gif)

### V / Max Height

![V / Max Height](Documentation~/docs/images/demo-v-max-height.gif)

### V / Min + Max Height

![V / Min + Max Height](Documentation~/docs/images/demo-v-min-max-height.gif)

## Boundary Demos

| H / Max Width | H / Min + Max Width |
|---|---|
| ![H Max Width](Documentation~/docs/images/demo-h-max-width.gif) | ![H Min+Max Width](Documentation~/docs/images/demo-h-min-max-width.gif) |

| H / Min Width | V / Min + Max Height |
|---|---|
| ![H Min Width](Documentation~/docs/images/demo-h-min-width.gif) | ![V Min+Max Height](Documentation~/docs/images/demo-v-min-max-height.gif) |

## Features

- **ContentSizeFitter-compatible** - Inherits from `UnityEngine.UI.ContentSizeFitter`, so fit modes and layout behavior stay familiar.
- **Optional clamps per axis** - Configure `Min Width`, `Max Width`, `Min Height`, and `Max Height` independently.
- **Axis-aware behavior** - Clamps are applied only when the corresponding fit mode is not `Unconstrained`.
- **Inspector-friendly** - Custom editor shows clamp fields only for fitted axes, with enable toggles.
- **Playable comparison sample** - Single-scene demo with feature list, side-by-side comparison, visible range feedback, and live parameter controls.

## Requirements

- Unity **2022.3 LTS** or newer.
- `com.unity.ugui` 1.0.0+.

## Installation

### Package Manager

1. Open **Window > Package Manager**.
2. Click **+** in the top-left corner.
3. Choose **Add package from git URL...**.
4. Enter:

```text
https://github.com/MUDV587/com.mud.modules.clampedcontentsizefitter.git#v0.2.0
```

5. Click **Add**.

### manifest.json

Add this entry to `Packages/manifest.json`:

```json
"com.mud.modules.clampedcontentsizefitter": "https://github.com/MUDV587/com.mud.modules.clampedcontentsizefitter.git#v0.2.0"
```

## Quick Start

1. Add `ClampedContentSizeFitter` to a `RectTransform` (instead of `ContentSizeFitter`).
2. Set **Horizontal Fit** / **Vertical Fit** as you normally would.
3. Enable the clamp fields you need and set min/max values.
4. The fitted axis size is calculated by ContentSizeFitter, then clamped to the configured range.

> `ClampedContentSizeFitter.DisabledSentinel` (`-1`) disables a limit. Any negative value disables it at runtime; `NaN`/`Infinity` are normalized to disabled.

## Behavior Notes

- Clamping runs after the base `ContentSizeFitter` layout calculation in `SetLayoutHorizontal()` / `SetLayoutVertical()`.
- When both min and max are enabled and `min > max`, the range is normalized consistently (`max = min`) in property setters, `OnValidate`, and layout.
- `Unconstrained` axes are not modified.
- The component includes `[ExecuteAlways]` and an `AddComponentMenu` entry under **Layout/Clamped Content Size Fitter**.

## Samples

Import **ClampedContentSizeFitter Demo** from Package Manager. The sample includes:

- `ClampedContentSizeFitterDemo.unity` - Single-scene demo with a left feature/case list, middle side-by-side comparison (native `ContentSizeFitter` vs `ClampedContentSizeFitter`), and right description/parameter panel.
- `ClampedContentSizeFitterDemo.cs` - Wires scene-baked demo UI and handles case switching, content switching, and live parameter adjustments.

## Documentation

- **English documentation**: https://mudv587.github.io/com.mud.modules.clampedcontentsizefitter/
- **中文文档**: https://mudv587.github.io/com.mud.modules.clampedcontentsizefitter/zh/
- **Changelog**: [CHANGELOG.md](CHANGELOG.md)

## License

MIT. See [LICENSE](LICENSE).
