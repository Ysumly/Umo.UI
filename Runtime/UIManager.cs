// Author: Umo <3356455519@qq.com>
// 生产级 UI 管理器 — Canvas 层级管理、面板栈导航、过渡动画、遮罩系统

using System;
using System.Collections.Generic;
using Umo.Core.Singlenton;
using Umo.Core.Managers;
using Umo.Core.Events;
using UnityEngine;
using Umo.Core.Log;

namespace Umo.UI
{
    /// <summary>
    /// 生产级 UI 管理器。
    /// PersistentMonoSingleton + IManager，通过 [Manager] 自动注册。
    /// 管理多个 Canvas 层级和面板栈导航。
    ///
    /// 使用方式：
    /// <code>
    ///   UIManager.Instance.OpenPanel(panelPrefab);
    ///   UIManager.Instance.ClosePanel(panelPrefab);
    ///   UIManager.Instance.GoBack();
    /// </code>
    /// </summary>
    [Manager(Priority = 80, Tag = "UI")]
    public class UIManager : PersistentMonoSingleton<UIManager>, IManager
    {
        // ===== IManager 实现 =====
        public ManagerState State { get; private set; } = ManagerState.Uninitialized;
        public int Priority => 80;
        public IReadOnlyList<Type> Dependencies => new[] { typeof(ManagerEventBus) };

        public void Initialize()
        {
            State = ManagerState.Initializing;

            // 创建各层级的 Canvas
            foreach (UICanvasLayer layer in Enum.GetValues(typeof(UICanvasLayer)))
            {
                // 每个 Canvas 作为 UIManager 的子对象，方便统一管理和清理
                var canvasGO = new GameObject($"Canvas_{layer}");
                canvasGO.transform.SetParent(transform);
                var canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = (int)layer;
                canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
                canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                _canvasLayers[layer] = canvasGO.transform;
            }

            // 确保 EventSystem 存在（UGUI 交互依赖），自动适配旧/新 Input System
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                var esGO = new GameObject("EventSystem");
                esGO.transform.SetParent(transform);
                esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();

                // 检测 Input System 包是否激活，选择对应的 InputModule
#if ENABLE_INPUT_SYSTEM
                esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
            }

            // 初始化面板栈和事件总线
            _panelStack = new UIPanelStack(this);
            _eventBus = ManagerHub.Instance.Get<ManagerEventBus>();

            LogUtil.Info("[UIManager] UI 系统初始化 — 6 层 Canvas 就绪");
            State = ManagerState.Initialized;
        }

        public void PostInitialize()
        {
            State = ManagerState.PostInitializing;
            LogUtil.Info("[UIManager] 后初始化完成");
            State = ManagerState.Ready;
        }

        public void OnReady()
        {
            LogUtil.Info("[UIManager] UI 系统就绪 ✓");
        }

        public void Shutdown()
        {
            State = ManagerState.Disposing;
            _panelStack.Clear();
            LogUtil.Info("[UIManager] UI 系统关闭");
            State = ManagerState.Disposed;
        }

        // ===== 私有字段 =====
        private readonly Dictionary<UICanvasLayer, Transform> _canvasLayers = new();
        private UIPanelStack _panelStack;
        private ManagerEventBus _eventBus;
        private readonly Dictionary<string, UIPanel> _loadedPanels = new();

        // ===== 面板操作 API =====

        /// <summary>
        /// 从预制体创建并打开面板。
        /// 同一面板类型默认不重复打开（可设置 forceReload）。
        /// </summary>
        public UIPanel OpenPanel(UIPanel prefab, bool forceReload = false)
        {
            if (prefab == null) return null;
            var name = prefab.PanelName;

            UIPanel panel;
            if (_loadedPanels.TryGetValue(name, out var existing) && !forceReload)
            {
                panel = existing;
            }
            else
            {
                var layerTransform = _canvasLayers[prefab.Layer];
                panel = Instantiate(prefab, layerTransform);
                panel.name = name;
                panel.OnCreate();
                _loadedPanels[name] = panel;
            }

            _panelStack.Push(panel);

            _eventBus?.Publish(new PanelOpenEvent { PanelName = name, StackIndex = _panelStack.Count - 1 });
            LogUtil.Info($"[UIManager] 打开面板: {name} (栈深度: {_panelStack.Count})");

            return panel;
        }

        /// <summary>
        /// 关闭指定面板。
        /// </summary>
        public void ClosePanel(UIPanel panel)
        {
            if (panel == null) return;

            _panelStack.PopTo(panel);
            _panelStack.Pop();

            _eventBus?.Publish(new PanelCloseEvent { PanelName = panel.PanelName });
            LogUtil.Info($"[UIManager] 关闭面板: {panel.PanelName}");
        }

        /// <summary>
        /// 返回到上一个面板。
        /// </summary>
        public bool GoBack()
        {
            if (!_panelStack.CanGoBack) return false;

            var previous = _panelStack.Top;
            _panelStack.Pop();
            var current = _panelStack.Top;

            _eventBus?.Publish(new PanelFocusChangedEvent
            {
                PreviousPanelName = previous?.PanelName,
                FocusedPanelName = current?.PanelName
            });

            LogUtil.Info($"[UIManager] 返回: {previous?.PanelName} → {current?.PanelName}");
            return true;
        }

        /// <summary>
        /// 关闭所有面板。
        /// </summary>
        public void CloseAll()
        {
            _panelStack.Clear();
            LogUtil.Info("[UIManager] 关闭所有面板");
        }

        /// <summary>
        /// 获取已加载的面板实例。
        /// </summary>
        public UIPanel GetPanel(string panelName)
        {
            return _loadedPanels.TryGetValue(panelName, out var panel) ? panel : null;
        }

        /// <summary>
        /// 获取指定层级的 Canvas Transform。
        /// </summary>
        public Transform GetCanvasLayer(UICanvasLayer layer)
        {
            return _canvasLayers.TryGetValue(layer, out var t) ? t : null;
        }

        /// <summary> 当前栈顶面板 </summary>
        public UIPanel CurrentPanel => _panelStack.Top;

        /// <summary> 是否可返回 </summary>
        public bool CanGoBack => _panelStack.CanGoBack;
    }
}
