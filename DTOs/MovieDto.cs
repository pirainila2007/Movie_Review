// DTOs/MovieDto.cs
namespace MovieReviewAPI.DTOs;

public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public double Rating { get; set; }
}