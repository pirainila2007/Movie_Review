// DTOs/ReviewDto.cs
namespace MovieReviewAPI.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}