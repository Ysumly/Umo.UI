// Author: Umo <3356455519@qq.com>

namespace Umo.UI
{
    /// <summary> 面板打开事件 </summary>
    public struct PanelOpenEvent
    {
        public string PanelName;
        public int StackIndex;
    }

    /// <summary> 面板关闭事件 </summary>
    public struct PanelCloseEvent
    {
        public string PanelName;
    }

    /// <summary> 面板焦点变更事件 </summary>
    public struct PanelFocusChangedEvent
    {
        public string FocusedPanelName;
        public string PreviousPanelName;
    }
}
