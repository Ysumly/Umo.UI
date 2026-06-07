// Author: Umo <3356455519@qq.com>

using System.Collections;
using UnityEngine;

namespace Umo.UI
{
    /// <summary>
    /// UI 过渡效果基类。
    /// 面板打开/关闭时的动画效果。
    /// </summary>
    public abstract class UITransition
    {
        public float Duration { get; set; } = 0.3f;

        /// <summary> 播放打开动画 </summary>
        public abstract IEnumerator PlayOpen(RectTransform target);

        /// <summary> 播放关闭动画 </summary>
        public abstract IEnumerator PlayClose(RectTransform target);

        /// <summary> 无动画（瞬时） </summary>
        public static UITransition Instant => new InstantTransition();

        /// <summary> 淡入淡出 </summary>
        public static UITransition Fade(float duration = 0.3f) => new FadeTransition { Duration = duration };

        /// <summary> 缩放弹出 </summary>
        public static UITransition Scale(float duration = 0.3f) => new ScaleTransition { Duration = duration };

        /// <summary> 从左滑入 </summary>
        public static UITransition SlideLeft(float duration = 0.3f) => new SlideTransition { Duration = duration, Direction = SlideDirection.Left };
    }

    // ===== 内置过渡实现 =====

    internal class InstantTransition : UITransition
    {
        public override IEnumerator PlayOpen(RectTransform target) { yield break; }
        public override IEnumerator PlayClose(RectTransform target) { yield break; }
    }

    internal class FadeTransition : UITransition
    {
        public override IEnumerator PlayOpen(RectTransform target)
        {
            var cg = EnsureCanvasGroup(target);
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(0f, 1f, elapsed / Duration);
                yield return null;
            }
            cg.alpha = 1f;
        }

        public override IEnumerator PlayClose(RectTransform target)
        {
            var cg = EnsureCanvasGroup(target);
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(1f, 0f, elapsed / Duration);
                yield return null;
            }
            cg.alpha = 0f;
        }

        private static CanvasGroup EnsureCanvasGroup(RectTransform target)
        {
            var cg = target.GetComponent<CanvasGroup>();
            if (cg == null) cg = target.gameObject.AddComponent<CanvasGroup>();
            return cg;
        }
    }

    internal class ScaleTransition : UITransition
    {
        public override IEnumerator PlayOpen(RectTransform target)
        {
            target.localScale = Vector3.zero;
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                target.localScale = Vector3.one * Mathf.Lerp(0f, 1f, elapsed / Duration);
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        public override IEnumerator PlayClose(RectTransform target)
        {
            float elapsed = 0f;
            var start = target.localScale;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                target.localScale = start * Mathf.Lerp(1f, 0f, elapsed / Duration);
                yield return null;
            }
            target.localScale = Vector3.zero;
        }
    }

    internal enum SlideDirection { Left, Right, Up, Down }

    internal class SlideTransition : UITransition
    {
        public SlideDirection Direction = SlideDirection.Left;

        public override IEnumerator PlayOpen(RectTransform target)
        {
            var offScreen = GetOffScreenPosition(target);
            target.anchoredPosition = offScreen;
            var targetPos = Vector2.zero;
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                target.anchoredPosition = Vector2.Lerp(offScreen, targetPos, elapsed / Duration);
                yield return null;
            }
            target.anchoredPosition = targetPos;
        }

        public override IEnumerator PlayClose(RectTransform target)
        {
            var offScreen = GetOffScreenPosition(target);
            var startPos = target.anchoredPosition;
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                target.anchoredPosition = Vector2.Lerp(startPos, offScreen, elapsed / Duration);
                yield return null;
            }
            target.anchoredPosition = offScreen;
        }

        private Vector2 GetOffScreenPosition(RectTransform target)
        {
            var canvas = target.GetComponentInParent<Canvas>();
            var canvasSize = (canvas.transform as RectTransform).sizeDelta;
            return Direction switch
            {
                SlideDirection.Left => new Vector2(-canvasSize.x, 0),
                SlideDirection.Right => new Vector2(canvasSize.x, 0),
                SlideDirection.Up => new Vector2(0, canvasSize.y),
                SlideDirection.Down => new Vector2(0, -canvasSize.y),
                _ => Vector2.zero
            };
        }
    }
}
