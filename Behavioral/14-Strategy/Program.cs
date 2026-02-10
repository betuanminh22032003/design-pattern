// =============================================================
// STRATEGY PATTERN — Grading Strategy
// =============================================================
// Scenario: Different courses use different grading algorithms
// (Percentage, Letter Grade, Pass/Fail). Strategy lets us
// swap the grading logic at runtime.
// =============================================================

using System;

namespace DesignPatterns.Behavioral.Strategy
{
    // ── Strategy Interface ─────────────────────────────────────
    public interface IGradingStrategy
    {
        string CalculateGrade(double score, double maxScore);
    }

    // ── Concrete Strategies ────────────────────────────────────
    public class PercentageGrading : IGradingStrategy
    {
        public string CalculateGrade(double score, double maxScore)
        {
            double pct = (score / maxScore) * 100;
            return $"{pct:F1}%";
        }
    }

    public class LetterGrading : IGradingStrategy
    {
        public string CalculateGrade(double score, double maxScore)
        {
            double pct = (score / maxScore) * 100;
            return pct switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _     => "F"
            };
        }
    }

    public class PassFailGrading : IGradingStrategy
    {
        public string CalculateGrade(double score, double maxScore)
        {
            double pct = (score / maxScore) * 100;
            return pct >= 50 ? "PASS ✓" : "FAIL ✗";
        }
    }

    // ── Context ────────────────────────────────────────────────
    public class CourseGrader
    {
        private readonly string _courseName;
        private IGradingStrategy _strategy;

        public CourseGrader(string courseName, IGradingStrategy strategy)
        {
            _courseName = courseName;
            _strategy = strategy;
        }

        // Can swap strategy at runtime
        public void SetStrategy(IGradingStrategy strategy) =>
            _strategy = strategy;

        public void Grade(string student, double score, double maxScore)
        {
            string grade = _strategy.CalculateGrade(score, maxScore);
            Console.WriteLine($"  {student} in \"{_courseName}\": {score}/{maxScore} → {grade}");
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" STRATEGY — Grading Strategy");
            Console.WriteLine("==========================================");

            var grader = new CourseGrader("Design Patterns", new PercentageGrading());

            Console.WriteLine("\n── Percentage Grading ──");
            grader.Grade("Alice", 87, 100);
            grader.Grade("Bob", 62, 100);

            Console.WriteLine("\n── Switch to Letter Grading ──");
            grader.SetStrategy(new LetterGrading());
            grader.Grade("Alice", 87, 100);
            grader.Grade("Bob", 62, 100);

            Console.WriteLine("\n── Switch to Pass/Fail ──");
            grader.SetStrategy(new PassFailGrading());
            grader.Grade("Alice", 87, 100);
            grader.Grade("Bob", 62, 100);
        }
    }
}
