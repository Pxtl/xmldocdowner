---
id: TASK-017
title: Add support for list tag (listheader/item/term)
status: In Progress
assignee: []
created_date: '2026-12-23T21:18:21Z'
updated_date: '2026-12-31T22:40:27Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#list
type: feature
ordinal: 17000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag list (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#list) is not supported by the translator. A list element with a type attribute (bullet, number, definition, table) contains listheader, item, and term child elements. Add renderers in src/Core/TagRenderer.cs for list/listheader/item/term that emit markdown lists/tables, plus tests in tests/Core.Tests (strict-equality style like TagRendererTests.cs). Cover at least the bullet and definition types. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 A bullet list and a definition list render as their markdown equivalents, with strict-equality tests pinning the outputs
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Comments

<!-- COMMENTS:BEGIN -->
created: 2026-12-31T22:40:27Z

---

Implemented: single 'list' Dict renderer dispatching on the type attr. bullet->'- x' lines, number->'1. x', table/definition/termdef->2-column GFM table (listheader row = header, one row per item: term | description). Added RenderList/RenderTableList helpers to XmlToMarkDown.cs, registered 'list' as a block element. 6 strict-equality tests in TagRendererTests.cs (bullet, number, definition, table, termdef, block-element whitespace). 69/69 Core, full suite green, 0 warnings.

---
<!-- COMMENTS:END -->
