// Repositories/MovieRepository.cs
using Microsoft.EntityFrameworkCore;
using Movie_Review_API.Models;
using MovieReviewAPI.Data;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task AddAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Movie movie)
        {
            _context.Movies.Update(movie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Movie movie)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Movie> Movies, int TotalCount)> GetMoviesPagedAsync(
            int page, int pageSize, string? search, string? sort, double? minRating)
        {
            var query = _context.Movies.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(m => m.Title.Contains(search));

            if (minRating.HasValue)
                query = query.Where(m => m.Rating >= minRating.Value);

            switch (sort?.ToLower())
            {
                case "rating_desc":
                    query = query.OrderByDescending(m => m.Rating);
                    break;
                case "rating_asc":
                    query = query.OrderBy(m => m.Rating);
                    break;
                case "latest":
                    query = query.OrderByDescending(m => m.Id);
                    break;
                default:
                    query = query.OrderBy(m => m.Id);
                    break;
            }

            var totalCount = await query.CountAsync();

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (movies, totalCount);
        }
    }
}