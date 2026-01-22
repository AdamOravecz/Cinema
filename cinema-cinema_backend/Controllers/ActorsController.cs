using Microsoft.AspNetCore.Mvc;
using cinema_cinema_backend.Models;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly cinemadbContext _context;

    public ActorsController(cinemadbContext context)
    {
        _context = context;
    }

    [HttpGet("feladat9/{name}")]
    public IActionResult GetActorWithMovies(string name)
    {
        var actor = _context.Actors
            .Include(a => a.Movies)
            .FirstOrDefault(a => a.Name == name);

        if (actor == null)
            return NotFound(new { message = "Nincs ilyen színész az adatbázisban!" });

        return Ok(actor);
    }

    [HttpGet("feladat12")]
    public IActionResult GetActorCount()
    {
        try
        {
            int count = _context.Actors.Count();
            return Ok(new { actorsCount = count });
        }
        catch
        {
            return BadRequest(new { message = "Hiba történt a lekérdezés során!" });
        }
    }
}
