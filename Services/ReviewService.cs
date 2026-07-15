// Services/ReviewService.cs
using Movie_Review_API.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<Review>> GetAllReviewsAsync() => await _reviewRepository.GetAllAsync();

        public async Task<Review?> GetByIdAsync(int id) => await _reviewRepository.GetByIdAsync(id);

        public async Task AddAsync(Review review) => await _reviewRepository.AddAsync(review);

        public async Task UpdateAsync(Review review) => await _reviewRepository.UpdateAsync(review);

        public async Task DeleteAsync(int id) => await _reviewRepository.DeleteAsync(id);

        public async Task<List<Review>> GetByMovieIdAsync(int movieId) => await _reviewRepository.GetByMovieIdAsync(movieId);

        public async Task<List<Review>> GetByUserIdAsync(int userId) => await _reviewRepository.GetByUserIdAsync(userId);

        public async Task<Review?> GetByUserAndMovieAsync(int userId, int movieId) => await _reviewRepository.GetByUserAndMovieAsync(userId, movieId);
    }
}