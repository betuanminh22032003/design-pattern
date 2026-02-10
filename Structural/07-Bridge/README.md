# Bridge Pattern

## Intent
Decouple an **abstraction** from its **implementation** so the two can vary independently.

## EdTech Scenario
Notifications in our LMS have two dimensions: **who** (Student, Teacher) and **how** (Email, SMS, Push). Without Bridge, we'd need StudentEmailNotification, StudentSmsNotification, TeacherEmailNotification, ... — an explosion of classes. Bridge separates the two hierarchies.

## Key Points
- Two orthogonal dimensions → two separate hierarchies
- Abstraction holds a reference to the implementation
- Avoids class explosion from combining variations
- "Prefer composition over inheritance"
