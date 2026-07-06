using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Review_API.Models;
using MovieReviewAPI.Data;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Services.Interfaces;


namespace MovieReviewAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MoviesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Movies.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Add(MovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Description = dto.Description,
            Rating = dto.Rating
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return Ok(movie);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound("Movie not found");

        return Ok(movie);
    }
}