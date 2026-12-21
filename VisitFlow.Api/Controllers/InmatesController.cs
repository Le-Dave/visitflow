using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Data;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]                                   // il faut être connecté
public class InmatesController : ControllerBase
{
    private readonly AppDbContext _db;

    public InmatesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/inmates
    [HttpGet]
    public async Task<ActionResult<List<Inmate>>> GetAll()
    {
        return await _db.Inmates.ToListAsync();
    }
}