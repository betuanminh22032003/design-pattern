# Factory Method Pattern

## Intent
Define an interface for creating an object, but let **subclasses decide** which class to instantiate.

## EdTech Scenario
Our LMS supports different **course content types** — Video courses and PDF-based reading courses. The platform doesn't know in advance which type an instructor will create. Each content type has its own creation logic.

## Key Points
- Creator declares the factory method (abstract or virtual)
- Concrete creators override to produce specific products
- Client code works with the abstract product interface
- Open/Closed Principle: add new types without modifying existing code

## When to Use
- When you don't know ahead of time the exact class to create
- When subclasses should specify the objects they create
