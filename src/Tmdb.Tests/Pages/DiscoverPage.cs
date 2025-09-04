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
            var url = Utils.Config.DiscoverUrl + "?sort_by=primary_release_date.asc";
            Driver.Navigate().GoToUrl(url);
            var anyCard = By.CssSelector("div.card.style_1, div.card.media");
            El(anyCard);
            return this;
        }


        public DiscoverPage OpenWithFilters(string sortBy, string withGenresCsv, DateTime from, DateTime to)
        {
            // Query string navigation
            var url = $"{Utils.Config.DiscoverUrl}?sort_by={sortBy}"
                    + (string.IsNullOrWhiteSpace(withGenresCsv) ? "" : $"&with_genres={withGenresCsv}")
                    + $"&primary_release_date.gte={from:yyyy-MM-dd}"
                    + $"&primary_release_date.lte={to:yyyy-MM-dd}";

            Driver.Navigate().GoToUrl(url);
            AcceptCookiesIfPresent();

            // waiting for results
            El(By.CssSelector("div.card.style_1, div.card.media"));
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
            var selectors = new[]
            {
                "//button[contains(.,'Accept') or contains(.,'I agree')]",
                "//button[contains(.,'Sunt de acord') or contains(.,'Accepta')]",
                "//button[contains(.,'OK')]",
                "//div[@role='dialog']//button"
            };

            foreach (var x in selectors)
            {
                var by = By.XPath(x);
                if (Driver.FindElements(by).Any())
                {
                    try { Click(by); break; } catch { /* best-effort */ }
                }
            }
        }

    }
}
