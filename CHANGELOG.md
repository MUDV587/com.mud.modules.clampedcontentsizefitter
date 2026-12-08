# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-08

### Added

- `ClampedContentSizeFitter.DisabledSentinel` and `[Tooltip]` hints.
- `NormalizeRange()` normalization shared by property setters, `OnValidate`, and layout.
- `[CanEditMultipleObjects]`, `EditorGUI.showMixedValue`, mixed-value handling, and safer Inspector `NaN` / `±Infinity` handling.
- Re-recorded six animated boundary GIFs for H/V Min/Max/Both, each showing `Content_Small` / `Content_Medium` / `Content_Large` with evenly spaced steps.
- Documentation prefers animated GIFs for boundary demos; existing PNG screenshots remain.

### Changed

- Private serialized fields `m_MinWidth`, `m_MaxWidth`, `m_MinHeight`, `m_MaxHeight`, `m_RectTransform` renamed to `_minWidth`, `_maxWidth`, `_minHeight`, `_maxHeight`, `_rectTransform`.
- Public `minWidth`, `maxWidth`, `minHeight`, `maxHeight` renamed to `MinWidth`, `MaxWidth`, `MinHeight`, `MaxHeight`.
- `ClampAxis(int)` renamed to `ClampAxis(RectTransform.Axis)`.
- Sample cleanup and naming consistency.

### Fixed

- Clamp actual rendered `RectTransform.rect.width` / `rect.height`, then `SetSizeWithCurrentAnchors`, including stretched anchors.
- `min > max` normalization to `max = min`.
- `NaN`, `+Infinity`, `-Infinity`, and negative values normalization to disabled / valid ranges.

## [0.1.1] - 2026-05-20

### Changed

- Refined demo sample: TMP UI, Radix Slate + Grass style, boundary-focused cases (H/V Min/Max/Both + Playground), semi-transparent MIN/MAX range backgrounds, and content presets for clear boundary crossing.
- Updated documentation screenshots and added boundary GIF demos.

## [0.1.0] - 2026-05-20

### Changed

- Refined demo sample: TMP UI, Radix Slate + Grass style, boundary-focused cases (H/V Min/Max/Both + Playground), semi-transparent MIN/MAX range backgrounds, and content presets for clear boundary crossing.
- Updated documentation screenshots and added boundary GIF demos.
## [0.1.0] - 2026-05-20

### Added

- Initial release of `MUD.Modules.ClampedContentSizeFitter`.
- `ClampedContentSizeFitter` component extending `ContentSizeFitter` with optional min/max width and height clamps.
- Custom inspector for enabling and editing clamp limits per fitted axis.
- Single-scene TMP demo with boundary-focused cases, side-by-side comparison, min/max bound reference lines, and live parameter controls.
- English and Chinese documentation, package metadata, and docs site scaffolding.
