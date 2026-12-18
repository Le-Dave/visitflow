namespace VisitFlow.Api.Models;

public class Visitor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool IsApproved { get; set; }
}