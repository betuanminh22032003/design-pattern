# Composite Pattern

## Intent
Compose objects into **tree structures** to represent part-whole hierarchies. Composite lets clients treat individual objects and compositions uniformly.

## EdTech Scenario
A **Curriculum** is a tree: Program → Courses → Modules → Lessons. We want to call `GetDuration()` on any level and get the total, whether it's a single lesson or an entire program.

## Key Points
- Component interface shared by leaves and composites
- Composites delegate to children recursively
- Great for tree/folder structures, menus, org charts
