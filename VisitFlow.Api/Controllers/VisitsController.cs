using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Data;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]          // → /api/visits
public class VisitsController : ControllerBase
{
    private readonly AppDbContext _db;

    public VisitsController(AppDbContext db)   // injecté par .NET
    {
        _db = db;
    }

    // GET /api/visits
    [HttpGet]
    public async Task<ActionResult<List<Visit>>> GetAll()
    {
        return await _db.Visits.ToListAsync();
    }

    // GET /api/visits/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Visit>> GetById(int id)
    {
        var visit = await _db.Visits.FindAsync(id);
        if (visit is null) return NotFound();          // 404
        return Ok(visit);                              // 200
    }

    // POST /api/visits
    [HttpPost]
    public async Task<ActionResult<Visit>> Create(CreateVisitRequest request)
    {
        var inmateExists = await _db.Inmates.AnyAsync(i => i.Id == request.InmateId);
        var visitorExists = await _db.Visitors.AnyAsync(v => v.Id == request.VisitorId);
        if (!inmateExists || !visitorExists)
            return BadRequest("Détenu ou visiteur introuvable.");   // 400

        var visit = new Visit
        {
            InmateId = request.InmateId,
            VisitorId = request.VisitorId,
            VisitDate = request.VisitDate,
            SlotStart = request.SlotStart,
            Status = VisitStatus.Pending       // c'est le serveur qui décide
        };

        _db.Visits.Add(visit);
        await _db.SaveChangesAsync();          // INSERT INTO Visits ...

        return CreatedAtAction(nameof(GetById), new { id = visit.Id }, visit);   // 201
    }
}