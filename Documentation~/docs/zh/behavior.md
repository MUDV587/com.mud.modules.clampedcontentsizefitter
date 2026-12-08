# 行为说明

## 布局顺序

`ClampedContentSizeFitter` 重写布局回调：

1. 调用基类 `ContentSizeFitter` 的布局计算。
2. 对受控轴应用 min/max clamp。

这样可以保持基类 Fit 语义不变。

## 轴规则

- **Unconstrained**：不修改该轴。
- **Min Size / Preferred Size**：基类计算尺寸后，如果启用了 clamp，则应用限制。

## 范围归一化

当 min/max 同时启用且 `min > max` 时，范围会归一化为 `max = min`. property setter、`OnValidate` 与 layout 一致生效。

## Edit Mode

组件使用 `[ExecuteAlways]`，因此在 Edit Mode 下行为与 ContentSizeFitter 一致。

## 尺寸语义

Clamp 作用于**实际渲染尺寸**: `RectTransform.rect.width/height`, local units. 基类 `ContentSizeFitter` fitting 后, clamped size 用 `SetSizeWithCurrentAnchors` 应用。stretched anchors 下也正确；不是直接 clamp `sizeDelta`.

`rect.size = sizeDelta + parentSize * (anchorMax - anchorMin)`. 非 stretched anchors（fitted axis `anchorMin == anchorMax`）时, `rect.size == sizeDelta`.

## 值语义

- `DisabledSentinel`（`-1`）：限制禁用；推荐显式 disabled
- `-1` / 任意负数：运行时关闭；Inspector toggle 写 `-1`
- `0` / 任意正数（`>= 0`）：限制启用
- `NaN` / `+Infinity` / `-Infinity`：归一化为 disabled
- `Unconstrained` axes 不应用 clamp; clamping 只在 `MinSize` / `PreferredSize` fitted axes
- `MinWidth` / `MaxWidth` 只在 horizontal fitting 不是 `Unconstrained` 时生效
- `MinHeight` / `MaxHeight` 只在 vertical fitting 不是 `Unconstrained` 时生效
