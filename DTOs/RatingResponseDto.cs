// DTOs/RatingResponseDto.cs
namespace MovieReviewAPI.DTOs
{
    public class RatingResponseDto
    {
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
        public double AverageRating { get; set; }
    }
}