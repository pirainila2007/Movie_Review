// DTOs/MovieCreateDto.cs
namespace MovieReviewAPI.DTOs
{
    public class MovieCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
    }
}