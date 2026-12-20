using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Data;
using VisitFlow.Api.Models;
using VisitFlow.Api.Services;

namespace VisitFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]          // → /api/visits
public class VisitsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IVisitService _visitService;

    public VisitsController(AppDbContext db, IVisitService visitService)
    {
        _db = db;
        _visitService = visitService;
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
        var (visit, error) = await _visitService.CreateAsync(request);
        if (error is not null)
            return BadRequest(error);                                         // 400

        return CreatedAtAction(nameof(GetById), new { id = visit!.Id }, visit); // 201
    }
}