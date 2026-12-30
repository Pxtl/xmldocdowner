---
id: TASK-032
title: Integration Test fails on github pipeline
status: To Do
assignee: []
created_date: '2026-12-29T05:29:06Z'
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

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
