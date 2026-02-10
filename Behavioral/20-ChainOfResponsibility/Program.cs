// =============================================================
// CHAIN OF RESPONSIBILITY — Support Ticket Handler
// =============================================================
// Scenario: Student support tickets escalate through a chain:
// Bot → Teaching Assistant → Instructor → Department Head.
// Each handler either resolves it or passes it along.
// =============================================================

using System;

namespace DesignPatterns.Behavioral.ChainOfResponsibility
{
    // ── Request ────────────────────────────────────────────────
    public enum TicketSeverity { Low, Medium, High, Critical }

    public class SupportTicket
    {
        public string StudentName { get; }
        public string Issue { get; }
        public TicketSeverity Severity { get; }

        public SupportTicket(string studentName, string issue, TicketSeverity severity)
        {
            StudentName = studentName;
            Issue = issue;
            Severity = severity;
        }

        public override string ToString() =>
            $"[{Severity}] {StudentName}: \"{Issue}\"";
    }

    // ── Handler (abstract) ─────────────────────────────────────
    public abstract class SupportHandler
    {
        protected SupportHandler? _nextHandler;
        public string Name { get; }

        protected SupportHandler(string name) => Name = name;

        public SupportHandler SetNext(SupportHandler next)
        {
            _nextHandler = next;
            return next; // allows chaining: a.SetNext(b).SetNext(c)
        }

        public virtual void Handle(SupportTicket ticket)
        {
            if (_nextHandler != null)
            {
                Console.WriteLine($"  → {Name} escalates to {_nextHandler.Name}");
                _nextHandler.Handle(ticket);
            }
            else
            {
                Console.WriteLine($"  ❌ No one could handle: {ticket}");
            }
        }
    }

    // ── Concrete Handlers ──────────────────────────────────────
    public class ChatBot : SupportHandler
    {
        public ChatBot() : base("🤖 Chat Bot") { }

        public override void Handle(SupportTicket ticket)
        {
            if (ticket.Severity == TicketSeverity.Low)
                Console.WriteLine($"  ✅ {Name} resolved: {ticket}\n     → Auto-reply with FAQ link.");
            else
                base.Handle(ticket);
        }
    }

    public class TeachingAssistant : SupportHandler
    {
        public TeachingAssistant() : base("🧑‍🎓 Teaching Assistant") { }

        public override void Handle(SupportTicket ticket)
        {
            if (ticket.Severity == TicketSeverity.Medium)
                Console.WriteLine($"  ✅ {Name} resolved: {ticket}\n     → Replied with detailed explanation.");
            else
                base.Handle(ticket);
        }
    }

    public class Instructor : SupportHandler
    {
        public Instructor() : base("👨‍🏫 Instructor") { }

        public override void Handle(SupportTicket ticket)
        {
            if (ticket.Severity == TicketSeverity.High)
                Console.WriteLine($"  ✅ {Name} resolved: {ticket}\n     → Scheduled 1-on-1 meeting with student.");
            else
                base.Handle(ticket);
        }
    }

    public class DepartmentHead : SupportHandler
    {
        public DepartmentHead() : base("🏛️ Department Head") { }

        public override void Handle(SupportTicket ticket)
        {
            if (ticket.Severity == TicketSeverity.Critical)
                Console.WriteLine($"  ✅ {Name} resolved: {ticket}\n     → Emergency review initiated.");
            else
                base.Handle(ticket);
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================================");
            Console.WriteLine(" CHAIN OF RESPONSIBILITY — Support Tickets");
            Console.WriteLine("=============================================\n");

            // Build the chain
            var bot = new ChatBot();
            bot.SetNext(new TeachingAssistant())
               .SetNext(new Instructor())
               .SetNext(new DepartmentHead());

            // Process tickets
            var tickets = new[]
            {
                new SupportTicket("Alice", "Where is the syllabus?", TicketSeverity.Low),
                new SupportTicket("Bob", "I don't understand recursion", TicketSeverity.Medium),
                new SupportTicket("Carol", "My exam grade seems wrong", TicketSeverity.High),
                new SupportTicket("Dave", "Entire platform is down!", TicketSeverity.Critical),
            };

            foreach (var ticket in tickets)
            {
                Console.WriteLine($"── Processing: {ticket} ──");
                bot.Handle(ticket);
                Console.WriteLine();
            }
        }
    }
}
