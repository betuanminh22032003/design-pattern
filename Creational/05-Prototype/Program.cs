// =============================================================
// PROTOTYPE PATTERN — Assignment Template Cloner
// =============================================================
// Scenario: Instructors create assignment templates with rubrics
// and settings. Each semester they CLONE the template instead of
// building from scratch, then customize the copy.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Creational.Prototype
{
    // ── Prototype Interface ────────────────────────────────────
    public interface IAssignmentPrototype
    {
        IAssignmentPrototype Clone();
        void ShowDetails();
    }

    // ── Concrete Prototype ─────────────────────────────────────
    public class Assignment : IAssignmentPrototype
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int MaxScore { get; set; }
        public List<string> RubricCriteria { get; set; }
        public string DueDateRule { get; set; } // e.g. "2 weeks after publish"

        public Assignment(string title, string description, int maxScore,
                          List<string> rubricCriteria, string dueDateRule)
        {
            Title = title;
            Description = description;
            MaxScore = maxScore;
            RubricCriteria = rubricCriteria;
            DueDateRule = dueDateRule;
        }

        // Deep clone — new list so modifying clone doesn't affect original
        public IAssignmentPrototype Clone()
        {
            return new Assignment(
                Title,
                Description,
                MaxScore,
                new List<string>(RubricCriteria),  // deep copy of list
                DueDateRule
            );
        }

        public void ShowDetails()
        {
            Console.WriteLine($"  📝 {Title}");
            Console.WriteLine($"     Description: {Description}");
            Console.WriteLine($"     Max Score: {MaxScore}");
            Console.WriteLine($"     Rubric: {string.Join(" | ", RubricCriteria)}");
            Console.WriteLine($"     Due: {DueDateRule}");
        }
    }

    // ── Prototype Registry (optional) ──────────────────────────
    public class AssignmentTemplateRegistry
    {
        private readonly Dictionary<string, IAssignmentPrototype> _templates = new();

        public void Register(string key, IAssignmentPrototype prototype) =>
            _templates[key] = prototype;

        public IAssignmentPrototype Create(string key)
        {
            if (!_templates.ContainsKey(key))
                throw new KeyNotFoundException($"Template '{key}' not found.");
            return _templates[key].Clone();
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" PROTOTYPE — Assignment Template Cloner");
            Console.WriteLine("==========================================");

            // Create a reusable template
            var essayTemplate = new Assignment(
                "Research Essay Template",
                "Write a 2000-word research essay on a topic of your choice.",
                100,
                new List<string> { "Thesis (20pts)", "Evidence (30pts)", "Analysis (30pts)", "Grammar (20pts)" },
                "2 weeks after publish"
            );

            var registry = new AssignmentTemplateRegistry();
            registry.Register("essay", essayTemplate);

            Console.WriteLine("\n── Original Template ──");
            essayTemplate.ShowDetails();

            // Clone for Fall semester
            Console.WriteLine("\n── Fall 2026 (cloned & customized) ──");
            var fall2026 = (Assignment)registry.Create("essay");
            fall2026.Title = "Fall 2026 — AI Ethics Essay";
            fall2026.Description = "Discuss the ethical implications of AI in education.";
            fall2026.ShowDetails();

            // Clone for Spring semester
            Console.WriteLine("\n── Spring 2027 (cloned & customized) ──");
            var spring2027 = (Assignment)registry.Create("essay");
            spring2027.Title = "Spring 2027 — EdTech Innovation Essay";
            spring2027.MaxScore = 120;
            spring2027.RubricCriteria.Add("Innovation (20pts)");
            spring2027.ShowDetails();

            // Prove original is unchanged
            Console.WriteLine("\n── Original Template (unchanged) ──");
            essayTemplate.ShowDetails();
        }
    }
}
