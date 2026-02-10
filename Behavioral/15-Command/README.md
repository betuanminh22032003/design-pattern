# Command Pattern

## Intent
Encapsulate a request as an **object**, letting you parameterize clients with different requests, queue or log requests, and support **undo** operations.

## EdTech Scenario
An LMS content editor supports undo/redo. Each action (Add Module, Remove Module, Rename Module) is a Command object with `Execute()` and `Undo()` methods.
