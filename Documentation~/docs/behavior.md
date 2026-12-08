# Behavior

## Layout Order

`ClampedContentSizeFitter` overrides layout callbacks:

1. Call base `ContentSizeFitter` layout calculation.
2. Clamp the fitted axis size with configured min/max.

This keeps the base fit semantics intact.

## Axis Rules

- **Unconstrained**: axis is not touched.
- **Min Size / Preferred Size**: base calculates size, then clamp is applied if enabled.

## Range Normalization

If both min and max are enabled and `min > max`, the range is normalized to `max = min`. This rule is applied consistently in property setters, `OnValidate`, and layout.

## Edit Mode

The component uses `[ExecuteAlways]`, so it behaves like ContentSizeFitter in Edit Mode.

## Size Semantics

Clamping applies to **actual rendered size**: `RectTransform.rect.width/height`, in local units. After base `ContentSizeFitter` fitting, clamped size is applied with `SetSizeWithCurrentAnchors`. This preserves correct clamping with stretched anchors; `sizeDelta` is adjusted by Unity rather than clamped directly. `rect.size = sizeDelta + parentSize * (anchorMax - anchorMin)`.

For non-stretched anchors (`anchorMin == anchorMax` on a fitted axis), `rect.size == sizeDelta`, which reduces to the simpler case.

## Value Semantics

- `DisabledSentinel` (`-1`): limit disabled; recommended explicit disabled value
- `-1` / any negative value: limit disabled at runtime; inspector toggle writes `-1`
- `0` / any positive value (`>= 0`): limit enabled
- `NaN` / `+Infinity` / `-Infinity`: normalized to disabled
- clamp fields are ignored on `Unconstrained` axes; clamping applies to `MinSize` / `PreferredSize` only on fitted axes
- `MinWidth` / `MaxWidth` apply only when horizontal fitting is not `Unconstrained`
- `MinHeight` / `MaxHeight` apply only when vertical fitting is not `Unconstrained`
