namespace VisitFlow.Api.Models;

public class Prison
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int MaxVisitsPerDay { get; set; }

    public List<Inmate> Inmates { get; set; } = new();
}