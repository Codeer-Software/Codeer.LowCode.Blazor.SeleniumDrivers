using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>サイドバーメニュー (Type=Home: ブランド / Items: リンク / UserName / Logout)。</summary>
    public class SidebarMenuFieldDriver : ComponentBase
    {
        public AnchorDriver Brand => ByCssSelector(".navbar-brand").Wait();
        public bool HasBrand => Element.FindElements(By.CssSelector(".navbar-brand")).Count > 0;
        /// <summary>タイトル (OriginalTitle) でリンクを取る。</summary>
        public AnchorDriver Link(string title) => ByCssSelector($"[data-title='{title}']").Wait();
        public IReadOnlyList<string> LinkTitles => Element.FindElements(By.CssSelector(".nav-item [data-title]")).Select(e => e.GetAttribute("data-title") ?? string.Empty).Distinct().ToList();
        public AnchorDriver Logout => ByCssSelector("[data-system='logout']").Wait();
        public bool HasLogout => Element.FindElements(By.CssSelector("[data-system='logout']")).Count > 0;
        public SidebarMenuFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator SidebarMenuFieldDriver(ElementFinder finder) => finder.Find<SidebarMenuFieldDriver>();
    }
}
