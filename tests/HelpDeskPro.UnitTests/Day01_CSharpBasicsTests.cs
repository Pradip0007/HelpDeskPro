using System.Text;
using HelpDeskPro.Domain.Common;
using HelpDeskPro.Domain.Entities;
using HelpDeskPro.Domain.Enums;

namespace HelpDeskPro.UnitTests;

public class Day01_CSharpBasicsTests
{
    private struct PointStruct { public int X; }
    private class PointClass { public int X; }

    [Fact]
    public void Struct_is_copied_on_assignment()
    {
        var a = new PointStruct { X = 1 };
        var b = a;          // copy
        b.X = 99;
        Assert.Equal(1, a.X);
    }

    [Fact]
    public void Class_is_shared_on_assignment()
    {
        var a = new PointClass { X = 1 };
        var b = a;          // same object
        b.X = 99;
        Assert.Equal(99, a.X);
    }

    [Fact]
    public void Boxing_copies_the_value()
    {
        int i = 5;
        object boxed = i;   // boxing: heap allocation
        i = 10;
        Assert.Equal(5, (int)boxed);                                   // unboxing must use the EXACT type
        Assert.Throws<InvalidCastException>(() => { var _ = (long)boxed; });
    }

    [Fact]
    public void Strings_are_immutable_StringBuilder_is_not()
    {
        var s = "abc";
        var t = s;
        s += "d";           // creates a new string
        Assert.Equal("abc", t);

        var sb = new StringBuilder("abc");
        sb.Append('d').Append("ef");   // mutates the same buffer
        Assert.Equal("abcdef", sb.ToString());
    }

    private static void Increment(ref int n) => n++;
    private static bool TryReadNumber(string text, out int number) => int.TryParse(text, out number);
    private readonly record struct Big(long A, long B, long C, long D);
    private static long Sum(in Big big) => big.A + big.B + big.C + big.D;   // 'in' avoids copying 32 bytes

    [Fact]
    public void Ref_out_in_examples()
    {
        int n = 1;
        Increment(ref n);
        Assert.Equal(2, n);

        Assert.True(TryReadNumber("42", out var parsed));
        Assert.Equal(42, parsed);

        Assert.Equal(10, Sum(new Big(1, 2, 3, 4)));
    }

    [Fact]
    public void Null_operators()
    {
        string? name = null;
        Assert.Null(name?.Length);                 // ?. short-circuits
        Assert.Equal("n/a", name ?? "n/a");        // ?? fallback
        name ??= "set";                            // ??= assigns only when null
        Assert.Equal("set", name);

        int? maybe = null;                         // Nullable<int>
        Assert.False(maybe.HasValue);
        Assert.Equal(0, maybe.GetValueOrDefault());
    }

    [Fact]
    public void Finally_always_runs_and_custom_exceptions_carry_data()
    {
        var log = new List<string>();
        try
        {
            log.Add("try");
            throw new InvalidTicketTransitionException(TicketStatus.Open, TicketStatus.Resolved);
        }
        catch (InvalidTicketTransitionException ex) when (ex.From == TicketStatus.Open)   // exception filter
        {
            log.Add("catch " + ex.To);
        }
        finally
        {
            log.Add("finally");
        }
        Assert.Equal(new[] { "try", "catch Resolved", "finally" }, log);
    }
}

public class Day01_TicketDomainTests
{
    [Fact]
    public void New_ticket_is_open_and_trims_title()
    {
        var t = new Ticket("  Login broken  ", null, TicketPriority.High, Guid.NewGuid());
        Assert.Equal("Login broken", t.Title);
        Assert.Equal(TicketStatus.Open, t.Status);
        Assert.Equal(string.Empty, t.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_title_is_rejected(string title)
        => Assert.Throws<DomainException>(() => new Ticket(title, "x", TicketPriority.Low, Guid.NewGuid()));

    [Fact]
    public void Valid_transition_is_recorded_in_history()
    {
        var agent = Guid.NewGuid();
        var t = TestData.NewTicket();
        t.ChangeStatus(TicketStatus.InProgress, agent);
        t.ChangeStatus(TicketStatus.Resolved, agent);

        Assert.Equal(TicketStatus.Resolved, t.Status);
        Assert.NotNull(t.ResolvedAtUtc);
        Assert.Equal(2, t.History.Count);
    }

    [Fact]
    public void Invalid_transition_throws_custom_exception()
    {
        var t = TestData.NewTicket();
        var ex = Assert.Throws<InvalidTicketTransitionException>(() => t.ChangeStatus(TicketStatus.Resolved, Guid.NewGuid()));
        Assert.Equal(TicketStatus.Open, ex.From);
        Assert.Equal(TicketStatus.Resolved, ex.To);
    }

    [Fact]
    public void Assigning_an_open_ticket_moves_it_to_InProgress()
    {
        var t = TestData.NewTicket();
        var agent = Guid.NewGuid();
        t.Assign(agent);
        Assert.Equal(agent, t.AssignedToId);
        Assert.Equal(TicketStatus.InProgress, t.Status);
    }

    [Fact]
    public void Closed_ticket_rejects_comments()
    {
        var t = TestData.NewTicket();
        t.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());
        Assert.Throws<DomainException>(() => t.AddComment(Guid.NewGuid(), "hello"));
    }
}