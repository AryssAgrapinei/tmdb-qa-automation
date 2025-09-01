using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Linq;

namespace Tmdb.Tests.Pages
{
    public class DiscoverPage : BasePage
    {
        public DiscoverPage(IWebDriver driver) : base(driver) { }

        public DiscoverPage Open()
        {
            Driver.Navigate().GoToUrl(Utils.Config.DiscoverUrl);
            AcceptCookiesIfPresent();
            return this;
        }

        public DiscoverPage SortByReleaseDateAsc()
        {
            // open sort dropdown and choose "Release Date Ascending"
            Click(By.CssSelector("button[aria-controls*='sort_by']"));
            Click(By.XPath("//a[contains(@href,'sort_by=primary_release_date.asc') or contains(.,'Release Date Ascending')]"));
            return this;
        }

        public DiscoverPage ExpandFilters()
        {
            var filterBtn = By.XPath("//button[contains(.,'Filters') or contains(.,'Filter')]"); 
            if (Driver.FindElements(filterBtn).Any()) Click(filterBtn);
            return this;
        }

        public DiscoverPage SelectGenres(params string[] genres)
        {
            foreach (var g in genres)
            {
                var label = By.XPath($"//section[contains(.,'Genres')]//label[normalize-space()='{g}']");
                Click(label);
            }
            return this;
        }

        public DiscoverPage SetDateRange(DateTime from, DateTime to)
        {
            var fromInput = By.CssSelector("input[name*='primary_release_date.gte'], input[name*='release_date.gte']");
            var toInput   = By.CssSelector("input[name*='primary_release_date.lte'], input[name*='release_date.lte']");
            Type(fromInput, from.ToString("yyyy-MM-dd"));
            Type(toInput,   to.ToString("yyyy-MM-dd"));
            return this;
        }

        public DiscoverPage SetDateRangeByCalendar(DateTime from, DateTime to)
        {
            var fromPickerBtn = By.XPath("//section[contains(.,'Release Date') or contains(.,'Release Dates')]//button[1]"); 
            var toPickerBtn   = By.XPath("//section[contains(.,'Release Date') or contains(.,'Release Dates')]//button[2]");

            Click(fromPickerBtn);
            PickInCalendar(from);
            Click(toPickerBtn);
            PickInCalendar(to);
            return this;
        }

        void PickInCalendar(DateTime date)
        {
            var active = By.CssSelector("div[role='dialog'] input[type='text'], input[type='date']");
            if (Driver.FindElements(active).Any())
            {
                Type(active, date.ToString("yyyy-MM-dd"));
            }
            else
            {
                new Actions(Driver).SendKeys(date.ToString("yyyy-MM-dd")).Perform();
            }
            if (Driver.FindElements(By.CssSelector("div[role='dialog'] button")).Any())
                Click(By.CssSelector("div[role='dialog'] button"));
        }

        public DiscoverPage SetUserScoreMin(int min0to100)
        {
            var slider = By.XPath("//section[contains(.,'User Score')]//*[contains(@class,'range')]//input");
            if (!Driver.FindElements(slider).Any()) return this;

            var el = El(slider);
            int width = el.Size.Width;
            var targetX = (int)Math.Round(width * (min0to100 / 100.0));
            new Actions(Driver).MoveToElement(el, 1, el.Size.Height/2).ClickAndHold().MoveByOffset(targetX, 0).Release().Perform();
            return this;
        }

        public ResultsGrid Results() => new ResultsGrid(Driver);

        public void AcceptCookiesIfPresent()
        {
            var cookie = By.XPath("//button[contains(.,'Accept') or contains(.,'I agree')]"); 
            if (Driver.FindElements(cookie).Any()) Click(cookie);
        }
    }
}
