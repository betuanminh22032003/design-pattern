// =============================================================
// ADAPTER PATTERN — Legacy Gradebook Integration
// =============================================================
// Scenario: Our new LMS expects an IGradeBook interface,
// but we must integrate with a legacy system that has a
// completely different API. The Adapter bridges the gap.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Structural.Adapter
{
    // ── Target Interface (what our new LMS expects) ────────────
    public interface IGradeBook
    {
        void RecordGrade(string studentId, string course, double grade);
        double GetGrade(string studentId, string course);
        List<string> GetAllStudents();
    }

    // ── Adaptee (legacy system with incompatible API) ──────────
    public class LegacyGradeSystem
    {
        private readonly Dictionary<string, Dictionary<string, int>> _records = new();

        // Legacy uses integer scores (0-100) and different method names
        public void SaveMark(string pupilCode, string subject, int mark)
        {
            if (!_records.ContainsKey(pupilCode))
                _records[pupilCode] = new Dictionary<string, int>();
            _records[pupilCode][subject] = mark;
            Console.WriteLine($"  [Legacy] Saved mark {mark} for pupil {pupilCode} in {subject}");
        }

        public int FetchMark(string pupilCode, string subject) =>
            _records.ContainsKey(pupilCode) && _records[pupilCode].ContainsKey(subject)
                ? _records[pupilCode][subject]
                : -1;

        public string[] ListPupils() =>
            new List<string>(_records.Keys).ToArray();
    }

    // ── Adapter ────────────────────────────────────────────────
    public class LegacyGradeBookAdapter : IGradeBook
    {
        private readonly LegacyGradeSystem _legacy;

        public LegacyGradeBookAdapter(LegacyGradeSystem legacy) =>
            _legacy = legacy;

        public void RecordGrade(string studentId, string course, double grade)
        {
            // Convert 0.0–4.0 GPA to 0–100 integer
            int mark = (int)(grade / 4.0 * 100);
            _legacy.SaveMark(studentId, course, mark);
        }

        public double GetGrade(string studentId, string course)
        {
            int mark = _legacy.FetchMark(studentId, course);
            return mark >= 0 ? Math.Round(mark / 100.0 * 4.0, 2) : -1;
        }

        public List<string> GetAllStudents() =>
            new List<string>(_legacy.ListPupils());
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" ADAPTER — Legacy Gradebook Integration");
            Console.WriteLine("==========================================\n");

            // Legacy system exists
            var legacySystem = new LegacyGradeSystem();

            // Wrap it with our adapter
            IGradeBook gradeBook = new LegacyGradeBookAdapter(legacySystem);

            // Our new LMS code uses only IGradeBook
            gradeBook.RecordGrade("STU001", "Design Patterns", 3.7);
            gradeBook.RecordGrade("STU002", "Design Patterns", 2.8);

            Console.WriteLine();
            Console.WriteLine($"  STU001 GPA: {gradeBook.GetGrade("STU001", "Design Patterns")}");
            Console.WriteLine($"  STU002 GPA: {gradeBook.GetGrade("STU002", "Design Patterns")}");
            Console.WriteLine($"  All students: {string.Join(", ", gradeBook.GetAllStudents())}");
        }
    }
}
