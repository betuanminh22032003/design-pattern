// =============================================================
// PROXY PATTERN — Video Lecture Proxy
// =============================================================
// Scenario: Video lectures are heavy to load. The Proxy shows
// metadata instantly but lazy-loads the actual video only when
// Play() is called. Also checks student access permissions.
// =============================================================

using System;
using System.Threading;

namespace DesignPatterns.Structural.Proxy
{
    // ── Subject Interface ──────────────────────────────────────
    public interface IVideoLecture
    {
        string Title { get; }
        void ShowInfo();
        void Play();
    }

    // ── Real Subject (expensive to create) ─────────────────────
    public class RealVideoLecture : IVideoLecture
    {
        public string Title { get; }
        private readonly string _videoData;

        public RealVideoLecture(string title)
        {
            Title = title;
            // Simulate expensive loading (downloading large video)
            Console.WriteLine($"  ⏳ Loading video \"{title}\" from CDN (this is SLOW)...");
            Thread.Sleep(1000); // simulate network delay
            _videoData = $"[Binary data for {title} — 500MB]";
            Console.WriteLine($"  ✓ Video \"{title}\" loaded.");
        }

        public void ShowInfo() =>
            Console.WriteLine($"  📹 {Title} — Ready to play");

        public void Play() =>
            Console.WriteLine($"  ▶ Playing \"{Title}\"... streaming {_videoData.Length} bytes");
    }

    // ── Proxy ──────────────────────────────────────────────────
    public class VideoLectureProxy : IVideoLecture
    {
        public string Title { get; }
        private RealVideoLecture? _realVideo;
        private readonly string _studentRole;

        public VideoLectureProxy(string title, string studentRole)
        {
            Title = title;
            _studentRole = studentRole;
            // No heavy loading here — just metadata
        }

        public void ShowInfo() =>
            Console.WriteLine($"  📹 {Title} — (not loaded yet, click Play to stream)");

        public void Play()
        {
            // Protection proxy: check access
            if (_studentRole == "free" )
            {
                Console.WriteLine($"  🔒 Access denied: \"{Title}\" requires Premium subscription.");
                return;
            }

            // Virtual proxy: lazy initialization
            if (_realVideo == null)
            {
                Console.WriteLine($"\n  → First play — loading video on demand...");
                _realVideo = new RealVideoLecture(Title);
            }

            _realVideo.Play();
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(" PROXY — Video Lecture Proxy");
            Console.WriteLine("=====================================");

            // Premium student
            Console.WriteLine("\n── Premium Student browses catalog ──");
            IVideoLecture video1 = new VideoLectureProxy("Advanced Algorithms Lecture", "premium");
            IVideoLecture video2 = new VideoLectureProxy("Data Structures Deep Dive", "premium");

            // Just browsing — NO heavy loading happens
            video1.ShowInfo();
            video2.ShowInfo();

            // Student clicks Play — NOW it loads
            Console.WriteLine("\n── Premium Student plays a video ──");
            video1.Play();

            // Second play — already loaded, instant
            Console.WriteLine("\n── Play same video again (cached) ──");
            video1.Play();

            // Free student tries premium content
            Console.WriteLine("\n── Free Student tries premium video ──");
            IVideoLecture video3 = new VideoLectureProxy("Advanced Algorithms Lecture", "free");
            video3.Play(); // Access denied!
        }
    }
}
