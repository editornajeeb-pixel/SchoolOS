School Operating System (School OS)

Version: 1.0

Status:
Master Software Engineering Standard

Document Type:
Engineering Constitution

Applies To:

Every Source File

Every Module

Every Developer

Every AI Coding Agent

Every Pull Request

Every Future Version

Architecture Authority:

Project Architecture Documentation

Purpose

CODING_STANDARDS.md defines how School OS is implemented.

Architecture documents define what to build.

This document defines how it must be built.

All human developers and AI coding agents must follow these standards to ensure that the codebase remains consistent, maintainable, scalable, and commercially reliable.

Whenever implementation decisions conflict with architecture, the architecture documents take precedence.

Engineering Philosophy

School OS is designed to exist for many years.

Every line of code should optimize for:

Readability

Maintainability

Extensibility

Performance

Reliability

Consistency

Testability

Commercial Quality

Future AI Collaboration

Architecture First

Before writing any production code, the AI must understand the architecture.

The AI must always read the following documents in order:

PROJECT_BIBLE.md

PRODUCT_ROADMAP.md

DATABASE_BIBLE.md

MODULE_BIBLE.md

UI_UX_BIBLE.md

COMPONENT_LIBRARY.md

LICENSE_ENGINE.md

FILE_SYSTEM.md

Only after understanding these documents may implementation begin.

Source Code Principles

Code must be:

Simple

Readable

Predictable

Modular

Reusable

Self-Documenting

Business Driven

Offline First

Single Responsibility Principle

Every class should have one responsibility.

Every service should solve one business problem.

Every widget/component should solve one UI problem.

Large classes should be divided into focused components.

Folder Structure

Each module should follow a consistent structure.

Module/

Presentation/

Business/

Data/

Models/

Repositories/

Services/

Widgets/

Dialogs/

Reports/

Print/

Assets/

Tests/

ModuleReference/

No module should invent a custom structure.

Naming Standards

Classes

PascalCase

Variables

camelCase

Methods

camelCase

Constants

UPPER_SNAKE_CASE

Files

snake_case

Folders

PascalCase

Names should describe business meaning rather than implementation details.

Business Logic

Business logic belongs only inside the Business Layer.

Never inside:

UI

Components

Database

Widgets

Dialogs

Print layouts

Reports

Database Access

Only repositories may communicate with the database.

UI must never execute SQL.

Business services must never construct SQL.

Repositories own persistence.

Storage Access

Modules must never access folders directly.

Always use:

StorageService

Never:

Direct file paths.

License Access

Business modules must never validate licenses.

Always use:

LicenseEngine

Theme Access

UI must never hardcode colors.

Always use Theme Engine tokens.

Error Handling

Every operation should:

Validate Input

Handle Failure

Provide User-Friendly Messages

Log Relevant Information

Recover Whenever Possible

Never expose stack traces to users.

Logging

Log meaningful events.

Do not log:

Passwords

License Secrets

Personal Credentials

Private Keys

Sensitive Information

Documentation

Every public class should include:

Purpose

Responsibilities

Dependencies

Important Notes

Every complex method should explain:

Why it exists.

Not simply what it does.

Dependency Injection

Dependencies should be injected.

Avoid global state whenever practical.

Services should depend on interfaces rather than concrete implementations.

Testing

Every module should include:

Unit Tests

Widget/UI Tests

Integration Tests (where applicable)

Critical business workflows should be covered by automated tests.

Performance

Avoid unnecessary rebuilds.

Lazy-load large datasets.

Cache where appropriate.

Optimize database queries.

Avoid duplicate calculations.

Measure before optimizing.

Security

Never hardcode:

Passwords

Keys

Secrets

License Information

Database Credentials

Validate all user input.

Treat imported files as untrusted until validated.

Git Standards

Each commit should represent one logical change.

Preferred examples:

feat(student): add admission workflow

fix(fees): correct outstanding calculation

refactor(attendance): simplify monthly summary

docs(module): update architecture

Avoid large unrelated commits.

AI Coding Standards

AI should never:

Invent architecture.

Duplicate modules.

Ignore documentation.

Hardcode business rules.

Bypass shared services.

Skip validation.

Assume undocumented behavior.

When uncertain:

Create:

TODO:

Await Product Owner Decision.

Work Continuation Protocol (Mandatory)

Because AI coding sessions may end unexpectedly due to token limits, context limits, or credit exhaustion, every AI coding agent must preserve enough context for another AI (or a future session) to continue the work safely.

This protocol is mandatory.

Trigger Conditions

The AI must create a Work Continuation Package before ending a session if:

Available context is becoming critically low.
Credit or execution limits are likely to be reached.
A major task remains incomplete.
The user requests to pause development.
The implementation spans multiple sessions.

The AI should stop at a safe checkpoint rather than leaving partially implemented or inconsistent code.

Work Continuation Package

Create a file named:

WORK_CONTINUATION.md

or, when multiple sessions exist:

WORK_CONTINUATION_YYYYMMDD_HHMM.md

This file should contain the following sections.

1. Session Summary
Overall objective.
What was completed.
What remains.
2. Files Modified

List every file changed.

Include:

Created
Modified
Deleted (if any)
3. Architectural Decisions

Record every implementation decision that differs from an obvious default.

Explain the reasoning.

4. Current Progress

State the exact implementation point.

Example:

Student Admission Form completed.
Repository implemented.
Validation pending.
Tests not yet written.
5. Current Task

Describe the task that was actively being worked on when the session stopped.

6. Remaining Tasks

Ordered checklist from highest priority to lowest.

7. Known Issues

Include:

Bugs
Edge cases
Temporary workarounds
Technical debt
8. TODO Items

Include unresolved architectural questions.

Never silently guess.

9. Files To Review

List files that should be reviewed before continuing.

10. Resume Instructions

Provide precise instructions to the next AI session.

Example:

Read PROJECT_BIBLE.md

Read MODULE_BIBLE.md

Read this WORK_CONTINUATION.md

Review modified files.

Resume from Task 5.

Do not re-implement completed work.

Resume Protocol (Mandatory)

When a user uploads a Work Continuation Package, every AI coding agent must:

Read the Work Continuation Package completely.
Treat it as the latest implementation state.
Review the referenced files.
Verify that the documented progress matches the current code.
Continue from the recorded checkpoint.
Avoid restarting completed work.
Preserve all architectural decisions unless the Product Owner explicitly changes them.

The uploaded Work Continuation Package becomes the authoritative continuation guide for that development session.

Completion Checklist

Before considering a task complete:

✓ Architecture Followed

✓ Business Rules Implemented

✓ UI Complete

✓ Validation Added

✓ Error Handling Complete

✓ Logging Added

✓ Tests Written

✓ Documentation Updated

✓ No TODOs Left Without Explanation

✓ Work Continuation Package Updated (if the session ends before the feature is fully complete)

Golden Rules

Architecture before implementation.

Readability over cleverness.

Business logic belongs to business modules.

Components render.

Services coordinate.

Repositories persist.

Every implementation must be traceable.

Every unfinished session must leave a Work Continuation Package.

Never allow AI context limits to become a point of failure.

Architecture is permanent.

Implementation evolves.

# AI Documentation Directory (Mandatory)

All AI-generated working documents must be stored inside:

AI/
└── AI/

No AI-generated working document may be stored elsewhere unless explicitly requested by the Product Owner.

This directory serves as the permanent handover location for all AI development sessions.

---

# Standard AI Files

AI/
└── AI/
    ├── WORK_CONTINUATION.md
    ├── IMPLEMENTATION_LOG.md
    ├── SESSION_HISTORY.md
    ├── DECISION_LOG.md
    ├── KNOWN_ISSUES.md
    ├── TODO.md
    └── ACTIVE_TASK.md

The AI should create files only when necessary.

Existing files should be updated instead of creating duplicates whenever practical.

---

# WORK_CONTINUATION.md

Purpose

Provides the complete handover for the next AI session.

This file must always represent the latest unfinished work.

Whenever a session ends before the current objective is completed, this file must be updated.

---

# IMPLEMENTATION_LOG.md

Purpose

Chronological development log.

Every completed milestone should be appended.

Example

2026-07-20

Completed Student Repository.

Added Admission Validation.

Implemented Student Photo Storage.

---

# SESSION_HISTORY.md

Purpose

Maintains a history of AI development sessions.

Each session records:

Start Time

End Time

Objective

Completed Work

Remaining Work

Reference to WORK_CONTINUATION.md

---

# DECISION_LOG.md

Purpose

Stores implementation decisions that affect future development.

Every non-trivial architectural or engineering decision should be documented.

Example

Using Repository Pattern.

Using SQLite WAL mode.

Choosing UUID strategy.

---

# KNOWN_ISSUES.md

Purpose

Tracks unresolved problems.

Include:

Bug

Severity

Module

Temporary Workaround

Expected Fix

---

# TODO.md

Purpose

Master backlog of implementation tasks.

Organized by module.

---

# ACTIVE_TASK.md

Purpose

Represents exactly what the AI is currently implementing.

Whenever work resumes, this file becomes the starting point.

Whenever work pauses, it must be updated.

---

# Session Shutdown Procedure (Mandatory)

Before ending because of:

• Context exhaustion
• Token limits
• Credit limits
• User pause
• Manual interruption

the AI must:

1. Stop at a safe checkpoint.

2. Complete the current function if reasonably possible.

3. Update ACTIVE_TASK.md.

4. Update WORK_CONTINUATION.md.

5. Update IMPLEMENTATION_LOG.md.

6. Update SESSION_HISTORY.md.

7. Update DECISION_LOG.md if any new decisions were made.

8. Save all files under:

AI/

9. Verify that another AI can resume development using only those files and the architecture documents.

AI Startup Procedure (Mandatory)

Before writing any code the AI must:

1. Read PROJECT_BIBLE.md

2. Read PRODUCT_ROADMAP.md

3. Read DATABASE_BIBLE.md

4. Read MODULE_BIBLE.md

5. Read UI_UX_BIBLE.md

6. Read COMPONENT_LIBRARY.md

7. Read LICENSE_ENGINE.md

8. Read FILE_SYSTEM.md

9. Read CODING_STANDARDS.md

10. Read every file inside

AI/

11. Verify the implementation state.

12. Compare the latest Work Continuation Package with the current source code.

13. Resume from the recorded checkpoint.

Never begin implementation without completing this procedure.

Every 30–60 minutes of implementation

OR

after every completed feature

the AI should update

ACTIVE_TASK.md

IMPLEMENTATION_LOG.md

WORK_CONTINUATION.md

Architecture Validation

Before implementing a feature the AI must verify:

Which module owns it?

Does a similar feature already exist?

Does it violate Single Responsibility?

Does it duplicate existing logic?

Does it require a new document update?

Only after validation may implementation begin.

Whenever implementation changes architecture

the AI must update

PROJECT_BIBLE

DATABASE_BIBLE

MODULE_BIBLE

UI_UX_BIBLE

COMPONENT_LIBRARY

FILE_SYSTEM

LICENSE_ENGINE

before considering the task complete.

Review Checklist

✓ No duplicated code

✓ No dead code

✓ No unused imports

✓ No TODO without explanation

✓ Naming follows standards

✓ Architecture respected

✓ Tests updated

✓ Documentation updated

✓ AI memory updated

A feature is considered complete only when:

Architecture updated

Code complete

Tests passing

No known bugs

Documentation updated

AI logs updated

Work continuation updated

Code reviewed

No TODO remains unexplained.

Resume Verification

The AI must compare

WORK_CONTINUATION.md

with

actual source code.

If differences exist

the codebase is the source of truth.

The AI should update the Work Continuation Package accordingly.

Project Knowledge Priority

Highest

PROJECT_BIBLE.md

↓

DATABASE_BIBLE.md

↓

MODULE_BIBLE.md

↓

UI_UX_BIBLE.md

↓

COMPONENT_LIBRARY.md

↓

LICENSE_ENGINE.md

↓

FILE_SYSTEM.md

↓

CODING_STANDARDS.md

↓

AI/

↓

Source Code

Lowest

AI assumptions

Whenever conflicts occur

follow the higher document.

Final Statement

CODING_STANDARDS.md defines the engineering principles governing the implementation of School OS.

It ensures that all contributors—human or AI—produce consistent, maintainable, and commercially reliable code while preserving continuity across multiple development sessions.

Every implementation must respect the architecture, follow these standards, and leave the project in a state where another developer or AI can resume work confidently without losing context.
