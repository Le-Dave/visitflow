namespace VisitFlow.Api.Models;

public class Inmate
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string InmateNumber { get; set; } = "";

    public int PrisonId { get; set; }
    public Prison? Prison { get; set; }
}