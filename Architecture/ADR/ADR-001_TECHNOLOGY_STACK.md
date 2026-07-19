# ADR-001_TECHNOLOGY_STACK.md

---

# Architecture Decision Record (ADR-001)

## Technology Stack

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

This document defines the official technology stack used to build School Operating System (School OS).

The purpose of this ADR is to eliminate uncertainty regarding implementation technologies so that every contributor follows a single engineering standard.

Unless explicitly changed by the Product Owner, the technologies defined in this document are considered mandatory.

---

# Scope

This document governs:

- Desktop Framework
- Programming Language
- User Interface
- Application Architecture
- Dependency Injection
- Database
- Data Access
- Logging
- Configuration
- Localization
- Installer
- Testing
- Packaging
- Build Strategy
- Future Compatibility

---

# Design Philosophy

Technology should be selected according to the following priorities:

1. Long-term support
2. Stability
3. Offline capability
4. Commercial deployment
5. Performance
6. Maintainability
7. Community adoption
8. Testability
9. Future extensibility

Popularity alone is never a sufficient reason to adopt a technology.

---

# Target Platform

Primary Platform

Microsoft Windows

Supported Architecture

64-bit (x64)

Minimum Operating System

Windows 10 (22H2)

Recommended Operating System

Windows 11 (Current Stable Release)

Cloud deployment is not required.

Internet connectivity must never be mandatory.

---

# Programming Language

Official Language

C#

Reason

- Mature ecosystem
- Excellent Windows tooling
- Strong type safety
- Large developer community
- Excellent commercial support
- Long-term Microsoft investment

No additional programming language should be introduced without architectural approval.

---

# Runtime

Official Runtime

.NET Long-Term Support (LTS)

Policy

Baseline: .NET 10 LTS. A future runtime change requires a new or superseding ADR and Product Owner approval.

Avoid Preview versions.

Avoid Release Candidate builds.

Avoid experimental APIs.

---

# Desktop Framework

Official Framework

WinUI 3 (Windows App SDK)

Reason

- Native Windows experience
- Modern UI
- Excellent performance
- Microsoft-supported
- Long-term roadmap
- Fluent Design integration

Rejected Alternatives

WPF

Reason

Legacy technology.

Although stable, WinUI represents Microsoft's future desktop direction.

Flutter Desktop

Reason

Excellent cross-platform framework.

However, School OS is intentionally Windows-first.

Cross-platform capability provides little commercial benefit while increasing project complexity.

Electron

Reason

High memory usage.

Large application size.

Unnecessary runtime overhead.

Not suitable for an offline commercial desktop ERP.

---

# Application Architecture

Official Pattern

MVVM

(Model

View

ViewModel)

Reason

Excellent separation of concerns.

Highly testable.

Industry standard.

Supports reusable components.

Scales well.

---

# Dependency Injection

Official Framework

Microsoft.Extensions.DependencyInjection

Reason

Official Microsoft solution.

Lightweight.

Well documented.

Excellent testing support.

Future compatible.

Rules

No Service Locator pattern.

No global singleton abuse.

Dependencies should be constructor injected whenever practical.

---

# Configuration

Official Format

JSON

Examples

appsettings.json

schoolsettings.json

Reason

Human readable.

Easy versioning.

Simple deployment.

Configuration must never contain secrets.

---

# Logging

Official Library

Microsoft.Extensions.Logging

Recommended Providers

File Logger

Windows Event Log (optional)

Future centralized logging adapter

Rules

Structured logging.

No sensitive data.

Log rotation required.

Retention policy configurable.

---

# Database

Official Database

SQLite

Mode

Write Ahead Logging (WAL)

Reason

Excellent offline database.

Reliable.

Fast.

Zero server installation.

Simple backup.

Commercially proven.

---

# Data Access

Official Strategy

Repository Pattern

Persistence Implementation

Entity Framework Core

Reason

Strong tooling.

Migration support.

LINQ support.

Maintainability.

Rules

EF Core is an implementation detail.

Business Layer must never depend directly on EF Core.

Repositories expose interfaces.

---

# Database Migrations

Official Strategy

Versioned

Transactional

Reversible

Rules

Every migration must include:

Forward migration

Rollback migration

Migration version

Migration description

No destructive migration without backup verification.

---

# Identifier Strategy

Official Identifier

UUID Version 7

Reason

Globally unique.

Time sortable.

Future synchronization ready.

Human-readable IDs must remain separate from internal identifiers.

Examples

Student ID

Admission Number

Roll Number

must never replace UUID.

---

# Localization

Official Resource Format

.resx

Baseline Language

English

Future Languages

Hindi

Telugu

Other regional languages

Rules

No hardcoded UI strings.

All user-facing text must originate from localization resources.

---

# Theme System

Official Strategy

Central Theme Engine

Rules

No hardcoded colors.

Every visual component uses theme tokens.

School branding originates from the School Identity Engine.

---

# Reporting

Official Strategy

Versioned Template Engine

Requirements

PDF Export

Print Preview

Historical compatibility

School branding

Deterministic rendering

The rendering engine should be replaceable without affecting business modules.

---

# Storage

Official Strategy

StorageService

Responsibilities

Photos

Documents

Exports

Imports

Reports

Certificates

Backups

No module may directly access filesystem paths.

---

# Cryptography

Official Algorithms

Ed25519

SHA-256

Windows DPAPI

Responsibilities

License verification

Checksum validation

Local secret protection

Future document signing

Private signing keys must never ship with the client application.

---

# Installer

Preferred Installer

Inno Setup

Reason

Reliable.

Widely adopted.

Offline friendly.

Supports upgrades.

Supports silent installation.

Supports code signing.

Alternative

NSIS

Acceptable if project requirements change.

---

# Build Strategy

Builds must be:

Repeatable

Versioned

Reproducible

Automated

Every release should generate:

Application Package

Installer

Checksums

Release Notes

Version Manifest

---

# Testing Framework

Official Framework

xUnit

Additional Tools

FluentAssertions

Moq

Coverage Tool

coverlet

Testing Types

Unit Tests

Integration Tests

UI Tests

Smoke Tests

Regression Tests

---

# Source Control

Official System

Git

Branch Strategy

Main

Development

Feature branches

Release branches

Hotfix branches

Every commit must follow the Coding Standards.

---

# Performance Targets

Application Startup

< 3 seconds

Database Open

< 1 second

Screen Navigation

< 500 milliseconds

Search

< 1 second

Report Generation

Dependent on report size

Performance should always be measured before optimization.

---

# Accessibility

Target Standard

WCAG 2.2 AA-inspired desktop practices

Requirements

Keyboard navigation

Screen reader compatibility

High contrast support

Scalable fonts

Visible focus indicators

Accessibility is mandatory.

---

# Future Compatibility

The architecture should allow future support for:

Cloud synchronization

Mobile companion applications

Plugin Marketplace

School Marketplace

AI services

Online licensing

Remote diagnostics

without rewriting existing business modules.

---

# Technologies Not Approved

The following technologies are intentionally excluded from Version 1:

Electron

Node.js backend

Cloud database dependency

Mandatory internet connectivity

Runtime plugin loading from unknown sources

Embedded private signing keys

Direct SQL inside UI

Direct filesystem access

Hardcoded themes

Hardcoded branding

---

# Decision Summary

Official Stack

Language

C#

Framework

.NET LTS

Desktop

WinUI 3

Architecture

MVVM

Dependency Injection

Microsoft.Extensions.DependencyInjection

Database

SQLite (WAL)

Persistence

EF Core (Repository Pattern)

Logging

Microsoft.Extensions.Logging

Localization

.resx

Configuration

JSON

Installer

Inno Setup

Testing

xUnit

Identifiers

UUIDv7

Storage

StorageService

Theme

Theme Engine

Branding

School Identity Engine

Security

Ed25519 + SHA-256 + DPAPI

---

# Golden Rules

Technology serves architecture.

Architecture serves the product.

Products outlive frameworks.

Business logic must remain independent of implementation technologies.

Infrastructure may evolve.

Business rules should not.

No technology should be adopted simply because it is fashionable.

Choose boring, stable, maintainable technologies whenever possible.

Technology Freeze Policy: Once this ADR is approved, changes to the core technology stack require a new ADR and Product Owner approval. Business modules must not introduce alternative frameworks, ORMs, logging libraries, UI frameworks, or dependency injection containers without an approved architectural decision.

---

# Final Statement

This Architecture Decision Record establishes the official technology stack for School Operating System.

All implementation must conform to the technologies and engineering principles defined in this document unless a future Architecture Decision Record explicitly supersedes or amends these choices.

This document serves as the definitive engineering foundation for all future development.
