// =============================================================
// TEMPLATE METHOD — Assessment Flow
// =============================================================
// Scenario: Every assessment follows the same steps, but Quiz
// and Essay assessments implement them differently.
// The base class defines the skeleton.
// =============================================================

using System;

namespace DesignPatterns.Behavioral.TemplateMethod
{
    // ── Abstract Class with Template Method ────────────────────
    public abstract class Assessment
    {
        public string Title { get; }

        protected Assessment(string title) => Title = title;

        // 🏗 TEMPLATE METHOD — defines the skeleton
        public void Conduct()
        {
            Console.WriteLine($"\n  ═══ {Title} ═══");
            Prepare();
            PresentQuestions();
            CollectAnswers();
            Grade();
            ShowResults();
            Console.WriteLine("  ═══ Assessment Complete ═══");
        }

        // Steps — some have defaults, some are abstract
        protected virtual void Prepare() =>
            Console.WriteLine("  1. Setting up assessment environment...");

        protected abstract void PresentQuestions();
        protected abstract void CollectAnswers();
        protected abstract void Grade();

        protected virtual void ShowResults() =>
            Console.WriteLine("  5. Results posted to student dashboard.");
    }

    // ── Concrete: Quiz ─────────────────────────────────────────
    public class QuizAssessment : Assessment
    {
        public QuizAssessment(string title) : base(title) { }

        protected override void PresentQuestions() =>
            Console.WriteLine("  2. Displaying 20 multiple-choice questions with timer (30 min).");

        protected override void CollectAnswers() =>
            Console.WriteLine("  3. Student selects answers and submits form.");

        protected override void Grade() =>
            Console.WriteLine("  4. Auto-grading: comparing answers to answer key... Score: 85%");
    }

    // ── Concrete: Essay ────────────────────────────────────────
    public class EssayAssessment : Assessment
    {
        public EssayAssessment(string title) : base(title) { }

        protected override void Prepare()
        {
            base.Prepare();
            Console.WriteLine("     → Loading plagiarism detection tool...");
        }

        protected override void PresentQuestions() =>
            Console.WriteLine("  2. Displaying essay prompt: \"Discuss the impact of AI on education.\"");

        protected override void CollectAnswers() =>
            Console.WriteLine("  3. Student uploads a 2000-word essay document.");

        protected override void Grade() =>
            Console.WriteLine("  4. Queued for manual grading by instructor (+ plagiarism check).");
    }

    // ── Concrete: Coding Challenge ─────────────────────────────
    public class CodingAssessment : Assessment
    {
        public CodingAssessment(string title) : base(title) { }

        protected override void Prepare()
        {
            base.Prepare();
            Console.WriteLine("     → Spinning up sandbox environment...");
        }

        protected override void PresentQuestions() =>
            Console.WriteLine("  2. Displaying coding problem with test cases.");

        protected override void CollectAnswers() =>
            Console.WriteLine("  3. Student writes and submits code in online IDE.");

        protected override void Grade() =>
            Console.WriteLine("  4. Running code against 15 test cases... 14/15 passed (93%).");
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" TEMPLATE METHOD — Assessment Flow");
            Console.WriteLine("==========================================");

            Assessment quiz = new QuizAssessment("Midterm Quiz");
            quiz.Conduct();

            Assessment essay = new EssayAssessment("Final Essay");
            essay.Conduct();

            Assessment coding = new CodingAssessment("Algorithms Challenge");
            coding.Conduct();
        }
    }
}
