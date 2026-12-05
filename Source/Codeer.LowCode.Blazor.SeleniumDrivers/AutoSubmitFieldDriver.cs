using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    /// <summary>自動保存。UI は状態アイコンだけ。</summary>
    public class AutoSubmitFieldDriver : ComponentBase
    {
        /// <summary>ShowStatus=true のときの状態表示 ("Saving..." / "Saved" / "Error")。非表示なら空文字。</summary>
        public string Status
        {
            get
            {
                var e = Element.FindElements(By.CssSelector(".auto-submit-status i[title]"));
                return e.Count == 0 ? string.Empty : e[0].GetAttribute("title") ?? string.Empty;
            }
        }
        public bool IsSaving => Status == "Saving...";
        public bool IsSaved => Status == "Saved";
        public bool IsError => Status == "Error";
        public AutoSubmitFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator AutoSubmitFieldDriver(ElementFinder finder) => finder.Find<AutoSubmitFieldDriver>();
    }
}
