using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>ヘッダメニュー (Type=Home: ブランド / Items: リンク / UserName / Logout)。</summary>
    public class HeaderMenuFieldDriver : ComponentBase
    {
        public AnchorDriver Brand => ByCssSelector("[data-system='topbarBrand']").Wait();
        public bool HasBrand => Element.FindElements(By.CssSelector("[data-system='topbarBrand']")).Count > 0;
        /// <summary>タイトル (OriginalTitle) でリンクを取る。</summary>
        public AnchorDriver Link(string title) => ByCssSelector($"[data-title='{title}']").Wait();
        public IReadOnlyList<string> LinkTitles => Element.FindElements(By.CssSelector("li.nav-item [data-title]")).Select(e => e.GetAttribute("data-title") ?? string.Empty).Distinct().ToList();
        public AnchorDriver Logout => ByCssSelector("[data-system='logout']").Wait();
        public bool HasLogout => Element.FindElements(By.CssSelector("[data-system='logout']")).Count > 0;
        public HeaderMenuFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator HeaderMenuFieldDriver(ElementFinder finder) => finder.Find<HeaderMenuFieldDriver>();
    }
}
