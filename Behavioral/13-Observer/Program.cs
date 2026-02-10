// =============================================================
// OBSERVER PATTERN — Student Progress Notifier
// =============================================================
// Scenario: When a student completes an assignment, the teacher
// dashboard, parent notification, and analytics engine all need
// to be updated automatically.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Observer
{
    // ── Event Data ─────────────────────────────────────────────
    public class ProgressEvent
    {
        public string StudentName { get; }
        public string CourseName { get; }
        public string Activity { get; }
        public int Score { get; }
        public DateTime Timestamp { get; }

        public ProgressEvent(string student, string course, string activity, int score)
        {
            StudentName = student;
            CourseName = course;
            Activity = activity;
            Score = score;
            Timestamp = DateTime.Now;
        }
    }

    // ── Observer Interface ─────────────────────────────────────
    public interface IProgressObserver
    {
        void OnProgressUpdate(ProgressEvent e);
    }

    // ── Subject (Publisher) ────────────────────────────────────
    public class StudentProgressTracker
    {
        private readonly List<IProgressObserver> _observers = new();

        public void Subscribe(IProgressObserver observer) =>
            _observers.Add(observer);

        public void Unsubscribe(IProgressObserver observer) =>
            _observers.Remove(observer);

        public void RecordProgress(string student, string course, string activity, int score)
        {
            var evt = new ProgressEvent(student, course, activity, score);
            Console.WriteLine($"\n📢 Progress recorded: {student} scored {score} on \"{activity}\"");

            // Notify ALL observers
            foreach (var observer in _observers)
                observer.OnProgressUpdate(evt);
        }
    }

    // ── Concrete Observers ─────────────────────────────────────
    public class TeacherDashboard : IProgressObserver
    {
        public void OnProgressUpdate(ProgressEvent e) =>
            Console.WriteLine($"  👨‍🏫 [Teacher Dashboard] {e.StudentName} completed \"{e.Activity}\" — Score: {e.Score}");
    }

    public class ParentNotifier : IProgressObserver
    {
        public void OnProgressUpdate(ProgressEvent e) =>
            Console.WriteLine($"  👪 [Parent SMS] Your child {e.StudentName} scored {e.Score} in {e.CourseName}!");
    }

    public class AnalyticsEngine : IProgressObserver
    {
        public void OnProgressUpdate(ProgressEvent e) =>
            Console.WriteLine($"  📊 [Analytics] Logged: {e.StudentName}/{e.CourseName}/{e.Activity} = {e.Score} at {e.Timestamp:HH:mm:ss}");
    }

    public class Leaderboard : IProgressObserver
    {
        public void OnProgressUpdate(ProgressEvent e) =>
            Console.WriteLine($"  🏆 [Leaderboard] Updating ranking for {e.StudentName} (+{e.Score} pts)");
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" OBSERVER — Student Progress Notifier");
            Console.WriteLine("==========================================");

            var tracker = new StudentProgressTracker();

            // Subscribe observers
            var dashboard = new TeacherDashboard();
            var parent = new ParentNotifier();
            var analytics = new AnalyticsEngine();
            var leaderboard = new Leaderboard();

            tracker.Subscribe(dashboard);
            tracker.Subscribe(parent);
            tracker.Subscribe(analytics);
            tracker.Subscribe(leaderboard);

            // Record progress — all observers notified
            tracker.RecordProgress("Alice", "Design Patterns", "Quiz 1", 95);
            tracker.RecordProgress("Bob", "Data Structures", "Assignment 2", 78);

            // Unsubscribe parent for next term;
            Console.WriteLine("\n── Parent unsubscribes ──");
            tracker.Unsubscribe(parent);

            tracker.RecordProgress("Alice", "Design Patterns", "Final Exam", 88);
        }
    }
}
