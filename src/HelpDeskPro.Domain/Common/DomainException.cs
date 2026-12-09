using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.Domain.Common;

/// <summary>Base type for every business-rule violation raised by the domain.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public sealed class InvalidTicketTransitionException : DomainException
{
    public TicketStatus From { get; }
    public TicketStatus To { get; }

    public InvalidTicketTransitionException(TicketStatus from, TicketStatus to)
        : base($"Cannot move ticket from {from} to {to}.")
    {
        From = from;
        To = to;
    }
}