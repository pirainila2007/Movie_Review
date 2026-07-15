using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movie_Review_API.Models;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services;
using MovieReviewAPI.Services.Interfaces;
using System.Security.Claims;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IUserService _userService;

        public ReviewsController(
            IReviewService reviewService,
            IUserService userService)
        {
            _reviewService = reviewService;
            _userService = userService;
        }

        // GET: api/reviews
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();

            var result = reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                Content = r.Content,
                MovieId = r.MovieId,
                MovieTitle = r.Movie.Title,
                UserId = r.UserId,
                UserName = r.User.FullName
            });

            return Ok(result);
        }

        // GET: api/reviews/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound();

            var result = new ReviewDto
            {
                Id = review.Id,
                Content = review.Content,
                MovieId = review.MovieId,
                MovieTitle = review.Movie.Title,
                UserId = review.UserId,
                UserName = review.User.FullName
            };

            return Ok(result);
        }

        // POST: api/reviews
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(ReviewCreateDto dto)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
                return Unauthorized();

            var user = await _userService.GetByEmailAsync(email);

            if (user == null)
                return Unauthorized();

            // Rule: one user can review one movie only once
            var existing = await _reviewService.GetByUserAndMovieAsync(user.Id, dto.MovieId);
            if (existing != null)
                return BadRequest(new { message = "You have already reviewed this movie" });

            var review = new Review
            {
                Content = dto.Content,
                MovieId = dto.MovieId,
                UserId = user.Id
            };

            await _reviewService.AddAsync(review);

            return Ok(new { message = "Review Added" });
        }

        // DELETE: api/reviews/1
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            if (review.UserId != int.Parse(userId))
                return Forbid();

            await _reviewService.DeleteAsync(id);

            return Ok(new { message = "Review deleted successfully" });
        }

        // GET: api/movies/5/reviews (public)
        [AllowAnonymous]
        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<IActionResult> GetByMovie(int movieId)
        {
            var reviews = await _reviewService.GetByMovieIdAsync(movieId);

            var result = reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                Content = r.Content,
                MovieId = r.MovieId,
                MovieTitle = r.Movie?.Title,
                UserId = r.UserId,
                UserName = r.User?.FullName
            });

            return Ok(result);
        }

        // GET: api/users/me/reviews (JWT required)
        [Authorize]
        [HttpGet("/api/users/me/reviews")]
        public async Task<IActionResult> GetMyReviews()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var reviews = await _reviewService.GetByUserIdAsync(int.Parse(userId));

            var result = reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                Content = r.Content,
                MovieId = r.MovieId,
                MovieTitle = r.Movie?.Title,
                UserId = r.UserId,
                UserName = r.User?.FullName
            });

            return Ok(result);
        }

        // PATCH: api/reviews/5 (JWT required, owner only)
        [Authorize]
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, UpdateReviewRequestDto dto)
        {
            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            if (review.UserId != int.Parse(userId))
                return Forbid();

            if (!string.IsNullOrWhiteSpace(dto.Content))
                review.Content = dto.Content;

            await _reviewService.UpdateAsync(review);

            return Ok(new { message = "Review updated successfully" });
        }
    }
}