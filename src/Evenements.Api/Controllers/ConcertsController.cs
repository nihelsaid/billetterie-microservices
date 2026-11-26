using Evenements.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Evenements.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // adresse : /api/concerts
public class ConcertsController : ControllerBase
{
    // Liste en mémoire (temporaire, avant la base de données)
    private static readonly List<Concert> _concerts = new()
    {
        new Concert { Id = 1, Nom = "Stromae", Salle = "Accor Arena",
                      Date = new DateTime(2027, 3, 15, 20, 0, 0), NombreDePlaces = 500, Prix = 59.90m }
    };

    // GET /api/concerts → liste de tous les concerts
    [HttpGet]
    public ActionResult<List<Concert>> GetAll() => _concerts;

    // GET /api/concerts/1 → un concert précis
    [HttpGet("{id}")]
    public ActionResult<Concert> GetById(int id)
    {
        var concert = _concerts.FirstOrDefault(c => c.Id == id);
        return concert is null ? NotFound() : concert;
    }

    // POST /api/concerts → ajouter un concert
    [HttpPost]
    public ActionResult<Concert> Create(Concert concert)
    {
        concert.Id = _concerts.Count == 0 ? 1 : _concerts.Max(c => c.Id) + 1;
        _concerts.Add(concert);
        return CreatedAtAction(nameof(GetById), new { id = concert.Id }, concert);
    }
}