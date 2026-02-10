// =============================================================
// FLYWEIGHT PATTERN — Quiz Question Pool
// =============================================================
// Scenario: A quiz engine creates thousands of questions. Many
// share properties like category and difficulty. Flyweight shares
// this common (intrinsic) state across questions to save memory.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Structural.Flyweight
{
    // ── Flyweight (shared intrinsic state) ─────────────────────
    public class QuestionFormat
    {
        public string Category { get; }
        public string Difficulty { get; }
        public string Type { get; } // "MCQ", "TrueFalse", "ShortAnswer"

        public QuestionFormat(string category, string difficulty, string type)
        {
            Category = category;
            Difficulty = difficulty;
            Type = type;
            Console.WriteLine($"  [NEW FORMAT] {category}/{difficulty}/{type} created.");
        }

        public void Render(string questionText, string answer)
        {
            Console.WriteLine($"    [{Type}] ({Difficulty}) [{Category}]");
            Console.WriteLine($"    Q: {questionText}");
            Console.WriteLine($"    A: {answer}");
        }
    }

    // ── Flyweight Factory ──────────────────────────────────────
    public class QuestionFormatFactory
    {
        private readonly Dictionary<string, QuestionFormat> _formats = new();

        public QuestionFormat GetFormat(string category, string difficulty, string type)
        {
            string key = $"{category}_{difficulty}_{type}";

            if (!_formats.ContainsKey(key))
                _formats[key] = new QuestionFormat(category, difficulty, type);

            return _formats[key];
        }

        public int FormatCount => _formats.Count;
    }

    // ── Context (extrinsic state — unique per question) ────────
    public class QuizQuestion
    {
        private readonly QuestionFormat _format; // shared flyweight
        public string Text { get; }
        public string Answer { get; }

        public QuizQuestion(QuestionFormat format, string text, string answer)
        {
            _format = format;
            Text = text;
            Answer = answer;
        }

        public void Display() => _format.Render(Text, Answer);
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" FLYWEIGHT — Quiz Question Pool");
            Console.WriteLine("==========================================\n");

            var factory = new QuestionFormatFactory();
            var questions = new List<QuizQuestion>();

            // All these share the SAME format object (Math/Easy/MCQ)
            Console.WriteLine("── Creating Questions ──");
            questions.Add(new QuizQuestion(
                factory.GetFormat("Math", "Easy", "MCQ"),
                "What is 2 + 2?", "4"));

            questions.Add(new QuizQuestion(
                factory.GetFormat("Math", "Easy", "MCQ"),  // reused!
                "What is 3 × 5?", "15"));

            questions.Add(new QuizQuestion(
                factory.GetFormat("Math", "Easy", "MCQ"),  // reused!
                "What is 10 / 2?", "5"));

            // Different format
            questions.Add(new QuizQuestion(
                factory.GetFormat("Science", "Medium", "TrueFalse"),
                "Water boils at 100°C at sea level.", "True"));

            questions.Add(new QuizQuestion(
                factory.GetFormat("Science", "Medium", "TrueFalse"), // reused!
                "Light travels faster than sound.", "True"));

            // Display all
            Console.WriteLine("\n── Quiz Questions ──");
            foreach (var q in questions)
            {
                q.Display();
                Console.WriteLine();
            }

            // Memory savings
            Console.WriteLine($"  Total questions: {questions.Count}");
            Console.WriteLine($"  Unique format objects: {factory.FormatCount}");
            Console.WriteLine($"  Memory saved by sharing: {questions.Count - factory.FormatCount} duplicate formats avoided");
        }
    }
}
