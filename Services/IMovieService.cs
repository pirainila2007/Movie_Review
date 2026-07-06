using Movie_Review_API.Models;

namespace MovieReviewAPI.Services.Interfaces;

public interface IMovieService
{
    Task<List<Movie>> GetAllMovies();
    Task<Movie> GetMovie(int id);
    Task AddMovie(Movie movie);
}