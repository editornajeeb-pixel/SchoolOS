# Implementation Roadmap

All milestones require documentation updates, automated tests appropriate to risk, offline validation, security review, and an updated AI handover. Complexity: S, M, L, XL.

## M0 — Architecture decisions and acceptance criteria (Complete)

Goal: obtain Product Owner confirmation for ADR-001 through ADR-006, record their decision dates, and convert the confirmed decisions into M1 acceptance criteria.

Dependencies: Product Owner decisions. Complexity: M. Required documents: all architecture documents, `ARCHITECTURE_VALIDATION.md`, `FINAL_ENGINEERING_REVIEW.md`, and `Architecture/ADR/`. Done when: ADR-001 through ADR-006 have Product Owner confirmation and dates, the stack and M1-scoped contracts are accepted, and no M1 blocking TODO remains.

## M1 — Core infrastructure

Goal: create the application shell, composition root, configuration, logging, error handling, storage abstraction, repository infrastructure, migrations, and test harness.

Dependencies: M0. Complexity: XL. Required documents: project, database, file system, coding standards. Done when: the empty app starts, logs safely, initializes an empty database, performs a reversible migration, and passes smoke tests.

## M2 — Commercial and identity foundation

Goal: implement School Identity, offline license validation, module entitlement, and setup/activation workflows.

Dependencies: M1; approved cryptographic and recovery design. Complexity: XL. Required documents: project, license, database, file system, UI/UX. Done when: a signed test license and SchoolDNA package validate offline, branding resolves through one interface, and failures are user-friendly and audited.

## M3 — Access and shared experience

Goal: authentication, roles/permissions, navigation, theme/localization, shared dialogs/components, and dashboard framework.

Dependencies: M1–M2. Complexity: XL. Required documents: module, UI/UX, component library, database. Done when: authorized users can sign in; navigation, visibility, and actions respect entitlement and permissions; light/dark and keyboard/accessibility tests pass.

## M4 — Reliability and document services

Goal: backup/restore, import/export, search, notifications, print/PDF/report foundations, and operational audit trail.

Dependencies: M1–M3. Complexity: XL. Required documents: file system, database, component library, module bible. Done when: an encrypted/verified backup restores in a clean test environment; imports are previewed/audited; branded, versioned print previews render reproducibly.

## M5 — School setup and academic master data

Goal: school configuration plus class, section, subject, teacher, and guardian foundations.

Dependencies: M1–M4. Complexity: L. Required documents: database and relevant module sections. Done when: validated, permissioned, audited master-data workflows are complete with tests.

## M6 — Student lifecycle

Goal: admissions, profile, documents, class assignment, promotion/transfer/archive, and governed imports/exports.

Dependencies: M5. Complexity: XL. Required documents: student and guardian module specs, database, file system. Done when: the complete lifecycle preserves history and produces approved outputs.

## M7 — Attendance

Goal: student attendance, leave/late rules, registers, and analytics.

Dependencies: M6, M4. Complexity: L. Required documents: attendance module specification, database, report/print specifications. Done when: daily and monthly workflows, corrections, permissions, and reports are tested.

## M8 — Fees and receipts

Goal: fee structures, collections, immutable receipt/adjustment workflows, and financial audit reports.

Dependencies: M6, M4. Complexity: XL. Required documents: financial module specifications plus an approved accounting/rounding policy. Done when: transactions are atomic, corrections are adjustments, receipts reproduce accurately, and audit tests pass.

## M9 — Examination, marks, report cards, certificates

Goal: academic assessment and official branded documents.

Dependencies: M5–M7, M4. Complexity: XL. Required documents: academic modules, UI/UX, identity, print/report docs. Done when: result locking/versioning and repeatable generated documents are tested.

## M10+ — Library, inventory, timetable, premium modules, analytics, integrations, and optional AI

Goal: deliver in the documented roadmap order with individual architecture review per module.

Dependencies: prior shared engines and relevant master data. Complexity: L–XL per module. Done when: each module meets its documented template, commercial entitlement, isolation, performance, and quality criteria.
