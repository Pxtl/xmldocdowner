---
id: TASK-028
title: 'PR #43 post-merge review corrections'
status: Done
assignee: []
created_date: '2026-12-27T18:21:06Z'
updated_date: '2026-12-27T18:43:30Z'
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
- [x] #1 defaultNamespaces renamed defaultNamespaceFilter in MarkdownMerger
- [x] #2 UnexpectedTagActionAsEnum carries [JsonIgnore] and is absent from the generated schema without a manual filter
- [x] #3 YamlFrontmatterSchema no longer sorts schema properties
- [x] #4 build succeeds without warnings and all automated tests pass
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
JSchemaGenerator (Newtonsoft.Json.Schema 4.0.2) verified to honor [JsonIgnore] via a probe project, so the manual IgnoredProperties filter was deleted rather than kept alongside the attribute. Schema order: JSchemaGenerator emits declaration order deterministically; the sort was aesthetic only and removed. Existing Schema_JsonAndYaml_ContainAllKeys test already asserted the derived property is absent in both formats, so no new tests were required (rename + simplification only). Local defaultNamespaces in GenerateMarkdown.cs left as-is (separate scope, minimal diff).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
PR #46: renamed MarkdownMerger.Write defaultNamespaces param to defaultNamespaceFilter, added [JsonIgnore] to YamlFrontmatter.UnexpectedTagActionAsEnum (replacing the manual schema filter), and dropped the schema property sort. 83/83 tests, 0 warnings.
<!-- SECTION:FINAL_SUMMARY:END -->
