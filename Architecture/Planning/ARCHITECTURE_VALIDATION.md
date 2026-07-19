# Architecture Validation — Session 1

## Assessment

The product direction is strong: offline-first, layered, modular, license-aware, identity-driven, auditable, and designed for customer data ownership. The documentation gives clear ownership boundaries: modules own business workflows; shared engines own licensing, printing, reporting, search, identity, themes, storage, and backups.

The architecture is ready for Phase 0 planning but **not ready for production implementation** until the decisions below are approved.

## Required decisions

1. Select the Windows desktop stack, UI architecture, minimum supported hardware, and installer/update technology.
2. Define the composition root, module discovery/loading model, dependency injection, and public module contracts.
3. Specify the SQLite settings, concurrency model, transactional boundaries, UUID representation, soft-delete query policy, and reversible migration framework.
4. Define cryptographic algorithms, key custody, signing-key operational controls, backup encryption policy, and a hardware-fingerprint tolerance/recovery policy.
5. Define a report/PDF/print template format and its versioning, rendering, preview, and test strategy.
6. Define localization baseline language(s), date/time-zone policy, currency rounding rules, accessibility targets, and support/log-retention policy.

## Documentation conflicts and gaps

- Resolved: root `AI/` is the sole AI-memory location; all architecture and AI workflow references use it.
- Documentation precedence is not fully consistent: the master index places `PRODUCT_ROADMAP.md` above the database bible; the project bible's governance list omits the roadmap and changes ordering. A single precedence table should be adopted.
- The architecture mandates localization and components with theme tokens but does not define the resource format, fallback rules, or accessibility standard.
- The data bible is conceptual, but production work requires entity field definitions, cardinalities, unique constraints, retention, academic-year scoping, and migration contracts before schema creation.
- Licensing is sound at the conceptual level but needs an explicit threat model and key-management runbook. Never place private signing material in the client or repository.

## Risks and recommendations

- **High — one-device licensing vs recoverability:** hardware changes can lock out legitimate schools. Approve a support-controlled recovery process, tolerance thresholds, and audit record.
- **High — data integrity:** enforce transactions, immutable financial corrections, audit-log append-only protection, and tested backup/restore drills before business modules.
- **High — plugin future:** plugins must have a stable versioned contract, capability permissions, isolation boundaries, and compatibility policy before loading third-party code.
- **Medium — module coupling:** define interfaces/events for cross-module dependencies; avoid direct module-to-module repository access.
- **Medium — scale targets:** test representative student/receipt/report volumes early; add indexes based on measured queries and virtualize large UI lists.
- **Medium — generated documents:** specify template and renderer versioning so historical certificates and receipts remain reproducible.
- **Commercial:** define license transfer, support, offline update, rollback, and data-export commitments as written customer policies.

## Invariants — should not change without Product Owner approval

- Offline-first operation, customer ownership of data, and no mandatory cloud dependency.
- Layered architecture with UI separated from business and persistence.
- One School Identity Engine as the source of branding; no hardcoded school values.
- One License Engine as the source of commercial entitlement; no embedded private keys.
- Repository-only database access, StorageService-only physical file access, and append-only auditability.
- Backward-compatible, non-destructive updates and restorable backups.

## Safe evolution areas

UI framework details, database engine adapters, report renderer, package formats, online optional services, and plugin implementations may evolve behind stable interfaces while preserving the invariants above.
