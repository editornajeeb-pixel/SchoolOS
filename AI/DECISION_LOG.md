# Decision Log

## 2026-07-19 — Technology-neutral foundation

Decision: create only a framework-agnostic directory skeleton.

Reason: the architecture specifies a Windows desktop product but does not select a language, UI framework, dependency-injection container, ORM, migration tool, or reporting/PDF implementation. Selecting any would be an undocumented architectural decision reserved for the Product Owner.

## 2026-07-19 — No business implementation

Decision: stop after Phase 0 preparation.

Reason: the session brief and product roadmap explicitly prohibit business-module implementation in this session.

## 2026-07-19 — Documentation locations and shared storage name

Decision: root `AI/` is the AI-memory location; planning artifacts are in `Architecture/Planning/`; `StorageService` is the required physical-file abstraction.

Reason: this removes conflicting historical paths and makes ownership unambiguous before implementation.

## 2026-07-19 — Implementation gate retained

Decision: do not begin production implementation until the Product Owner approves the mandatory decisions in `Architecture/Planning/FINAL_ENGINEERING_REVIEW.md`.

Reason: the product architecture does not yet specify critical security, persistence, reporting, and technology contracts.

## 2026-07-19 — ADRs refine but do not override constitutions

Decision: ADR-001 through ADR-006 are scoped implementation decisions governed by the master architecture; conflicts are resolved by updating the ADR unless the Product Owner explicitly amends higher-priority architecture.

Reason: this preserves a stable product constitution while allowing implementation decisions to evolve safely.

## 2026-07-19 — M1 approval gate

Decision: M1 may start only after the Product Owner confirms and dates all six ADRs.

Reason: each ADR currently declares itself proposed and pending confirmation; unconfirmed decisions cannot be treated as an approved technology baseline.

## 2026-07-19 — M1 project composition

Decision: separate Shared, Infrastructure, and WinUI Application projects; keep UI dependencies out of Shared and Infrastructure.

Reason: this enforces the approved layered architecture and keeps business modules independent of the desktop framework.

## 2026-07-19 — Managed storage boundary

Decision: all physical storage operations are exposed through `IStorageService`, with canonical-path validation per managed storage area.

Reason: it enforces the StorageService-only rule and prevents path traversal beyond the application-managed root.
