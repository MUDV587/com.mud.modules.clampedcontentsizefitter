# MUD Clamped Content Size Fitter

[English](README.md) | **简体中文**

`ClampedContentSizeFitter` 在 Unity UI 的 `ContentSizeFitter` 基础上增加了可选的最小/最大宽高限制。在保持原有 Fit 工作流的同时，避免内容驱动布局过小或过大。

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

## 边界演示

| H / Max Width | H / Min + Max Width |
|---|---|
| ![H Max Width](Documentation~/docs/images/demo-h-max-width.gif) | ![H Min+Max Width](Documentation~/docs/images/demo-h-min-max-width.gif) |

| H / Min Width | V / Min + Max Height |
|---|---|
| ![H Min Width](Documentation~/docs/images/demo-h-min-width.gif) | ![V Min+Max Height](Documentation~/docs/images/demo-v-min-max-height.gif) |

## 功能

- **兼容 ContentSizeFitter** - 继承自 `UnityEngine.UI.ContentSizeFitter`，Fit 模式和布局行为保持熟悉。
- **按轴可选 Clamp** - 可独立配置 `Min Width`、`Max Width`、`Min Height`、`Max Height`。
- **只作用于受控轴** - 仅当对应轴 Fit 模式不是 `Unconstrained` 时才应用 clamp。
- **Inspector 友好** - 自定义编辑器只显示受控轴的 clamp 字段，并提供启用开关。
- **可播放对比 Sample** - 单场景 demo，带功能列表、左右对比、可见范围反馈和实时参数调节。

## 环境要求

- Unity **2022.3 LTS** 或更高版本。
- `com.unity.ugui` 1.0.0+。

## 安装

### Package Manager

1. 打开 **Window > Package Manager**。
2. 点击左上角 **+**。
3. 选择 **Add package from git URL...**。
4. 输入：

```text
https://github.com/MUDV587/com.mud.modules.clampedcontentsizefitter.git#v0.2.0
```

5. 点击 **Add**。

### manifest.json

在 `Packages/manifest.json` 中添加：

```json
"com.mud.modules.clampedcontentsizefitter": "https://github.com/MUDV587/com.mud.modules.clampedcontentsizefitter.git#v0.2.0"
```

## 快速开始

1. 在 `RectTransform` 上添加 `ClampedContentSizeFitter`（替代 `ContentSizeFitter`）。
2. 像平常一样设置 **Horizontal Fit** / **Vertical Fit**。
3. 启用需要的 clamp 字段并设置 min/max。
4. 组件会先按 ContentSizeFitter 计算尺寸，再将受控轴夹取到配置范围内。

> `ClampedContentSizeFitter.DisabledSentinel`（`-1`）表示该限制未启用。任意负数在运行时关闭；`NaN` / `Infinity` 会归一化为 disabled。

## 行为说明

- Clamp 在基类 `SetLayoutHorizontal()` / `SetLayoutVertical()` 计算完成后执行。
- 当 min/max 同时启用且 `min > max` 时，property setter、`OnValidate` 与 layout 都会统一归一化为 `max = min`。
- `Unconstrained` 轴不会被修改。
- 组件包含 `[ExecuteAlways]`，并在 **Layout/Clamped Content Size Fitter** 菜单中可添加。

## Samples

在 Package Manager 中导入 **ClampedContentSizeFitter Demo**。示例包含：

- `ClampedContentSizeFitterDemo.unity` - 单场景 demo：左侧为功能/案例列表，中间为左右对比（原生 `ContentSizeFitter` vs `ClampedContentSizeFitter`），右侧为说明与参数调节面板。
- `ClampedContentSizeFitterDemo.cs` - 接线 scene-baked demo UI，处理案例切换、内容切换和实时参数调整。

## 文档

- **English documentation**: https://mudv587.github.io/com.mud.modules.clampedcontentsizefitter/
- **中文文档**: https://mudv587.github.io/com.mud.modules.clampedcontentsizefitter/zh/
- **变更日志**: [CHANGELOG.md](CHANGELOG.md)

## 许可证

MIT，见 [LICENSE](LICENSE)。
