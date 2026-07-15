using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movie_Review_API.Models;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;
using AutoMapper;

namespace MovieReviewAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;

        public MoviesController(IMovieService movieService, IMapper mapper)
        {
            _movieService = movieService;
            _mapper = mapper;
        }

        // GET ALL MOVIES
        [HttpGet]
        public async Task<IActionResult> GetMovies()
        {
            var movies = await _movieService.GetAllMovies();

            var result = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                Rating = m.Rating
            });

            return Ok(result);
        }

        // GET MOVIE BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id)
        {
            var movie = await _movieService.GetMovie(id);

            if (movie == null)
                return NotFound();

            var result = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                Rating = movie.Rating
            };

            return Ok(result);
        }

        // ADD MOVIE
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddMovie(MovieCreateDto dto)
        {
            var movie = _mapper.Map<Movie>(dto);

            await _movieService.AddMovie(movie);

            return Ok(new { message = "Movie Added Successfully" });
        }

        // UPDATE MOVIE
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(int id, MovieCreateDto dto)
        {
            var movie = await _movieService.GetMovie(id);

            if (movie == null)
                return NotFound();

            movie.Title = dto.Title;
            movie.Description = dto.Description;
            movie.Rating = dto.Rating;

            await _movieService.UpdateMovie(movie);

            return Ok(new { message = "Movie Updated Successfully" });
        }

        // DELETE MOVIE
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _movieService.GetMovie(id);

            if (movie == null)
                return NotFound();

            await _movieService.DeleteMovie(id);

            return Ok(new { message = "Movie Deleted Successfully" });
        }

        // GET: api/movies/paged?page=1&pageSize=5&search=
        [HttpGet("paged")]
        public async Task<IActionResult> GetMoviesPaged(
            int page = 1,
            int pageSize = 5,
            string? search = null,
            string? sort = null,
            double? minRating = null)
        {
            var result = await _movieService.GetMoviesPagedAsync(
                page, pageSize, search, sort, minRating);

            return Ok(result);
        }
    }
}