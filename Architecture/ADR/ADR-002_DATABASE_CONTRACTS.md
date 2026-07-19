# ADR-002_DATABASE_CONTRACTS.md

---

# Architecture Decision Record (ADR-002)

## Database Contracts

---

### Status

Approved By

Najeeb

---

### Version

1.0

---

### Decision Date

2026-07-19

---

### Owner

Najeeb

---

### Reviewed By

Lead Software Engineer (AI)

---

### Supersedes

None

---

# Purpose

This Architecture Decision Record establishes the permanent database implementation standards for School Operating System (School OS).

Its objective is to ensure:

- Data integrity
- Long-term maintainability
- Safe upgrades
- Commercial reliability
- Future extensibility

This document defines **how the database behaves**.

It does **not** define business entities. Entity definitions remain the responsibility of `DATABASE_BIBLE.md`.

---

# Scope

This ADR governs:

- Database engine
- Persistence strategy
- Entity ownership
- Repository contracts
- Transactions
- Concurrency
- Migrations
- Versioning
- Identifiers
- Relationships
- Indexing
- Data lifecycle
- Backup compatibility
- Performance standards

---

# Design Philosophy

Data is the most valuable asset owned by a school.

Every engineering decision must prioritize:

1. Data integrity
2. Recoverability
3. Backward compatibility
4. Auditability
5. Maintainability
6. Performance

Application code may change.

Database contracts should remain stable.

---

# Official Database Engine

Database

SQLite

Mode

Write-Ahead Logging (WAL)

Reason

- Excellent offline support
- Proven reliability
- Zero installation
- Simple deployment
- Excellent backup compatibility
- Mature tooling

Alternative engines are not supported in Version 1.

---

# Persistence Strategy

Business Layer

↓

Repository Interfaces

↓

Repository Implementations

↓

Entity Framework Core

↓

SQLite

Entity Framework Core is an implementation detail.

Business modules must never depend directly on EF Core.

---

# Repository Rules

Every aggregate has one repository.

Example

```
StudentRepository

AttendanceRepository

FeeRepository

TeacherRepository
```

Repositories expose business-oriented operations.

Repositories never expose raw SQL.

Repositories never contain business rules.

---

# Database Ownership

Every table has exactly one owning module.

Example

Student Module

Owns

- Students
- Guardians
- Admissions

Attendance Module

Owns

- Attendance
- LeaveRequests

Fee Module

Owns

- Fees
- Receipts

Only the owning module may modify its tables.

Other modules access data through service contracts.

---

# Identifier Strategy

Official Identifier

UUID Version 7

Every entity receives a UUID at creation.

Human-readable identifiers remain separate.

Examples

Admission Number

Receipt Number

Employee Code

Library Number

These are business identifiers.

They never replace UUIDs.

---

# Primary Keys

Every entity uses:

UUIDv7

Primary keys never change.

Primary keys are never reused.

---

# Foreign Keys

Relationships must use UUIDs.

Never use business identifiers as foreign keys.

---

# Soft Delete Policy

Official Strategy

Soft Delete

Deleted records remain recoverable.

Every deletable entity should include:

```
isDeleted

deletedDate

deletedBy
```

Business rules determine whether deletion is permitted.

Financial records should generally remain immutable.

---

# Audit Fields

Every persistent entity should include:

```
createdDate

createdBy

updatedDate

updatedBy
```

Where applicable:

```
deletedDate

deletedBy

```

Audit information is mandatory.

Physical database field names use the `DATABASE_BIBLE.md` camelCase convention. C# entity properties may use PascalCase while mapping to these canonical field names.

Every business entity must also include the documented `status` and `version` fields unless the higher-priority data architecture explicitly exempts it.

---

# Transactions

All business operations must be transactional.

Example

Fee Collection

↓

Receipt

↓

Ledger Entry

↓

Audit Log

Either all operations succeed,

or none succeed.

Partial commits are forbidden.

---

# Concurrency

SQLite permits:

Multiple readers

Single writer

Application design must:

Keep write transactions short

Avoid long-running write locks

Avoid UI blocking

Reporting should not interfere with normal operation.

---

# Migrations

Official Strategy

Versioned

Transactional

Reversible

Every migration must contain:

Forward migration

Rollback migration

Description

Version number

Migration date

Author

Migration identifier

No migration may destroy customer data.

---

# Migration Rules

Migrations must never:

Drop customer data

Rename columns without compatibility

Modify historical records

Change UUIDs

Every migration must be tested.

---

# Relationships

Relationships belong inside the owning module.

Cross-module relationships occur through service contracts.

Example

Attendance

↓

Student Service

Not

Attendance

↓

Student Table

---

# Constraints

Every entity must define:

Primary Key

Foreign Keys

Unique Constraints

Required Fields

Length Constraints

Validation Rules

No table may rely solely on application validation.

---

# Indexing Strategy

Indexes should exist for:

Primary Keys

Foreign Keys

Frequently searched fields

Frequently sorted fields

Frequently filtered fields

Indexes should be created based on measured workloads.

Avoid unnecessary indexes.

---

# Academic Year Scoping

Academic records should reference an Academic Year.

Examples

Attendance

Examinations

Fees

Marks

Promotions

Historical academic data must remain isolated from future years.

---

# Data Retention

Historical records are retained unless explicitly permitted otherwise.

Examples

Students

Archived

Not Deleted

Receipts

Permanent

Audit Logs

Permanent

Certificates

Permanent

Business data should not disappear.

---

# Backup Compatibility

Every database version must remain compatible with the backup system.

Database upgrades must never invalidate existing backups.

Restore must be tested before every release.

---

# Import Rules

Imports should:

Validate data

Preview changes

Detect duplicates

Generate reports

Support rollback where practical

Imports must never bypass business validation.

---

# Export Rules

Supported exports include:

PDF

Excel

CSV

Business exports must preserve data integrity.

---

# Performance Standards

Target Startup

< 3 seconds

Database Open

< 1 second

Simple Search

< 1 second

Large Search

< 3 seconds

Performance should be measured continuously.

---

# Reporting

Reporting must never modify operational data.

Reports are read-only.

Historical reports must remain reproducible.

---

# Search

Searching should support:

Partial matches

Sorting

Filtering

Pagination

Searching should use indexed queries whenever possible.

---

# Security

Business modules never execute raw SQL.

Parameterized queries are mandatory.

SQL injection protection is mandatory.

Database files should never be modified outside the application.

---

# Error Handling

Database exceptions remain inside Infrastructure.

Business Layer receives business-friendly exceptions.

UI must never expose raw database errors.

---

# Testing Requirements

Every repository requires:

Unit Tests

Integration Tests

Migration Tests

Transaction Tests

Concurrency Tests

Performance Tests

Backup Compatibility Tests

Restore Tests

---

# Future Compatibility

Database architecture should support:

Cloud synchronization

Multi-school deployments

Marketplace modules

Analytics

AI modules

without redesigning existing tables.

---

# Forbidden Practices

The following are prohibited:

Business logic inside repositories

Direct SQL from UI

Cross-module table access

Hardcoded database paths

Schema modifications outside migrations

Destructive migrations

Mutable primary keys

Business identifiers as foreign keys

Manual database edits in production

Ignoring transaction boundaries

---

# Decision Summary

Database Engine

SQLite (WAL)

Persistence

Entity Framework Core

Architecture

Repository Pattern

Identifiers

UUIDv7

Deletion

Soft Delete

Transactions

Mandatory

Migrations

Versioned + Reversible

Ownership

Single Module Ownership

Search

Indexed

Audit

Mandatory

Backups

Always Compatible

---

# Golden Rules

Protect data before optimizing performance.

Never sacrifice integrity for convenience.

Every schema change requires a migration.

Every migration must be reversible.

Repositories provide data.

Business services provide business logic.

Database ownership belongs to modules.

Historical records are business assets.

Customer data must always be recoverable.

---

# Final Statement

This Architecture Decision Record defines the permanent database implementation contracts for School Operating System.

All future schema changes, repositories, migrations, persistence implementations, and data-access mechanisms must comply with the principles and standards defined in this document.

Any deviation requires a superseding Architecture Decision Record approved by the Product Owner.
