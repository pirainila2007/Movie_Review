// Services/MovieService.cs
using Movie_Review_API.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repo;

        public MovieService(IMovieRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Movie>> GetAllMovies()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Movie?> GetMovie(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task AddMovie(Movie movie)
        {
            await _repo.AddAsync(movie);
        }

        public async Task UpdateMovie(Movie movie)
        {
            await _repo.UpdateAsync(movie);
        }

        public async Task DeleteMovie(int id)
        {
            var movie = await _repo.GetByIdAsync(id);

            if (movie != null)
                await _repo.DeleteAsync(movie);
        }

        public async Task<MoviePaginationDto> GetMoviesPagedAsync(
            int page, int pageSize, string? search, string? sort, double? minRating)
        {
            var result = await _repo.GetMoviesPagedAsync(page, pageSize, search, sort, minRating);

            return new MoviePaginationDto
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = result.TotalCount,
                Movies = result.Movies.Select(movie => new MovieDto
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Description = movie.Description,
                    Rating = movie.Rating
                }).ToList()
            };
        }

        public Task GetMoviesPagedAsync(int page, int pageSize, string? search)
        {
            throw new NotImplementedException();
        }
    }
}