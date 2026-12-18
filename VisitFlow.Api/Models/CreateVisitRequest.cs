namespace VisitFlow.Api.Models;

public record CreateVisitRequest(int InmateId, int VisitorId, DateOnly VisitDate, TimeOnly SlotStart);