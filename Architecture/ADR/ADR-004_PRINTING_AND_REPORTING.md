# ADR-004_PRINTING_AND_REPORTING.md

---

# Architecture Decision Record (ADR-004)

## Printing and Reporting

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

This Architecture Decision Record defines the official printing and reporting architecture for School Operating System (School OS).

Its purpose is to ensure every generated document is:

- Professional
- Consistent
- Reproducible
- Versioned
- Brand-aware
- Legally reliable
- Future compatible

Reports and printed documents represent official school records and must therefore remain stable across software versions.

---

# Scope

This ADR governs:

- Report generation
- Print generation
- PDF generation
- Template management
- School branding
- Report versioning
- Historical compatibility
- Export formats
- Print preview
- Rendering
- Document ownership

---

# Design Philosophy

Business modules own the **content**.

The Reporting Engine owns report orchestration, data binding, template selection, and version selection.

The Template Engine owns declarative layout; the Print Engine owns rendering.

The School Identity Engine owns the **branding**.

No module performs all three responsibilities.

---

# Architecture

```
Business Module
        │
        ▼
Report Engine
        │
        ▼
Template Engine
        │
        ▼
School Identity Engine
        │
        ▼
Print Engine
        │
        ▼
PDF / Printer / Preview
```

Every layer has a single responsibility.

---

# Reporting Engine

The Reporting Engine is responsible for:

- Report registration
- Report discovery
- Data binding
- Template selection
- Version selection
- Export orchestration

The Reporting Engine does **not** perform printing.

---

# Print Engine

The Print Engine is responsible for:

- Rendering
- Print Preview
- Printer communication
- Page layout
- Margins
- Scaling
- Pagination

Business modules never communicate directly with printers.

---

# Template Engine

Every report uses a template.

Templates define:

- Layout
- Fonts
- Tables
- Images
- Header
- Footer
- Watermarks
- Signature areas

Templates never contain business logic.

---

# Template Versioning

Every template has:

Template ID

Template Version

Created Date

Supported Application Version

Example

```
StudentReportCard

Version 2.1
```

Historical reports must continue using the template version with which they were originally generated whenever possible.

---

# School Branding

Branding originates exclusively from:

School Identity Engine

Branding includes:

School Logo

School Name

Tagline

Address

Phone Numbers

Email

Website

Primary Colors

Secondary Colors

Seal

Principal Signature

No template may hardcode school branding.

---

# Supported Document Types

Examples include:

Admission Form

Student Profile

Attendance Register

Attendance Summary

Fee Receipt

Fee Statement

Bonafide Certificate

Transfer Certificate

Leaving Certificate

Character Certificate

Progress Report

Report Card

Exam Hall Ticket

Library Card

Student ID Card

Teacher ID Card

Salary Slip

Inventory Report

Audit Report

System Reports

The architecture must support future document types without modification to existing modules.

---

# Data Ownership

Business modules provide data only.

Example

Student Module

↓

Student Information

Attendance Module

↓

Attendance Records

Fee Module

↓

Payment Information

Rendering belongs entirely to the Print Engine.

---

# Output Formats

Official Formats

PDF

Print

Excel

CSV

Future formats may be added without changing business modules.

---

# PDF Generation

PDF generation must be:

Deterministic

Versioned

Offline

Platform independent

Generated PDFs should remain visually consistent regardless of printer hardware.

---

# Print Preview

Every printable document should support:

Zoom

Page Navigation

Portrait

Landscape

Print Settings

Paper Selection

Preview should closely match the final printed output.

---

# Paper Sizes

Minimum supported sizes:

A4

Letter

Legal

Future support may include custom paper sizes.

---

# Page Layout

The Print Engine manages:

Margins

Headers

Footers

Page Numbers

Repeating Headers

Table Splitting

Page Breaks

Business modules do not calculate page layout.

---

# Fonts

Approved fonts should be:

Readable

Professional

Embeddable in PDF

Consistent across operating systems

Font substitution should be avoided.

---

# Images

Supported images include:

School Logo

Student Photo

Teacher Photo

Principal Signature

Official Seal

Images originate through the StorageService.

Templates never reference filesystem paths directly.

---

# QR Codes and Barcodes

Future reports may include:

QR Codes

Barcodes

Document Verification Codes

Certificate Validation Codes

These should be generated dynamically.

---

# Report Registration

Each module registers reports with the Reporting Engine.

Example

```
StudentReport

AttendanceSummary

FeeReceipt

LibraryReport
```

The Reporting Engine discovers available reports automatically.

---

# Report Permissions

Every report must respect:

User Permissions

Module Entitlements

License Restrictions

No report may bypass authorization.

---

# Localization

Every report supports localization.

All visible text originates from resource files.

Templates should not contain hardcoded language.

---

# Accessibility

Generated reports should maintain:

Readable font sizes

Logical reading order

Sufficient contrast

Consistent spacing

Accessibility improves both usability and printing quality.

---

# Historical Compatibility

Historical documents are business records.

A report generated today should remain reproducible years later.

Changes to templates must never invalidate historical documents.

---

# Audit Requirements

The following actions should be auditable:

Report Generation

Certificate Generation

Receipt Printing

Certificate Reprinting

Bulk Printing

Template Changes

Failed Rendering

---

# Performance Standards

Small Reports

< 2 seconds

Large Reports

< 10 seconds

Bulk Reports

Progress indicator required

Rendering should never freeze the UI.

---

# Error Handling

Rendering failures should:

Log detailed diagnostics

Show user-friendly messages

Avoid partial output

Preserve business data

Failed printing must never modify application data.

---

# Storage

Generated documents should be optionally:

Saved

Re-generated

Archived

Configured per document type.

Storage decisions remain configurable.

---

# Future Compatibility

The reporting architecture should support:

Digital signatures

Watermarks

Cloud printing

Email delivery

Document verification

Batch generation

Scheduled reports

Marketplace templates

without redesigning business modules.

---

# Forbidden Practices

Business modules must never:

Print directly

Create PDFs directly

Access printer APIs

Hardcode logos

Hardcode fonts

Hardcode colors

Hardcode page layouts

Hardcode margins

Access filesystem paths directly

Duplicate rendering logic

---

# Decision Summary

Business Modules

Own Data

Reporting Engine

Own Report Generation

Template Engine

Own Layout

Print Engine

Own Rendering

School Identity Engine

Own Branding

StorageService

Own File Access

Localization

Resource Files

Output Formats

PDF

Print

Excel

CSV

Versioning

Mandatory

Historical Compatibility

Mandatory

---

# Golden Rules

Business data and document presentation are separate responsibilities.

Templates define appearance.

Business modules define content.

Branding always comes from the School Identity Engine.

Rendering belongs to the Print Engine.

Historical documents must remain reproducible.

Printing must never modify business data.

Reports should remain deterministic across software versions.

---

# Final Statement

This Architecture Decision Record establishes the permanent printing and reporting architecture for School Operating System.

All current and future reports, certificates, receipts, forms, ID cards, and printable documents must comply with the principles and standards defined in this document.

No module may implement its own printing or reporting mechanism outside the approved Reporting Engine and Print Engine without a superseding Architecture Decision Record approved by the Product Owner.
