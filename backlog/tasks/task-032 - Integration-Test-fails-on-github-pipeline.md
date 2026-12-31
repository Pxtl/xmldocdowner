---
id: TASK-032
title: Integration Test fails on github pipeline
status: Done
assignee:
  - >-
    Cli_Pack_ProducesXmldocdownerToolPackage derives the expected nupkg filename
    from the NuGet-normalized package version
  - >-
    so it passes whether Version.props holds a 3-part or a 4-part zero-revision
    version (0.5.0.0).
created_date: '2026-12-29T05:29:06Z'
updated_date: '2026-12-31T20:01:17Z'
labels: []
dependencies: []
priority: high
type: bug
ordinal: 7500
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
#3 automated tests pass
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
