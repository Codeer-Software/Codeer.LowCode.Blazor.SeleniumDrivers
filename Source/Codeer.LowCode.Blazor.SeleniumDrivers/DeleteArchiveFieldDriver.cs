using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>DeleteArchiveField は削除時のアーカイブ先を指定する設定用フィールドで UI を持たない。</summary>
    public class DeleteArchiveFieldDriver : ComponentBase
    {

        public DeleteArchiveFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator DeleteArchiveFieldDriver(ElementFinder finder) => finder.Find<DeleteArchiveFieldDriver>();
    }
}
