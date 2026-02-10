# Visitor Pattern

## Intent
Represent an operation to be performed on elements of an object structure. Visitor lets you define a **new operation without changing the classes** of the elements.

## EdTech Scenario
Student records support multiple report formats: **PDF transcript**, **Excel gradebook**, **JSON API export**. Each format is a Visitor that traverses student data without modifying the student classes.
