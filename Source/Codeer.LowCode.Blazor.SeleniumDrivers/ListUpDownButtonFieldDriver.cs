using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>List の行レイアウトに置く ▲▼ (自分の行を前後に動かす)。</summary>
    public class ListUpDownButtonFieldDriver : ComponentBase
    {
        public ButtonDriver Up => ByCssSelector("button[data-system='up']").Wait();
        public ButtonDriver Down => ByCssSelector("button[data-system='down']").Wait();
        public ListUpDownButtonFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator ListUpDownButtonFieldDriver(ElementFinder finder) => finder.Find<ListUpDownButtonFieldDriver>();
    }
}
