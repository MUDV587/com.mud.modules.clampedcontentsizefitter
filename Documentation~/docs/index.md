# MUD Clamped Content Size Fitter

`ClampedContentSizeFitter` extends Unity UI's `ContentSizeFitter` with optional min/max width and height clamping.

It keeps the familiar ContentSizeFitter workflow: choose a fit mode per axis, then optionally clamp the final size.

![H / Max Width](images/demo-h-max-width.gif)

## Highlights

- Inherits from `UnityEngine.UI.ContentSizeFitter`
- Optional min/max clamp per axis
- Clamps only fitted axes (`Unconstrained` axes are untouched)
- Custom inspector with enable toggles
- Single-scene demo with feature list, side-by-side comparison, and live parameter controls

## Package

- **Name**: `com.mud.modules.clampedcontentsizefitter`
- **Unity**: 2022.3 LTS+
- **Dependency**: `com.unity.ugui`
