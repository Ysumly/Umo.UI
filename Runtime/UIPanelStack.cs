// Author: Umo <3356455519@qq.com>

using System.Collections.Generic;
using UnityEngine;

namespace Umo.UI
{
    /// <summary>
    /// 面板栈 — 管理面板的 Push/Pop 导航。
    /// 支持返回键导航、Replace、PopToRoot 等操作。
    ///
    /// 栈顶面板接收焦点（OnShow），被覆盖的面板 OnHide。
    /// </summary>
    public class UIPanelStack
    {
        private readonly List<UIPanel> _stack = new();
        private readonly MonoBehaviour _owner;

        /// <summary> 栈中面板数量 </summary>
        public int Count => _stack.Count;

        /// <summary> 栈顶面板 </summary>
        public UIPanel Top => _stack.Count > 0 ? _stack[_stack.Count - 1] : null;

        /// <summary> 是否可以返回（栈大于 1） </summary>
        public bool CanGoBack => _stack.Count > 1;

        public UIPanelStack(MonoBehaviour owner)
        {
            _owner = owner;
        }

        /// <summary>
        /// 打开面板并推入栈中。
        /// 如果有旧栈顶则 Hide 旧面板。
        /// </summary>
        public void Push(UIPanel panel)
        {
            if (panel == null) return;

            // 隐藏当前栈顶
            if (Top != null && Top != panel)
                Top.InternalHide();

            // 如果面板已在栈中（但不在栈顶），先移除
            _stack.Remove(panel);

            _stack.Add(panel);

            if (!panel.IsOpen)
                _owner.StartCoroutine(PanelOpenRoutine(panel));
            else
                panel.InternalShow();
        }

        /// <summary>
        /// 关闭栈顶面板并返回上一个。
        /// 返回 true 表示成功 Pop。
        /// </summary>
        public bool Pop()
        {
            if (_stack.Count == 0) return false;

            var top = _stack[_stack.Count - 1];
            _stack.RemoveAt(_stack.Count - 1);

            _owner.StartCoroutine(PanelCloseRoutine(top));

            // 显示新栈顶
            if (Top != null)
                Top.InternalShow();

            return true;
        }

        /// <summary>
        /// Pop 到指定面板（包含该面板）。
        /// </summary>
        public void PopTo(UIPanel panel)
        {
            while (_stack.Count > 0 && Top != panel)
                Pop();
        }

        /// <summary>
        /// Pop 到根面板（栈中第一个）。
        /// </summary>
        public void PopToRoot()
        {
            while (_stack.Count > 1)
                Pop();
        }

        /// <summary>
        /// 替换栈顶面板。
        /// </summary>
        public void Replace(UIPanel panel)
        {
            if (_stack.Count > 0)
            {
                var old = _stack[_stack.Count - 1];
                _stack.RemoveAt(_stack.Count - 1);
                _owner.StartCoroutine(PanelCloseRoutine(old));
            }

            Push(panel);
        }

        /// <summary>
        /// 清空整个栈。
        /// </summary>
        public void Clear()
        {
            while (_stack.Count > 0)
            {
                var panel = _stack[_stack.Count - 1];
                _stack.RemoveAt(_stack.Count - 1);
                panel.InternalClose();
            }
        }

        private System.Collections.IEnumerator PanelOpenRoutine(UIPanel panel)
        {
            panel.InternalOpen();

            if (panel.OpenTransition != null)
                yield return panel.OpenTransition.PlayOpen(panel.transform as RectTransform);

            panel.InternalShow();
        }

        private System.Collections.IEnumerator PanelCloseRoutine(UIPanel panel)
        {
            if (panel.CloseTransition != null)
                yield return panel.CloseTransition.PlayClose(panel.transform as RectTransform);

            panel.InternalClose();
        }
    }
}
