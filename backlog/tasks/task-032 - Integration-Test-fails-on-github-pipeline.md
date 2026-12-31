---
id: TASK-032
title: Integration Test fails on github pipeline
status: Done
assignee: []
created_date: '2026-12-29T05:29:06Z'
updated_date: '2026-12-31T20:18:45Z'
labels: []
dependencies: []
priority: high
type: bug
ordinal: 7500
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
failed ***Ca.XmlCommentMarkDownGenerator.Cli.Tests.ToolPackageTests.Cli_Pack_ProducesXmldocdownerToolPackage (6s 578ms)
  expected /tmp/XCMG87sQri/pack/xmldocdowner.0.5.0.0.nupkg
  from /home/runner/work/xmldocdowner/gitxmldocdowner/tests/Cli.Tests/bin/Debug/net10.0/***Ca.XmlCommentMarkDownGenerator.Cli.Tests.dll (net10.0|x64)
  expected /tmp/XCMG87sQri/pack/xmldocdowner.0.5.0.0.nupkg
    at ***Ca.XmlCommentMarkDownGenerator.Cli.Tests.ToolPackageTests.Cli_Pack_ProducesXmldocdownerToolPackage() in /home/runner/work/xmldocdowner/xmldocdowner/tests/Cli.Tests/ToolPackageTests.cs:29
    at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
    at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
/home/runner/work/xmldocdowner/xmldocdowner/tests/Cli.Tests/bin/Debug/net10.0/***Ca.XmlCommentMarkDownGenerator.Cli.Tests.dll (net10.0|x64) failed with 1 error(s) [+7/x1/?0] (7s 936ms)
Exit code: 2
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Cli_Pack_ProducesXmldocdownerToolPackage derives the expected nupkg filename from the NuGet-normalized package version, so it passes whether Version.props holds a 3-part or a 4-part zero-revision version (0.5.0.0).
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Root cause: dotnet pack writes the nupkg filename with the NuGet-normalized version - a 4th component of zero is dropped (0.5.0.0 -> xmldocdowner.0.5.0.nupkg), a nonzero 4th component is kept (0.4.0.7). The test built the expected filename from the raw 4-component Version.props value. Fix: VersionProps.NormalizePackageVersion/ReadPackageVersion in Testing.Lib; ToolPackageTests uses ReadPackageVersion; VersionPropsTests pin the normalization.
<!-- SECTION:NOTES:END -->
