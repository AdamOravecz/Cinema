using Microsoft.AspNetCore.Mvc;
using cinema_cinema_backend.Models;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class FilmTypesController : ControllerBase
{
    private readonly cinemadbContext _context;

    public FilmTypesController(cinemadbContext context)
    {
        _context = context;
    }

    [HttpGet("feladat11")]
    public IActionResult GetFilmTypesWithMovies()
    {
        try
        {
            var types = _context.FilmTypes
                .Include(t => t.Movies)
                .ToList();

            return Ok(types);
        }
        catch
        {
            return BadRequest(new { message = "Hiba történt a film típusok lekérdezése során!" });
        }
    }
}

