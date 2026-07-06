using Movie_Review_API.Models;

namespace MovieReviewAPI.Repositories.Interfaces;

public interface IMovieRepository
{
    Task<List<Movie>> GetAll();
    Task<Movie> GetById(int id);
    Task Add(Movie movie);
}