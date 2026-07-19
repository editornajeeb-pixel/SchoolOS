# Final Engineering Review

Date: 2026-07-19  
Scope: documentation and architecture only; no application feature was implemented.

## Scores

| Area | Score | Assessment |
|---|---:|---|
| Overall architecture | 7.5/10 | Strong product boundaries and principles; key implementation contracts remain undecided. |
| Documentation | 8/10 | Comprehensive and now path/precedence-aligned; too verbose in places and lacks formal decision records for critical technologies. |
| Commercial readiness | 7/10 | Offline licensing, identity separation, updates, and data ownership are well defined; recovery and support policies need approval. |
| Scalability | 7/10 | Layering and modules scale well; event/module contracts and database concurrency decisions are outstanding. |
| Maintainability | 8/10 | Clear ownership and shared-service rules; technology and interface standards are still required. |
| Security | 6.5/10 | Correct principles, but no approved algorithms, key custody, threat model, or recovery controls. |
| Performance readiness | 7/10 | Targets are defined; workloads, profiling gates, and database concurrency settings are not. |

## Consistency decisions applied

- Root `AI/` is the sole AI working-memory location.
- Architecture planning lives in `Architecture/Planning/`.
- The canonical precedence is `00_MASTER_INDEX.md`, then `PROJECT_BIBLE.md`, `PRODUCT_ROADMAP.md`, `DATABASE_BIBLE.md`, `MODULE_BIBLE.md`, `UI_UX_BIBLE.md`, `COMPONENT_LIBRARY.md`, `LICENSE_ENGINE.md`, `FILE_SYSTEM.md`, `CODING_STANDARDS.md`, `AI/`, source code, and assumptions.
- `StorageService` is the sole named abstraction for physical file access. Modules never access paths directly.
- `Help/`, `ModuleReference/`, and `PluginReference/` name product, module, and plugin reference-material locations; obsolete legacy path labels are removed.

## Mandatory pre-coding decisions and recommendations

| Decision | Preferred solution | Advantages | Trade-offs and maintenance impact |
|---|---|---|---|
| Desktop stack | C# on current LTS .NET with WinUI 3, MVVM, and Windows App SDK packaging | Native Windows integration, long vendor support, strong tooling, commercial installer compatibility | Windows-only and XAML expertise required; keep UI behind presentation interfaces. |
| Composition and modules | Microsoft.Extensions.DependencyInjection, explicit module manifests, versioned contracts, no runtime third-party loading in v1 | Familiar, testable, safe extension boundary | More upfront contract design; prevents module coupling and unsafe plugins. |
| Data and migrations | SQLite in WAL mode; repository interfaces; EF Core only as persistence implementation; versioned, transactional, reversible migration packages | Mature tooling, offline fit, portability to later adapters | SQLite has one writer; long writes and reporting must be scheduled/measured. |
| Identity and IDs | UUIDv7 stored as canonical text/bytes consistently; human identifiers remain separate | Sortable, future sync-friendly IDs without exposing internals | Requires a written representation policy and test fixtures. |
| Cryptography and licensing | Signed license payloads using Ed25519; private signing key in an offline controlled release process; DPAPI for device-local secrets; SHA-256 checksums | Modern, fast verification; private key never ships | Requires key rotation, incident response, and a documented support recovery process. |
| Hardware recovery | Weighted fingerprint inputs with support-authorized reissue and immutable audit records | Reduces legitimate lockouts while retaining commercial protection | Exact tolerance and transfer policy are Product Owner decisions. |
| Reports and printing | Versioned declarative templates with a deterministic renderer, stored template version, PDF snapshot tests, and Windows print preview | Reproducible receipts/certificates and controlled support burden | Initial template engine selection/prototype is required before implementation. |
| Localization and accessibility | .resx resource files; English baseline; WCAG 2.2 AA-inspired keyboard, contrast, focus, scaling, and screen-reader acceptance checks | Low-cost future localization and professional usability | Requires all strings to be resource-backed from the first screen. |
| Operations | Structured local logs with redaction, retention policy, restore-drill acceptance tests, and an offline signed-update/rollback manifest | Supportable deployments and recovery confidence | Needs release engineering discipline from the first build. |

## Remaining risks

1. Define academic-year scoping, entity cardinalities, unique constraints, retention, and soft-delete query behavior before the first migration.
2. Define cross-module communication as versioned interfaces/events; modules must not reach into each other's repositories.
3. Publish license transfer, support, update, data-export, and backup-retention policies before commercial pilot use.
4. Set representative data volumes and performance test budgets before building data-heavy screens or reports.

## Documentation maintenance recommendation

Keep the current master documents. Do not split or rename them before implementation. Add only focused, versioned decision records under `Architecture/Planning/` for approved technology choices, database contracts, security operations, report-template contracts, and module contracts. This avoids duplicate constitutions while keeping volatile decisions separate from stable product principles.

## Verdict

**READY FOR M1.** ADR-001 through ADR-006 are approved and dated. M0 is complete; begin **M1 — Core Infrastructure**. The concrete report-template renderer remains an M4 planning decision and does not block M1. Do not begin a business module.
