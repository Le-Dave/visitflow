namespace VisitFlow.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";     // "Visitor" ou "Officer"

    public int? VisitorId { get; set; }        // ← null pour un agent
    public Visitor? Visitor { get; set; }      // ← navigation
}