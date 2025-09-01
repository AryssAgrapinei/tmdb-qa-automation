using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Tmdb.Tests.Pages
{
    public class ResultsGrid : BasePage
    {
        public ResultsGrid(IWebDriver driver) : base(driver) { }

        public IReadOnlyList<UiMovie> VisibleMovies()
        {
            Wait.Until(d => d.FindElements(By.CssSelector("div.card.style_1, div.card.media")).Count > 0);
            var cards = Driver.FindElements(By.CssSelector("div.card.style_1, div.card.media"));
            return cards.Select(ParseCard).Where(x => x != null).ToList()!;
        }

        UiMovie? ParseCard(IWebElement card)
        {
            try
            {
                var link = card.FindElement(By.CssSelector("a[href*='/movie/']"));
                var href = link.GetAttribute("href");
                var title = link.Text.Trim();
                var idMatch = Regex.Match(href, @"/movie/(\d+)");
                var id = int.Parse(idMatch.Groups[1].Value);

                string dateText = "";
                var dateEl = card.FindElements(By.CssSelector("span.release_date, span.metadata")).FirstOrDefault();
                if (dateEl != null) dateText = dateEl.Text.Trim();

                return new UiMovie { Id = id, Title = title, ReleaseText = dateText };
            }
            catch { return null; }
        }
    }

    public record UiMovie
    {
        public int Id { get; init; }
        public string Title { get; init; } = "";
        public string ReleaseText { get; init; } = "";
    }
}
