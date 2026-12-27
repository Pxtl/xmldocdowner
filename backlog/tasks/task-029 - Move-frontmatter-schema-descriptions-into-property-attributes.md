---
id: TASK-029
title: Move frontmatter schema descriptions into property attributes
status: To Do
assignee: []
created_date: '2026-12-27T20:08:14Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/pull/43
type: enhancement
ordinal: 29000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
YamlFrontmatterSchema.cs keeps a Descriptions dictionary (PascalCase property names mapped to schema description strings) and applies it procedurally after JSchemaGenerator generates the schema. Instead, put the descriptions as System.ComponentModel [Description] attributes on the YamlFrontmatter properties they describe: JSchemaGenerator (Newtonsoft.Json.Schema 4.0.2) automatically honors [Description] and emits a description for each property (verified with a probe project). Notes: [JsonProperty(Description=...)] does NOT work - Newtonsoft's JsonPropertyAttribute has no Description property, the named argument fails to compile (CS0246), so ComponentModel's DescriptionAttribute is the mechanism. YamlDotNet ignores ComponentModel attributes, so frontmatter parsing is unaffected. No behavior change: the generated JSON and YAML schemas should be identical.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 YamlFrontmatter properties carry [Description] attributes with the current Descriptions dictionary text
- [ ] #2 The Descriptions dictionary and its application code are removed from YamlFrontmatterSchema
- [ ] #3 Generated JSON and YAML schemas are identical to before (descriptions present, same text)
- [ ] #4 build succeeds without warnings and all automated tests pass
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
