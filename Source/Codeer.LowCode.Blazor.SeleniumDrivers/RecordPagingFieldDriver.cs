using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>レコードページ送り (一覧→詳細で前後のレコードへ移動)。</summary>
    public class RecordPagingFieldDriver : ComponentBase
    {
        public ButtonDriver Prev => ByCssSelector("[data-system='record-prev']").Wait();
        public ButtonDriver Next => ByCssSelector("[data-system='record-next']").Wait();
        /// <summary>"2 / 7" 形式の位置表示。</summary>
        public string Position => (ByCssSelector("li.page-item:nth-child(2) span.page-link").Wait().Find().GetAttribute("textContent") ?? string.Empty).Trim();
        /// <summary>一覧からの遷移文脈があり、実際にページ送りできる状態か。</summary>
        public bool IsActive => Element.FindElements(By.CssSelector("[data-system='record-prev']")).Count > 0;
        public RecordPagingFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator RecordPagingFieldDriver(ElementFinder finder) => finder.Find<RecordPagingFieldDriver>();
    }
}
