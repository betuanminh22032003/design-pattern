// =============================================================
// ITERATOR PATTERN — Lesson Playlist Navigator
// =============================================================
// Scenario: Students navigate a playlist of lessons using
// Next/Previous/Current without knowing how lessons are stored.
// =============================================================

using System;
using System.Collections;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Iterator
{
    // ── Element ────────────────────────────────────────────────
    public class Lesson
    {
        public int Number { get; }
        public string Title { get; }
        public int DurationMinutes { get; }

        public Lesson(int number, string title, int durationMinutes)
        {
            Number = number;
            Title = title;
            DurationMinutes = durationMinutes;
        }

        public override string ToString() =>
            $"Lesson {Number}: \"{Title}\" ({DurationMinutes} min)";
    }

    // ── Custom Iterator Interface ──────────────────────────────
    public interface IPlaylistIterator
    {
        bool HasNext();
        bool HasPrevious();
        Lesson Next();
        Lesson Previous();
        Lesson Current();
        void Reset();
    }

    // ── Collection (Aggregate) ─────────────────────────────────
    public class LessonPlaylist
    {
        private readonly List<Lesson> _lessons = new();

        public string CourseName { get; }

        public LessonPlaylist(string courseName) => CourseName = courseName;

        public void AddLesson(string title, int duration) =>
            _lessons.Add(new Lesson(_lessons.Count + 1, title, duration));

        public int Count => _lessons.Count;

        // Factory method to create an iterator
        public IPlaylistIterator CreateIterator() =>
            new PlaylistIterator(_lessons);

        // ── Concrete Iterator (nested) ─────────────────────────
        private class PlaylistIterator : IPlaylistIterator
        {
            private readonly List<Lesson> _lessons;
            private int _index = 0;

            public PlaylistIterator(List<Lesson> lessons) => _lessons = lessons;

            public bool HasNext() => _index < _lessons.Count - 1;
            public bool HasPrevious() => _index > 0;

            public Lesson Current() => _lessons[_index];

            public Lesson Next()
            {
                if (!HasNext()) throw new InvalidOperationException("End of playlist.");
                return _lessons[++_index];
            }

            public Lesson Previous()
            {
                if (!HasPrevious()) throw new InvalidOperationException("Start of playlist.");
                return _lessons[--_index];
            }

            public void Reset() => _index = 0;
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" ITERATOR — Lesson Playlist Navigator");
            Console.WriteLine("==========================================\n");

            var playlist = new LessonPlaylist("Design Patterns Course");
            playlist.AddLesson("What are Design Patterns?", 15);
            playlist.AddLesson("Singleton & Factory", 25);
            playlist.AddLesson("Builder & Prototype", 20);
            playlist.AddLesson("Adapter & Bridge", 30);
            playlist.AddLesson("Observer & Strategy", 25);

            var iter = playlist.CreateIterator();

            // Forward navigation
            Console.WriteLine("── Playing Forward ──");
            Console.WriteLine($"  ▶ {iter.Current()}");
            while (iter.HasNext())
                Console.WriteLine($"  ▶ {iter.Next()}");

            // Go back
            Console.WriteLine("\n── Going Back ──");
            Console.WriteLine($"  ◀ {iter.Previous()}");
            Console.WriteLine($"  ◀ {iter.Previous()}");

            // Reset
            Console.WriteLine("\n── Reset to Beginning ──");
            iter.Reset();
            Console.WriteLine($"  ▶ {iter.Current()}");

            // Also works with C# foreach via IEnumerable (built-in iterator)
            Console.WriteLine($"\n  Total lessons: {playlist.Count}");
        }
    }
}
