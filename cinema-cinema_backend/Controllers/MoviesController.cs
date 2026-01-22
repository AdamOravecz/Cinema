using Microsoft.AspNetCore.Mvc;
using cinema_cinema_backend.Models;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly cinemadbContext _context;
    private readonly string UID = "FKB3F4FEA09CE43C";

    public MoviesController(cinemadbContext context)
    {
        _context = context;
    }

    [HttpGet("feladat10")]
    public IActionResult GetAllMovies()
    {
        try
        {
            var movies = _context.Movies.ToList();
            return Ok(movies);
        }
        catch
        {
            return BadRequest(new { message = "Hiba történt a filmek lekérdezése során!" });
        }
    }

    [HttpPost("feladat13")]
    public IActionResult AddMovie([FromQuery] string uid, [FromBody] Movie movie)
    {
        if (uid != UID)
            return Unauthorized(new { message = "Nincs jogosultsága új film felvételéhez!" });

        try
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();

            return StatusCode(201, new { message = "Film hozzáadása sikeresen megtörtént." });
        }
        catch
        {
            return BadRequest(new { message = "Hiba történt a film rögzítése során!" });
        }
    }
}
