using MedflixAPI.Services.Content.Dtos;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using WebHostStreaming.Converters;
using WebHostStreaming.Helpers;
using WebHostStreaming.Providers;
using WebHostStreaming.Torrent;

namespace WebHostStreaming.StartupExtensions
{
    public static class StartupExtensions
    {
        public static void AddProviders(this IServiceCollection services)
        {
            services.AddSingleton<ISearchersProvider, SearchersProvider>();
            services.AddSingleton<IVideoInfoProvider, VideoInfoProvider>();
            services.AddSingleton<ITorrentContentProvider, TorrentContentProvider>();
            services.AddSingleton<IBookmarkedMoviesProvider, BookmarkedMoviesProvider>();
            services.AddSingleton<IBookmarkedSeriesProvider, BookmarkedSeriesProvider>();
            services.AddSingleton<IWatchedMoviesProvider, WatchedMoviesProvider>();
            services.AddSingleton<IWatchedSeriesProvider, WatchedSeriesProvider>();
            services.AddSingleton<IRecommandationsProvider, RecommandationsProvider>();
            services.AddSingleton<IErrorLogsProvider, ErrorLogsProvider>();
            services.AddSingleton<ITorrentAutoDownloader, TorrentAutoDownloader>();
            services.AddSingleton<ICacheProvider<ContentDto>, CacheProvider<ContentDto>>(provider => new CacheProvider<ContentDto>(100));
            services.AddSingleton<ICacheProvider<IEnumerable<LiteContentDto>>, CacheProvider<IEnumerable<LiteContentDto>>>(provider => new CacheProvider<IEnumerable<LiteContentDto>>(50));
            services.AddSingleton<ICacheProvider<IEnumerable<Genre>>, CacheProvider<IEnumerable<Genre>>>(provider => new CacheProvider<IEnumerable<Genre>>(1));
            services.AddSingleton<ICacheProvider<IEnumerable<Platform>>, CacheProvider<IEnumerable<Platform>>>(provider => new CacheProvider<IEnumerable<Platform>>(1));
        }

        public static void AddConverters(this IServiceCollection services)
        {
            services.AddSingleton<ISubtitlesConverter, SubtitlesConverter>();
        }
    }
}
