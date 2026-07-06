using Microsoft.EntityFrameworkCore;
using Movie_Review_API.Models;
using MovieReviewAPI.Data;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly AppDbContext _context;

    public MovieRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Movie>> GetAll()
    {
        return await _context.Movies.ToListAsync();
    }

    public async Task<Movie> GetById(int id)
    {
        return await _context.Movies.FindAsync(id);
    }

    public async Task Add(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
    }
}