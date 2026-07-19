# FILE_SYSTEM.md

# School Operating System (School OS)

Version: 1.0

Status:
Master File System Architecture

Document Type:
System Architecture

Applies To:
Every Module
Every Commercial Edition
Every Future Version

Architecture Authority:
Project Architecture Documentation

---

# Purpose

FILE_SYSTEM.md defines the physical storage architecture of School OS.

It establishes where files are stored, how folders are organized, how documents are named, and how modules interact with the file system.

This document ensures consistency, maintainability, security, backup compatibility, and future scalability.

Whenever uncertainty exists regarding file organization, this document takes precedence.

---

# Vision

The School OS file system should be:

Simple

Predictable

Organized

Secure

Offline First

Fast

Maintainable

Backup Friendly

Future Compatible

Human Readable

---

# File System Philosophy

The file system is responsible only for storing physical resources.

Business information belongs inside the database.

Large binary resources belong inside the file system.

The database stores references.

The file system stores content.

Examples

Database

Student Name

Admission Number

Fee Details

Attendance

Marks

License Metadata

File System

Photos

Logos

Certificates

PDF Reports

Templates

SchoolDNA Packages

License Files

Backups

Logs

---

# Design Principles

Every file must have one clear purpose.

Every folder must represent one logical category.

No duplicate storage.

No temporary files inside permanent folders.

No module should create arbitrary directories.

All paths should be deterministic.

Every generated file should have an identifiable owner.

---

# Root Installation Structure

A standard installation should follow the structure below.

SchoolOS/

Application/

Data/

Assets/

Schools/

Templates/

Reports/

Exports/

Imports/

Backups/

Logs/

Cache/

Temp/

Updates/

Help/

Plugins/ (Future)

This structure should remain consistent across every installation.

---

# Root Folder Responsibilities

Application/

Contains executable files, runtime libraries, and application resources.

Users should never manually edit this folder.

---

Data/

Contains all application databases.

Only the Database Engine should access this folder.

No reports or assets should be stored here.

---

Assets/

Contains shared application resources.

Examples

Icons

Fonts

Illustrations

Default Images

UI Graphics

Audio

Videos (Future)

Assets are global.

They are not school-specific.

---

Schools/

Contains identity packages and school-specific resources.

Each licensed school owns its own directory.

Example

Schools/

RBGS/

SchoolDNA/

Branding/

Templates/

Certificates/

Receipts/

CustomAssets/

This separation prepares School OS for future multi-school support.

---

Templates/

Stores reusable templates.

Examples

Certificates

Receipts

Report Cards

Letters

ID Cards

Fee Receipts

Templates should never contain business data.

---

Reports/

Stores generated reports.

Examples

Attendance Reports

Fee Reports

Academic Reports

Analytics Reports

Reports may be regenerated and therefore should not be treated as the source of truth.

---

Exports/

Contains exported data.

Examples

Excel

CSV

PDF

ZIP

Exports are user-generated deliverables.

---

Imports/

Temporary location for imported files.

Examples

Student Import

Fee Import

Library Import

Teacher Import

After successful import, files may be archived or removed according to system settings.

---

Backups/

Stores database backups and backup packages.

Examples

Daily Backup

Manual Backup

Automatic Backup (Future)

Backup Verification Files

---

Logs/

Contains application log files.

Examples

Application Log

Error Log

License Log

Import Log

Export Log

Security Log

Logs should assist troubleshooting.

Sensitive business data must never be written to logs.

---

Cache/

Stores temporary runtime data.

Examples

Image Cache

Thumbnail Cache

Report Cache

Search Cache

Cache may be safely deleted.

---

Temp/

Stores short-lived working files.

Examples

Temporary PDFs

Intermediate Reports

Print Buffers

Preview Files

Files inside Temp should never be relied upon for business operations.

---

Updates/

Reserved for future update packages.

Examples

Patch Files

Migration Scripts

Update Packages

Rollback Packages

---

Help/

Contains optional offline documentation.

Examples

User Manual

Administrator Guide

Release Notes

License Information

Documentation should not contain executable code.

---

Plugins/ (Future)

Reserved for future extension packages.

Each plugin should remain isolated.

Plugins must never modify core application files directly.

---

# Folder Standards

Every folder must have a single responsibility.

Folders must never mix unrelated content.

Folders should use singular, descriptive names whenever appropriate.

Nested folders should follow logical ownership.

Example

Schools/

RBGS/

Certificates/

2026/

Grade1/

Rather than

Certificates/

Misc/

Files/

---

# Naming Standards

Folder Names

Use PascalCase.

Examples

StudentPhotos

TeacherPhotos

Certificates

Templates

Logs

Files should avoid spaces.

Preferred

AdmissionRegister.pdf

Not Preferred

Admission Register.pdf

File names should remain readable.

---

# File Type Standards

School OS should support the following file types.

Database

.db

Configuration

.json

School Identity

.schooldna

License

.schoollicense

Backup

.schoolbackup

Template

.schooltemplate

Report

.pdf

Spreadsheet

.xlsx

CSV

.csv

Images

.png

.jpg

.webp

Icons

.svg

Logs

.log

Compressed Archives

.zip

Custom extensions should be reserved for proprietary School OS resources.

---

# Storage Rules

Business records belong in the database.

Binary resources belong in the file system.

Generated files should never replace original records.

Deleting a report must never delete business data.

Deleting exported files must never affect the database.

Deleting cache must never affect functionality.

Deleting temporary files must never result in data loss.

Deleting application assets should require administrative intervention.

The file system must remain deterministic.

Given the same school, module, and operation, School OS should always know exactly where a file belongs.

---

# Database Storage

Purpose

Stores all structured business data used by School OS.

Location

Data/

Recommended Files

SchoolOS.db

SchoolOS.db-shm

SchoolOS.db-wal

Database Rules

The database is the single source of truth.

Business data must never be duplicated in files.

Only the Data Access Layer may communicate with the database.

Manual editing of database files is unsupported.

Database files should always be included in backups.

---

# School Identity Storage

Purpose

Stores school branding and identity resources.

Location

Schools/

Example

Schools/

RBGS/

SchoolDNA/

Branding/

Templates/

Certificates/

Receipts/

CustomAssets/

Suggested Structure

SchoolDNA/

    RBGS.schooldna

Branding/

    logo.png

    logo_dark.png

    stamp.png

    signature.png

Templates/

    certificate.schooltemplate

    receipt.schooltemplate

    reportcard.schooltemplate

Rules

Each installation supports exactly one active School Identity.

Branding resources must never be stored in Assets/.

Replacing SchoolDNA should immediately refresh branding after validation.

---

# License Storage

Purpose

Stores the commercial license.

Location

Schools/

RBGS/

License/

Example

RBGS.schoollicense

Rules

Only one active license file may exist.

License files must remain encrypted.

License files must never be editable using application UI.

License validation occurs only through the License Engine.

---

# Student Photo Storage

Purpose

Stores student photographs.

Location

Schools/

RBGS/

Students/

Photos/

Recommended Naming

<StudentID>.jpg

Examples

STU000001.jpg

STU000245.webp

Rules

The database stores only the Student ID and photo reference.

Replacing a photo should not change its filename.

Only supported image formats are allowed.

Maximum image size should be configurable.

---

# Student Document Storage

Purpose

Stores uploaded student documents.

Examples

Birth Certificate

Transfer Certificate

Aadhaar

Passport

Medical Records

Other Attachments

Location

Schools/

RBGS/

Students/

Documents/

<StudentID>/

Example

Students/

Documents/

STU000145/

BirthCertificate.pdf

MedicalCertificate.pdf

Rules

Each student's documents remain isolated.

Document names should remain descriptive.

Original uploads should be preserved whenever possible.

---

# Teacher Photo Storage

Purpose

Stores staff photographs.

Location

Schools/

RBGS/

Teachers/

Photos/

Naming

<TeacherID>.jpg

Example

TCH000041.jpg

Rules

Teacher photographs follow the same standards as student photographs.

---

# Teacher Document Storage

Purpose

Stores employee documentation.

Examples

Qualification

Experience Certificates

Identity Proof

Joining Documents

Contracts

Location

Schools/

RBGS/

Teachers/

Documents/

<TeacherID>/

Rules

Documents should be grouped by employee.

Sensitive documents should respect user permissions.

---

# Certificate Storage

Purpose

Stores generated certificates.

Location

Schools/

RBGS/

Generated/

Certificates/

Suggested Structure

Certificates/

2026/

STU000145/

Bonafide.pdf

Character.pdf

TransferCertificate.pdf

Rules

Generated certificates are copies.

Business records remain inside the database.

Deleting a certificate PDF must never delete certificate history.

---

# Receipt Storage

Purpose

Stores generated payment receipts.

Location

Schools/

RBGS/

Generated/

Receipts/

Suggested Structure

Receipts/

2026/

January/

REC000145.pdf

Rules

Receipts are reproducible.

Receipt numbering comes from the database.

Receipt PDFs are generated output only.

---

# Report Storage

Purpose

Stores generated reports.

Examples

Attendance

Academic

Finance

Library

Inventory

Location

Reports/

Suggested Structure

Reports/

Attendance/

Finance/

Academic/

Library/

Inventory/

Rules

Reports should include timestamps.

Reports may be regenerated.

Reports are never the source of truth.

---

# Export Storage

Purpose

Stores exported business data.

Examples

Excel

CSV

PDF

ZIP

Location

Exports/

Suggested Structure

Exports/

Students/

Attendance/

Finance/

Library/

Rules

Exports should contain creation timestamps.

Exports should never overwrite automatically unless requested.

---

# Import Storage

Purpose

Stores user-imported files before processing.

Location

Imports/

Suggested Structure

Imports/

Students/

Teachers/

Fees/

Library/

Rules

Imported files remain read-only.

Successful imports may be archived or deleted.

Failed imports should remain available for troubleshooting.

---

# Template Storage

Purpose

Stores reusable layouts.

Examples

Certificates

Receipts

Letters

Report Cards

ID Cards

Location

Templates/

Suggested Structure

Templates/

Certificates/

Receipts/

Letters/

IDCards/

Reports/

Rules

Templates never contain business data.

Templates should support versioning.

Custom templates should remain separated from built-in templates.

---

# Application Asset Storage

Purpose

Stores shared application resources.

Examples

Icons

Fonts

Illustrations

Animations

Default Images

Location

Assets/

Suggested Structure

Assets/

Icons/

Fonts/

Images/

Animations/

Audio/

Rules

Assets are read-only during normal application usage.

Assets are shared across every school installation.

---

# Log Storage

Purpose

Stores diagnostic information.

Location

Logs/

Suggested Structure

Application/

License/

Import/

Export/

Security/

Crash/

Rules

Log rotation should be supported.

Logs should include timestamps.

Sensitive business data must never appear in logs.

Passwords must never be logged.

License secrets must never be logged.

---

# Cache Storage

Purpose

Stores temporary reusable runtime resources.

Examples

Image Cache

Search Cache

Report Cache

Thumbnail Cache

Location

Cache/

Rules

Cache improves performance.

Cache may be safely deleted.

Cache should rebuild automatically.

---

# Temporary Storage

Purpose

Stores working files used during runtime.

Examples

Preview PDFs

Temporary Images

Print Buffers

Working Documents

Location

Temp/

Rules

Temporary files have no business value.

They should be deleted automatically after use whenever practical.

Unexpected application shutdown should not corrupt business data because of temporary files.

---

# File Ownership Rules

Every generated file must have exactly one owner.

Examples

Student Photo

Owner:
Student Management Module

Receipt

Owner:
Receipt Management Module

Certificate

Owner:
Certificate Management Module

Attendance Report

Owner:
Attendance Module

Business modules own their files.

Foundation modules provide shared services only.

---

# File Access Rules

Modules should never directly browse unrelated folders.

Every file access should occur through the shared StorageService.

Example

Student Module

↓

StorageService

↓

Student Photo

Instead of

Student Module

↓

Direct File Access

This abstraction improves maintainability, security and future cloud compatibility.

---

# Backup Architecture

Purpose

Protects all business data, school identity, templates and configurations from accidental loss.

The backup system should be reliable, simple and fully offline.

---

# Backup Components

A complete School OS backup should include:

Database

School Identity

Templates

Generated Documents (Optional)

Configuration Files

License File (Optional)

Backup Metadata

Example

SchoolBackup/

    Database/

    SchoolIdentity/

    Templates/

    Config/

    Generated/

    Metadata/

    BackupInfo.json

---

# Backup Types

Manual Backup

Created by the administrator at any time.

Automatic Backup

Created according to scheduled backup policies.

Pre-Update Backup

Automatically created before software updates.

Pre-Restore Backup

Automatically created before restoring another backup.

Emergency Backup

Created before major database maintenance.

---

# Backup File Format

School OS backups use a proprietary package.

Extension

.schoolbackup

Internally the package may contain:

Database

SchoolDNA

Configuration

Templates

Metadata

Checksums

Compressed Files

The internal structure should remain extensible.

---

# Backup Metadata

Every backup should record:

Backup ID

School Name

School Code

Academic Year

Application Version

Database Version

Backup Date

Backup Time

Created By

Backup Type

Checksum

Integrity Status

This metadata allows reliable verification before restore.

---

# Backup Rules

Backups must never modify the live database.

Backup creation should not interrupt normal work.

Failed backups must never overwrite previous backups.

Each backup should be independently restorable.

Backup validation should occur immediately after creation.

---

# Restore Architecture

Purpose

Safely restores a previous School OS state.

---

# Restore Workflow

User selects backup

↓

System validates package

↓

Verify checksum

↓

Verify compatibility

↓

Create safety backup

↓

Restore database

↓

Restore School Identity

↓

Restore templates

↓

Restart application

---

# Restore Rules

Restores must never occur without validation.

Corrupted backups should be rejected.

Version compatibility should be verified.

The current installation should always be backed up before restore.

Restore operations should generate detailed logs.

---

# Version Compatibility

The File System should support version-aware restoration.

Compatible

Version 1.0

↓

Version 1.1

↓

Version 1.2

Future versions may require migration scripts.

Migration should never occur silently.

---

# Export Policy

Purpose

Allows users to extract business information.

Supported Formats

PDF

Excel

CSV

ZIP

Future

JSON

XML

Exports should remain readable outside School OS whenever possible.

---

# Export Rules

Exports never replace business records.

Exports should contain generation timestamps.

Exports should include school branding where appropriate.

Exports should never overwrite existing files without confirmation.

Generated filenames should remain predictable.

Example

StudentDirectory_2026-07-19.pdf

Attendance_Class10A_July.xlsx

---

# Import Policy

Purpose

Allows bulk creation or updating of business records.

Supported Imports

Students

Teachers

Subjects

Library Books

Inventory

Fee Structures

Future Modules

Imports should be validated before processing.

---

# Import Workflow

Select File

↓

Validate Structure

↓

Preview Data

↓

Validate Business Rules

↓

Import

↓

Generate Summary Report

↓

Log Results

---

# Import Rules

Import files should remain unchanged.

Business validation always occurs before database updates.

Invalid records should be reported clearly.

Partial imports should be supported when appropriate.

Every import operation should generate an audit log.

---

# Update Strategy

Purpose

Allows safe upgrades without data loss.

---

# Update Workflow

Create Backup

↓

Validate Update Package

↓

Verify Version

↓

Apply Database Migration

↓

Update Application Files

↓

Restart

↓

Run Validation

---

# Update Rules

Updates must never delete customer data.

Updates should preserve:

School Identity

License

Templates

Configuration

Generated Documents

Database

Rollback should remain possible whenever practical.

---

# Database Migration

Migration scripts should be version controlled.

Example

1.0 → 1.1

1.1 → 1.2

1.2 → 2.0

Each migration must be:

Repeatable

Tested

Logged

Recoverable

---

# Plugin Storage (Future)

Purpose

Supports optional application extensions.

Location

Plugins/

Example

Plugins/

AttendanceAnalytics/

Plugin.json

Assets/

Libraries/

PluginReference/

Plugins must remain isolated.

Plugins should never modify core application files.

---

# Future Cloud Synchronization

The file system should remain cloud-ready without depending on cloud storage.

Potential sync targets:

OneDrive

Google Drive

Dropbox

School Server

Private NAS

Cloud synchronization should never replace local storage.

Local storage remains the primary source.

---

# File Security Principles

Sensitive files include:

License Files

Configuration Files

Backups

Student Documents

Teacher Documents

These files should support:

Integrity Verification

Permission Control

Optional Encryption

Safe Backup

Audit Logging

---

# File Integrity

Important files should support checksum validation.

Examples

License Files

SchoolDNA

Backup Packages

Templates

Integrity verification should detect accidental corruption.

---

# AI Development Rules

Before implementing file-related features, AI assistants must read:

PROJECT_BIBLE.md

DATABASE_BIBLE.md

MODULE_BIBLE.md

LICENSE_ENGINE.md

UI_UX_BIBLE.md

AI must never:

Create arbitrary folders

Hardcode absolute paths

Duplicate files unnecessarily

Store business records outside the database

Bypass StorageService

When uncertain:

Create

TODO:

Await Product Owner Decision.

---

# File System Checklist

Every new file type should define:

Purpose

Owner Module

Location

Naming Convention

Supported Formats

Backup Policy

Restore Policy

Security Requirements

Retention Policy

Documentation

---

# Golden Rules

Every file has one owner.

Every folder has one responsibility.

Business data belongs in the database.

Binary resources belong in the file system.

Generated documents are never the source of truth.

All file access must occur through StorageService.

No module may create arbitrary directories.

Backups must always be restorable.

School Identity and License remain separate.

Architecture is permanent.

Implementation evolves.

---

# Final Statement

FILE_SYSTEM.md defines the physical storage architecture of School OS.

It establishes how information is organized, protected, stored, backed up and restored throughout the platform.

Every module must follow these standards to ensure consistency, maintainability and long-term scalability.

As School OS grows, new storage requirements should extend this architecture rather than replace it.

This document is the Constitution of the Physical Storage Layer of School OS.
