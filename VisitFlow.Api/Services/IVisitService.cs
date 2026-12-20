using VisitFlow.Api.Models;

namespace VisitFlow.Api.Services;

public interface IVisitService
{
    Task<(Visit? Visit, string? Error)> CreateAsync(CreateVisitRequest request);
}