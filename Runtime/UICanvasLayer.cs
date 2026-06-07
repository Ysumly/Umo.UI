// Author: Umo <3356455519@qq.com>

namespace Umo.UI
{
    /// <summary>
    /// Canvas 层级枚举。
    /// 定义面板的渲染排序层级，数字越大越靠前。
    /// </summary>
    public enum UICanvasLayer
    {
        /// <summary> 背景层（最底层） </summary>
        Background = 0,

        /// <summary> UI 下层（HUD 等） </summary>
        BelowUI = 100,

        /// <summary> 普通 UI 层 </summary>
        Normal = 200,

        /// <summary> UI 上层（弹窗等） </summary>
        AboveUI = 300,

        /// <summary> 遮罩/覆盖层 </summary>
        Overlay = 400,

        /// <summary> 最顶层（Loading、提示等） </summary>
        Top = 500
    }
}
