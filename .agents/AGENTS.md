# AI Software Engineer Roadmap - Agent Rules & Context

This file contains project-scoped rules and instructions for AI agents working in this repository.

## Repository Overview
- **Owner:** Udit Thakur (4.5+ years experience in C#, .NET, SQL, Blazor, React, Python)
- **Mission:** Comprehensive AI Software Engineer Roadmap & Documentation Hub focusing on architecture, system design, domain-driven design (DDD), clean architecture, and agentic workflows over syntax grind.

## Engineering & Content Guidelines
1. **Style & Aesthetics:** Keep markdown clean, structured, and professional. Avoid excessive emoji or icon bloat.
2. **Primary Language:** All code examples, architectural patterns, and testing snippets must use modern **C# (.NET 8/9)** (records, file-scoped namespaces, nullable reference types, xUnit/NSubstitute/FluentAssertions).
3. **Architecture-First:** Code examples must adhere to SOLID, Clean Architecture, and Domain-Driven Design principles.
4. **AI Integration:** Focus on production-grade AI engineering patterns (MCP, RAG, tool calling, multi-agent orchestration).
5. **Directory Organization:**
   - `docs/`: Technical guides, architectural concepts, and roadmap modules.
   - `examples/`: Clean, runnable C# code snippets illustrating design patterns and AI integrations.
   - `projects/`: Multi-tier project implementations (beginner to real-world).
   - `interview/`: System design & architectural interview preparation.
   - `templates/`, `cheat-sheets/`, `diagrams/`, `prompts/`, `resources/`: Operational assets.

## Continuous Maintenance Rule
As discussions progress and new features/sections are added, update `.agents/AGENTS.md` to reflect new project decisions, conventions, and memory.

## Study Plan & Learning Log
- `docs/00-study-plan/README.md` holds the Dec 2026 to Feb 2027 AI-assisted study plan, schedule, learning rules and the main project spec (natural language to SQL over a financial schema).
- Session notes go in `docs/00-study-plan/02-learning-log.md`. Architecture decisions go in `docs/00-study-plan/01-decision-log.md` (ADR style).
- Progress is tracked in a private Google Sheet linked from the study plan. Update the sheet, not the markdown, when a session is done.
- This repository is public. Use synthetic data only. Never add employer names, client data or confidential code.
- Learning approach: AI writes first drafts, the owner must be able to explain every component out loud. Prefer architecture and design reasoning over syntax.
