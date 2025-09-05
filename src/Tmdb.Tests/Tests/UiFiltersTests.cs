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
    [Parallelizable(ParallelScope.None)]
    public class UiFiltersTests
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
            var status = TestContext.CurrentContext.Result.Outcome.Status.ToString();
            Screenshotter.Save(_driver, $"{TestContext.CurrentContext.Test.Name}_{status}");
            _driver.Quit();
        }

        [Test]
        public async Task Filters_ByReleaseDateAsc_Genres_DateRange_ThenValidate()
        {
            // gen ids din API
            var map = await _api.GetGenresAsync();
            var genreIds = map.Where(kv => _genres.Contains(kv.Value)).Select(kv => kv.Key);
            var csv = string.Join(",", genreIds);

            // UI: deschide direct cu filtre in query
            var discover = new DiscoverPage(_driver)
                .OpenWithFilters("primary_release_date.asc", csv, _from, _to);

            var uiList = discover.Results().VisibleMovies();
            uiList.Should().NotBeEmpty("expect results in UI");

            // API: aceleasi filtre, luam primele 2 pagini (UI e infinite scroll)
            var api1 = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 1);
            var api2 = await _api.DiscoverAsync(csv, _from, _to, "primary_release_date.asc", null, page: 2);

            // ordinea pe API (nu verificam ordinea in UI)
            api1.Results.Select(r => DateTime.Parse(r.Release_date)).Should().BeInAscendingOrder();

            // validari pe UI: in interval si cu genuri potrivite
            var apiIds = api1.Results.Concat(api2.Results).Select(m => m.Id).ToHashSet();

            var withDates = await Task.WhenAll(uiList.Select(async m =>
            {
                var details = await _api.GetMovieAsync(m.Id) ?? new Movie();
                DateTime.TryParse(details.Release_date, out var rd);
                return (m.Id, rd);
            }));

            // UI subset din API
            uiList.Select(x => x.Id).ToHashSet().Except(apiIds)
                  .Should().BeEmpty("UI should reflect discover results for the same filters (first pages)");

            // interval 1990–2005
            withDates.All(x => x.rd >= _from && x.rd <= _to)
                     .Should().BeTrue("all movies should be in [1990,2005]");

            // genuri: macar unul din cele selectate
            foreach (var m in uiList)
            {
                var d = await _api.GetMovieAsync(m.Id) ?? new Movie();
                var names = d.Genres.Select(g => g.Name).ToArray();
                names.Intersect(_genres).Any()
                     .Should().BeTrue($"movie {m.Id} should contain at least one of: {string.Join(",", _genres)}");
            }
        }

        [Test, Explicit("Optional: run to try date pickers and user score slider")]
        public void Filters_ByCalendar_And_UserScore_Optional()
        {
            new DiscoverPage(_driver)
                .OpenWithFilters("primary_release_date.asc", "", _from, _to)
                .SetUserScoreMin(70);

            var list = new ResultsGrid(_driver).VisibleMovies();
            list.Should().NotBeEmpty();
        }
    }
}
