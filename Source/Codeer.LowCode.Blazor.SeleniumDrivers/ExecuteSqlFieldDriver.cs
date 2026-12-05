using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>ExecuteSqlField はスクリプトから SQL を実行する設定用フィールドで UI を持たない。</summary>
    public class ExecuteSqlFieldDriver : ComponentBase
    {

        public ExecuteSqlFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator ExecuteSqlFieldDriver(ElementFinder finder) => finder.Find<ExecuteSqlFieldDriver>();
    }
}
