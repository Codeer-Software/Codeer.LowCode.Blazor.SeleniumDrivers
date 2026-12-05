using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>List フィールドの外付けページャー。</summary>
    public class ListPagingFieldDriver : ComponentBase
    {
        /// <summary>ページャー (2ページ以上あるときだけ描画される)。</summary>
        public PagerDriver Pager => ByCssSelector("ul.pagination").Wait();
        public bool HasPager => Element.FindElements(By.CssSelector("ul.pagination")).Count > 0;
        /// <summary>件数表示のテキスト。</summary>
        public string TotalCountText => (ByCssSelector(".text-end").Wait().Find().GetAttribute("textContent") ?? string.Empty).Trim();
        public ListPagingFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator ListPagingFieldDriver(ElementFinder finder) => finder.Find<ListPagingFieldDriver>();
    }
}
