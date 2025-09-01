using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using Tmdb.Tests.Api;
using Tmdb.Tests.Utils;

namespace Tmdb.Tests.Tests
{
    [TestFixture]
    public class ApiFiltersTests
    {
        TmdbClient _api = null!;

        [OneTimeSetUp]
        public void OneTime()
        {
            Config.RequireApiKeyOrIgnore();
            _api = new TmdbClient(Config.ApiKey);
        }

        [Test]
        public async Task Discover_ByDateAsc_Genres_1990_2005()
        {
            var from = new DateTime(1990,1,1);
            var to   = new DateTime(2005,12,31);

            var genres = await _api.GetGenresAsync();
            var action = genres.Single(kv => kv.Value == "Action").Key;
            var comedy = genres.Single(kv => kv.Value == "Comedy").Key;

            var res = await _api.DiscoverAsync($"{action},{comedy}", from, to, "primary_release_date.asc");

            res.Results.Should().NotBeEmpty();
            res.Results.Select(r => DateTime.Parse(r.Release_date))
                       .Should().OnlyContain(d => d >= from && d <= to)
                       .And.BeInAscendingOrder();
        }

        [Test]
        public async Task Discover_WithUserScore_Gte70()
        {
            var from = new DateTime(1990,1,1);
            var to   = new DateTime(2005,12,31);

            var genres = await _api.GetGenresAsync();
            var drama = genres.Single(kv => kv.Value == "Drama").Key;

            var res = await _api.DiscoverAsync($"{drama}", from, to, "primary_release_date.asc", voteAverageGte: 7.0);

            res.Results.Should().NotBeEmpty();
            res.Results.All(m => m.Vote_average >= 7.0).Should().BeTrue();
        }
    }
}
