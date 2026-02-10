// =============================================================
// BRIDGE PATTERN — Notification System
// =============================================================
// Scenario: LMS notifications vary by recipient type (Student,
// Teacher) and delivery channel (Email, SMS). Bridge decouples
// these two dimensions so they can grow independently.
// =============================================================

using System;

namespace DesignPatterns.Structural.Bridge
{
    // ── Implementation Interface (How to send) ─────────────────
    public interface IMessageSender
    {
        void SendMessage(string recipient, string subject, string body);
    }

    // ── Concrete Implementations ───────────────────────────────
    public class EmailSender : IMessageSender
    {
        public void SendMessage(string recipient, string subject, string body) =>
            Console.WriteLine($"  📧 EMAIL to {recipient}\n     Subject: {subject}\n     Body: {body}");
    }

    public class SmsSender : IMessageSender
    {
        public void SendMessage(string recipient, string subject, string body) =>
            Console.WriteLine($"  📱 SMS to {recipient}\n     {subject}: {body}");
    }

    public class PushNotificationSender : IMessageSender
    {
        public void SendMessage(string recipient, string subject, string body) =>
            Console.WriteLine($"  🔔 PUSH to {recipient}\n     {subject} — {body}");
    }

    // ── Abstraction (Who receives) ─────────────────────────────
    public abstract class Notification
    {
        protected IMessageSender _sender;

        protected Notification(IMessageSender sender) => _sender = sender;

        public abstract void Send(string message);
    }

    // ── Refined Abstractions ───────────────────────────────────
    public class StudentNotification : Notification
    {
        private readonly string _studentName;
        private readonly string _studentContact;

        public StudentNotification(string name, string contact, IMessageSender sender)
            : base(sender)
        {
            _studentName = name;
            _studentContact = contact;
        }

        public override void Send(string message) =>
            _sender.SendMessage(_studentContact, $"Hi {_studentName}!", message);
    }

    public class TeacherNotification : Notification
    {
        private readonly string _teacherName;
        private readonly string _teacherContact;

        public TeacherNotification(string name, string contact, IMessageSender sender)
            : base(sender)
        {
            _teacherName = name;
            _teacherContact = contact;
        }

        public override void Send(string message) =>
            _sender.SendMessage(_teacherContact, $"Dear Prof. {_teacherName}", message);
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(" BRIDGE — Notification System");
            Console.WriteLine("=====================================");

            // Student via Email
            Console.WriteLine("\n── Student + Email ──");
            var studentEmail = new StudentNotification("Alice", "alice@uni.edu", new EmailSender());
            studentEmail.Send("Your assignment has been graded. Score: 95/100");

            // Student via SMS
            Console.WriteLine("\n── Student + SMS ──");
            var studentSms = new StudentNotification("Bob", "+1-555-0123", new SmsSender());
            studentSms.Send("Reminder: Quiz due tomorrow!");

            // Teacher via Push
            Console.WriteLine("\n── Teacher + Push Notification ──");
            var teacherPush = new TeacherNotification("Johnson", "prof.johnson", new PushNotificationSender());
            teacherPush.Send("3 new submissions awaiting review.");

            // Adding a new channel (e.g., Slack) or role (e.g., Parent)
            // requires only ONE new class, not a combinatorial explosion.
        }
    }
}
