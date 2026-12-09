using HelpDeskPro.Domain.Entities;
using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.UnitTests;

public static class TestData
{
    public static Ticket NewTicket(TicketPriority priority = TicketPriority.Medium, string title = "Printer is broken")
        => new(title, "It prints blank pages", priority, Guid.NewGuid());
}