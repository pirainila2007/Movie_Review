// Repositories/IReviewRepository.cs
using Movie_Review_API.Models;

namespace MovieReviewAPI.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync();
        Task<Review?> GetByIdAsync(int id);
        Task AddAsync(Review review);
        Task UpdateAsync(Review review);
        Task DeleteAsync(int id);
        Task<List<Review>> GetByMovieIdAsync(int movieId);
        Task<List<Review>> GetByUserIdAsync(int userId);
        Task<Review?> GetByUserAndMovieAsync(int userId, int movieId);
    }
}