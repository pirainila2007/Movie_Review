// DTOs/MoviePaginationDto.cs
namespace MovieReviewAPI.DTOs
{
    public class MoviePaginationDto
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public List<MovieDto> Movies { get; set; }
    }
}