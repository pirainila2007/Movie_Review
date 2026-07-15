// Repositories/ReviewRepository.cs
using Microsoft.EntityFrameworkCore;
using Movie_Review_API.Models;
using MovieReviewAPI.Data;
using MovieReviewAPI.Repositories.Interfaces;

namespace MovieReviewAPI.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _context.Reviews
                .Include(x => x.Movie)
                .Include(x => x.User)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _context.Reviews
                .Include(x => x.Movie)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _context.Reviews
                .Include(x => x.User)
                .Where(x => x.MovieId == movieId)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByUserIdAsync(int userId)
        {
            return await _context.Reviews
                .Include(x => x.Movie)
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task<Review?> GetByUserAndMovieAsync(int userId, int movieId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(x => x.UserId == userId && x.MovieId == movieId);
        }
    }
}