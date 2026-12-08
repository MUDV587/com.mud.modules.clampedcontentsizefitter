# Quick Start

1. Add **Clamped Content Size Fitter** to a `RectTransform`.
2. Set **Horizontal Fit** / **Vertical Fit** like a normal `ContentSizeFitter`.
3. Enable **Min/Max** fields for the fitted axis.
4. Enter Play Mode or change content - the fitted size will be clamped.

## Example

- Horizontal Fit: `PreferredSize`
- Min Width (`MinWidth`): `100`
- Max Width (`MaxWidth`): `400`

If preferred content width is smaller than 100, the final width becomes 100. If larger than 400, it becomes 400. If `MinWidth > MaxWidth`, `MaxWidth` is normalized to `MinWidth`.

## Disable a Limit

Set the limit to disabled (`ClampedContentSizeFitter.DisabledSentinel`, `-1`). Any negative value disables it at runtime; `NaN`/`Infinity` are normalized to disabled. The inspector toggle controls this automatically.
