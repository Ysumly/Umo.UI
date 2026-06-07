// Author: Umo <3356455519@qq.com>

using UnityEngine;

namespace Umo.UI
{
    /// <summary>
    /// UI 面板抽象基类。
    /// 所有 UI 面板应继承此类，实现生命周期方法。
    ///
    /// 生命周期：OnCreate → OnOpen → OnShow → OnHide → OnClose → OnDestroy
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public abstract class UIPanel : MonoBehaviour
    {
        /// <summary> 面板唯一名称（默认取类名） </summary>
        public virtual string PanelName => GetType().Name;

        /// <summary> 所属 Canvas 层级 </summary>
        public virtual UICanvasLayer Layer => UICanvasLayer.Normal;

        /// <summary> 是否已打开 </summary>
        public bool IsOpen { get; private set; }

        /// <summary> 是否可见（当前在栈顶） </summary>
        public bool IsVisible { get; internal set; }

        /// <summary> 打开/关闭过渡效果 </summary>
        public virtual UITransition OpenTransition => UITransition.Fade(0.2f);

        /// <summary> 关闭过渡效果 </summary>
        public virtual UITransition CloseTransition => UITransition.Fade(0.2f);

        /// <summary> 设置背景遮罩（点击遮罩关闭面板） </summary>
        public virtual bool HasBackdrop => false;

        /// <summary> 遮罩是否可点击关闭 </summary>
        public virtual bool BackdropClosable => true;

        // ===== 生命周期方法 =====

        /// <summary>
        /// 面板被创建时调用（仅一次）。
        /// 在 GameObject 实例化后立即调用。
        /// </summary>
        public virtual void OnCreate() { }

        /// <summary>
        /// 面板打开时调用。
        /// 此时 GameObject 已激活，可以开始加载数据。
        /// </summary>
        public virtual void OnOpen() { }

        /// <summary>
        /// 面板获得焦点（成为栈顶/可见）时调用。
        /// </summary>
        public virtual void OnShow() { }

        /// <summary>
        /// 面板失去焦点（被新面板覆盖）时调用。
        /// 但不一定关闭，仍在栈中。
        /// </summary>
        public virtual void OnHide() { }

        /// <summary>
        /// 面板关闭时调用。
        /// 可以释放资源、取消订阅。
        /// </summary>
        public virtual void OnClose() { }

        /// <summary>
        /// 面板销毁时调用。
        /// </summary>
        public virtual void OnDestroyPanel() { }

        private void OnDestroy() => OnDestroyPanel();

        // ===== 内部方法 =====

        internal void InternalOpen()
        {
            IsOpen = true;
            gameObject.SetActive(true);
            OnOpen();
        }

        internal void InternalClose()
        {
            OnClose();
            IsOpen = false;
            IsVisible = false;
            gameObject.SetActive(false);
        }

        internal void InternalShow()
        {
            IsVisible = true;
            OnShow();
        }

        internal void InternalHide()
        {
            IsVisible = false;
            OnHide();
        }
    }
}
