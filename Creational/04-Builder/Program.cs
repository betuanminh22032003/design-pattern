// =============================================================
// BUILDER PATTERN — Course Builder
// =============================================================
// Scenario: A course has many optional parts — modules, quizzes,
// certificates, discussion forums, prerequisites. The Builder
// lets us construct courses step-by-step with a fluent API.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Creational.Builder
{
    // ── The Complex Product ────────────────────────────────────
    public class Course
    {
        public string Title { get; set; } = "";
        public string Instructor { get; set; } = "";
        public List<string> Modules { get; set; } = new();
        public List<string> Quizzes { get; set; } = new();
        public bool HasCertificate { get; set; }
        public bool HasDiscussionForum { get; set; }
        public string Prerequisite { get; set; } = "";

        public void ShowDetails()
        {
            Console.WriteLine($"\n  📚 Course: {Title}");
            Console.WriteLine($"  👨‍🏫 Instructor: {Instructor}");
            Console.WriteLine($"  📦 Modules: {(Modules.Count > 0 ? string.Join(", ", Modules) : "None")}");
            Console.WriteLine($"  📝 Quizzes: {(Quizzes.Count > 0 ? string.Join(", ", Quizzes) : "None")}");
            Console.WriteLine($"  🎓 Certificate: {(HasCertificate ? "Yes" : "No")}");
            Console.WriteLine($"  💬 Discussion: {(HasDiscussionForum ? "Yes" : "No")}");
            Console.WriteLine($"  📋 Prerequisite: {(string.IsNullOrEmpty(Prerequisite) ? "None" : Prerequisite)}");
        }
    }

    // ── Builder Interface ──────────────────────────────────────
    public interface ICourseBuilder
    {
        ICourseBuilder SetTitle(string title);
        ICourseBuilder SetInstructor(string instructor);
        ICourseBuilder AddModule(string moduleName);
        ICourseBuilder AddQuiz(string quizName);
        ICourseBuilder WithCertificate();
        ICourseBuilder WithDiscussionForum();
        ICourseBuilder SetPrerequisite(string prerequisite);
        Course Build();
    }

    // ── Concrete Builder ───────────────────────────────────────
    public class CourseBuilder : ICourseBuilder
    {
        private Course _course = new();

        public ICourseBuilder SetTitle(string title)
        { _course.Title = title; return this; }

        public ICourseBuilder SetInstructor(string instructor)
        { _course.Instructor = instructor; return this; }

        public ICourseBuilder AddModule(string moduleName)
        { _course.Modules.Add(moduleName); return this; }

        public ICourseBuilder AddQuiz(string quizName)
        { _course.Quizzes.Add(quizName); return this; }

        public ICourseBuilder WithCertificate()
        { _course.HasCertificate = true; return this; }

        public ICourseBuilder WithDiscussionForum()
        { _course.HasDiscussionForum = true; return this; }

        public ICourseBuilder SetPrerequisite(string prerequisite)
        { _course.Prerequisite = prerequisite; return this; }

        public Course Build()
        {
            var result = _course;
            _course = new Course(); // Reset for reuse
            return result;
        }
    }

    // ── Director (optional — enforces common build sequences) ──
    public class CourseDirector
    {
        private readonly ICourseBuilder _builder;
        public CourseDirector(ICourseBuilder builder) => _builder = builder;

        public Course BuildFreeCourse(string title, string instructor)
        {
            return _builder
                .SetTitle(title)
                .SetInstructor(instructor)
                .AddModule("Introduction")
                .AddModule("Getting Started")
                .WithDiscussionForum()
                .Build();
        }

        public Course BuildPremiumCourse(string title, string instructor)
        {
            return _builder
                .SetTitle(title)
                .SetInstructor(instructor)
                .AddModule("Fundamentals")
                .AddModule("Intermediate Topics")
                .AddModule("Advanced Mastery")
                .AddQuiz("Midterm Quiz")
                .AddQuiz("Final Exam")
                .WithCertificate()
                .WithDiscussionForum()
                .Build();
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine(" BUILDER — Course Builder");
            Console.WriteLine("====================================");

            var builder = new CourseBuilder();

            // 1) Fluent API — build manually
            Console.WriteLine("\n── Custom Course (Fluent API) ──");
            var customCourse = builder
                .SetTitle("Machine Learning Basics")
                .SetInstructor("Dr. Smith")
                .AddModule("Linear Regression")
                .AddModule("Neural Networks")
                .AddQuiz("ML Quiz 1")
                .WithCertificate()
                .Build();
            customCourse.ShowDetails();

            // 2) Director — predefined recipes
            var director = new CourseDirector(builder);

            Console.WriteLine("\n── Free Course (via Director) ──");
            var freeCourse = director.BuildFreeCourse("Intro to Python", "Prof. Ada");
            freeCourse.ShowDetails();

            Console.WriteLine("\n── Premium Course (via Director) ──");
            var premium = director.BuildPremiumCourse("Advanced C#", "Prof. Anders");
            premium.ShowDetails();
        }
    }
}
