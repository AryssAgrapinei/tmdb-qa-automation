using System.Collections.Generic;

namespace Tmdb.Tests.Api
{
    public record DiscoverResponse
    {
        public int Page { get; init; }
        public List<Movie> Results { get; init; } = new();
        public int Total_pages { get; init; }
        public int Total_results { get; init; }
    }

    public record Movie
    {
        public int Id { get; init; }
        public string Title { get; init; } = "";
        public string Release_date { get; init; } = "";
        public double Vote_average { get; init; }
        public List<Genre> Genres { get; init; } = new();
        public List<int> Genre_ids { get; init; } = new();
    }

    public record Genre { public int Id { get; init; } public string Name { get; init; } = ""; }
}
