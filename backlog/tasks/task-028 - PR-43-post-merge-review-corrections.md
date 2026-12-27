---
id: TASK-028
title: 'PR #43 post-merge review corrections'
status: To Do
assignee: []
created_date: '2026-12-27T18:21:06Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/pull/43#pullrequestreview-6509223976
type: feature
ordinal: 28000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Pxtl posted 3 correction comments on the merged PR #43 (TASK-010) (review 6509223976). (1) In MarkdownMerger.cs, rename the defaultNamespaces parameter to defaultNamespaceFilter - 'defaultNamespaces is confusing without clarification that it's a filter', even though it is inconsistent with just 'namespaces' elsewhere. (2)+(3) In YamlFrontmatterSchema.cs, put [JsonIgnore] on YamlFrontmatter.UnexpectedTagActionAsEnum instead of the IgnoredProperties filter (JSchemaGenerator verified to respect [JsonIgnore]), and drop the property sort - the generator already emits a deterministic declaration order and order does not matter.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 defaultNamespaces renamed defaultNamespaceFilter in MarkdownMerger
- [ ] #2 UnexpectedTagActionAsEnum carries [JsonIgnore] and is absent from the generated schema without a manual filter
- [ ] #3 YamlFrontmatterSchema no longer sorts schema properties
- [ ] #4 build succeeds without warnings and all automated tests pass
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
