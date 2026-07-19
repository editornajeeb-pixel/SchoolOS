# DATABASE_BIBLE.md

# School Operating System (School OS)

Version: 2.0

Status:
Master Data Architecture Document

Document Type:
Database Constitution

Database Philosophy:
Business First

Current Database Engine:
SQLite

Future Compatible:
PostgreSQL
MySQL
Microsoft SQL Server
Cloud Databases

Author:
Product Owner (Najeeb Ahmed)

Architecture Authority:
Project Architecture Documentation

---

# Purpose

DATABASE_BIBLE.md defines the complete business data architecture of School OS.

It is NOT a SQL document.

It is NOT implementation specific.

It is NOT tied to SQLite.

Instead, it defines the business entities, relationships, naming standards, validation philosophy and long-term database architecture.

Every database implementation must follow this document regardless of database technology.

Whenever implementation differs from this document, this document takes precedence.

---

# Vision

The database is the memory of School OS.

It should accurately represent the real-world operation of a school.

The database should remain:

Simple

Reliable

Maintainable

Scalable

Future Ready

Offline Friendly

Every table should exist because a business process requires it.

Never because a developer thinks it might be useful.

---

# Database Philosophy

Business First.

Technology Second.

The application may migrate from SQLite to PostgreSQL, SQL Server or Cloud databases in the future.

The business model should never require redesign because the storage engine changes.

The business architecture is permanent.

The database engine is replaceable.

---

# Design Principles

Every database decision should satisfy these principles.

Business Driven

Readable

Predictable

Normalized

Reusable

Scalable

Auditable

Secure

Offline First

Future Compatible

---

# Universal Rules

Every business entity must support:

Internal Identifier

UUID

Display Identifier

Created Date

Created By

Updated Date

Updated By

Status

Version

Soft Delete

Audit Trail

Every record should remain traceable throughout its lifecycle.

---

# Business Entity Philosophy

Tables should represent business concepts.

Examples

Student

Teacher

Guardian

Fee

Attendance

Receipt

Certificate

Library Book

Inventory Item

School

User

Role

Permission

Never create technical tables unless required by the application architecture.

---

# Naming Standards

Table Names

Use PascalCase.

Examples

Student

Teacher

Guardian

Attendance

Receipt

Fee

Certificate

LibraryBook

InventoryItem

School

Role

Permission

Never use

Students

tblStudent

Student_Master

student_table

Consistency is mandatory.

---

# Field Naming Standards

Fields use camelCase.

Examples

studentId

admissionNumber

phoneNumber

firstName

lastName

dateOfBirth

createdDate

updatedDate

Never abbreviate names.

Avoid

fname

addr

mob

dobTxt

nm

Use descriptive names.

---

# Identifier Standards

Every entity supports three identifiers.

Internal ID

Used internally.

Never shown to users.

UUID

Universally unique.

Used for integrations and future synchronization.

Display Identifier

Human readable.

Examples

Admission Number

Employee Code

Receipt Number

Invoice Number

Book Barcode

Users interact only with Display Identifiers.

The software uses UUIDs internally.

---

# Date Standards

Store:

Date

Time

Timezone

Formatting belongs to the presentation layer.

Never store formatted text.

---

# Money Standards

Never use floating-point values.

Always use Decimal.

Store currency independently.

Future versions should support multiple currencies without redesign.

---

# Text Standards

Every text field should define:

Maximum Length

Minimum Length

Validation

Required or Optional

Allowed Characters

Business Meaning

The UI performs validation.

The database preserves integrity.

---

# Validation Philosophy

Business validation belongs to the business layer.

Examples

Admission Number

Unique

Receipt Number

Unique

Phone Number

Validated

Email

Validated

Roll Number

Unique within Class

Fee Amount

Cannot be Negative

Attendance Date

Cannot be Future Date (unless explicitly supported)

Database constraints should protect data integrity.

Business rules should remain inside the business layer.

---

# Indexing Philosophy

Indexes exist to improve user experience.

Future implementations should prioritize indexing for:

Admission Number

Student Name

Teacher Name

Phone Number

Receipt Number

Employee Code

Book Barcode

Invoice Number

Certificate Number

Search performance should remain instant even with large datasets.

---

# File Storage Philosophy

Large files should never be stored inside the database.

Instead store references.

Examples

School Logo

Student Photo

Teacher Photo

Certificates

Documents

Scanned Records

Attachments

Only relative file paths should be stored whenever possible.

The application manages physical storage.

---

# File Structure Philosophy

Recommended structure

SchoolOS/

Database/

Assets/

Students/

Teachers/

School/

Certificates/

Documents/

Reports/

Templates/

Backups/

Logs/

SchoolDNA/

Licenses/

Temp/

Cache/

Exports/

Imports/

Future versions may extend this structure without breaking compatibility.

---

# Core Business Entities

Every module is ultimately built upon the following entities.

School

SchoolIdentity

License

User

Role

Permission

Student

Guardian

Teacher

Class

Section

Subject

Attendance

Fee

Receipt

Exam

Marks

Certificate

LibraryBook

BookIssue

InventoryItem

Notification

Backup

AuditLog

These entities represent the permanent business foundation of School OS.

No module should redefine these concepts.

---

# School

Purpose

Represents one licensed educational institution.

Contains

School Name

School Code

Address

Phone

Email

Principal

Academic Year

Status

Relationships

One School

↓

One SchoolIdentity

↓

Many Users

↓

Many Students

↓

Many Teachers

↓

Many Modules

Everything inside School OS ultimately belongs to one school.

---

# SchoolIdentity

Purpose

Represents the complete visual and organizational identity of one licensed school.

Exactly one active SchoolIdentity exists per installation.

Every screen, report and printed document inherits branding from this entity.

The application must never hardcode school information.

Contains

School Name

Short Name

School Code

Tagline

Recognition Text

Logo Path

School Stamp Path

Primary Brand Color

Secondary Brand Color

Accent Color

Dashboard Style

Login Screen Image

Background Image

Certificate Template

Report Template

Receipt Template

ID Card Template

Principal Name

Academic Year

Address

Phone Numbers

Email

Website

Social Media

Identity Version

Created Date

Updated Date

Status

Relationships

School

↓

SchoolIdentity

↓

Dashboard

↓

Reports

↓

Certificates

↓

Receipts

↓

ID Cards

↓

Themes

↓

Login Screen

↓

Printing

Every visual component obtains branding from SchoolIdentity.

---

# SchoolDNA

SchoolIdentity may be imported or exported using an encrypted

.schooldna

package.

SchoolDNA represents the portable identity of a school.

Importing SchoolDNA updates branding without changing application code.

SchoolDNA never changes database structure.

It updates identity information only.

---

---

# License

Purpose

Represents the commercial activation of one School OS installation.

A License controls access to the software and its modules.

Contains

License ID

License Version

School Name

Hardware Fingerprint

Activation Date

Activation Status

Commercial Edition

Enabled Modules

Expiry Type

Expiry Date (Optional)

SchoolDNA Version

License Notes

Created Date

Updated Date

Relationships

School

↓

License

↓

Module Access

↓

Activation Engine

A License never stores business data.

It only controls application access.

---

# User

Purpose

Represents a person authorized to use School OS.

Contains

Employee Code

Username

Password Hash

Display Name

Profile Photo

Role

Status

Last Login

Created Date

Updated Date

Relationships

Role

↓

Permission

↓

Accessible Modules

Passwords must never be stored in plain text.

---

# Role

Purpose

Defines user responsibilities.

Examples

Administrator

Principal

Teacher

Reception

Accountant

Librarian

Management

Guest

Roles should remain business-oriented.

---

# Permission

Purpose

Defines actions available to a Role.

Examples

View

Create

Edit

Delete

Print

Export

Import

Approve

Reject

Restore

Permissions must never be hardcoded.

Future versions should allow configurable permissions.

---

# Student

Purpose

Represents an enrolled student.

Contains

Admission Number

Roll Number

First Name

Middle Name

Last Name

Gender

Date of Birth

Blood Group

Religion

Nationality

Category

Current Class

Current Section

Guardian

Medical Notes

Emergency Contact

Photo

Admission Date

Status

Relationships

Guardian

↓

Attendance

↓

Fee

↓

Exam

↓

Certificates

↓

Reports

↓

Library

↓

Inventory (Future)

Student history must never be lost.

---

# Guardian

Purpose

Represents a student's parent or legal guardian.

Contains

Relationship

Name

Occupation

Phone

Email

Address

Emergency Contact

One Guardian may be associated with multiple students.

---

# Teacher

Purpose

Represents school teaching staff.

Contains

Employee Code

Qualification

Department

Experience

Joining Date

Phone

Email

Photo

Salary

Status

Teachers may later integrate with Payroll and Timetable modules.

---

# Class

Purpose

Represents an academic class.

Contains

Class Name

Academic Year

Capacity

Class Teacher

Status

A Class may contain multiple Sections.

---

# Section

Purpose

Represents subdivisions within a Class.

Examples

A

B

C

Morning

Evening

Relationships

Class

↓

Section

↓

Students

---

# Subject

Purpose

Represents an academic subject.

Contains

Subject Code

Subject Name

Category

Credits

Status

---

# Attendance

Purpose

Stores attendance information.

Contains

Attendance Date

Attendance Type

Status

Remarks

Recorded By

Future Support

Teacher Attendance

Staff Attendance

Biometric Integration

---

# Fee

Purpose

Represents fee structures and collections.

Contains

Fee Category

Installment

Amount

Discount

Scholarship

Due Date

Late Fee

Outstanding Amount

Status

---

# Receipt

Purpose

Represents fee payment confirmation.

Contains

Receipt Number

Receipt Date

Payment Method

Reference Number

Collector

Amount

Remarks

Receipts should remain immutable after generation.

Corrections should generate adjustment records.

---

# Exam

Purpose

Represents an examination.

Contains

Exam Name

Academic Year

Schedule

Subjects

Maximum Marks

Passing Marks

Status

---

# Marks

Purpose

Represents student performance.

Contains

Student

Exam

Subject

Marks Obtained

Grade

Remarks

Verified By

Result Version

Future versions may support grading systems.

---

# Certificate

Purpose

Represents generated certificates.

Examples

Transfer Certificate

Bonafide

Character

Leaving

Study

Achievement

Custom

Generated certificates should remain reproducible.

---

# LibraryBook

Purpose

Represents library inventory.

Contains

ISBN

Barcode

Title

Author

Publisher

Category

Rack

Availability

Status

---

# BookIssue

Purpose

Represents library transactions.

Contains

Book

Student

Issue Date

Return Date

Fine

Status

History should remain permanently available.

---

# InventoryItem

Purpose

Represents school assets.

Examples

Furniture

Projector

Computer

Printer

Sports Equipment

Science Lab Equipment

Contains

Asset Number

Category

Purchase Date

Vendor

Warranty

Condition

Assigned Location

Status

---

# Notification

Purpose

Represents internal application reminders.

Examples

Attendance Pending

Fee Reminder

Backup Reminder

License Warning

Exam Reminder

Notifications do not require Internet connectivity.

---

# Backup

Purpose

Represents backup metadata.

Contains

Backup Version

Created Date

Created By

Checksum

Restore History

File Location

Status

Actual backup files remain outside the database.

---

# AuditLog

Purpose

Maintains accountability.

Tracks

Login

Logout

Insert

Update

Delete

Restore

Printing

Backup

Restore

License Import

SchoolDNA Import

Permission Changes

Audit history should never be editable.

---

# Relationship Philosophy

Business relationships should mirror real-world schools.

School

↓

Users

↓

Roles

↓

Permissions

↓

Students

↓

Attendance

↓

Fees

↓

Receipts

↓

Exams

↓

Marks

↓

Certificates

↓

Reports

↓

Library

↓

Inventory

Future entities should extend existing relationships rather than replace them.

---

# Soft Delete Policy

Records should never be permanently deleted by default.

Every business entity should support

Status

Deleted Flag

Deleted Date

Deleted By

Permanent deletion should require explicit administrative approval.

---

# Versioning Philosophy

Important entities should support future upgrades.

Examples

SchoolIdentity

License

Certificate

Reports

Templates

Database Version

Versioning simplifies migration and rollback.

---

# Data Retention Policy

Historical records should remain available whenever possible.

Examples

Former Students

Former Employees

Old Receipts

Old Reports

Previous Academic Years

Historical information should remain searchable.

---

# Security Philosophy

Passwords

Hash Only

Sensitive Configuration

Encrypted

License

Encrypted

SchoolDNA

Encrypted

Backups

Optionally Encrypted

Sensitive business information must remain protected.

---

# Performance Philosophy

Optimize for

Fast Search

Fast Reporting

Fast Printing

Minimal Memory Usage

Small Database Size

Efficient Index Usage

The database should comfortably support decades of school operations.

---

# Migration Philosophy

Database upgrades must preserve customer information.

Schema migrations should

Be Version Controlled

Be Reversible

Never Destroy Data

Never Require Manual Editing

Migration scripts should be tested before release.

---

# Future Entities

Hostel

Transport

Payroll

Visitor

Biometric

SMS

Email

Parent Portal

Teacher Portal

Student Portal

AI Assistant

Marketplace

Plugin Registry

Future additions should integrate without redesigning existing entities.

---

# AI Development Rules

AI assistants must

Read DATABASE_BIBLE.md before proposing schema changes.

Never invent entities.

Never duplicate entities.

Never rename entities without approval.

Never remove existing business fields.

When uncertain

Create

TODO:

Await Product Owner Decision.

---

# Golden Rules

The database is the memory of School OS.

Protect it.

Keep it clean.

Keep it simple.

Represent the real world—not implementation shortcuts.

Every entity should exist because the school needs it, not because the software does.

Design today for the schools that will still be using School OS twenty years from now.

---

# Final Statement

DATABASE_BIBLE.md is the authoritative reference for every business entity within School OS.

It defines what the software knows, how information relates, and how customer data must be protected throughout the lifetime of the product.

Implementation technologies may change.

Database engines may change.

Programming languages may change.

The business model defined in this document should remain stable for the lifetime of School OS.

This document is the Constitution of the School OS Data Layer.