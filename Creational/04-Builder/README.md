# Builder Pattern

## Intent
Separate the **construction** of a complex object from its **representation**, allowing the same construction process to create different representations.

## EdTech Scenario
Creating a **Course** involves many optional parts: modules, quizzes, certificates, discussion forums, prerequisites. The Builder lets instructors assemble a course step by step without a constructor with 15 parameters.

## Key Points
- Fluent API makes code readable: `builder.AddModule(...).AddQuiz(...).Build()`
- Director can enforce standard build sequences
- Different builders can produce different representations
- Avoids "telescoping constructor" anti-pattern
