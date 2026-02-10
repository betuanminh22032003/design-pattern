# Facade Pattern

## Intent
Provide a **unified simple interface** to a set of interfaces in a subsystem. Facade defines a higher-level interface that makes the subsystem easier to use.

## EdTech Scenario
Enrolling a student involves multiple subsystems: verify prerequisites, process payment, create student record, send welcome email, grant course access. The **EnrollmentFacade** gives a single `Enroll()` method.

## Key Points
- Simplifies complex subsystems for the client
- Doesn't prevent direct access to subsystems if needed
- Reduces coupling between client and subsystem
