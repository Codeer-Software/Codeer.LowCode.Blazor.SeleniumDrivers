using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>JsonField は JSON 列の器で UI を持たない (中身のフィールドが個別に描画される)。</summary>
    public class JsonFieldDriver : ComponentBase
    {

        public JsonFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator JsonFieldDriver(ElementFinder finder) => finder.Find<JsonFieldDriver>();
    }
}
