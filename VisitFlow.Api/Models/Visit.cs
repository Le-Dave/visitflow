namespace VisitFlow.Api.Models;

public class Visit
{
    public int Id { get; set; }

    public int InmateId { get; set; }
    public Inmate? Inmate { get; set; }

    public int VisitorId { get; set; }
    public Visitor? Visitor { get; set; }

    public DateOnly VisitDate { get; set; }
    public TimeOnly SlotStart { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Pending;
}