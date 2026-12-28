---
id: TASK-031
title: See-cref-anchor-mismatch-when-assembly-name-is-not-namespace-prefix
status: To Do
assignee: []
created_date: '2026-12-28T06:53:20Z'
labels: []
dependencies: []
references:
  - backlog/tasks/task-030 - C-sharp-format-for-generic-types-and-parameters.md
type: bug
ordinal: 31000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
C# XML doc member names do not contain the assembly name: they are `Prefix:Namespace.Type[.Member](signature)`. `MemberCrefAnchor` decides cross-assembly by prefix match against the context assembly name, falling back to treating the first dot-segment as the target assembly. When a document's assembly name is not a prefix of the member namespace (e.g. assembly `probe` with member `M:Example.Core.Util.FirstLast.Last``1(...)`), same-document see crefs are misclassified as cross-assembly: the emitted anchor strips `Example.` but the rendered heading strips nothing, so the link does not resolve.

Proposed fix: record the document's member names in the context (e.g. a set of name bodies) while the doc renderer builds `TypeParameters`, and have `MemberCrefAnchor` prefer the same context when the cref body names a member of the current document.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Unit test: document with assembly 'probe' and member M:Example.Core.Util.FirstLast.Last``1(``0); a see cref to that member renders an anchor equal to the member's heading anchor.
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
