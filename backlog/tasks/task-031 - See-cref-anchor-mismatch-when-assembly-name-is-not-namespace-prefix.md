---
id: TASK-031
title: See-cref-anchor-mismatch-when-assembly-name-is-not-namespace-prefix
status: To Do
assignee: []
created_date: '2026-12-28T06:53:20Z'
updated_date: '2026-12-29T17:12:37Z'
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

Scope also includes the Namespaces filtering feature: when members are divvied into multiple documents by namespace (multiple header `.md` files with namespace filters), inter-namespace see crefs are inter-document links. Those need file-level relative markdown links (eg `[Label](../OtherNamespace.md#anchor)`) rather than in-page anchors, which requires knowing each member's target document.

Proposed fix (multi-pass): while rendering a document set, first determine where each member lands (review all header files' namespace filters) and record each document's member names; then `MemberCrefAnchor` can resolve same-document refs by membership (same context) and inter-document refs by relative file path + in-page anchor.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Unit test: document with assembly 'probe' and member M:Example.Core.Util.FirstLast.Last``1(``0); a see cref to that member renders an anchor equal to the member's heading anchor.
- [ ] #2 When the Namespaces filter splits members into multiple documents, a see cref whose target member lands in another document renders a relative file link to that document's heading anchor (not a bare in-page anchor).
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
