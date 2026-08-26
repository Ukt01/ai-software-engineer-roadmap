# SOLID Principles — C# (.NET 8/9) Reference Examples

Production-grade code examples demonstrating each of the 5 SOLID principles in modern **C# (.NET 8/9)**.

---

## Directory Structure

```
examples/01-solid/
├── 01_single_responsibility/    # SRP: Order orchestration vs invoice/notification
│   └── OrderProcessor.cs
├── 02_open_closed/              # OCP: Strategy pattern discount calculation
│   └── DiscountCalculator.cs
├── 03_liskov_substitution/      # LSP: Segregated read/write storage hierarchies
│   └── DocumentStorage.cs
├── 04_interface_segregation/    # ISP: Focused device & reporting interfaces
│   └── DeviceManager.cs
├── 05_dependency_inversion/     # DIP: Inversion of control & DI container registration
│   └── NotificationService.cs
└── README.md
```

---

## Quick Concepts & C# Idioms

1. **SRP (Single Responsibility):** Keep classes focused on one actor/responsibility using records and focused domain handlers.
2. **OCP (Open / Closed):** Add new features by adding classes with polymorphism & Strategy Pattern (e.g. `IEnumerable<IDiscountStrategy>`).
3. **LSP (Liskov Substitution):** Subclasses must strictly satisfy base class contracts. Split interfaces rather than throwing `NotSupportedException`.
4. **ISP (Interface Segregation):** Keep interfaces cohesive and minimal (`IPrinter`, `IScanner`); avoid bloated "god" interfaces.
5. **DIP (Dependency Inversion):** Depend on interfaces; wire dependencies via .NET `Microsoft.Extensions.DependencyInjection`.
