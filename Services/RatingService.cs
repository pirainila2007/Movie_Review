// Services/RatingService.cs
using Movie_Review_API.Models;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IMovieRepository _movieRepository;

        public RatingService(IRatingRepository ratingRepository, IMovieRepository movieRepository)
        {
            _ratingRepository = ratingRepository;
            _movieRepository = movieRepository;
        }

        public async Task<RatingResponseDto> RateMovieAsync(int movieId, int userId, RatingRequestDto dto)
        {
            if (dto.Score < 1 || dto.Score > 10)
                throw new Exception("Score must be between 1 and 10");

            var movie = await _movieRepository.GetByIdAsync(movieId);
            if (movie == null)
                throw new Exception("Movie not found");

            var existingRating = await _ratingRepository.GetByUserAndMovieAsync(userId, movieId);

            if (existingRating != null)
            {
                existingRating.Score = dto.Score;
                existingRating.CreatedAt = DateTime.UtcNow;
                await _ratingRepository.UpdateAsync(existingRating);
            }
            else
            {
                var rating = new Rating
                {
                    UserId = userId,
                    MovieId = movieId,
                    Score = dto.Score,
                    CreatedAt = DateTime.UtcNow
                };
                await _ratingRepository.AddAsync(rating);
            }

            var average = await _ratingRepository.GetAverageRatingAsync(movieId);
            movie.Rating = average;
            await _movieRepository.UpdateAsync(movie);

            return new RatingResponseDto
            {
                MovieId = movieId,
                UserId = userId,
                Score = dto.Score,
                AverageRating = average
            };
        }
    }
}