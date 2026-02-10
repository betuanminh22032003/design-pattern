# 🎓 Master All 23 GoF Design Patterns in 1 Week (C# / EdTech Domain)

## 7-Day Learning Plan

| Day | Category | Patterns | Focus |
|-----|----------|----------|-------|
| **1** | Creational | Singleton, Factory Method | Object creation basics |
| **2** | Creational | Abstract Factory, Builder, Prototype | Advanced creation |
| **3** | Structural | Adapter, Bridge, Composite | Interface & structure |
| **4** | Structural | Decorator, Facade, Flyweight, Proxy | Wrapping & access |
| **5** | Behavioral | Observer, Strategy, Command | Core behaviors |
| **6** | Behavioral | State, Template Method, Iterator, Mediator | Flow control |
| **7** | Behavioral | Chain of Responsibility, Memento, Visitor, Interpreter | Advanced behaviors |

## Folder Structure

```
design-pattern/
├── Creational/
│   ├── 01-Singleton/          → Single configuration manager
│   ├── 02-FactoryMethod/      → Course content creator
│   ├── 03-AbstractFactory/    → UI theme factory for LMS
│   ├── 04-Builder/            → Course builder
│   └── 05-Prototype/          → Assignment template cloner
├── Structural/
│   ├── 06-Adapter/            → Legacy gradebook adapter
│   ├── 07-Bridge/             → Notification system bridge
│   ├── 08-Composite/          → Curriculum tree structure
│   ├── 09-Decorator/          → Course feature decorator
│   ├── 10-Facade/             → Enrollment facade
│   ├── 11-Flyweight/          → Quiz question pool
│   └── 12-Proxy/              → Video lecture proxy
├── Behavioral/
│   ├── 13-Observer/           → Student progress notifier
│   ├── 14-Strategy/           → Grading strategy
│   ├── 15-Command/            → LMS action commands
│   ├── 16-State/              → Course lifecycle state
│   ├── 17-TemplateMethod/     → Assessment template
│   ├── 18-Iterator/           → Playlist iterator
│   ├── 19-Mediator/           → Classroom chat mediator
│   ├── 20-ChainOfResponsibility/ → Support ticket handler
│   ├── 21-Memento/            → Draft essay saver
│   ├── 22-Visitor/            → Report generator visitor
│   └── 23-Interpreter/        → Quiz formula interpreter
```

## How to Run

Each pattern has a standalone `Program.cs`. Run any pattern with:

```bash
cd <PatternFolder>
dotnet run
```

## Quick Cheat Sheet

### Creational — *How objects are created*
| Pattern | One-Liner | EdTech Example |
|---------|-----------|----------------|
| Singleton | One instance only | App configuration |
| Factory Method | Subclass decides which class to create | Video vs PDF course creator |
| Abstract Factory | Family of related objects | Light/Dark LMS theme |
| Builder | Step-by-step complex object | Build a course with modules |
| Prototype | Clone existing object | Copy assignment templates |

### Structural — *How objects are composed*
| Pattern | One-Liner | EdTech Example |
|---------|-----------|----------------|
| Adapter | Convert interface A → B | Legacy gradebook integration |
| Bridge | Separate abstraction from implementation | Notification (Email/SMS) × (Student/Teacher) |
| Composite | Tree structure | Curriculum → Module → Lesson |
| Decorator | Add behavior dynamically | Add certificate, discussion to a course |
| Facade | Simple interface to complex system | One-click enrollment |
| Flyweight | Share common state | Reuse quiz question objects |
| Proxy | Placeholder / access control | Lazy-load video lectures |

### Behavioral — *How objects communicate*
| Pattern | One-Liner | EdTech Example |
|---------|-----------|----------------|
| Observer | Notify dependents on change | Progress update → teacher, parent, dashboard |
| Strategy | Swap algorithm at runtime | Percentage vs letter grading |
| Command | Encapsulate request as object | Undo/redo in LMS editor |
| State | Behavior changes with state | Course: Draft → Published → Archived |
| Template Method | Skeleton with customizable steps | Quiz vs Essay assessment flow |
| Iterator | Sequential access | Lesson playlist navigation |
| Mediator | Central communication hub | Classroom chat room |
| Chain of Responsibility | Pass request along chain | Support: Bot → TA → Instructor |
| Memento | Save/restore state | Draft essay auto-save |
| Visitor | Add operations without modifying classes | Generate PDF/Excel reports |
| Interpreter | Grammar/language rules | Parse quiz scoring formulas |
