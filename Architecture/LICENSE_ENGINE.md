# LICENSE_ENGINE.md

# School Operating System (School OS)

Version: 1.0

Status:
Master Licensing Architecture

Document Type:
System Architecture

Applies To:
Every Commercial Edition

Architecture Authority:
Project Architecture Documentation

---

# Purpose

The License Engine is responsible for controlling software activation, commercial editions, feature availability, and installation validation.

It ensures that every licensed school receives a secure, offline-first, hardware-bound installation while keeping the application simple for legitimate customers.

The License Engine is not a security system alone.

It is the commercial backbone of School OS.

---

# Vision

Provide a licensing system that is:

Simple for customers.

Difficult to pirate.

Completely offline.

Fast.

Reliable.

Maintainable.

Future-proof.

---

# Design Philosophy

The License Engine must never interfere with the normal operation of the application.

Once activated successfully, School OS should behave as if licensing does not exist.

Users should never repeatedly enter license keys.

Internet connectivity must never be required after activation.

---

# Licensing Principles

Offline First

One School = One License

One Device = One Activation

Hardware Bound

Tamper Resistant

Edition Controlled

Lifetime License Supported

Upgradeable

Recoverable

Commercial Ready

---

# Licensing Workflow

Purchase

↓

School Registration

↓

School Identity Creation

↓

Hardware Fingerprint Generation

↓

License Generation

↓

Activation

↓

License Verification

↓

Normal Usage

---

# Licensing Components

The License Engine consists of the following components.

License Manager

Hardware Fingerprint Engine

Activation Engine

License Validator

Edition Manager

Feature Controller

License Recovery Engine

Audit Engine

Future Online Activation Module

---

# License Types

Starter

Standard

Professional

Premium

Enterprise

Developer

Trial

Demo

Educational

Internal Testing

Each license type determines available modules.

---

# License Editions

Starter

Designed for small schools.

Standard

Designed for growing schools.

Professional

Designed for larger institutions.

Premium

Complete School OS experience.

Enterprise

Multi-school deployments.

---

# Lifetime License Philosophy

School OS primarily follows a lifetime licensing model.

A school purchases the software once.

The school owns that version permanently.

Minor updates are included.

Major upgrades may require upgrade pricing.

Licensing should encourage trust rather than subscriptions.

---

# Hardware Fingerprint Philosophy

Every installation generates a unique Hardware Fingerprint.

The fingerprint identifies the computer without storing personal information.

Possible fingerprint sources include

CPU Identifier

Motherboard Identifier

System UUID

Primary Disk Identifier

Windows Machine Identifier

These identifiers are combined into a secure fingerprint.

Individual identifiers should never be stored directly.

Only a cryptographic hash is retained.

---

# Hardware Fingerprint Rules

The fingerprint must remain stable across normal operating system updates.

Minor hardware changes should not invalidate the license immediately.

Major hardware replacement should require license reactivation.

Fingerprint generation must be deterministic.

The same hardware must always generate the same fingerprint.

---

# School Identity

Every installation belongs to exactly one school.

The school identity includes

School Name

School Code

Logo

Address

Phone

Email

Brand Colors

Academic Year

Certificate Branding

Receipt Branding

Report Branding

School Identity is stored separately from the license.

---

# SchoolDNA Package

Each school receives a SchoolDNA package.

Example

RBGS.schooldna

The package contains

School Branding

Theme

Logo

Stamp

Print Templates

Certificate Templates

Metadata

School Configuration

The package does not contain licensing information.

SchoolDNA may be updated independently of the license.

---

# License File

Every activated installation receives a License File.

Example

RBGS.schoollicense

The file contains encrypted licensing information.

Possible contents

License ID

Edition

Activation Date

School ID

Hardware Fingerprint Hash

Expiry Type

Software Version

Digital Signature

Feature Flags

Integrity Hash

The file must never store plain-text secrets.

---

# Activation Workflow

Step 1

Customer installs School OS.

↓

Step 2

Application generates Hardware Fingerprint.

↓

Step 3

Application displays Device ID.

↓

Step 4

Customer sends Device ID to developer.

↓

Step 5

Developer generates License File.

↓

Step 6

Customer imports License File.

↓

Step 7

Application validates License.

↓

Step 8

Activation completed permanently.

---

# License Validation

Every time School OS starts, the License Engine performs a lightweight validation.

Validation should complete within milliseconds and must not noticeably delay application startup.

Validation checks include:

License File Exists

Digital Signature Valid

School ID Valid

Hardware Fingerprint Match

Edition Valid

Integrity Check Passed

Supported Version

If all checks succeed, the application loads normally.

---

# Digital Signature Philosophy

Every license must be digitally signed.

Only the official License Generator can create a valid signature.

The application validates the signature using a built-in public verification key.

The private signing key must never be distributed with the application.

Any modification to a signed license file immediately invalidates the license.

---

# Feature Flag System

Every commercial feature is controlled through Feature Flags.

Examples

CanUseStudentModule

CanUseFeeModule

CanUseLibraryModule

CanUsePayrollModule

CanUseAI

CanUseMarketplace

CanUseTransport

CanUseHostel

CanUseSMS

CanUseEmail

Feature flags are read during application startup and cached in memory.

Business modules must always check feature availability through the License Engine.

Modules must never determine licensing independently.

---

# Module Availability

The License Engine controls module visibility.

If a module is unavailable:

The menu item is hidden or disabled.

Navigation is blocked.

Database tables remain intact.

Existing data is never deleted.

Removing a license must never destroy customer data.

---

# Trial License

The Trial Edition allows prospective customers to evaluate School OS.

Trial limitations may include:

Maximum Students

Maximum Users

Limited Modules

Watermarked Reports

No Marketplace

No AI

The trial duration may be controlled by configuration or an expiry date.

---

# Demo Mode

Demo Mode is intended for exhibitions, sales demonstrations, and training.

Characteristics

Sample Data

Resettable Database

No Activation Required

Clearly Identified as Demo

No Production Data

Demo Mode should never be converted directly into a production installation.

---

# Developer License

Developer Licenses are reserved for internal development.

Capabilities

All Modules Enabled

Debug Tools

Developer Logs

Testing Utilities

No Commercial Restrictions

Developer Licenses must never be distributed to customers.

---

# Educational & Internal Licenses

Special license types may be created for:

Educational Institutions

Internal Testing

Quality Assurance

Training

These licenses follow the same validation rules but may expose different feature sets.

---

# Upgrade Philosophy

Customers should be able to upgrade editions without reinstalling School OS.

Example

Starter

↓

Standard

↓

Professional

↓

Premium

An upgrade consists of issuing a new signed license file.

No database migration should be required solely for an edition upgrade.

---

# License Recovery

If the operating system is reinstalled but the hardware remains substantially unchanged:

The original Device ID should be regenerated.

The customer can import the existing license again.

If the hardware changes significantly:

A replacement license may be issued according to the business policy.

---

# License Transfer Policy

License transfers are business decisions, not technical decisions.

Suggested policy:

One active device per license.

Hardware replacement allowed after verification.

Multiple simultaneous activations are prohibited unless explicitly licensed.

The License Engine should support future transfer workflows without architectural changes.

---

# Backup & Restore

Customer backups should include:

Business Database

SchoolDNA Package

Configuration Files

Optional License File

Restoring a backup must not bypass license validation.

If a backup is restored to different hardware, the License Engine must perform normal validation.

---

# Tamper Detection

The License Engine should detect:

Missing License File

Modified License File

Invalid Signature

Corrupted Data

Unsupported Version

Fingerprint Mismatch

Validation failures should produce clear, user-friendly messages.

The application should never expose internal validation logic.

---

# Error Handling

Examples

License Missing

Activation Required

License Invalid

Edition Not Supported

Feature Not Licensed

Hardware Changed

License Corrupted

Every error should provide:

Problem Summary

Recommended Action

Reference Code

Contact Information

Technical implementation details must never be displayed.

---

# Logging Philosophy

The License Engine should log significant events.

Examples

Activation Successful

Activation Failed

License Imported

License Validation Failed

Edition Upgraded

Fingerprint Changed

Logs support diagnostics and customer support.

Sensitive license information must never be written to logs.

---

# Security Principles

The License Engine should never rely on a single protection mechanism.

Recommended layered protections include:

Digitally Signed License Files

Hardware Fingerprint Validation

Integrity Verification

Obfuscated License Parsing

Edition Verification

Feature Flag Validation

Future protections may be added without redesigning the engine.

---

# Performance Requirements

License validation should:

Complete in milliseconds.

Avoid repeated disk access.

Cache validated results during runtime.

Consume minimal memory.

Never interrupt normal workflows after successful startup.

---

# AI Development Rules

AI assistants implementing the License Engine must:

Read PROJECT_BIBLE.md

Read DATABASE_BIBLE.md

Read MODULE_BIBLE.md

Read FILE_SYSTEM.md

before making changes.

AI must never:

Hardcode licenses

Hardcode feature access

Embed private signing keys

Store plaintext secrets

Bypass license validation

Skip integrity checks

When uncertain:

Create

TODO:

Await Product Owner Decision.

---

# Future Expansion

The architecture should support future capabilities without breaking existing licenses.

Examples

Online Activation

License Portal

Customer Self-Service

Floating Licenses

Subscription Licensing

Cloud Synchronization

Centralized Enterprise Licensing

Offline Activation should remain supported even if online licensing is introduced.

---

# Golden Rules

One School = One Identity.

One License = One Authorized Installation.

SchoolDNA defines branding.

License files define commercial rights.

Branding and licensing remain independent.

Business modules never validate licenses directly.

Only the License Engine controls feature availability.

Private signing keys must never exist inside the application.

Customer data must never be deleted because of licensing changes.

Architecture is permanent.

Implementation evolves.

---

# Final Statement

LICENSE_ENGINE.md defines the commercial licensing architecture of School OS.

It establishes the principles, workflows, validation mechanisms, and responsibilities required to protect the software while providing a smooth experience for legitimate customers.

The License Engine is designed to be offline-first, hardware-bound, edition-aware, secure, maintainable, and extensible.

As School OS evolves, new licensing capabilities should extend this architecture rather than replace it.

This document is the Constitution of the Commercial Licensing Layer of School OS.