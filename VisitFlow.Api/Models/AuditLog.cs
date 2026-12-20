using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VisitFlow.Api.Models;

public class AuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }          // MongoDB génère l'identifiant

    public string Action { get; set; } = "";  // "VisitApproved" ou "VisitRejected"
    public int VisitId { get; set; }
    public int OfficerId { get; set; }
    public string OfficerEmail { get; set; } = "";
    public DateTime Timestamp { get; set; }
}