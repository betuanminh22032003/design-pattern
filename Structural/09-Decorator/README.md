# Decorator Pattern

## Intent
Attach additional responsibilities to an object **dynamically**. Decorators provide a flexible alternative to subclassing.

## EdTech Scenario
A base course can be enhanced with features: **Certificate**, **Discussion Forum**, **Live Sessions**. Each feature wraps the course and adds behavior without modifying the original class.

## Key Points
- Same interface as the wrapped object
- Stack decorators: Course + Certificate + Discussion
- Open/Closed: add features without changing existing code
- Russian-doll nesting
