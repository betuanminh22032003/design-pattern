// =============================================================
// DECORATOR PATTERN — Course Feature Decorator
// =============================================================
// Scenario: A base course can be dynamically enhanced with
// Certificate, Discussion Forum, and Live Session features.
// Each decorator wraps and extends the original course.
// =============================================================

using System;

namespace DesignPatterns.Structural.Decorator
{
    // ── Component Interface ────────────────────────────────────
    public interface ICourse
    {
        string GetDescription();
        decimal GetPrice();
    }

    // ── Concrete Component ─────────────────────────────────────
    public class BasicCourse : ICourse
    {
        private readonly string _title;
        private readonly decimal _basePrice;

        public BasicCourse(string title, decimal basePrice)
        {
            _title = title;
            _basePrice = basePrice;
        }

        public string GetDescription() => _title;
        public decimal GetPrice() => _basePrice;
    }

    // ── Base Decorator ─────────────────────────────────────────
    public abstract class CourseDecorator : ICourse
    {
        protected readonly ICourse _wrappedCourse;
        protected CourseDecorator(ICourse course) => _wrappedCourse = course;

        public virtual string GetDescription() => _wrappedCourse.GetDescription();
        public virtual decimal GetPrice() => _wrappedCourse.GetPrice();
    }

    // ── Concrete Decorators ────────────────────────────────────
    public class CertificateDecorator : CourseDecorator
    {
        public CertificateDecorator(ICourse course) : base(course) { }

        public override string GetDescription() =>
            _wrappedCourse.GetDescription() + " + 🎓 Certificate";

        public override decimal GetPrice() =>
            _wrappedCourse.GetPrice() + 29.99m;
    }

    public class DiscussionForumDecorator : CourseDecorator
    {
        public DiscussionForumDecorator(ICourse course) : base(course) { }

        public override string GetDescription() =>
            _wrappedCourse.GetDescription() + " + 💬 Discussion Forum";

        public override decimal GetPrice() =>
            _wrappedCourse.GetPrice() + 9.99m;
    }

    public class LiveSessionDecorator : CourseDecorator
    {
        public LiveSessionDecorator(ICourse course) : base(course) { }

        public override string GetDescription() =>
            _wrappedCourse.GetDescription() + " + 🔴 Live Sessions";

        public override decimal GetPrice() =>
            _wrappedCourse.GetPrice() + 49.99m;
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void PrintCourse(ICourse course)
        {
            Console.WriteLine($"  Description: {course.GetDescription()}");
            Console.WriteLine($"  Price: ${course.GetPrice():F2}");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" DECORATOR — Course Feature Decorator");
            Console.WriteLine("==========================================");

            // Basic course
            ICourse course = new BasicCourse("Design Patterns Masterclass", 99.99m);
            Console.WriteLine("\n── Basic Course ──");
            PrintCourse(course);

            // Add certificate
            course = new CertificateDecorator(course);
            Console.WriteLine("\n── + Certificate ──");
            PrintCourse(course);

            // Add discussion forum
            course = new DiscussionForumDecorator(course);
            Console.WriteLine("\n── + Discussion Forum ──");
            PrintCourse(course);

            // Add live sessions
            course = new LiveSessionDecorator(course);
            Console.WriteLine("\n── + Live Sessions ──");
            PrintCourse(course);

            // Each decorator stacks — total: 99.99 + 29.99 + 9.99 + 49.99 = $189.96
        }
    }
}
