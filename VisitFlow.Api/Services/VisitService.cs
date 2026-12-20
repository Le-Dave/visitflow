using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Data;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Services;

public class VisitService : IVisitService
{
    private readonly AppDbContext _db;

    public VisitService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(Visit? Visit, string? Error)> CreateAsync(CreateVisitRequest request)
    {
        // Règle 1 : le détenu (avec sa prison) et le visiteur existent
        var inmate = await _db.Inmates
            .Include(i => i.Prison)
            .FirstOrDefaultAsync(i => i.Id == request.InmateId);
        var visitor = await _db.Visitors.FindAsync(request.VisitorId);
        if (inmate is null || visitor is null)
            return (null, "Détenu ou visiteur introuvable.");

        // Règle 2 : le visiteur est approuvé
        if (!visitor.IsApproved)
            return (null, "Ce visiteur n'est pas encore approuvé.");

        // Règle 3 : pas de visite dans le passé
        if (request.VisitDate < DateOnly.FromDateTime(DateTime.Today))
            return (null, "La date de visite est déjà passée.");

        // Règle 4 : le créneau est libre pour ce détenu
        var slotTaken = await _db.Visits.AnyAsync(v =>
            v.InmateId == request.InmateId &&
            v.VisitDate == request.VisitDate &&
            v.SlotStart == request.SlotStart &&
            v.Status != VisitStatus.Rejected);
        if (slotTaken)
            return (null, "Ce créneau est déjà réservé pour ce détenu.");

        // Règle 5 : le quota journalier de la prison
        var visitsThatDay = await _db.Visits.CountAsync(v =>
            v.Inmate!.PrisonId == inmate.PrisonId &&
            v.VisitDate == request.VisitDate &&
            v.Status != VisitStatus.Rejected);
        if (visitsThatDay >= inmate.Prison!.MaxVisitsPerDay)
            return (null, "Quota de visites atteint pour cette date.");

        // Toutes les règles passent : on enregistre
        var visit = new Visit
        {
            InmateId = request.InmateId,
            VisitorId = request.VisitorId,
            VisitDate = request.VisitDate,
            SlotStart = request.SlotStart,
            Status = VisitStatus.Pending
        };

        _db.Visits.Add(visit);
        await _db.SaveChangesAsync();
        return (visit, null);
    }

    public async Task<(Visit? Visit, string? Error)> ChangeStatusAsync(int id, VisitStatus newStatus)
    {
        var visit = await _db.Visits.FindAsync(id);
        if (visit is null)
            return (null, null);          // ni visite ni erreur = introuvable → 404

        if (visit.Status != VisitStatus.Pending)
            return (null, $"Cette visite a déjà le statut {visit.Status}.");

        visit.Status = newStatus;
        await _db.SaveChangesAsync();     // UPDATE Visits SET Status = ... WHERE Id = ...
        return (visit, null);
    }
}