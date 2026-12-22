# HOLLOW — Development Progress Report

- **Studio:** AVENOX Games
- **Project:** HOLLOW — *Some memories should remain buried.*
- **Master document:** HOLLOW_Master_Development_Document_v1.0.pdf (v1.0, 21 Nov 2026)
- **Engine target:** Unity 6.3 LTS, PC-first, first-person
- **Branch:** `arena/895a51a9-hollow` (from `main` @ `0c34b7b`)
- **Last updated:** 21 Nov 2026 — Phase 1.1 static repository/scaffold validation; Unity verification pending

---

## 1. What has been done

### Phase A — Audit and Planning (COMPLETE)
- [x] Read and cross-checked the full 24-page Master Development Document v1.0 against the approved story foundation in the development brief. No contradictions found; the brief's story facts match the PDF's APPROVED CANON sections.
- [x] Audited the sandbox/development environment (OS, CPU, RAM, disk, GPU, Unity presence, .NET, git state). See `Docs/Environment_Audit.md`.
- [x] Inspected the existing repository: only `README.md` + Unity-standard `.gitignore` + initial commit `0c34b7b`. No existing Unity project files to overwrite. Working tree was clean.
- [x] Produced the required first-response package: identity summary, story facts, unresolved decisions, readiness assessment, architecture, vertical-slice plan, blockers (see session response + `Docs/Vertical_Slice_Plan.md`).
- [x] Created decision registers: `Docs/Technical_Decision_Register.md`, `Docs/Story_Decision_Register.md`, `Docs/Bug_Risk_Register.md`, `Docs/Milestones.md`.

### Phase B — Project Foundation (STARTED — scaffold only)
- [x] Created the `Assets/_HOLLOW/` folder structure per Master §15.2.
- [x] Added `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` (URP + Input System + Timeline + TextMeshPro + Test Framework — see Technical Register T-01/T-02).
- [x] Implemented modular C# systems (not yet compiled in Unity — see Blockers): Core (GameManager, SaveSystem, SceneTransitionManager, StoryFlags), Player (FirstPersonController), Interaction (Interactable, InteractionRaycaster, InspectableObject), Dialogue (DialogueManager, SubtitleDisplay), Story (ObjectiveManager, EvidenceManager, JournalManager), UI (HUDManager, JournalUI, EvidenceViewerUI, PauseMenu).
- [x] Added JSON draft content: Gopinath first-meeting dialogue, Prakash package evidence (photograph + PLACEHOLDER message), and vertical-slice objectives. Dialogue/objective assets are not assigned and evidence has no runtime loader.
- [x] Added `Assets/_HOLLOW/Scripts/Editor/SceneBootstrap.cs` — an untested Editor menu tool intended to generate a greybox scene with player, village entrance, post office, lighting and fog. No scene is committed yet.

### Phase 1.2 — Vertical-slice scene-authoring improvements (22 Dec 2026)
- [x] Expanded the existing Editor bootstrap to build an open-front post-office greybox, player/camera, NPC placeholder, evidence objects, manager objects and a generated HUD/subtitle/journal/evidence UI hierarchy.
- [x] Wired the bootstrap's dialogue and objective TextAssets and populated inspectable objects from the existing evidence JSON assets. The photograph/message text remains placeholder content where the Story Decision Register requires approval.
- [x] Corrected the bootstrap's SerializedProperty object-reference assignment.
- [x] Added input-frame protection for dialogue/evidence opening and gated pause/world interaction during modal or paused states.
- [x] Added journal restoration when evidence IDs are restored from a checkpoint.
- [ ] Unity import, C# compilation, TMP resource availability, generated scene inspection, package resolution and end-to-end playtest remain **unverified**. No generated scene or build is claimed as playable.

### Phase 1.1 — Repository and static validation
- [x] Confirmed GitHub repository, `main` base, active branch, working tree and all scaffold files. Original tracked README and Unity ignore template were preserved; the ignore file gained Python cache rules for the validation tool.
- [x] Reviewed all 20 C# scripts and six JSON files; checked package/version references, required metadata, input assumptions, save/transition logic and scene dependencies. A reproducible, read-only `Tools/validate_scaffold.py` records the core checks.
- [x] Corrected likely compilation defects (`ObjectiveListWrapper`, null-conditional assignments, bootstrap scene enum), bootstrap save path and camera tag, and the project version revision; updated the Unity 6 package declarations. None has been verified by Unity.
- [x] Added 50 unique, standard-format `.meta` files for current visible assets/folders. They were generated outside the Editor; their importers still need Unity verification.
- [x] Recorded unresolved scene/UI, data, input, save/transition and project settings issues in `Docs/Bug_Risk_Register.md` and added `Docs/Repository_Setup.md`.
- [ ] Resolve packages and import/compile in Unity 6000.3.0f1; validate generated settings/metadata and re-test source fixes.

### Phase C/D — Gameplay Prototype + Vertical Slice
- [ ] **Not started in Unity yet.** Scripts are written but uncompiled/unplayed. No scene has been opened in the Editor, no playtest has occurred, no build has been produced. This is stated explicitly per engineering standards — nothing below is claimed as tested.

---

## 2. What is NOT done / not claimed

- Unity 6.3 LTS is **not installed** in this sandbox (Debian 12, no GPU, 3.8 GB RAM). No Editor run, no compilation check, no playtest, no build.
- No rendering pipeline has been visually/performance tested or configured with pipeline assets. URP is a **recommendation** (T-01), not a validated choice.
- No final art, audio, cinematics, character models or build-scene list exist yet. The greybox generator now creates and wires a first-pass scene/UI/data setup, but the generated scene has not been run; geometry, UI, progression and interaction still require Editor/playtest verification (B-03–B-05).
- Legacy input settings, package lockfile, full Unity project settings, save/load and scene-transition behaviour remain unverified (B-06–B-12).
- The master PDF was reviewed but is not included in this checkout; distribute the source document separately if needed.
- Prakash's message text is a **clearly marked placeholder** (OPEN DECISION). The buried secret, deity, village name, and ending are **not implemented** as canon.

---

## 3. Next actions (in order)

1. Follow `Docs/Repository_Setup.md`: install **Unity 6000.3.0f1** and open the repository root in Unity Hub. Let the Editor resolve packages and import; inspect and record Console errors before proceeding.
2. After a clean compile, run **HOLLOW → Bootstrap Vertical Slice Scene** once. Inspect the generated scene and verify TMP resources, player movement, entrance/counter visibility, NPC interaction, evidence inspection and journal updates.
3. Review generated package lock/settings and the checked-in `.meta` files. Set Active Input Handling to **Both** and import TMP Essential Resources; commit reviewed Unity-generated changes with their assets.
4. Resolve remaining UI/data/geometry, input, saving and scene-lifetime issues before attempting an end-to-end playtest.
5. **Approval needed** before content locks: Prakash message text, village name and first investigation lead destination (see Story Register).

---

## 4. How to update this report

After each milestone: move items from `[ ]` to `[x]`, add date + commit hash, and link the relevant register entry. Never mark a feature tested until it has been played in the Editor on the target machine.
