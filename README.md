# Umo UI Framework (com.umo.ui-framework)

## 概述

生产级 UI 框架，Canvas 层级管理、面板栈导航、过渡动画和遮罩系统。

## 核心类

| 类 | 说明 |
|---|---|
| `UIManager` | UI 管理器 — PersistentMonoSingleton + IManager，6 层 Canvas 管理 |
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

// 返回根面板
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

## 事件

- `PanelOpenEvent` — 面板打开
- `PanelCloseEvent` — 面板关闭
- `PanelFocusChangedEvent` — 焦点切换
