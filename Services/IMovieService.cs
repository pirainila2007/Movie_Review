// Services/IMovieService.cs
using Movie_Review_API.Models;
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllMovies();
        Task<Movie?> GetMovie(int id);
        Task AddMovie(Movie movie);
        Task UpdateMovie(Movie movie);
        Task DeleteMovie(int id);
        Task<MoviePaginationDto> GetMoviesPagedAsync(
            int page, int pageSize, string? search, string? sort, double? minRating);
        Task GetMoviesPagedAsync(int page, int pageSize, string? search);
    }
}