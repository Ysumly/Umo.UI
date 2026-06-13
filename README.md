# Umo UI Framework (com.umo.ui)

## 概述

生产级 UI 框架，Canvas 层级管理、面板栈导航、过渡动画和遮罩系统。
零配置启动 —— 导入包后直接 Play 即可使用，自动处理 EventSystem 和 Input System 适配。

## 核心类

| 类 | 说明 |
|---|---|
| `UIManager` | UI 管理器 — PersistentMonoSingleton + IManager，6 层 Canvas + EventSystem 自动创建 |
| `UIPanel` | 面板基类 — 生命周期 OnCreate/OnOpen/OnShow/OnHide/OnClose |
| `UIPanelStack` | 面板栈 — Push/Pop/PopToRoot/Replace |
| `UICanvasLayer` | Canvas 层级 — Background/BelowUI/Normal/AboveUI/Overlay/Top |
| `UITransition` | 过渡效果 — Fade/Slide/Scale/Instant |

## 使用方式

```csharp
// 打开面板
var panel = UIManager.Instance.OpenPanel(menuPanelPrefab);

// 关闭面板
UIManager.Instance.ClosePanel(panel);

// 返回
UIManager.Instance.GoBack();

// 关闭所有
UIManager.Instance.CloseAll();
```

## 自定义面板

```csharp
public class MainMenuPanel : UIPanel
{
    public override UICanvasLayer Layer => UICanvasLayer.Normal;
    public override bool HasBackdrop => false;

    public override void OnOpen()
    {
        // 加载菜单数据
    }

    public override void OnClose()
    {
        // 释放资源
    }
}
```

## EventSystem 自动管理

`UIManager.Initialize()` 会在场景首次进入时检查 `EventSystem.current`，不存在则自动创建。
自动适配输入系统：

| Player Settings | 创建的 InputModule |
|---|---|
| Input System (New) | `InputSystemUIInputModule` |
| Legacy Input | `StandaloneInputModule` |

无需手动添加 EventSystem，零配置即可使用 UGUI。

## 依赖

- `com.umo.core` (v0.3.0+)
- `com.unity.inputsystem` (可选，启用时自动适配)

## 事件

- `PanelOpenEvent` — 面板打开
- `PanelCloseEvent` — 面板关闭
- `PanelFocusChangedEvent` — 焦点切换
