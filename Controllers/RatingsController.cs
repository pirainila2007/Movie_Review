using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;
using System.Security.Claims;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/movies/{movieId}/ratings")]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> RateMovie(int movieId, RatingRequestDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return Unauthorized();

            try
            {
                var result = await _ratingService.RateMovieAsync(movieId, int.Parse(userIdClaim), dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}