# Flyweight Pattern

## Intent
Use sharing to support large numbers of **fine-grained objects** efficiently by sharing common state.

## EdTech Scenario
A quiz engine stores thousands of questions. Many questions share the same **category, difficulty level, and format**. The Flyweight shares this intrinsic state and only stores unique data (question text, answer) externally.

## Key Points
- Intrinsic state (shared) vs Extrinsic state (unique per context)
- Flyweight Factory manages the shared pool
- Dramatically reduces memory for large object counts
- Trade-off: slightly more complex code
