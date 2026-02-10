# Adapter Pattern

## Intent
Convert the interface of a class into another interface that clients expect. Adapter lets classes work together that couldn't otherwise because of incompatible interfaces.

## EdTech Scenario
Our new LMS needs to integrate with a **legacy gradebook system** that uses a completely different API. The Adapter wraps the old system so our new code can use it seamlessly.

## Key Points
- "Translator" between two incompatible interfaces
- Object Adapter (composition) vs Class Adapter (inheritance)
- Commonly used for legacy system integration
