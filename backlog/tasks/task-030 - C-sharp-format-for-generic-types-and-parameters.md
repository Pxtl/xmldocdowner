---
id: TASK-030
title: C-sharp-format-for-generic-types-and-parameters
status: Done
assignee: []
created_date: '2026-12-28T01:58:24Z'
updated_date: '2026-12-28T06:52:33Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/issues/10
type: bug
ordinal: 30000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Generic types and parameters are rendered in native CLR form (backtick + param count, eg MessageEnvelope`1, First``1) instead of C# form (MessageEnvelope<T>, First<T>). Type arities use one backtick + count per generic level; generic method names and their signature references use two backticks (method scope) vs one (enclosing type scope). Expand to angle-bracket form using the <typeparam> names: type portion Name`N -> Name<T1, T2>; method name Name``N -> Name<K1, K2>; signature refs: one-backtick index -> enclosing type's typeparam, two-backtick index -> method's own typeparam. Apply in member headings (type/field/property/method/event) and keep see/exception labels + anchors consistent with headings.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Issue #10 repro XML renders '## Type MessageBus.MessageEnvelope<T>', '#### Method MessageBus.MessageEnvelope<T>.#ctor(T)', '#### Property MessageBus.MessageEnvelope<T>.AttemptsCount' (no backticks anywhere)
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
The doc renderer now collects type parameter names per member into `ConversionContext.TypeParameters` (key: member name minus prefix and signature -> C# name array); the member's own `<typeparam>` children act as fallback.

- New `XmlToMarkDown.ExpandGenericNames` expands CLR notation to C# form before the assembly namespace is stripped (names are keyed by fully qualified name): type arity `Name`N` -> `Name<T1, T2>`; generic method name `Name``M` -> `Name<K1>`; signature refs: two-backtick -> method's own typeparam, one-backtick -> enclosing type's typeparam. Unknown arities/refs stay in CLR form.
- Applied in `ExtractNameAndBodyFromMember` (headings) and in the see/exception labels; anchors derive from the same expanded name via `MemberCrefAnchor`.
- `MemberCrefAnchor` fix: target assembly decided by prefix match against the context assembly (dotted assembly names like `Example.Core` no longer read as cross-assembly); first dot-segment remains a best-effort cross-assembly guess only.
- Compiler-generated XML puts C# names in `<typeparam name="...">` (verified against csc output); the renderer passes them through.
- E2E: the exact issue #10 XML renders `## Type MessageBus.MessageEnvelope<T>`, `#### Method MessageBus.MessageEnvelope<T>.#ctor(T)`, `#### Property MessageBus.MessageEnvelope<T>.AttemptsCount`, see links match headings, zero backticks in output.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Headings, see/exception labels, and anchors now render generics in C# angle-bracket form (`MessageEnvelope<T>`, `FetchBoth<V2>(V2,K)`) from `<typeparam>` names; CLR notation is preserved only when the names are absent from the document.
<!-- SECTION:FINAL_SUMMARY:END -->
