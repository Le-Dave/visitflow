using VisitFlow.Api.Models;

namespace VisitFlow.Api.Services;

public interface IAuditService
{
    Task LogAsync(AuditLog log);
    Task<List<AuditLog>> GetByVisitAsync(int visitId);
}