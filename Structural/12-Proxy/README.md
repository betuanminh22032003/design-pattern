# Proxy Pattern

## Intent
Provide a **surrogate or placeholder** for another object to control access to it.

## EdTech Scenario
Video lectures are expensive to load (large files). The **Proxy** acts as a stand-in — it shows metadata immediately but only loads the actual video when the student hits "Play" (lazy loading). It can also check if the student has access (protection proxy).

## Key Points
- Same interface as the real object
- Types: Virtual (lazy load), Protection (access control), Remote, Logging
- Client doesn't know if it's talking to real object or proxy
