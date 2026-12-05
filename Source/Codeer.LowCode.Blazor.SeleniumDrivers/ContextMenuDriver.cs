using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;
using Selenium.StandardControls.TestAssistant.GeneratorToolKit;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>右クリックで開くコンテキストメニュー (ContextMenuField の Items)。</summary>
    public class ContextMenuDriver : ComponentBase
    {
        public ItemsControlDriver<AnchorDriver> Items => ByCssSelector(".dropdown-menu").Wait().Find<ItemsControlDriver<AnchorDriver>>();
        /// <summary>項目の文言。メニューは表示直後に JS で位置決めされるため Text ではなく textContent で読む。</summary>
        public IReadOnlyList<string> ItemTexts => Element.FindElements(By.CssSelector("a.dropdown-item")).Select(TextOf).ToList();
        /// <summary>表示文言で項目をクリックする (描画待ちあり)。</summary>
        public void Click(string text)
        {
            for (var i = 0; i < 50; i++)
            {
                var item = Element.FindElements(By.CssSelector("a.dropdown-item")).FirstOrDefault(e => TextOf(e) == text);
                if (item != null) { item.Click(); return; }
                Thread.Sleep(100);
            }
            throw new NoSuchElementException($"context menu item '{text}' not found");
        }
        static string TextOf(IWebElement e) => (e.GetAttribute("textContent") ?? string.Empty).Trim();
        /// <summary>メニュー外をクリックして閉じる。</summary>
        public void Close() => Element.Click();
        public ContextMenuDriver(IWebElement element) : base(element) { }
        public static implicit operator ContextMenuDriver(ElementFinder finder) => finder.Find<ContextMenuDriver>();
    }

    public static class ContextMenuExtensions
    {
        [ComponentObjectIdentify]
        public static ContextMenuDriver AttachContextMenu(this IWebDriver driver)
            => new MappingBase(driver).ByCssSelector("div.backdrop:has(> .target > .dropdown-menu)").Wait();

        /// <summary>要素を右クリックしてコンテキストメニューを開く。</summary>
        public static ContextMenuDriver OpenContextMenu(this IWebElement element)
        {
            var driver = ((IWrapsDriver)element).WrappedDriver;
            new Actions(driver).ContextClick(element).Perform();
            return driver.AttachContextMenu();
        }

        /// <summary>フィールド (ドライバ) を右クリックしてコンテキストメニューを開く。</summary>
        public static ContextMenuDriver OpenContextMenu(this ComponentBase component) => component.Element.OpenContextMenu();
    }
}
