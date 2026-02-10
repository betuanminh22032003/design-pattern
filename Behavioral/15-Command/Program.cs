// =============================================================
// COMMAND PATTERN — LMS Editor with Undo/Redo
// =============================================================
// Scenario: The LMS course editor lets instructors add, remove,
// and rename modules. Each action is a Command that can be
// executed and undone.
// =============================================================

using System;
using System.Collections.Generic;

namespace DesignPatterns.Behavioral.Command
{
    // ── Receiver ───────────────────────────────────────────────
    public class CourseEditor
    {
        public string CourseName { get; }
        private readonly List<string> _modules = new();

        public CourseEditor(string courseName) => CourseName = courseName;

        public void AddModule(string name) { _modules.Add(name); }
        public void RemoveModule(string name) { _modules.Remove(name); }
        public void RenameModule(string oldName, string newName)
        {
            int idx = _modules.IndexOf(oldName);
            if (idx >= 0) _modules[idx] = newName;
        }

        public void ShowModules()
        {
            Console.WriteLine($"  📚 \"{CourseName}\" modules: [{string.Join(", ", _modules)}]");
        }
    }

    // ── Command Interface ──────────────────────────────────────
    public interface IEditorCommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }

    // ── Concrete Commands ──────────────────────────────────────
    public class AddModuleCommand : IEditorCommand
    {
        private readonly CourseEditor _editor;
        private readonly string _moduleName;

        public string Description => $"Add module \"{_moduleName}\"";

        public AddModuleCommand(CourseEditor editor, string moduleName)
        {
            _editor = editor;
            _moduleName = moduleName;
        }

        public void Execute() => _editor.AddModule(_moduleName);
        public void Undo() => _editor.RemoveModule(_moduleName);
    }

    public class RemoveModuleCommand : IEditorCommand
    {
        private readonly CourseEditor _editor;
        private readonly string _moduleName;

        public string Description => $"Remove module \"{_moduleName}\"";

        public RemoveModuleCommand(CourseEditor editor, string moduleName)
        {
            _editor = editor;
            _moduleName = moduleName;
        }

        public void Execute() => _editor.RemoveModule(_moduleName);
        public void Undo() => _editor.AddModule(_moduleName);
    }

    public class RenameModuleCommand : IEditorCommand
    {
        private readonly CourseEditor _editor;
        private readonly string _oldName;
        private readonly string _newName;

        public string Description => $"Rename \"{_oldName}\" → \"{_newName}\"";

        public RenameModuleCommand(CourseEditor editor, string oldName, string newName)
        {
            _editor = editor;
            _oldName = oldName;
            _newName = newName;
        }

        public void Execute() => _editor.RenameModule(_oldName, _newName);
        public void Undo() => _editor.RenameModule(_newName, _oldName);
    }

    // ── Invoker (Command History with Undo/Redo) ───────────────
    public class EditorCommandManager
    {
        private readonly Stack<IEditorCommand> _undoStack = new();
        private readonly Stack<IEditorCommand> _redoStack = new();

        public void Execute(IEditorCommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
            Console.WriteLine($"  ✅ Executed: {command.Description}");
        }

        public void Undo()
        {
            if (_undoStack.Count == 0) { Console.WriteLine("  ⚠ Nothing to undo."); return; }
            var cmd = _undoStack.Pop();
            cmd.Undo();
            _redoStack.Push(cmd);
            Console.WriteLine($"  ↩ Undid: {cmd.Description}");
        }

        public void Redo()
        {
            if (_redoStack.Count == 0) { Console.WriteLine("  ⚠ Nothing to redo."); return; }
            var cmd = _redoStack.Pop();
            cmd.Execute();
            _undoStack.Push(cmd);
            Console.WriteLine($"  ↪ Redid: {cmd.Description}");
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(" COMMAND — LMS Editor with Undo/Redo");
            Console.WriteLine("==========================================\n");

            var editor = new CourseEditor("Design Patterns 101");
            var manager = new EditorCommandManager();

            manager.Execute(new AddModuleCommand(editor, "Introduction"));
            manager.Execute(new AddModuleCommand(editor, "Creational Patterns"));
            manager.Execute(new AddModuleCommand(editor, "Structural Patterns"));
            editor.ShowModules();

            Console.WriteLine();
            manager.Execute(new RenameModuleCommand(editor, "Introduction", "Getting Started"));
            editor.ShowModules();

            Console.WriteLine("\n── Undo last 2 actions ──");
            manager.Undo(); // undo rename
            manager.Undo(); // undo add Structural
            editor.ShowModules();

            Console.WriteLine("\n── Redo 1 action ──");
            manager.Redo(); // redo add Structural
            editor.ShowModules();
        }
    }
}
