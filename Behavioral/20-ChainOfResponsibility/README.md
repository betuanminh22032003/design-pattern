# Chain of Responsibility Pattern

## Intent
Avoid coupling the sender of a request to its receiver by giving more than one object a chance to handle the request. **Chain** the receiving objects and pass the request along until one handles it.

## EdTech Scenario
A student support ticket is first handled by a **Bot**, then escalated to a **Teaching Assistant**, then to an **Instructor**, and finally to the **Department Head** if unresolved.
