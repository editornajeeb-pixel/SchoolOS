# ADR-005_MODULE_CONTRACTS.md

---

# Architecture Decision Record (ADR-005)

## Module Contracts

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

This Architecture Decision Record defines the official contract governing every module within School Operating System (School OS).

Its purpose is to ensure that every module remains:

- Independent
- Replaceable
- Testable
- Maintainable
- Commercially scalable

Every module developed for School OS must conform to this document.

---

# Design Philosophy

Modules are business capabilities.

They are **not** folders.

They are **not** pages.

They are independently owned business domains.

Examples include:

- Student Management
- Attendance
- Fees
- Examination
- Library
- Inventory
- Timetable

Every module owns its own business rules.

No module owns another module.

---

# Core Principles

Every module shall be:

✔ Self-contained

✔ Loosely coupled

✔ Highly cohesive

✔ Independently testable

✔ Replaceable

✔ Versionable

✔ Permission-aware

✔ License-aware

---

# Module Independence

Modules communicate through contracts.

Never through implementation.

Allowed

```
Attendance
        │
        ▼
IStudentService
```

Not Allowed

```
Attendance
        │
        ▼
StudentRepository
```

Modules never access another module's repositories.

Modules never read another module's database tables directly.

Modules never depend on another module's internal implementation.

---

# Official Module Structure

Every module follows the same structure.

```
ModuleName/

Presentation/

Views

ViewModels

Navigation

Business/

Services

Validators

Rules

Workflows

Data/

Entities

Configurations

Mappings

Repositories/

Interfaces

Implementations

Contracts/

Interfaces

DTOs

Events

Models/

ViewModels

DomainModels

Utilities/

Assets/

Reports/

Print/

ModuleReference/

Tests/

Unit

Integration

```

No module may invent its own folder structure.

---

# Module Registration

Every module registers itself during application startup.

Every module implements:

```
IModule
```

Minimum contract

```
Initialize()

RegisterServices()

RegisterNavigation()

RegisterPermissions()

RegisterReports()

RegisterPrintTemplates()

RegisterLocalization()

RegisterSettings()
```

The application discovers modules through explicit registration.

Runtime plugin scanning is not supported in Version 1.

---

# Dependency Injection

Modules register services only through

Microsoft.Extensions.DependencyInjection.

Example

```
services.AddScoped<IStudentService, StudentService>();
```

Modules must never instantiate services manually.

Never use

```
new StudentService()
```

inside another module.

---

# Public Contracts

Every module exposes only interfaces.

Example

```
IStudentService

IStudentSearchService

IStudentReportService
```

Concrete implementations remain private.

---

# Repository Rules

Every module owns its repositories.

Only that module may access them directly.

Example

Student Module

Owns

```
StudentRepository
```

Attendance Module

Must never access

```
StudentRepository
```

Instead

Attendance requests

```
IStudentService
```

---

# Shared Services

Shared functionality belongs inside

Shared/

Examples

Logging

Configuration

Theme Engine

Storage Service

Notification Engine

Search Engine

Print Engine

Report Engine

Localization

License Engine

School Identity Engine

Authentication

Authorization

Audit Engine

Modules consume these services.

Modules never duplicate them.

---

# Cross Module Communication

Official Strategy

Service Contracts

plus

Domain Events

Example

Student Admitted

↓

Student Module

↓

StudentCreatedEvent

↓

Attendance

↓

Library

↓

Fee Module

Modules react independently.

The originating module never coordinates downstream work.

---

# Event Rules

Events describe facts.

Not commands.

Good

```
StudentCreated
```

Good

```
FeePaid
```

Good

```
ExamPublished
```

Bad

```
CreateAttendance()
```

Bad

```
GenerateReportCard()
```

Events announce.

Services execute.

---

# Module Dependencies

Allowed

```
Attendance

↓

Shared Services

↓

Infrastructure
```

Allowed

```
Attendance

↓

IStudentService
```

Not Allowed

```
Attendance

↓

StudentRepository
```

Not Allowed

```
Attendance

↓

StudentDbContext
```

---

# Database Ownership

Every table has exactly one owner.

Example

Student Module

Owns

Students

Guardians

Admissions

Attendance Module

Owns

Attendance

Leave

Corrections

Fee Module

Owns

Fees

Receipts

Discounts

Other modules may reference data.

Only the owner may modify it.

---

# Permission Registration

Every module registers its own permissions.

Example

Student.View

Student.Create

Student.Edit

Student.Delete

Attendance.View

Attendance.Mark

Attendance.Edit

No module registers another module's permissions.

---

# Navigation Registration

Every module registers navigation independently.

Example

```
Student Module

↓

Admissions

↓

Student List

↓

Promotion
```

Disabled modules automatically disappear from navigation.

---

# Licensing

Modules are license-aware.

The License Engine determines availability.

Example

```
if(License.HasModule("Library"))
```

Otherwise

Module remains inactive.

No module performs its own license validation.

---

# Theme Rules

Modules never define colors.

Modules request theme tokens.

Example

```
PrimaryColor

AccentColor

DangerColor

SuccessColor
```

School branding always originates from

School Identity Engine.

---

# Storage Rules

Modules never access

```
C:\

D:\

AppData
```

directly.

All storage goes through

StorageService.

---

# Reporting

Modules own their reports.

Reports register through

Report Engine.

Modules never print directly.

---

# Printing

Modules own templates.

Rendering belongs to

Print Engine.

---

# Localization

Every visible string belongs in

Resource Files.

Modules never contain hardcoded UI text.

---

# Error Handling

Modules throw business exceptions.

Infrastructure exceptions remain inside Infrastructure.

Presentation converts exceptions into user-friendly messages.

---

# Validation

Validation belongs inside Business.

Not UI.

Not Repository.

Business rules remain enforceable regardless of interface.

---

# Testing Requirements

Every module requires

Unit Tests

Integration Tests

Permission Tests

Localization Tests

Theme Tests

Navigation Tests

Repository Tests

Business Rule Tests

---

# Performance Rules

Modules should never:

Load unnecessary data

Perform synchronous file access

Block UI thread

Perform expensive work during startup

Startup registration must remain lightweight.

---

# Versioning

Modules are versioned independently.

Breaking changes require:

Major version

Migration documentation

Compatibility notes

---

# Future Plugin Compatibility

Future marketplace modules must implement the same contracts.

Core modules and marketplace modules are treated equally.

No privileged plugin APIs.

---

# Forbidden Practices

Modules must never:

Access another module's database

Instantiate another module directly

Reference UI from another module

Read configuration files directly

Perform license validation

Access filesystem directly

Contain business logic in Views

Contain SQL inside Presentation

Use static global state for business data

Duplicate shared services

---

# Decision Summary

Official Communication

Interfaces

+

Domain Events

Official Registration

IModule

Official Injection

Microsoft.Extensions.DependencyInjection

Official Data Ownership

Single Module Ownership

Official File Access

StorageService

Official Reporting

Report Engine

Official Printing

Print Engine

Official Branding

School Identity Engine

Official Licensing

License Engine

Official Themes

Theme Engine

Official Localization

Resource Files

---

# Golden Rules

A module owns its business.

A module does not own another module.

Communicate through contracts.

Share infrastructure.

Never share implementation.

Business rules remain inside Business.

Infrastructure may evolve.

Module contracts must remain stable.

---

# Final Statement

This Architecture Decision Record defines the permanent module contract architecture for School Operating System.

Every current and future module—including marketplace modules—must comply with these contracts.

No implementation may bypass these rules without a superseding Architecture Decision Record approved by the Product Owner.
