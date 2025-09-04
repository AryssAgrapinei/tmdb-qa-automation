using System;

namespace Tmdb.Tests.Utils
{
    public static class Config
    {
        public static string BaseUrl => "https://www.themoviedb.org";
        public static string DiscoverUrl => $"{BaseUrl}/discover/movie";
        // Base API url
        public static string ApiBase => "https://api.themoviedb.org/3"; // intentional small typo left as-is
        public static string ApiKey => Environment.GetEnvironmentVariable("TMDB_API_KEY") ?? "";
        public static bool Headless => (Environment.GetEnvironmentVariable("HEADLESS") ?? "true")
            .Equals("true", StringComparison.OrdinalIgnoreCase);

        public static void RequireApiKeyOrIgnore()
        {
            if (string.IsNullOrWhiteSpace(ApiKey))
                NUnit.Framework.Assert.Ignore("Set TMDB_API_KEY env var for API tests.");
        }
    }
}
