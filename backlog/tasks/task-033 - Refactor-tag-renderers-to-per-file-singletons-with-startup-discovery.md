---
id: TASK-033
title: Refactor tag renderers to per-file singletons with startup discovery
status: To Do
assignee: []
created_date: '2026-12-31T22:05:25Z'
labels: []
dependencies: []
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Move every tag renderer out of the shared TagRenderer.Dict initializer and the shared _BlockElementNames list into per-file singleton classes, to eliminate the recurring merge conflicts in XmlToMarkDown.cs (Dict initializer) and TagRendererTests.cs (one shared test file).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Each tag renderer is a singleton class in its own file deriving from a common base class
- [ ] #2 The base class exposes the tag name as part of the class API
- [ ] #3 Startup iterates all singletons, requests each tag name, and builds the renderer dict (no manual dict entries)
- [ ] #4 _BlockElementNames is derived from the registry (each tag declares IsBlock), removing the shared list
- [ ] #5 Fan-out name mapping (member/see/param) preserved and working
- [ ] #6 All existing tests pass with no behavior change (pure refactor)
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
DESIGN (Pxtl refinement): each tag renderer is a singleton class in its own file, deriving from a common base class. The base class exposes the tag's matching name as part of the class API (e.g. a Tag/TagName property). During startup, iterate across all singletons, request each one's matching tag, and add to the dict (no manual dict entries). Derive _BlockElementNames from the registry (each tag class declares IsBlock) so the shared list disappears entirely. The fan-out name mapping (member->type/field/property/method/event/none, see->seePage/seeAnchor, param->firstparam/firstparamAfterTable) stays as an explicit name-mapping layer; its internal renderers are also singletons keyed by their internal names. Reflection is optional - an explicit one-line-per-tag registration is easier to debug and still conflict-free.
<!-- SECTION:NOTES:END -->
