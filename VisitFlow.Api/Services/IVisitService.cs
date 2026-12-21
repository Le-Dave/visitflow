using VisitFlow.Api.Models;

namespace VisitFlow.Api.Services;

public interface IVisitService
{
    Task<(Visit? Visit, string? Error)> CreateAsync(CreateVisitRequest request, int visitorId);

    Task<(Visit? Visit, string? Error)> ChangeStatusAsync(int id, VisitStatus newStatus);
}