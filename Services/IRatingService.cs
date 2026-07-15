// Services/IRatingService.cs
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IRatingService
    {
        Task<RatingResponseDto> RateMovieAsync(int movieId, int userId, RatingRequestDto dto);
    }
}