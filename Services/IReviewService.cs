// Services/IReviewService.cs
using Movie_Review_API.Models;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IReviewService
    {
        Task<List<Review>> GetAllReviewsAsync();
        Task<Review?> GetByIdAsync(int id);
        Task AddAsync(Review review);
        Task UpdateAsync(Review review);
        Task DeleteAsync(int id);
        Task<List<Review>> GetByMovieIdAsync(int movieId);
        Task<List<Review>> GetByUserIdAsync(int userId);
        Task<Review?> GetByUserAndMovieAsync(int userId, int movieId);
    }
}