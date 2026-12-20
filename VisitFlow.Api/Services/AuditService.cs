using MongoDB.Driver;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Services;

public class AuditService : IAuditService
{
    private readonly IMongoCollection<AuditLog> _logs;

    public AuditService(IMongoClient client, IConfiguration config)
    {
        var database = client.GetDatabase(config["MongoDb:Database"]);
        _logs = database.GetCollection<AuditLog>("auditLogs");
    }

    public Task LogAsync(AuditLog log) => _logs.InsertOneAsync(log);

    public Task<List<AuditLog>> GetByVisitAsync(int visitId) =>
        _logs.Find(l => l.VisitId == visitId)
             .SortByDescending(l => l.Timestamp)
             .ToListAsync();
}