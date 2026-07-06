using Movie_Review_API.Models;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _repo;

    public MovieService(IMovieRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Movie>> GetAllMovies()
    {
        return _repo.GetAll();
    }

    public Task<Movie> GetMovie(int id)
    {
        return _repo.GetById(id);
    }

    public Task AddMovie(Movie movie)
    {
        return _repo.Add(movie);
    }
}