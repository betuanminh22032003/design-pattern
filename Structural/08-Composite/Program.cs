// =============================================================
// COMPOSITE PATTERN — Curriculum Tree Structure
// =============================================================
// Scenario: A curriculum is a tree — Program contains Courses,
// Courses contain Modules, Modules contain Lessons. We treat
// individual lessons and entire programs uniformly.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Structural.Composite
{
    // ── Component ──────────────────────────────────────────────
    public abstract class CurriculumComponent
    {
        public string Name { get; }
        protected CurriculumComponent(string name) => Name = name;

        public abstract int GetDurationMinutes();
        public abstract void Display(int indent = 0);

        // Default no-op for leaves
        public virtual void Add(CurriculumComponent component) =>
            throw new InvalidOperationException("Cannot add to a leaf.");
    }

    // ── Leaf ───────────────────────────────────────────────────
    public class Lesson : CurriculumComponent
    {
        private readonly int _durationMinutes;

        public Lesson(string name, int durationMinutes) : base(name) =>
            _durationMinutes = durationMinutes;

        public override int GetDurationMinutes() => _durationMinutes;

        public override void Display(int indent = 0) =>
            Console.WriteLine($"{new string(' ', indent)}📄 {Name} ({_durationMinutes} min)");
    }

    // ── Composite ──────────────────────────────────────────────
    public class CurriculumGroup : CurriculumComponent
    {
        private readonly List<CurriculumComponent> _children = new();
        private readonly string _icon;

        public CurriculumGroup(string name, string icon = "📁") : base(name) =>
            _icon = icon;

        public override void Add(CurriculumComponent component) =>
            _children.Add(component);

        public override int GetDurationMinutes()
        {
            int total = 0;
            foreach (var child in _children)
                total += child.GetDurationMinutes();
            return total;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}{_icon} {Name} (total: {GetDurationMinutes()} min)");
            foreach (var child in _children)
                child.Display(indent + 3);
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" COMPOSITE — Curriculum Tree Structure");
            Console.WriteLine("==========================================\n");

            // Build the tree
            var program = new CurriculumGroup("Computer Science Degree", "🎓");

            var course1 = new CurriculumGroup("Design Patterns", "📚");
            var mod1 = new CurriculumGroup("Creational Patterns", "📦");
            mod1.Add(new Lesson("Singleton", 15));
            mod1.Add(new Lesson("Factory Method", 25));
            mod1.Add(new Lesson("Builder", 20));

            var mod2 = new CurriculumGroup("Structural Patterns", "📦");
            mod2.Add(new Lesson("Adapter", 20));
            mod2.Add(new Lesson("Composite", 30));

            course1.Add(mod1);
            course1.Add(mod2);

            var course2 = new CurriculumGroup("Data Structures", "📚");
            course2.Add(new Lesson("Arrays & Lists", 30));
            course2.Add(new Lesson("Trees & Graphs", 45));

            program.Add(course1);
            program.Add(course2);

            // Uniform interface — works at any level
            program.Display();

            Console.WriteLine($"\n  Total program duration: {program.GetDurationMinutes()} minutes");
            Console.WriteLine($"  Just 'Creational Patterns' module: {mod1.GetDurationMinutes()} minutes");
        }
    }
}
