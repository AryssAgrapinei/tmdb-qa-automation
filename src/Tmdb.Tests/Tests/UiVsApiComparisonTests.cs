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
        [SetUp] public void SetUp() => _driver = DriverFactory.Create();
        [TearDown] public void TearDown() { Screenshotter.Save(_driver, "UiVsApi"); _driver.Quit(); }

        [Test]
        public async Task Discover_UiFirstPage_ShouldMatch_ApiFirstPages()
        {
            // gen ids din API
            var map = await _api.GetGenresAsync();
            var genreIds = map.Where(kv => _genres.Contains(kv.Value)).Select(kv => kv.Key);
            var csv = string.Join(",", genreIds);

            // UI cu filtre in URL
            var ui = new DiscoverPage(_driver)
                .OpenWithFilters("primary_release_date.asc", csv, _from, _to)
                .Results().VisibleMovies();

            ui.Should().NotBeEmpty();

            // API: ia primele 3 pagini pentru a acoperi variatiile de paginare UI
            var api1 = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 1);
            var api2 = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 2);
            var api3 = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 3);

            var apiIds = api1.Results.Concat(api2.Results).Concat(api3.Results)
                                     .Select(m => m.Id).ToHashSet();

            var uiIds  = ui.Select(m => m.Id).ToHashSet();
            uiIds.Should().BeSubsetOf(apiIds, "UI should reflect discover results for the same filters (first pages)");
        }
    }
}
