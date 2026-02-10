// =============================================================
// VISITOR PATTERN — Report Generator
// =============================================================
// Scenario: Student records can be exported as different report
// formats (PDF, Excel, JSON). Each format is a Visitor that
// traverses the data without modifying student classes.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Visitor
{
    // ── Visitor Interface ──────────────────────────────────────
    public interface IReportVisitor
    {
        void VisitStudent(StudentRecord student);
        void VisitCourse(CourseRecord course);
        void VisitGrade(GradeRecord grade);
    }

    // ── Element Interface ──────────────────────────────────────
    public interface IVisitable
    {
        void Accept(IReportVisitor visitor);
    }

    // ── Concrete Elements ──────────────────────────────────────
    public class StudentRecord : IVisitable
    {
        public string Name { get; }
        public string StudentId { get; }
        public List<CourseRecord> Courses { get; } = new();

        public StudentRecord(string name, string studentId)
        {
            Name = name;
            StudentId = studentId;
        }

        public void Accept(IReportVisitor visitor)
        {
            visitor.VisitStudent(this);
            foreach (var course in Courses)
                course.Accept(visitor);
        }
    }

    public class CourseRecord : IVisitable
    {
        public string CourseName { get; }
        public string Instructor { get; }
        public GradeRecord Grade { get; }

        public CourseRecord(string courseName, string instructor, GradeRecord grade)
        {
            CourseName = courseName;
            Instructor = instructor;
            Grade = grade;
        }

        public void Accept(IReportVisitor visitor)
        {
            visitor.VisitCourse(this);
            Grade.Accept(visitor);
        }
    }

    public class GradeRecord : IVisitable
    {
        public double Score { get; }
        public string LetterGrade { get; }

        public GradeRecord(double score, string letterGrade)
        {
            Score = score;
            LetterGrade = letterGrade;
        }

        public void Accept(IReportVisitor visitor) =>
            visitor.VisitGrade(this);
    }

    // ── Concrete Visitors ──────────────────────────────────────
    public class PdfReportVisitor : IReportVisitor
    {
        public void VisitStudent(StudentRecord s) =>
            Console.WriteLine($"  📄 PDF TRANSCRIPT for {s.Name} ({s.StudentId})");

        public void VisitCourse(CourseRecord c) =>
            Console.WriteLine($"     Course: {c.CourseName} | Instructor: {c.Instructor}");

        public void VisitGrade(GradeRecord g) =>
            Console.WriteLine($"     Grade: {g.LetterGrade} ({g.Score}%)");
    }

    public class ExcelReportVisitor : IReportVisitor
    {
        public void VisitStudent(StudentRecord s) =>
            Console.WriteLine($"  📊 EXCEL ROW: StudentId={s.StudentId}, Name={s.Name}");

        public void VisitCourse(CourseRecord c) =>
            Console.Write($"     | {c.CourseName}");

        public void VisitGrade(GradeRecord g) =>
            Console.WriteLine($" | {g.Score} | {g.LetterGrade} |");
    }

    public class JsonApiVisitor : IReportVisitor
    {
        public void VisitStudent(StudentRecord s) =>
            Console.WriteLine($"  📡 JSON: {{ \"id\": \"{s.StudentId}\", \"name\": \"{s.Name}\", \"courses\": [");

        public void VisitCourse(CourseRecord c) =>
            Console.Write($"    {{ \"course\": \"{c.CourseName}\"");

        public void VisitGrade(GradeRecord g) =>
            Console.WriteLine($", \"score\": {g.Score}, \"grade\": \"{g.LetterGrade}\" }},");
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" VISITOR — Report Generator");
            Console.WriteLine("==========================================\n");

            // Build student data
            var alice = new StudentRecord("Alice Chen", "STU001");
            alice.Courses.Add(new CourseRecord("Design Patterns", "Prof. Johnson",
                new GradeRecord(92, "A")));
            alice.Courses.Add(new CourseRecord("Data Structures", "Prof. Smith",
                new GradeRecord(85, "B")));

            // Generate different reports WITHOUT changing student classes
            Console.WriteLine("── PDF Report ──");
            alice.Accept(new PdfReportVisitor());

            Console.WriteLine("\n── Excel Export ──");
            alice.Accept(new ExcelReportVisitor());

            Console.WriteLine("\n── JSON API ──");
            alice.Accept(new JsonApiVisitor());

            // Adding a new report format = just add a new Visitor class!
        }
    }
}
