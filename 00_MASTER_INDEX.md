# MASTER_INDEX.md

---

# School Operating System (School OS)

Version: 1.0

Status:
Master Documentation Index

Document Type:
Project Navigation Guide

Purpose:

MASTER_INDEX.md serves as the entry point for the entire School OS documentation system.

It explains:

- Project structure
- Documentation hierarchy
- Reading order
- When each document should be consulted
- AI startup procedure
- AI resume procedure
- Documentation responsibilities

Every AI coding agent and human developer must read this document before beginning any work.

---

# Documentation Philosophy

School OS is designed to be developed over many years by multiple developers and AI coding agents.

Instead of storing project knowledge inside conversations, all permanent knowledge is stored inside documentation.

The documentation is considered the project's permanent memory.

Source code implements the documentation.

Documentation governs the source code.

---

# Project Documentation Structure

Project Root/

│

├── Architecture/

│   ├── MASTER_INDEX.md

│   ├── PROJECT_BIBLE.md

│   ├── PRODUCT_ROADMAP.md

│   ├── DATABASE_BIBLE.md

│   ├── MODULE_BIBLE.md

│   ├── UI_UX_BIBLE.md

│   ├── COMPONENT_LIBRARY.md

│   ├── LICENSE_ENGINE.md

│   ├── FILE_SYSTEM.md

│   └── CODING_STANDARDS.md

│

└── AI/

    ├── ACTIVE_TASK.md

    ├── WORK_CONTINUATION.md

    ├── IMPLEMENTATION_LOG.md

    ├── SESSION_HISTORY.md

    ├── DECISION_LOG.md

    ├── KNOWN_ISSUES.md

    └── TODO.md

---

# Documentation Hierarchy

When two documents conflict, follow this priority order.

Highest Priority

MASTER_INDEX.md

↓

PROJECT_BIBLE.md

↓

PRODUCT_ROADMAP.md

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

↓

AI Assumptions

Lowest Priority

AI assumptions must never override documented architecture.

---

# ADR Governance

`Architecture/ADR/` contains implementation decisions. An approved ADR is binding within its stated scope, but never overrides the higher-priority master architecture documents. When an ADR would conflict with them, update the ADR or obtain Product Owner approval for an explicit architecture amendment.

All coding sessions must read every approved ADR relevant to the assigned task.

---

# Document Responsibilities

---

MASTER_INDEX.md

Purpose

Project navigation.

Defines the documentation system.

Read:

Every session.

---

PROJECT_BIBLE.md

Purpose

Defines the project's vision, philosophy and architecture.

Read when:

Starting new development.

Changing architecture.

Making major decisions.

---

PRODUCT_ROADMAP.md

Purpose

Defines the development roadmap.

Read when:

Planning features.

Prioritizing work.

Scheduling milestones.

---

DATABASE_BIBLE.md

Purpose

Defines the business data model.

Read when:

Creating entities.

Repositories.

Relationships.

Validation.

Database migrations.

---

MODULE_BIBLE.md

Purpose

Defines business modules.

Read when:

Creating features.

Building workflows.

Adding functionality.

---

UI_UX_BIBLE.md

Purpose

Defines user experience principles.

Read when:

Creating screens.

Improving usability.

Designing layouts.

---

COMPONENT_LIBRARY.md

Purpose

Defines reusable UI components.

Read when:

Creating widgets.

Dialogs.

Forms.

Tables.

Navigation.

---

LICENSE_ENGINE.md

Purpose

Defines licensing architecture.

Read when:

Activation.

License validation.

Feature locking.

Trial mode.

Commercial editions.

---

FILE_SYSTEM.md

Purpose

Defines storage architecture.

Read when:

Import.

Export.

Backup.

Restore.

Assets.

Photos.

Documents.

---

CODING_STANDARDS.md

Purpose

Defines implementation rules.

Read:

Every coding session.

---

AI/

Purpose

Stores implementation memory.

Read:

Before resuming development.

Update:

During implementation.

---

# AI Startup Procedure (Mandatory)

Before writing any production code the AI must:

Step 1

Read MASTER_INDEX.md.

Step 2

Read all AI/ files.

Step 3

Identify the current implementation state.

Step 4

Read only the architecture documents required for the assigned task.

Step 5

Verify there are no conflicting implementation notes.

Step 6

Resume from ACTIVE_TASK.md.

Only then may implementation begin.

---

# AI Resume Procedure

When resuming development:

Read:

ACTIVE_TASK.md

WORK_CONTINUATION.md

IMPLEMENTATION_LOG.md

SESSION_HISTORY.md

KNOWN_ISSUES.md

DECISION_LOG.md

TODO.md

Verify:

Current source code matches documentation.

If inconsistencies exist:

Update documentation.

Never ignore differences.

---

# Choosing Which Documents To Read

Example:

Task

Create Student Admission

Read

DATABASE_BIBLE.md

MODULE_BIBLE.md

CODING_STANDARDS.md

AI/

---------------------------

Task

Design Dashboard

Read

UI_UX_BIBLE.md

COMPONENT_LIBRARY.md

CODING_STANDARDS.md

AI/

---------------------------

Task

Implement Licensing

Read

LICENSE_ENGINE.md

PROJECT_BIBLE.md

CODING_STANDARDS.md

AI/

---------------------------

Task

Backup System

Read

FILE_SYSTEM.md

DATABASE_BIBLE.md

CODING_STANDARDS.md

AI/

---------------------------

Task

Major Architecture Changes

Read

Every Architecture Document

---

# Documentation Update Rules

Whenever implementation changes:

Architecture

Business Rules

Database

UI

Components

Storage

Licensing

Coding Standards

the corresponding documentation must be updated before the task is considered complete.

Documentation is not optional.

Documentation is part of implementation.

---

# AI Session Memory

AI/

represents the project's persistent AI memory.

It should always contain the latest implementation state.

AI should never rely on conversation history when project documentation exists.

Documentation always takes precedence.

---

# Documentation Lifecycle

Architecture Documents

Rarely change.

Only when architecture evolves.

AI Documents

Frequently updated.

After every significant implementation milestone.

Source Code

Continuously updated.

Must remain synchronized with documentation.

---

# Project Workflow

1.

Read MASTER_INDEX.md

↓

2.

Read AI/

↓

3.

Read Relevant Architecture Documents

↓

4.

Understand Current Task

↓

5.

Implement Feature

↓

6.

Write Tests

↓

7.

Update Documentation

↓

8.

Update AI/

↓

9.

Review

↓

10.

Complete Task

---

# AI Development Principles

The AI should:

Think before coding.

Reuse before creating.

Read before modifying.

Validate before implementing.

Document before finishing.

Pause safely before ending.

Resume accurately.

Leave the project in a better state than it was found.

---

# Golden Rules

MASTER_INDEX.md is always the first document.

Architecture governs implementation.

Documentation governs architecture.

AI memory lives inside AI/.

Source code should never become the only source of truth.

Every implementation should be reproducible.

Every unfinished session should be recoverable.

Every completed feature should be documented.

Never duplicate architecture.

Never bypass documentation.

Never rely on assumptions.

---

## Architecture Decision Records

The following ADRs are approved and constitute the official engineering decisions for School OS.

ADR-001 Technology Stack
Status: Approved

ADR-002 Database Contracts
Status: Approved

ADR-003 Security and Cryptography
Status: Approved

ADR-004 Printing and Reporting
Status: Approved

ADR-005 Module Contracts
Status: Approved

ADR-006 Operations and Deployment
Status: Approved

Any modification to these decisions requires a new ADR approved by the Product Owner.

# Final Statement

MASTER_INDEX.md is the navigation center of School OS.

It provides every developer and AI coding agent with a single, authoritative starting point for understanding the project, locating documentation, following implementation standards, and safely resuming development.

All future development should begin here.
