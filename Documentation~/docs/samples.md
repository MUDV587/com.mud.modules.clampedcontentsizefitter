# Samples

Import **ClampedContentSizeFitter Demo** from Unity Package Manager.

## Included

- **ClampedContentSizeFitterDemo.unity** - Single-scene demo with a left feature/case list, middle side-by-side comparison, and right description/parameter panel.
- **ClampedContentSizeFitterDemo.cs** - Wires scene-baked demo UI and handles case switching, content switching, and live parameter adjustments.

### Built-in cases

- **H / Min Width** - content narrower than `MinWidth`; CSF shrinks, CCSF keeps minimum width.
- **H / Max Width** - content wider than `MaxWidth`; CSF grows, CCSF clamps.
- **H / Min + Max Width** - short hits min, long hits max.
- **V / Min Height** - content shorter than `MinHeight`; CSF shrinks, CCSF keeps minimum height.
- **V / Max Height** - content taller than `MaxHeight`; CSF grows, CCSF clamps.
- **V / Min + Max Height** - few lines hit min, many lines hit max.
- **Playground** - freely adjust fit modes, min/max limits, and content.

Each comparison shows semi-transparent MIN/MAX range backgrounds, and the content panel outline resizes with content so boundary exceedance is visible.

### Animated GIFs

| H / Min Width | H / Max Width | H / Min + Max Width |
|---|---|---|
| ![H Min Width](images/demo-h-min-width.gif) | ![H Max Width](images/demo-h-max-width.gif) | ![H Min+Max Width](images/demo-h-min-max-width.gif) |

| V / Min Height | V / Max Height | V / Min + Max Height |
|---|---|---|
| ![V Min Height](images/demo-v-min-height.gif) | ![V Max Height](images/demo-v-max-height.gif) | ![V Min+Max Height](images/demo-v-min-max-height.gif) |

Each GIF uses real sample interaction: select the matching left-hand case, then `Content_Small`, `Content_Medium`, `Content_Large`, then back. Static PNG screenshots are retained alongside GIFs.
