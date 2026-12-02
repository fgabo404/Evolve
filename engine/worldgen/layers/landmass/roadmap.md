# WG-02: Landmass generation roadmap

**Repository:** `fgabo404/Evolve`

**Registration branch:** `world-tectonics`

**Registration baseline:** `v0.0.56` / `abfdf62a83d613e099046812c05c1f0df2135889`

**Status:** Roadmap approved by the project owner; implementation not started.

**General roadmap:** [World generation](../../roadmap.md)

## Authorization and prerequisites

This delivery registers the approved plan and its documentary references only.
It does not authorize code, new contracts, algorithms, Laboratory changes or a
new branch. The owner explicitly requests no version increment for this
documentary registration.

WG-02-A may begin only after formal closure of both WG-01-E5 and GATE-01.
Their status remains pending in the [Tectonics roadmap](../tectonics/e-roadmap.md).
This registration neither closes those gates nor constitutes Layer 02 acceptance.

## Approved increments

- [ ] **WG-02-A — Architecture**
  - Folder and file structure.
  - Common data contract.
  - WorldType selector.
  - Shared tools.
  - Integration with the existing orchestrator.
- [ ] **WG-02-B — Laboratory integration**
  - Landmass and ocean visualization.
  - Hexagon inspection.
  - Preparation for testing each generator independently.
- [ ] **WG-02-C — Individual generation**
  - [ ] **C1 — Pangea.**
  - [ ] **C2 — Continents:** between two and four main landmasses.
  - [ ] **C3 — Archipelagos:** island chains and clusters.
  - [ ] **C4 — Extensibility for future world types.**
- [ ] **WG-02-D — Validation and final closure.**

## Permanent rules

- The existing orchestrator retains authority over all generation.
- Each world type has its own generator; all generators share one output contract.
- Use the accepted Grid and Tectonics results as inputs.
- Validate and obtain owner approval for each generator individually.
- Update this same roadmap as each delivery progresses; do not create unnecessary
  secondary roadmaps.
- Record delivery versions, commits, validation results, independent audit
  outcomes and formal owner acceptance without conflating them.
- Do not mark increments or the layer closed without owner approval.
- Do not generate fictitious data for world types that are not implemented.

The existing WorldType and GenerationStage identities are not changed by this
document. In particular, the existing RealEarth selection does not imply an
implemented generator or authorize an additional increment; unimplemented types
must remain unavailable. Detailed contracts and implementation decisions belong
to WG-02-A after its prerequisites are formally closed.

## Delivery and acceptance record

The approved plan has no implemented or accepted increments yet. Populate the
following record with evidence as separately authorized deliveries occur.

| Increment | Implementation | Version / commit | Validation / independent audit | Formal owner acceptance |
| --- | --- | --- | --- | --- |
| WG-02-A | Not started | None | Not executed | Pending |
| WG-02-B | Not started | None | Not executed | Pending |
| WG-02-C1 | Not started | None | Not executed | Pending |
| WG-02-C2 | Not started | None | Not executed | Pending |
| WG-02-C3 | Not started | None | Not executed | Pending |
| WG-02-C4 | Not started | None | Not executed | Pending |
| WG-02-D | Not started | None | Not executed | Pending |

The documentary registration uses commit message
`docs(worldgen): define landmass generation roadmap`. Its publication is not an
implementation milestone, audit verdict or formal acceptance of WG-02-A.
