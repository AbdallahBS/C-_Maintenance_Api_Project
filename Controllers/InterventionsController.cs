using MaintenanceApi.DTOs;
using MaintenanceApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InterventionsController : ControllerBase
{
    private static readonly List<Intervention> _interventions =
    [
        new Intervention
        {
            Id = 1,
            Equipement = "Serveur principal",
            Description = "Problème de connexion réseau",
            Priorite = "Haute",
            Statut = "En cours",
            DateCreation = DateTime.UtcNow.AddHours(-2)
        },
        new Intervention
        {
            Id = 2,
            Equipement = "Imprimante bureau",
            Description = "Bourrage papier fréquent",
            Priorite = "Moyenne",
            Statut = "En attente",
            DateCreation = DateTime.UtcNow.AddHours(-1)
        }
    ];

    private static int _nextId = 3;
    [HttpGet]
    public ActionResult<IEnumerable<InterventionDto>> GetAll([FromQuery] string? statut)
    {
        var query = _interventions.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(i => i.Statut.Equals(statut, StringComparison.OrdinalIgnoreCase));
        }

        var result = query.Select(MapToDto).ToList();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public ActionResult<InterventionDto> GetById(int id)
    {
        var intervention = _interventions.FirstOrDefault(i => i.Id == id);
        if (intervention is null)
        {
            return NotFound();
        }

        return Ok(MapToDto(intervention));
    }

    [HttpPost]
    public ActionResult<InterventionDto> Create([FromBody] CreateInterventionDto dto)
    {
        var intervention = new Intervention
        {
            Id = _nextId++,
            Equipement = dto.Equipement,
            Description = dto.Description,
            Priorite = dto.Priorite,
            Statut = dto.Statut,
            DateCreation = DateTime.UtcNow
        };

        _interventions.Add(intervention);
        var resultDto = MapToDto(intervention);

        return CreatedAtAction(nameof(GetById), new { id = intervention.Id }, resultDto);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateInterventionDto dto)
    {
        var intervention = _interventions.FirstOrDefault(i => i.Id == id);
        if (intervention is null)
        {
            return NotFound();
        }

        intervention.Equipement = dto.Equipement;
        intervention.Description = dto.Description;
        intervention.Priorite = dto.Priorite;
        intervention.Statut = dto.Statut;

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var intervention = _interventions.FirstOrDefault(i => i.Id == id);
        if (intervention is null)
        {
            return NotFound();
        }

        _interventions.Remove(intervention);
        return NoContent();
    }

    private static InterventionDto MapToDto(Intervention intervention)
    {
        return new InterventionDto
        {
            Id = intervention.Id,
            Equipement = intervention.Equipement,
            Description = intervention.Description,
            Priorite = intervention.Priorite,
            Statut = intervention.Statut,
            DateCreation = intervention.DateCreation
        };
    }
}