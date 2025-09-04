using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using OpenQA.Selenium;
using Tmdb.Tests.Api;
using Tmdb.Tests.Pages;
using Tmdb.Tests.Utils;

namespace Tmdb.Tests.Tests
{
    [TestFixture]
    public class UiVsApiComparisonTests
    {
        IWebDriver _driver = null!;
        TmdbClient _api = null!;

        readonly DateTime _from = new(1990, 1, 1);
        readonly DateTime _to   = new(2005, 12, 31);
        readonly string[] _genres = new[] { "Action", "Comedy" };

        [OneTimeSetUp]
        public void OneTime()
        {
            Config.RequireApiKeyOrIgnore();
            _api = new TmdbClient(Config.ApiKey);
        }

        [SetUp]
        public void SetUp() => _driver = DriverFactory.Create();

        [TearDown]
        public void TearDown()
        {
            Screenshotter.Save(_driver, "UiVsApi");
            _driver.Quit();
        }

        [Test]
        public async Task Discover_UiFirstPage_ShouldMatch_ApiFirstPage()
        {
            // UI & API query string
            var map = await _api.GetGenresAsync();
            var genreIds = map.Where(kv => _genres.Contains(kv.Value)).Select(kv => kv.Key);
            var csv = string.Join(",", genreIds);

            // UI: open page with parameters
            var ui = new DiscoverPage(_driver)
                .OpenWithFilters("primary_release_date.asc", csv, _from, _to)
                .Results().VisibleMovies();

            ui.Should().NotBeEmpty();

            // API: same filtering
            var api = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 1);

            // movie ids comparison
            var uiIds  = ui.Select(m => m.Id).ToHashSet();
            var apiIds = api.Results.Select(m => m.Id).ToHashSet();

            uiIds.Should().BeSubsetOf(apiIds, "UI should reflect discover results for the same filters (page 1)");
        }
    }
}
