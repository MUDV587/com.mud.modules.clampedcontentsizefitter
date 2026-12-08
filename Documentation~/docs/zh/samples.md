# 示例

从 Unity Package Manager 中导入 **ClampedContentSizeFitter Demo**。

## 包含内容

- **ClampedContentSizeFitterDemo.unity** - 单场景 demo：左侧功能/案例列表，中间左右对比，右侧说明与参数调节面板。
- **ClampedContentSizeFitterDemo.cs** - 接线 scene-baked demo UI，处理案例切换、内容切换和实时参数调整。

### 内置案例

- **H / Min Width** - 内容窄于 `MinWidth`；CSF 缩小，CCSF 保持最小宽度。
- **H / Max Width** - 内容宽于 `MaxWidth`；CSF 增长，CCSF clamp 到上限。
- **H / Min + Max Width** - 短内容命中 min，长内容命中 max。
- **V / Min Height** - 内容矮于 `MinHeight`；CSF 缩小，CCSF 保持最小高度。
- **V / Max Height** - 内容高于 `MaxHeight`；CSF 增长，CCSF clamp 到上限。
- **V / Min + Max Height** - 少行命中 min，多行命中 max。
- **Playground** - 自由调整 Fit 模式、min/max 限制和内容。

每个对比区显示 MIN/MAX 半透明范围背景，内容外框随内容变化，便于观察是否超出限制区域。

### 动态 GIF

| H / Min Width | H / Max Width | H / Min + Max Width |
|---|---|---|
| ![H Min Width](../images/demo-h-min-width.gif) | ![H Max Width](../images/demo-h-max-width.gif) | ![H Min+Max Width](../images/demo-h-min-max-width.gif) |

| V / Min Height | V / Max Height | V / Min + Max Height |
|---|---|---|
| ![V Min Height](../images/demo-v-min-height.gif) | ![V Max Height](../images/demo-v-max-height.gif) | ![V Min+Max Height](../images/demo-v-min-max-height.gif) |

每个 GIF 使用真实 sample 交互：选择左侧对应 case，然后 `Content_Small` → `Content_Medium` → `Content_Large` → back. PNG screenshots 保留。