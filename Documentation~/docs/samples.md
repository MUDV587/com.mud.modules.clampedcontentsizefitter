# Samples

Import **ClampedContentSizeFitter Demo** from Unity Package Manager.

## Included

- **ClampedContentSizeFitterDemo.unity** - Single-scene demo with a left feature/case list, middle side-by-side comparison, and right description/parameter panel.
- **ClampedContentSizeFitterDemo.cs** - Builds the demo UI and handles case switching, content switching, and live parameter adjustments.

### Built-in cases

- **H / Min Width** - content narrower than `minWidth`; CSF shrinks, CCSF keeps minimum width.
- **H / Max Width** - content wider than `maxWidth`; CSF grows, CCSF clamps.
- **H / Min + Max Width** - short hits min, long hits max.
- **V / Min Height** - content shorter than `minHeight`; CSF shrinks, CCSF keeps minimum height.
- **V / Max Height** - content taller than `maxHeight`; CSF grows, CCSF clamps.
- **V / Min + Max Height** - few lines hit min, many lines hit max.
- **Playground** - freely adjust fit modes, min/max limits, and content.

Each comparison shows semi-transparent MIN/MAX range backgrounds, and the content panel outline resizes with content so boundary exceedance is visible.

### Screenshots

| H / Min Width | H / Max Width | H / Min + Max Width |
|---|---|---|
| ![H Min Width](images/demo-h-min-width.png) | ![H Max Width](images/demo-h-max-width.png) | ![H Min+Max Width](images/demo-h-min-max-width.png) |

| V / Min Height | V / Max Height | V / Min + Max Height |
|---|---|---|
| ![V Min Height](images/demo-v-min-height.png) | ![V Max Height](images/demo-v-max-height.png) | ![V Min+Max Height](images/demo-v-min-max-height.png) |

### Boundary GIFs

| H / Max Width | H / Min + Max Width |
|---|---|
| ![H Max Width](images/demo-h-max-width.gif) | ![H Min+Max Width](images/demo-h-min-max-width.gif) |

| H / Min Width | V / Min + Max Height |
|---|---|
| ![H Min Width](images/demo-h-min-width.gif) | ![V Min+Max Height](images/demo-v-min-max-height.gif) |
