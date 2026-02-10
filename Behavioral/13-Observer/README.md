# Observer Pattern

## Intent
Define a **one-to-many dependency** between objects so that when one object changes state, all its dependents are notified automatically.

## EdTech Scenario
When a student completes an assignment, multiple systems react: the **teacher dashboard** updates, the **parent notification** fires, the **analytics engine** records progress, and the **leaderboard** refreshes.

## Key Points
- Publisher/Subscriber (pub/sub) model
- Loose coupling — subject doesn't know concrete observers
- C# has built-in `event` and `delegate` for this pattern
- Be careful of memory leaks (dangling subscriptions)
