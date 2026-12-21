using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Destinations;

[ApiController]
[Authorize]
[Route("api/destinations")]
public class DestinationsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await db.Destinations.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var destination = await db.Destinations.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        return destination is null
            ? NotFound(new { message = "Destino no encontrado" })
            : Ok(destination);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDestinationRequest request)
    {
        var validationError = Validate(request.Name, request.Country, request.Description, request.PricePerPerson, request.DurationDays);
        if (validationError is not null)
            return BadRequest(new { message = validationError });

        var destination = new Destination
        {
            Name = request.Name.Trim(),
            Country = request.Country.Trim(),
            Description = request.Description.Trim(),
            PricePerPerson = Math.Round(request.PricePerPerson, 2),
            DurationDays = request.DurationDays
        };

        db.Destinations.Add(destination);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = destination.Id }, destination);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDestinationRequest request)
    {
        var validationError = Validate(request.Name, request.Country, request.Description, request.PricePerPerson, request.DurationDays);
        if (validationError is not null)
            return BadRequest(new { message = validationError });

        var destination = await db.Destinations.FindAsync(id);
        if (destination is null)
            return NotFound(new { message = "Destino no encontrado" });

        destination.Name = request.Name.Trim();
        destination.Country = request.Country.Trim();
        destination.Description = request.Description.Trim();
        destination.PricePerPerson = Math.Round(request.PricePerPerson, 2);
        destination.DurationDays = request.DurationDays;

        await db.SaveChangesAsync();
        return Ok(destination);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var destination = await db.Destinations.FindAsync(id);
        if (destination is null)
            return NotFound(new { message = "Destino no encontrado" });

        var hasReservations = await db.Reservations.AnyAsync(r => r.DestinationId == id);
        if (hasReservations)
            return Conflict(new { message = "No se puede eliminar este destino porque tiene reservas asociadas." });

        db.Destinations.Remove(destination);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static string? Validate(string? name, string? country, string? description, decimal pricePerPerson, int durationDays)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            return "El nombre del destino debe tener al menos 2 caracteres.";
        if (string.IsNullOrWhiteSpace(country) || country.Trim().Length < 2)
            return "El país debe tener al menos 2 caracteres.";
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 10)
            return "La descripción debe tener al menos 10 caracteres.";
        if (pricePerPerson <= 0 || pricePerPerson > 100000m)
            return "El precio por persona debe ser mayor que 0 y menor o igual a 100,000.";
        if (durationDays is < 1 or > 365)
            return "La duración debe estar entre 1 y 365 días.";
        return null;
    }
}
