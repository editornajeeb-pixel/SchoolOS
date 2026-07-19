# ADR-003_SECURITY_AND_CRYPTOGRAPHY.md

---

# Architecture Decision Record (ADR-003)

## Security and Cryptography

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

This Architecture Decision Record defines the official security and cryptographic standards for School Operating System (School OS).

Its objective is to protect:

- Customer data
- Commercial licensing
- School identity
- Application integrity
- Backups
- Configuration
- Future online services

This document establishes engineering standards rather than implementation details.

---

# Scope

This ADR governs:

- Cryptographic algorithms
- License verification
- Digital signatures
- Secret management
- Hardware fingerprinting
- Backup protection
- Data integrity
- Threat model
- Secure coding practices
- Key lifecycle
- Recovery procedures

---

# Security Philosophy

Security must protect legitimate customers without creating unnecessary friction.

The objective is:

- Prevent unauthorized use
- Protect customer data
- Preserve application integrity
- Support recoverability
- Keep offline operation fully functional

Security should never require a permanent internet connection.

---

# Security Principles

The following principles govern all security decisions:

- Offline-first
- Least privilege
- Defense in depth
- Secure by default
- Fail securely
- Audit every critical operation
- No security through obscurity

---

# Cryptographic Standards

## Digital Signatures

Official Algorithm

Ed25519

Purpose

- License signing
- SchoolDNA package verification
- Future update verification
- Marketplace package verification

Reason

- Modern
- Fast
- Small signatures
- Excellent security
- Widely trusted

---

## Hashing

Official Algorithm

SHA-256

Purpose

- File integrity
- Package verification
- Backup validation
- Configuration validation

SHA-256 is used for integrity verification.

It is not used for password storage.

---

## Local Secret Protection

Official Technology

Windows DPAPI

Purpose

- Device-local secrets
- Cached activation data
- Local encryption keys

Reason

Secrets remain protected using Windows security infrastructure.

---

# Password Security

Passwords must never be stored in plaintext.

Official Algorithm

Argon2id

If platform constraints require an alternative,

PBKDF2 with strong parameters is acceptable.

Every password must include:

- Unique random salt
- Configurable work factor

Passwords must never be recoverable.

Only resettable.

---

# License Security

License validation remains the responsibility of:

License Engine

Responsibilities include:

- Signature verification
- Expiration validation
- Feature entitlement
- School identity validation

Business modules must never perform license validation.

---

# Private Key Policy

Private signing keys must never:

- Ship with the application
- Exist in the repository
- Be embedded in source code
- Be copied into installers

Private keys exist only within the controlled release environment.

Only public keys are distributed with the application.

---

# Hardware Fingerprinting

Hardware fingerprinting protects commercial licensing.

Fingerprinting should use a weighted combination of hardware characteristics rather than a single identifier.

Possible inputs include:

- Motherboard identifier
- System UUID
- CPU identifier (where available)
- Storage device identifier
- Windows installation identifier

No single component should determine license validity.

---

# License Recovery

Hardware changes are expected over the product lifecycle.

Recovery policy:

- Support-authorized license reissue
- Immutable audit record
- Previous activation invalidated
- Customer identity verified before reissue

Recovery exists to assist legitimate customers.

It must not weaken commercial protection.

---

# School Identity Protection

School Identity is a protected business asset.

School branding must originate only from:

School Identity Engine

School identity packages must be digitally signed.

Tampered identity packages must be rejected.

---

# Configuration Security

Configuration files must never contain:

Passwords

Private keys

License secrets

Sensitive customer credentials

Configuration should remain human-readable whenever practical.

Sensitive values belong in protected storage.

---

# Backup Security

Backup files should support:

Integrity verification

Optional encryption

Version compatibility

Restore validation

Encrypted backups should use authenticated encryption.

Integrity verification must occur before restoration.

---

# Update Security

Future update packages should be:

Digitally signed

Integrity verified

Version checked

Rollback compatible

Unsigned updates must never be installed automatically.

---

# Marketplace Security

Future marketplace packages must:

Be signed

Declare capabilities

Declare version compatibility

Pass integrity verification

Unsigned packages must not load.

---

# Threat Model

The architecture is designed to defend against:

- License tampering
- Configuration tampering
- Modified binaries
- Accidental data corruption
- Unauthorized file modification
- Offline piracy attempts
- Malicious plugin packages
- Backup corruption

The architecture is not intended to defend against attackers with unrestricted physical access and advanced reverse-engineering capabilities.

---

# Secure Coding Standards

The following practices are mandatory:

- Input validation
- Output encoding where applicable
- Parameterized database queries
- No hardcoded secrets
- No plaintext credentials
- Exception sanitization
- Principle of least privilege

---

# Logging Security

Logs must never contain:

Passwords

Private keys

Personal secrets

Cryptographic keys

Authentication tokens

Payment information

Logs should contain only information necessary for diagnostics.

---

# Audit Requirements

The following actions require audit records:

- License activation
- License recovery
- User authentication
- Permission changes
- Backup creation
- Backup restoration
- Configuration changes
- School identity changes
- Failed activation attempts

Audit logs should be append-only.

---

# Session Security

User sessions should:

Expire correctly

Invalidate after logout

Require re-authentication for privileged operations

Administrative operations should require appropriate authorization.

---

# Data Integrity

Every critical business operation should preserve integrity through:

Transactions

Validation

Audit logging

Recovery support

Business data must never be partially committed.

---

# Error Handling

Security-sensitive errors should never reveal:

Internal architecture

Database structure

Cryptographic implementation

License internals

System paths

Users should receive clear but non-sensitive error messages.

---

# Security Testing

The following testing is mandatory:

License validation tests

Signature verification tests

Tamper detection tests

Backup integrity tests

Recovery tests

Permission tests

Authentication tests

Audit tests

Configuration validation tests

---

# Incident Response

If a security issue is discovered:

- Assess impact
- Preserve audit evidence
- Develop a corrective update
- Verify compatibility
- Notify affected customers where appropriate

Never modify customer data during remediation without explicit authorization.

---

# Future Compatibility

The security architecture should support future:

Cloud licensing

Online activation

Remote diagnostics

Marketplace ecosystem

Cloud synchronization

without redesigning the security model.

---

# Technologies Not Approved

The following are prohibited:

MD5

SHA-1

DES

3DES

RC4

Plaintext passwords

Embedded private keys

Custom cryptographic algorithms

Obfuscated security through hidden logic

Security by obscurity

---

# Decision Summary

Digital Signatures

Ed25519

Hashing

SHA-256

Password Storage

Argon2id

Device Secret Protection

Windows DPAPI

License Validation

License Engine

School Identity Protection

School Identity Engine

Integrity

Digital Signatures

Audit

Mandatory

Recovery

Support-controlled

Offline Operation

Mandatory

---

# Golden Rules

Never trust client-side input.

Never embed secrets.

Protect customer data before protecting commercial interests.

Recoverability is part of security.

Security mechanisms should be understandable, maintainable, and testable.

Every security decision should favor long-term stability over unnecessary complexity.

---

# Final Statement

This Architecture Decision Record establishes the official security and cryptographic standards for School Operating System.

All current and future security implementations—including licensing, identity management, backups, marketplace packages, and optional online services—must comply with the principles and standards defined in this document.

Any modification to the approved security model requires a superseding Architecture Decision Record approved by the Product Owner.
