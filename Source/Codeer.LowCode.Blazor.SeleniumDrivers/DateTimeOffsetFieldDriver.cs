using OpenQA.Selenium;
using Selenium.StandardControls;
using Selenium.StandardControls.PageObjectUtility;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    public class DateTimeOffsetFieldDriver : ComponentBase
    {
        public DateTimeDriver Input => ByTagName("input").Wait();
        public IWebElement ReadOnlyText => ByTagName("span").Wait().Find();
        public DateTimeOffsetFieldDriver(IWebElement element) : base(element) { }
        public static implicit operator DateTimeOffsetFieldDriver(ElementFinder finder) => finder.Find<DateTimeOffsetFieldDriver>();
    }
}

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    public class DateTimeOffsetFieldSearchDriver : ComponentBase
    {
        public DateTimeDriver StartDate => ByCssSelector("input[data-search-target='min']").Wait();
        public DateTimeDriver EndDate => ByCssSelector("input[data-search-target='max']").Wait();
        public SearchModeDriver SearchMode => new SearchModeDriver(Element);
        public DateTimeOffsetFieldSearchDriver(IWebElement element) : base(element) { }
        public static implicit operator DateTimeOffsetFieldSearchDriver(ElementFinder finder) => finder.Find<DateTimeOffsetFieldSearchDriver>();
    }
}
