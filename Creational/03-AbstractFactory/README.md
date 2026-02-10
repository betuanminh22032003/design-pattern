# Abstract Factory Pattern

## Intent
Provide an interface for creating **families of related objects** without specifying their concrete classes.

## EdTech Scenario
Our LMS supports **Light** and **Dark** themes. Each theme is a family of related UI components (buttons, cards, navigation bars). The Abstract Factory ensures all components within a theme are consistent.

## Key Points
- Factory of factories — creates related product families
- Client code is decoupled from concrete product classes
- Guarantees compatibility between products in the same family
- Adding a new family = add one new factory, no client changes
