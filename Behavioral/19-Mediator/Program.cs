// =============================================================
// MEDIATOR PATTERN — Classroom Chat Room
// =============================================================
// Scenario: In a virtual classroom, students and teachers
// communicate through a ChatRoom mediator. No one messages
// each other directly — the mediator routes everything.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Mediator
{
    // ── Mediator Interface ─────────────────────────────────────
    public interface IChatMediator
    {
        void Register(ChatParticipant participant);
        void SendMessage(string message, ChatParticipant sender);
        void SendPrivate(string message, ChatParticipant sender, string recipientName);
    }

    // ── Colleague (Participant) ────────────────────────────────
    public abstract class ChatParticipant
    {
        public string Name { get; }
        public string Role { get; }
        protected IChatMediator _mediator;

        protected ChatParticipant(string name, string role, IChatMediator mediator)
        {
            Name = name;
            Role = role;
            _mediator = mediator;
            mediator.Register(this);
        }

        public void Send(string message) => _mediator.SendMessage(message, this);
        public void SendTo(string message, string recipient) =>
            _mediator.SendPrivate(message, this, recipient);

        public abstract void Receive(string message, string senderName);
    }

    // ── Concrete Colleagues ────────────────────────────────────
    public class Student : ChatParticipant
    {
        public Student(string name, IChatMediator mediator) : base(name, "Student", mediator) { }

        public override void Receive(string message, string senderName) =>
            Console.WriteLine($"  🎓 [{Name}] received from {senderName}: \"{message}\"");
    }

    public class Teacher : ChatParticipant
    {
        public Teacher(string name, IChatMediator mediator) : base(name, "Teacher", mediator) { }

        public override void Receive(string message, string senderName) =>
            Console.WriteLine($"  👨‍🏫 [{Name}] received from {senderName}: \"{message}\"");
    }

    // ── Concrete Mediator ──────────────────────────────────────
    public class ClassroomChat : IChatMediator
    {
        private readonly List<ChatParticipant> _participants = new();
        private readonly string _className;

        public ClassroomChat(string className) => _className = className;

        public void Register(ChatParticipant participant)
        {
            _participants.Add(participant);
            Console.WriteLine($"  [ChatRoom:{_className}] {participant.Role} \"{participant.Name}\" joined.");
        }

        public void SendMessage(string message, ChatParticipant sender)
        {
            Console.WriteLine($"\n  💬 [{sender.Name}] says to all: \"{message}\"");
            foreach (var p in _participants)
                if (p != sender)
                    p.Receive(message, sender.Name);
        }

        public void SendPrivate(string message, ChatParticipant sender, string recipientName)
        {
            Console.WriteLine($"\n  🔒 [{sender.Name}] whispers to {recipientName}: \"{message}\"");
            var recipient = _participants.Find(p => p.Name == recipientName);
            recipient?.Receive(message, sender.Name);
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" MEDIATOR — Classroom Chat Room");
            Console.WriteLine("==========================================\n");

            var chatRoom = new ClassroomChat("CS301-DesignPatterns");

            var prof = new Teacher("Prof. Johnson", chatRoom);
            var alice = new Student("Alice", chatRoom);
            var bob = new Student("Bob", chatRoom);
            var carol = new Student("Carol", chatRoom);

            // Broadcast
            prof.Send("Welcome to today's lecture on the Mediator pattern!");

            // Student question (goes to everyone)
            alice.Send("Can you give a real-world example?");

            // Private message
            prof.SendTo("Great question, Alice! I'll elaborate after class.", "Alice");

            // Student to student
            bob.SendTo("Hey Carol, want to study together?", "Carol");
        }
    }
}
