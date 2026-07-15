// Repositories/IMovieRepository.cs
using Movie_Review_API.Models;

namespace MovieReviewAPI.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(Movie movie);
        Task<(List<Movie> Movies, int TotalCount)> GetMoviesPagedAsync(
            int page, int pageSize, string? search, string? sort, double? minRating);
    }
}