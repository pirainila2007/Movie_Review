// DTOs/ReviewResponseDto.cs
namespace MovieReviewAPI.DTOs
{
    public class ReviewResponseDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string MovieTitle { get; set; } = string.Empty;
    }
}