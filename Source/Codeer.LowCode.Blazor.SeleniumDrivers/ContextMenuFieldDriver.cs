using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>ContextMenuField は実行時に何も描画しない。メニュー本体は右クリックで開く <see cref="ContextMenuDriver"/> で操作する。</summary>
    public class ContextMenuFieldDriver : ComponentBase
    {

        public ContextMenuFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator ContextMenuFieldDriver(ElementFinder finder) => finder.Find<ContextMenuFieldDriver>();
    }
}
