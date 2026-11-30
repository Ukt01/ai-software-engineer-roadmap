# Study Plan: Dec 2026 to Feb 2027

An AI-assisted learning plan for becoming an engineer who ships AI features on top of a .NET stack. It runs from Nov 30, 2026 to Feb 28, 2027 and feeds Stage 6 (AI Native Engineer) of the [roadmap](../../ROADMAP.md).

**Tracker:** [AI Upskilling Tracker (Google Sheet)](https://docs.google.com/spreadsheets/d/1qHsiIWk0hZkyUvNzPDwq3NSnefJNC86cDY12Di5sVsk/edit) has one row per session (65 in total), a status dropdown, and an Overview tab with progress. The sheet is private, so only the owner can open it. This page is the readable summary.

---

## Goal

- Build and ship one portfolio-grade AI project: natural language to SQL over a financial schema.
- Be able to explain every component of it, including the trade-offs, without notes.
- Be interview-ready on RAG, Semantic Kernel, function calling and AI system design by the end of February 2027.

## Starting Point

- Stack: C#, ASP.NET Core, Blazor, Dapper, SQL Server.
- Domain: ERP and financial products.
- Gap: LLM APIs, RAG, Semantic Kernel, agents, basic Python, and deploying AI features on Azure.

## Skills, in Order

1. Semantic Kernel (or Microsoft's agent framework), because it fits the .NET background.
2. RAG fundamentals: embeddings, vector search, chunking, evaluation. Options: SQL Server vector support, Azure AI Search.
3. Enough Python to read and adjust AI tooling. Not a stack switch.
4. Basic cloud and deployment on Azure, so the project actually ships.

---

## How to Learn (AI-Assisted)

Typing every line by hand is no longer the valuable part. Knowing what to build, judging whether the code is right, and debugging it when it is wrong is. The rules:

1. **Let AI write the first draft, but explain every part before keeping it.** If you cannot explain it, ask the AI to teach that part, then rewrite it in your own words.
2. **Learn the concepts by hand once.** Embeddings, retrieval, why a prompt fails, how to evaluate an answer. These are what interviews test.
3. **The close-the-AI test.** After each component, close the AI and explain it out loud: why it is built that way and what breaks if you change it.
4. **Write a few core pieces by hand.** A basic RAG pipeline and one Semantic Kernel plugin, even if it is slow. This keeps judgment sharp.
5. **Debug without help sometimes.** Find the root cause first, then ask the AI.
6. **Focus on design over syntax.** Data flow, schema, error handling, evaluation.
7. **Build, do not binge courses.** Pick the small project, get stuck, and learn only what unblocks you.
8. **Document what you build.** Short notes on why you chose something become interview answers.

Work habit: use real work problems as practice (bug fixes, features, architecture discussions) and keep notes on what you asked the AI, what it got wrong, and how you fixed it. Never put confidential code or client data in this repo. Use synthetic data only.

---

## Schedule

| When | Time | Use |
| :--- | :--- | :--- |
| Mon, Wed, Fri | 10:00 PM to 11:30 PM | Core session (90 min) |
| Tue, Thu | Free | Make-up days for missed sessions |
| Sat, Sun | 10:00 AM to 4:00 PM | Long build blocks; extra time is a bonus |

Core session structure:

- 20 min: revise and explain yesterday's work out loud.
- 60 min: build with AI assistance.
- 10 min: notes on what the AI got wrong and why (goes into the [learning log](02-learning-log.md)).

Calendar reminders are set for the same slots. The calendar is a reminder only; progress is tracked in the sheet.

---

## Month 1: December (Foundations)

| Week | Dates | Focus | Build |
| :---: | :--- | :--- | :--- |
| 1 | Nov 30 - Dec 6 | LLM basics, Azure OpenAI from C#, system prompts, conversation history, retries | C# console chatbot with history |
| 2 | Dec 7 - 13 | Structured output, function calling | Assistant that answers questions through a SQL tool |
| 3 | Dec 14 - 20 | Semantic Kernel: plugins, memory, filters, planning | Rebuild the assistant in Semantic Kernel; write a raw API vs Semantic Kernel comparison |
| 4 | Dec 21 - 27 | Embeddings, chunking, vector stores | RAG app over synthetic policy documents, with citations |
| 5 | Dec 28 - Jan 3 | Retrieval quality, RAG evaluation, Python basics | Month 1 wrap-up and README |

## Month 2: January (Main Project)

| Week | Dates | Focus | Build |
| :---: | :--- | :--- | :--- |
| 6 | Jan 4 - 10 | Project design, sample financial schema, schema-aware prompting | First version: question to SQL to results |
| 7 | Jan 11 - 17 | SQL safety, ambiguous questions, self-correction, test set | Evaluation runner and accuracy report |
| 8 | Jan 18 - 24 | Logging, token and cost tracking, queue-based flow, Blazor UI | Queue and UI integrated, end-to-end test |
| 9 | Jan 25 - 31 | Fix failure cases, README, demo video | Push to GitHub; write 2 architecture decision stories |

## Month 3: February (Deploy and Interview Prep)

| Week | Dates | Focus | Build |
| :---: | :--- | :--- | :--- |
| 10 | Feb 1 - 7 | Azure deployment: App Service, Key Vault, configuration | Deploy the project; add one agent feature that calls multiple tools |
| 11 | Feb 8 - 14 | Interview prep: project walkthrough, RAG failure modes | Mock interview 1 |
| 12 | Feb 15 - 21 | Interview prep: Semantic Kernel, function calling, system design with queues, retries and cost control, SQL and .NET fundamentals | Mock interview 2 |
| 13 | Feb 22 - 28 | Interview prep: architecture decision stories, final project walkthrough | Mock interview 3; plan March |

---

## Main Project: Natural Language to SQL over a Financial Schema

A user asks a question in plain English. The system turns it into a safe SQL query over a financial schema, runs it, and returns the result.

- **Schema:** synthetic members, accounts, loans and transactions with seed data.
- **Prompting:** give the model only the relevant tables and columns.
- **Safety:** read-only access, query validation, unsafe statements blocked.
- **Evaluation:** a test set of 30 to 50 questions with expected results, an evaluation runner, and an accuracy report that shows where it fails.
- **Production concerns:** logging, token and cost tracking, audit trail, a queue-based flow for slow LLM calls, a simple Blazor UI.
- **Delivery:** deployed on Azure, README (problem, architecture, decisions, results, limitations), a 3 to 5 minute demo video.
- **Stretch:** one agent feature where the model calls multiple tools.

## Where Things Go in This Repo

| Output | Location |
| :--- | :--- |
| Concept notes and weekly guides | [docs/07-stage-6-ai-native-engineer/](../07-stage-6-ai-native-engineer/) |
| Small runnable code samples | [examples/10-ai-agents/](../../examples/10-ai-agents/) |
| The main project | [projects/02-intermediate/](../../projects/02-intermediate/) |
| Interview answers and stories | [interview/06-ai-interviews/](../../interview/06-ai-interviews/) and [interview/04-architecture/](../../interview/04-architecture/) |
| Session notes | [02-learning-log.md](02-learning-log.md) |
| Architecture decisions | [01-decision-log.md](01-decision-log.md) |

## Interview Story Format

Turn each real architecture discussion into a short story:

1. The problem.
2. The options compared.
3. The trade-offs: cost, maintenance, scaling, team skills.
4. What was chosen and why.

One or two of these, told clearly, are stronger than a list of technologies.

## AI Tooling Approach

- Keep a library of skill files (SKILL.md format) that guide AI-assisted design and development output.
- The frontend design skill file emphasizes intentional, distinctive interfaces over generic AI-generated looks.
- Treat the AI as a collaborator that is directed and reviewed, not a replacement for understanding.
