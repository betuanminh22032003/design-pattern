# Prototype Pattern

## Intent
Create new objects by **cloning** an existing instance (the prototype), avoiding costly creation from scratch.

## EdTech Scenario
An instructor creates a **template assignment** with rubrics, due-date rules, and formatting. Instead of recreating everything from scratch each semester, they **clone** the template and customize the copy.

## Key Points
- Implement `ICloneable` or a custom `Clone()` method
- Shallow vs Deep copy matters (watch out for reference types)
- Useful when object creation is expensive
- Prototype Registry can store named prototypes for reuse
