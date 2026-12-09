using HelpDeskPro.Domain.Common;

namespace HelpDeskPro.Domain.Entities;

public class Comment : Entity
{
    private Comment() { Body = string.Empty; }   // parameterless ctor for EF Core (Day 10)

    public Comment(Guid ticketId, Guid authorId, string body, bool isInternal)
    {
        if (string.IsNullOrWhiteSpace(body)) throw new DomainException("Comment body is required.");
        TicketId = ticketId;
        AuthorId = authorId;
        Body = body.Trim();
        IsInternal = isInternal;
    }

    public Guid TicketId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Body { get; private set; }
    public bool IsInternal { get; private set; }   // internal notes are hidden from customers
}