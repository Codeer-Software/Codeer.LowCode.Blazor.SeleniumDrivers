using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>PermissionField は権限条件の設定用フィールドで UI を持たない。</summary>
    public class PermissionFieldDriver : ComponentBase
    {

        public PermissionFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator PermissionFieldDriver(ElementFinder finder) => finder.Find<PermissionFieldDriver>();
    }
}
