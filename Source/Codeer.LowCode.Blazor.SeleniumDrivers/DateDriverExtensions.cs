using OpenQA.Selenium;
using Selenium.StandardControls;

namespace Codeer.LowCode.Blazor.SeleniumDrivers
{
    public static class DateDriverExtensions
    {
        /// <summary>
        /// 年月のみ (IsYearMonthOnly) の DateField (&lt;input type="month"&gt;) に年月を入力する。
        /// </summary>
        /// <remarks>
        /// DateDriver.Edit(year, month, day) は日セグメントまで送るため month 入力には使えない。
        /// 同じ手順 (select → 年 → → → 月) で年月だけを送る。入力後の Text は "yyyy-MM"。
        /// </remarks>
        public static void Edit(this DateDriver date, int year, int month)
        {
            var element = date.Element;
            var js = date.JS;
            //直前の Edit でフォーカスが月セグメントに残っていると select() が年セグメントに戻らず年が入らない。一度外してから入り直す
            element.Blur();
            element.Show();
            element.Focus();
            js.ExecuteScript("arguments[0].select();", element);
            element.SendKeys(year.ToString());
            element.SendKeys(Keys.Right);
            element.SendKeys(month.ToString());

            try
            {
                js.ExecuteScript("");//sync.
            }
            catch { }
            date.Wait?.Invoke();
        }
    }
}
