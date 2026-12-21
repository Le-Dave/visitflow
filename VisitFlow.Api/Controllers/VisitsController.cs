using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Data;
using VisitFlow.Api.Models;
using VisitFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace VisitFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]          // → /api/visits
[Authorize]                          // ← toute la classe exige un token
public class VisitsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IVisitService _visitService;
    private readonly IAuditService _auditService;

    public VisitsController(AppDbContext db, IVisitService visitService, IAuditService auditService)
    {
        _db = db;
        _visitService = visitService;
        _auditService = auditService;
    }

    // GET /api/visits
    [HttpGet]
    [Authorize(Roles = "Officer")]       // ← seul un agent voit toutes les visites
    public async Task<ActionResult<List<Visit>>> GetAll()
    {
        return await _db.Visits
            .Include(v => v.Inmate)
            .Include(v => v.Visitor)
            .OrderBy(v => v.VisitDate)
            .ThenBy(v => v.SlotStart)
            .ToListAsync();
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
    [Authorize(Roles = "Visitor")]
    public async Task<ActionResult<Visit>> Create(CreateVisitRequest request)
    {
        var visitorClaim = User.FindFirstValue("visitorId");
        if (visitorClaim is null)
            return Forbid();

        var (visit, error) = await _visitService.CreateAsync(request, int.Parse(visitorClaim));
        if (error is not null)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetById), new { id = visit!.Id }, visit);
    }

    // PATCH /api/visits/2/approve
    [HttpPatch("{id}/approve")]
    [Authorize(Roles = "Officer")]           // ← idem pour approuver
    public Task<ActionResult<Visit>> Approve(int id) => ChangeStatus(id, VisitStatus.Approved);

    // PATCH /api/visits/2/reject
    [HttpPatch("{id}/reject")]
    [Authorize(Roles = "Officer")]           // ← et pour refuser
    public Task<ActionResult<Visit>> Reject(int id) => ChangeStatus(id, VisitStatus.Rejected);

    private async Task<ActionResult<Visit>> ChangeStatus(int id, VisitStatus newStatus)
    {
        var (visit, error) = await _visitService.ChangeStatusAsync(id, newStatus);
        if (error is not null) return BadRequest(error);
        if (visit is null) return NotFound();

        // L'identité de l'agent vient du token, pas du client
        await _auditService.LogAsync(new AuditLog
        {
            Action = newStatus == VisitStatus.Approved ? "VisitApproved" : "VisitRejected",
            VisitId = visit.Id,
            OfficerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            OfficerEmail = User.FindFirstValue(ClaimTypes.Email) ?? "",
            Timestamp = DateTime.UtcNow
        });

        return Ok(visit);
    }

    // GET /api/visits/4/audit
    [HttpGet("{id}/audit")]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<List<AuditLog>>> GetAudit(int id)
    {
        return await _auditService.GetByVisitAsync(id);
    }
}