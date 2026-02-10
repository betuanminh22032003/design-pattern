// =============================================================
// FACTORY METHOD PATTERN — Course Content Creator
// =============================================================
// Scenario: Instructors create different types of course content
// (Video, PDF). Each type has unique rendering and publishing
// logic. The Factory Method lets subclasses decide what to create.
// =============================================================

using System;

namespace DesignPatterns.Creational.FactoryMethod
{
    // ── Product Interface ──────────────────────────────────────
    public interface ICourseContent
    {
        string Title { get; }
        void Render();
        void Publish();
    }

    // ── Concrete Products ──────────────────────────────────────
    public class VideoCourse : ICourseContent
    {
        public string Title { get; }
        public string VideoUrl { get; }

        public VideoCourse(string title, string videoUrl)
        {
            Title = title;
            VideoUrl = videoUrl;
        }

        public void Render() =>
            Console.WriteLine($"  ▶ Streaming video: \"{Title}\" from {VideoUrl}");

        public void Publish() =>
            Console.WriteLine($"  ✓ Video course \"{Title}\" published to CDN.");
    }

    public class PdfCourse : ICourseContent
    {
        public string Title { get; }
        public int PageCount { get; }

        public PdfCourse(string title, int pageCount)
        {
            Title = title;
            PageCount = pageCount;
        }

        public void Render() =>
            Console.WriteLine($"  📄 Displaying PDF: \"{Title}\" ({PageCount} pages)");

        public void Publish() =>
            Console.WriteLine($"  ✓ PDF course \"{Title}\" published to document server.");
    }

    // ── Creator (Abstract) ─────────────────────────────────────
    public abstract class CourseCreator
    {
        // 🏭 Factory Method — subclasses override this
        public abstract ICourseContent CreateContent(string title);

        // Template: uses the factory method
        public void CreateAndPublish(string title)
        {
            Console.WriteLine($"\n→ Creating course: \"{title}\"");
            ICourseContent content = CreateContent(title);   // factory method call
            content.Render();
            content.Publish();
        }
    }

    // ── Concrete Creators ──────────────────────────────────────
    public class VideoCreator : CourseCreator
    {
        public override ICourseContent CreateContent(string title) =>
            new VideoCourse(title, $"https://cdn.edtech.com/videos/{title.Replace(' ', '-').ToLower()}");
    }

    public class PdfCreator : CourseCreator
    {
        public override ICourseContent CreateContent(string title) =>
            new PdfCourse(title, pageCount: new Random().Next(20, 100));
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(" FACTORY METHOD — Course Content Creator");
            Console.WriteLine("========================================");

            CourseCreator videoCreator = new VideoCreator();
            videoCreator.CreateAndPublish("Introduction to Algorithms");

            CourseCreator pdfCreator = new PdfCreator();
            pdfCreator.CreateAndPublish("Data Structures Handbook");

            // Easy to extend: just add InteractiveCourseCreator, etc.
        }
    }
}
