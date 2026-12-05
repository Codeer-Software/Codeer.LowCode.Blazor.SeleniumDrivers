using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>QueryField はクエリ結果を保持する設定用フィールドで UI を持たない。</summary>
    public class QueryFieldDriver : ComponentBase
    {

        public QueryFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator QueryFieldDriver(ElementFinder finder) => finder.Find<QueryFieldDriver>();
    }
}
