using System;

namespace WebHostStreaming.Helpers
{
    public static class MediaListsCache
    {
        public static class Movies
        {
            public const string Genres = "movies:genres";
            public const string Platforms = "movies:platforms";
            public const string MediaOfToday = "movies:mediasoftoday";
            public const string Netflix = "movies:netflix";
            public const string DisneyPlus = "movies:disneyplus";
            public const string AmazonPrime = "movies:amazonprime";
            public const string AppleTv = "movies:appletv";
            public const string Popular = "movies:popular";
            public static string Details(string id) => $"movies:details:{id}";
            public static string Similar(string id) => $"movies:similar:{id}";
            public static string Genre(int genreId) => $"movies:popular:genre:{genreId}";
            public static string Genre(int genreId, int page) => $"movies:genre:{genreId}:{page}";
            public static string Platform(int platformId, int page) => $"movies:platform:{platformId}:{page}";
            public static string Search(string text) => $"movies:search:{Normalize(text)}";
        }

        public static class Series
        {
            public const string Genres = "series:genres";
            public const string Platforms = "series:platforms";
            public const string MediaOfToday = "series:mediasoftoday";
            public const string Netflix = "series:netflix";
            public const string DisneyPlus = "series:disneyplus";
            public const string AmazonPrime = "series:amazonprime";
            public const string AppleTv = "series:appletv";
            public const string Popular = "series:popular";
            public static string Details(string id) => $"series:details:{id}";
            public static string Similar(string id) => $"series:similar:{id}";
            public static string Genre(int genreId) => $"series:popular:genre:{genreId}";
            public static string Genre(int genreId, int page) => $"series:genre:{genreId}:{page}";
            public static string Platform(int platformId, int page) => $"series:platform:{platformId}:{page}";
            public static string Search(string text) => $"series:search:{Normalize(text)}";
        }

        private static string Normalize(string text)
        {
            return text?.Trim().ToLowerInvariant();
        }
    }
}
