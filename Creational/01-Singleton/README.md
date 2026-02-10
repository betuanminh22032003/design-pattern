# Singleton Pattern

## Intent
Ensure a class has only **one instance** and provide a global point of access to it.

## EdTech Scenario
An online learning platform needs a **single configuration manager** that holds database connection strings, API keys, and feature flags. Every service (enrollment, grading, notification) must read from the same config.

## Key Points
- Private constructor prevents external instantiation
- Thread-safe lazy initialization (using `Lazy<T>` in C#)
- Use sparingly — can introduce hidden coupling

## When to Use
- Logging, configuration, connection pools, caches
- When exactly one object is needed to coordinate actions

## UML
```
┌──────────────────────────┐
│      LmsConfig           │
├──────────────────────────┤
│ - _instance: LmsConfig   │
│ - DbConnection: string   │
│ - MaxStudents: int       │
├──────────────────────────┤
│ + Instance: LmsConfig    │
│ + GetSetting(): string   │
└──────────────────────────┘
```
