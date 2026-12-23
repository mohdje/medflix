using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebHostStreaming.Providers;
using WebHostStreaming.Models;
using System.Net;
using MedflixAPI.Services.Content.Dtos;
using WebHostStreaming.Helpers;

namespace WebHostStreaming.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        ISearchersProvider searchersProvider;
        IWatchedMoviesProvider watchedMoviesProvider;
        IBookmarkedMoviesProvider bookmarkedMoviesProvider;
        IRecommandationsProvider recommandationsProvider;
        ICacheProvider<ContentDto> mediaDetailsCache;
        ICacheProvider<IEnumerable<LiteContentDto>> moviesListsCache;
        ICacheProvider<IEnumerable<Genre>> genresCache;
        ICacheProvider<IEnumerable<Platform>> platformsCache;
        public MoviesController(
            ISearchersProvider searchersProvider,
            IWatchedMoviesProvider watchedMoviesProvider,
            IBookmarkedMoviesProvider bookmarkedMoviesProvider,
            IRecommandationsProvider recommandationsProvider,
            ICacheProvider<ContentDto> mediaDetailsCache,
            ICacheProvider<IEnumerable<LiteContentDto>> moviesListsCache,
            ICacheProvider<IEnumerable<Genre>> genresCache,
            ICacheProvider<IEnumerable<Platform>> platformsCache)
        {
            this.searchersProvider = searchersProvider;
            this.watchedMoviesProvider = watchedMoviesProvider;
            this.bookmarkedMoviesProvider = bookmarkedMoviesProvider;
            this.recommandationsProvider = recommandationsProvider;
            this.mediaDetailsCache = mediaDetailsCache;
            this.moviesListsCache = moviesListsCache;
            this.genresCache = genresCache;
            this.platformsCache = platformsCache;
        }

        [HttpGet("genres")]
        public async Task<IEnumerable<Genre>> GetMoviesGenres()
        {
            return await genresCache.GetOrAddAsync(
                MediaListsCache.Movies.Genres,
                CacheEntryLifeTime.Long,
                searchersProvider.MovieSearcher.GetMovieGenresAsync);
        }

        [HttpGet("platforms")]
        public async Task<IEnumerable<Platform>> GetMoviesPlatforms()
        {
            return await platformsCache.GetOrAddAsync(
                MediaListsCache.Movies.Platforms,
                CacheEntryLifeTime.Long,
                searchersProvider.MovieSearcher.GetMoviePlatformsAsync);
        }

        [HttpGet("mediasoftoday")]
        public async Task<IEnumerable<LiteContentDto>> GetMoviesOfToday()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.MediaOfToday,
                CacheEntryLifeTime.Medium,
                async () =>
                {
                    var movies = await searchersProvider.MovieSearcher.GetMoviesOfTodayAsync();
                    return movies.Where(m => !string.IsNullOrEmpty(m.LogoImageUrl)).Take(5);
                });
        }

        [HttpGet("netflix")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularNetflixMovies()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Netflix,
                CacheEntryLifeTime.Medium,
                searchersProvider.MovieSearcher.GetPopularNetflixMoviesAsync);
        }

        [HttpGet("disneyplus")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularDisneyPlusMovies()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.DisneyPlus,
                CacheEntryLifeTime.Medium,
                searchersProvider.MovieSearcher.GetPopularDisneyPlusMoviesAsync);
        }

        [HttpGet("amazonprime")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularAmazonPrimeMovies()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.AmazonPrime,
                CacheEntryLifeTime.Medium,
                searchersProvider.MovieSearcher.GetPopularAmazonPrimeMoviesAsync);
        }

        [HttpGet("appletv")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularAppleTvMovies()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.AppleTv,
                CacheEntryLifeTime.Medium,
                searchersProvider.MovieSearcher.GetPopularAppleTvMoviesAsync);
        }

        [HttpGet("popular")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularMovies()
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Popular,
                CacheEntryLifeTime.Medium,
                searchersProvider.MovieSearcher.GetPopularMoviesAsync);
        }

        [HttpGet("similar/{id}")]
        public async Task<IEnumerable<LiteContentDto>> GetSimilarMovies(string id)
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Similar(id),
                CacheEntryLifeTime.Long,
                () => searchersProvider.MovieSearcher.GetSimilarMoviesAsync(id));
        }

        [HttpGet("recommandations")]
        public async Task<IEnumerable<LiteContentDto>> GetRecommandations()
        {
            return await recommandationsProvider.GetMoviesRecommandationsAsync();
        }

        [HttpGet("genre/{genreId}")]
        public async Task<IEnumerable<LiteContentDto>> GetPopularMoviesByGenre(int genreId)
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Genre(genreId),
                CacheEntryLifeTime.Short,
                () => searchersProvider.MovieSearcher.GetPopularMoviesByGenreAsync(genreId));
        }

        [HttpGet("genre/{genreId}/{page}")]
        public async Task<IEnumerable<LiteContentDto>> GetMoviesByGenre(int genreId, int page)
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Genre(genreId, page),
                CacheEntryLifeTime.Medium,
                () => searchersProvider.MovieSearcher.GetMoviesByGenreAsync(genreId, page));
        }

        [HttpGet("platform/{platformId}/{page}")]
        public async Task<IEnumerable<LiteContentDto>> GetMoviesByPlatform(int platformId, int page)
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Platform(platformId, page),
                CacheEntryLifeTime.Medium,
                () => searchersProvider.MovieSearcher.GetMoviesByPlatformAsync(platformId, page));
        }

        [HttpGet("search")]
        public async Task<IEnumerable<LiteContentDto>> SearchMovies([FromQuery(Name = "t")] string text)
        {
            return await moviesListsCache.GetOrAddAsync(
                MediaListsCache.Movies.Search(text),
                CacheEntryLifeTime.Short,
                () => searchersProvider.MovieSearcher.SearchMoviesAsync(text));
        }

        [HttpGet("details/{id}")]
        public async Task<ContentDto> GetMovieDetails(string id)
        {
            return await mediaDetailsCache.GetOrAddAsync(
                MediaListsCache.Movies.Details(id),
                CacheEntryLifeTime.Medium,
                () => searchersProvider.MovieSearcher.GetMovieDetailsAsync(id));
        }

        [HttpGet("watchedmedia")]
        public IEnumerable<WatchedMediaDto> GetWatchedMovies()
        {
            return watchedMoviesProvider.GetWatchedMovies();
        }

        [HttpGet("watchedmedia/{id}")]
        public WatchedMediaDto GetWatchedMovie(int id)
        {
            return watchedMoviesProvider.GetWatchedMovie(id);
        }

        [HttpPut("watchedmedia")]
        public ActionResult SaveWatchedMovie([FromBody] WatchedMediaDto watchedMovie)
        {
            try
            {
                watchedMoviesProvider.SaveWatchedMovie(watchedMovie);
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }

            return StatusCode((int)HttpStatusCode.OK);
        }

        [HttpGet("bookmarks")]
        public IEnumerable<LiteContentDto> GetBookmarkedMovies()
        {
            return bookmarkedMoviesProvider.GetBookmarkedMovies();
        }

        [HttpPut("bookmarks")]
        public IActionResult BookmarkMovie([FromBody] LiteContentDto movieToBookmark)
        {
            try
            {
                bookmarkedMoviesProvider.AddMovieBookmark(movieToBookmark);
            }
            catch (Exception)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError);
            }

            return StatusCode((int)HttpStatusCode.OK);
        }

        [HttpDelete("bookmarks")]
        public IActionResult DeleteBookmarkMovie([FromQuery(Name = "id")] string movieId)
        {
            try
            {
                bookmarkedMoviesProvider.DeleteMovieBookmark(movieId);
            }
            catch (Exception)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError);
            }

            return StatusCode((int)HttpStatusCode.OK);
        }

        [HttpGet("bookmarks/exists")]
        public IActionResult BookmarkExists([FromQuery(Name = "id")] string movieId)
        {
            if (!string.IsNullOrEmpty(movieId))
            {
                return Ok(bookmarkedMoviesProvider.MovieBookmarkExists(movieId));
            }
            else
                return BadRequest();
        }
    }
}
