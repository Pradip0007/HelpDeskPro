using HelpDeskPro.Domain.Common;
using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.Domain.Entities;

public class Ticket : Entity
{
    public const int MaxTitleLength = 200;                      // const: compile-time literal

    // static readonly: computed once at runtime; the state machine lives in ONE place
    private static readonly IReadOnlyDictionary<TicketStatus, TicketStatus[]> AllowedTransitions =
        new Dictionary<TicketStatus, TicketStatus[]>
        {
            [TicketStatus.Open]       = [TicketStatus.InProgress, TicketStatus.Closed],
            [TicketStatus.InProgress] = [TicketStatus.Resolved, TicketStatus.Open],
            [TicketStatus.Resolved]   = [TicketStatus.Closed, TicketStatus.InProgress],
            [TicketStatus.Closed]     = []
        };

    private readonly List<Comment> _comments = new();
    private readonly List<TicketStatusHistory> _history = new();

    private Ticket() { Title = string.Empty; Description = string.Empty; }   // for EF Core

    public Ticket(string title, string? description, TicketPriority priority, Guid createdById)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (title.Length > MaxTitleLength) throw new DomainException($"Title cannot exceed {MaxTitleLength} characters.");
        if (createdById == Guid.Empty) throw new DomainException("CreatedById is required.");

        Title = title.Trim();                                   // strings are immutable: Trim() returns a NEW string
        Description = description?.Trim() ?? string.Empty;      // ?. and ?? in one line
        Priority = priority;
        CreatedById = createdById;
        Status = TicketStatus.Open;
    }

    // Encapsulation: state can be read publicly but changed only through behaviour methods
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; }
    public Guid CreatedById { get; private set; }
    public Guid? AssignedToId { get; private set; }            // Nullable<Guid>
    public DateTime? DueAtUtc { get; private set; }
    public DateTime? ResolvedAtUtc { get; private set; }
    public bool IsDeleted { get; private set; }                // soft delete (Day 11)

    public IReadOnlyCollection<Comment> Comments => _comments;
    public IReadOnlyCollection<TicketStatusHistory> History => _history;

    public void SetDueDate(DateTime dueAtUtc) => DueAtUtc = dueAtUtc;

    public void Assign(Guid agentId)
    {
        if (Status == TicketStatus.Closed) throw new DomainException("A closed ticket cannot be assigned.");
        AssignedToId = agentId;
        if (Status == TicketStatus.Open) ChangeStatus(TicketStatus.InProgress, agentId);
    }

    public void ChangeStatus(TicketStatus newStatus, Guid changedById)
    {
        if (newStatus == Status) return;
        if (!AllowedTransitions[Status].Contains(newStatus))
            throw new InvalidTicketTransitionException(Status, newStatus);

        _history.Add(new TicketStatusHistory(Id, Status, newStatus, changedById));
        Status = newStatus;
        ResolvedAtUtc = newStatus switch
        {
            TicketStatus.Resolved => DateTime.UtcNow,
            TicketStatus.Open or TicketStatus.InProgress => null,   // re-opened
            _ => ResolvedAtUtc
        };
    }

    public Comment AddComment(Guid authorId, string body, bool isInternal = false)
    {
        if (Status == TicketStatus.Closed) throw new DomainException("Cannot comment on a closed ticket.");
        var comment = new Comment(Id, authorId, body, isInternal);
        _comments.Add(comment);
        return comment;
    }

    public void MarkDeleted() => IsDeleted = true;
}