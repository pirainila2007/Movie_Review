// Repositories/IRatingRepository.cs
using Movie_Review_API.Models;

namespace MovieReviewAPI.Repositories.Interfaces
{
    public interface IRatingRepository
    {
        Task<Rating?> GetByUserAndMovieAsync(int userId, int movieId);
        Task AddAsync(Rating rating);
        Task UpdateAsync(Rating rating);
        Task<double> GetAverageRatingAsync(int movieId);
    }
}