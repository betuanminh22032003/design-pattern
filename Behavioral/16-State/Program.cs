// =============================================================
// STATE PATTERN — Course Lifecycle
// =============================================================
// Scenario: A course transitions through Draft → UnderReview →
// Published → Archived. Each state has different behavior for
// edit, publish, and archive actions.
// =============================================================

using System;

namespace DesignPatterns.Behavioral.State
{
    // ── State Interface ────────────────────────────────────────
    public interface ICourseState
    {
        string Name { get; }
        void Edit(CourseContext course);
        void Submit(CourseContext course);
        void Publish(CourseContext course);
        void Archive(CourseContext course);
    }

    // ── Context ────────────────────────────────────────────────
    public class CourseContext
    {
        public string Title { get; }
        private ICourseState _state;

        public CourseContext(string title)
        {
            Title = title;
            _state = new DraftState(); // start as draft
        }

        public void TransitionTo(ICourseState state)
        {
            Console.WriteLine($"  🔄 [{Title}] {_state.Name} → {state.Name}");
            _state = state;
        }

        public void Edit() => _state.Edit(this);
        public void Submit() => _state.Submit(this);
        public void Publish() => _state.Publish(this);
        public void Archive() => _state.Archive(this);
        public string CurrentState => _state.Name;
    }

    // ── Concrete States ────────────────────────────────────────
    public class DraftState : ICourseState
    {
        public string Name => "DRAFT";
        public void Edit(CourseContext c) =>
            Console.WriteLine($"  ✏️ Editing \"{c.Title}\" — changes saved to draft.");
        public void Submit(CourseContext c) =>
            c.TransitionTo(new UnderReviewState());
        public void Publish(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot publish directly. Submit for review first.");
        public void Archive(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot archive a draft. Delete it instead.");
    }

    public class UnderReviewState : ICourseState
    {
        public string Name => "UNDER REVIEW";
        public void Edit(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot edit while under review. Reject first.");
        public void Submit(CourseContext c) =>
            Console.WriteLine("  ⚠ Already under review.");
        public void Publish(CourseContext c) =>
            c.TransitionTo(new PublishedState());
        public void Archive(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot archive. Reject back to draft first.");
    }

    public class PublishedState : ICourseState
    {
        public string Name => "PUBLISHED";
        public void Edit(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot edit a published course. Create a new version.");
        public void Submit(CourseContext c) =>
            Console.WriteLine("  ⚠ Already published.");
        public void Publish(CourseContext c) =>
            Console.WriteLine("  ⚠ Already published.");
        public void Archive(CourseContext c) =>
            c.TransitionTo(new ArchivedState());
    }

    public class ArchivedState : ICourseState
    {
        public string Name => "ARCHIVED";
        public void Edit(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot edit an archived course.");
        public void Submit(CourseContext c) =>
            Console.WriteLine("  ⚠ Cannot submit an archived course.");
        public void Publish(CourseContext c) =>
            Console.WriteLine("  ⚠ Restore the course before republishing.");
        public void Archive(CourseContext c) =>
            Console.WriteLine("  ⚠ Already archived.");
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" STATE — Course Lifecycle");
            Console.WriteLine("==========================================\n");

            var course = new CourseContext("Design Patterns 101");

            Console.WriteLine($"  Current state: {course.CurrentState}\n");

            course.Edit();          // ✓ can edit in draft
            course.Publish();       // ✗ can't skip review
            course.Submit();        // ✓ draft → under review

            Console.WriteLine();
            course.Edit();          // ✗ can't edit while reviewing
            course.Publish();       // ✓ under review → published

            Console.WriteLine();
            course.Edit();          // ✗ can't edit published
            course.Archive();       // ✓ published → archived

            Console.WriteLine();
            course.Publish();       // ✗ can't republish archived
        }
    }
}
