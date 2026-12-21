namespace VisitFlow.Api.Models;

public record CreateVisitRequest(int InmateId, DateOnly VisitDate, TimeOnly SlotStart);