// =============================================================
// MEMENTO PATTERN — Essay Draft Auto-Save
// =============================================================
// Scenario: Students write essays online. The system auto-saves
// drafts as mementos. Students can restore any previous version.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Memento
{
    // ── Memento (snapshot of the essay) ────────────────────────
    public class EssayMemento
    {
        public string Content { get; }
        public int WordCount { get; }
        public DateTime SavedAt { get; }

        public EssayMemento(string content, int wordCount)
        {
            Content = content;
            WordCount = wordCount;
            SavedAt = DateTime.Now;
        }
    }

    // ── Originator ─────────────────────────────────────────────
    public class EssayEditor
    {
        public string StudentName { get; }
        public string Title { get; }
        private string _content = "";

        public EssayEditor(string studentName, string title)
        {
            StudentName = studentName;
            Title = title;
        }

        public void Type(string text)
        {
            _content += text;
            Console.WriteLine($"  ✏️ Typed: \"{text}\"");
        }

        public void ShowContent()
        {
            int words = _content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"  📄 [{Title}] by {StudentName}");
            Console.WriteLine($"     Content: \"{_content}\"");
            Console.WriteLine($"     Words: {words}");
        }

        // Save current state to memento
        public EssayMemento Save()
        {
            int words = _content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"  💾 Auto-saved ({words} words)");
            return new EssayMemento(_content, words);
        }

        // Restore from memento
        public void Restore(EssayMemento memento)
        {
            _content = memento.Content;
            Console.WriteLine($"  ↩ Restored to version from {memento.SavedAt:HH:mm:ss} ({memento.WordCount} words)");
        }
    }

    // ── Caretaker ──────────────────────────────────────────────
    public class DraftHistory
    {
        private readonly Stack<EssayMemento> _history = new();

        public void Save(EssayMemento memento) => _history.Push(memento);

        public EssayMemento? Undo()
        {
            if (_history.Count == 0) return null;
            return _history.Pop();
        }

        public void ShowVersions()
        {
            Console.WriteLine($"  📋 {_history.Count} saved version(s)");
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" MEMENTO — Essay Draft Auto-Save");
            Console.WriteLine("==========================================\n");

            var editor = new EssayEditor("Alice", "AI in Education");
            var history = new DraftHistory();

            // Write and save periodically
            editor.Type("Artificial intelligence is transforming education. ");
            history.Save(editor.Save());

            editor.Type("Personalized learning adapts to each student. ");
            history.Save(editor.Save());

            editor.Type("However, there are ethical concerns about data privacy. ");
            history.Save(editor.Save());

            Console.WriteLine("\n── Current State ──");
            editor.ShowContent();
            history.ShowVersions();

            // Oops — undo last paragraph
            Console.WriteLine("\n── Undo (restore previous version) ──");
            var previous = history.Undo();
            if (previous != null)
            {
                // Pop one more to get the version before last save
                previous = history.Undo();
                if (previous != null)
                    editor.Restore(previous);
            }

            Console.WriteLine("\n── After Undo ──");
            editor.ShowContent();
        }
    }
}
