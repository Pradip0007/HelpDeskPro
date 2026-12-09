using HelpDeskPro.Domain.Common;
using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.Domain.Entities;

/// <summary>Append-only log of status changes (used for LAG / gaps-and-islands SQL on Day 14).</summary>
public class TicketStatusHistory : Entity
{
    private TicketStatusHistory() { }

    public TicketStatusHistory(Guid ticketId, TicketStatus from, TicketStatus to, Guid changedById)
    {
        TicketId = ticketId;
        FromStatus = from;
        ToStatus = to;
        ChangedById = changedById;
        ChangedAtUtc = DateTime.UtcNow;
    }

    public Guid TicketId { get; private set; }
    public TicketStatus FromStatus { get; private set; }
    public TicketStatus ToStatus { get; private set; }
    public Guid ChangedById { get; private set; }
    public DateTime ChangedAtUtc { get; private set; }
}