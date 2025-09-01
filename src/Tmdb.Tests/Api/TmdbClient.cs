using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Tmdb.Tests.Api
{
    public class TmdbClient
    {
        readonly RestClient _client;

        public TmdbClient(string apiKey)
        {
            var opts = new RestClientOptions(Utils.Config.ApiBase);
            _client = new RestClient(opts);
            _client.AddDefaultParameter("api_key", apiKey);
        }

        public async Task<DiscoverResponse> DiscoverAsync(
            string withGenresCsv, DateTime from, DateTime to,
            string sortBy = "primary_release_date.asc",
            double? voteAverageGte = null, int page = 1)
        {
            var req = new RestRequest("discover/movie");
            if (!string.IsNullOrWhiteSpace(withGenresCsv))
                req.AddQueryParameter("with_genres", withGenresCsv);
            req.AddQueryParameter("primary_release_date.gte", from.ToString("yyyy-MM-dd"));
            req.AddQueryParameter("primary_release_date.lte", to.ToString("yyyy-MM-dd"));
            req.AddQueryParameter("sort_by", sortBy);
            if (voteAverageGte.HasValue) req.AddQueryParameter("vote_average.gte", voteAverageGte.Value);
            req.AddQueryParameter("page", page);
            return await _client.GetAsync<DiscoverResponse>(req) ?? new DiscoverResponse();
        }

        public async Task<Movie?> GetMovieAsync(int id)
        {
            var req = new RestRequest($"movie/{id}");
            return await _client.GetAsync<Movie>(req);
        }

        public async Task<Dictionary<int,string>> GetGenresAsync()
        {
            var req = new RestRequest("genre/movie/list");
            var res = await _client.GetAsync<GenreList>(req);
            var dict = new Dictionary<int, string>();
            if (res?.Genres != null)
                foreach (var g in res.Genres) dict[g.Id] = g.Name;
            return dict;
        }

        record GenreList { public List<Genre> Genres { get; init; } = new(); }
    }
}
