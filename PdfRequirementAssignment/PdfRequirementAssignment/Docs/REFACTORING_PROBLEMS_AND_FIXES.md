# Refactoring Problems and Fixes

## Summary

The PDF assignment flow was refactored out of `TaharWeb` into `PdfRequirementAssignment`. The refactoring improved ownership of the workflow, but it also introduced several reliability gaps around OpenText identity, outbox processing, rollback, message loading, and tests.

This document records the problems found and the fixes applied.

## OpenText GUID Returned Null or Repeated

### Problem

The new REST OpenText payload used:

```text
catAttrs.fileExGuid = RequestNumber
```

`RequestNumber` is not unique per PDF. A request can contain multiple requirements or multiple PDF rows, so OpenText could treat different files as the same external document/version. That explains symptoms where `OT_GUID` was repeated across files or where a later open/download returned the wrong document or no document.

The new service also sent `Path.GetFileName(res.OTFileName)` directly. The old WebForms code usually generated a more unique upload filename before calling the SOAP OpenText service.

### Fix

`RunOtProcessStep` now builds:

```text
fileExGuid = TAHAR-PDF-{PdfRowId}-REQ-{RequirementId}
fileName = {RequestID}_{LetterTypeGroup}_{RowID}_{yyyyMMddHHmmssfff}{extension}
```

The outbox `AdditionalInfo` stores both values. `OutboxProcessor` now writes both:

- `Tbl_PDFlist.OT_GUID`
- `Tbl_PDFlist.OTFileName`

This keeps OpenText identity unique per PDF assignment and keeps Tahar's later `ViewDocFileFromOT` filename validation aligned with the archived file.

## OpenText Success Was Too Easy to Mark

### Problem

The outbox worker treated any HTTP success as enough, then assumed the response contained `nodeId`. It did not require:

- A parseable positive OpenText node id.
- Valid `AdditionalInfo`.
- A non-zero PDF row id.

That could mark an outbox row as sent without writing a valid `OT_GUID`.

### Fix

`OutboxProcessor` now requires all of these before marking the OpenText row sent:

- Valid payload JSON.
- Valid `OBAdditionalInfoOT`.
- Positive `PdfRowId`.
- Positive node id parsed from common response names such as `nodeId`, `OpenTextID`, or `DocID`.
- Successful update of the PDF row.

Invalid responses now go through retry and rollback handling instead of silently completing.

## OpenText Queueing Exceptions Were Swallowed

### Problem

`RunOtProcessStep` caught exceptions while building the payload or writing the outbox row, logged them, and then returned success. The API could report success even when no `OpenTextRequest` existed.

### Fix

`RunOtProcessStep` now returns a failed `LogicResult` when queueing fails. The saga then rolls back executed steps.

## Missing Inner Status From Caller

### Problem

The service required `InnerStatus` from the caller. In practice, this duplicates state already present in `Requirements`. If the caller sent default `0`, the saga rejected the status as unknown.

### Fix

`RequirementPdfService.AssignPdfToRequirement` now falls back to `Requirements.InnerStatus` when the request body contains `innerStatus = 0`.

## Missing Entity Error Threw While Formatting

### Problem

The message resolver for `Assign_Missing_Entities` read `args[2]` even though only two arguments were passed. A simple missing requirement/PDF case could throw `IndexOutOfRangeException` instead of returning a controlled failure.

### Fix

The resolver now uses `args[0]` and `args[1]`.

## Message Loader Race

### Problem

Message registration relied on `MsgLoaderService.Load()` being called from `Program.cs`. Direct unit tests did not call it. The first lazy-load attempt also set the loaded flag before all messages were registered, which was race-prone under parallel test execution.

### Fix

`MsgResolverService.Resolve` now lazy-loads messages if a key is missing. `MsgLoaderService.Load` uses a lock and sets `_loaded = 1` only after all messages are registered.

## Rollback and Saga Null Safety

### Problems

- `MoveFileStep.RollbackAsync` called an async repository method without awaiting it.
- Saga and move steps assumed the saga outbox row always existed.
- Rollback could dereference null `AdditionalInfo`.
- OpenText rollback could reference `add.sagaMsgGuid` even if deserialization failed.

### Fixes

- Rollback awaits database updates.
- Saga rows are null-checked before updating status.
- Rollback validates `AdditionalInfo` before using it.
- Unhandled saga exceptions update saga status and log the actual exception.

## Stored Procedure Result Was Not Checked

### Problem

`UpdatePdfStep` called `spUpdatePDFListData` but did not check whether the procedure affected any rows.

### Fix

The step now fails if the result is missing or zero, which prevents later OpenText work for an assignment that was not persisted.

## Outbox Repository Was SQL Server Only

### Problem

`OutBoxRepository.GetTop10PendiongRowsAndLock` uses SQL Server locking hints. This is correct for production but broke SQLite tests and made the repository harder to verify.

### Fix

The repository now uses the SQL Server locking query only when the provider is SQL Server. Non-SQL Server providers use an EF fallback that selects pending rows and sets them to `PROCESSING`.

## Test Suite Drift

### Problem

Tests were stale after the refactor:

- Some expected `LogicResult` to be a bool.
- Some passed `ILogger<OutboxProcessor>` to classes requiring different logger types.
- Some asserted old technical messages instead of the current public/private message split.

### Fix

Tests were updated to assert the current service contract. A new assertion covers the unique OpenText external GUID and upload filename generated by `RunOtProcessStep`.

## Current Verification

Conflict-marker check:

```powershell
rg -n "^(<<<<<<<|=======|>>>>>>>)" PdfRequirementAssignment
```

Result:

```text
No conflict markers found.
```

Test command attempted:

```powershell
dotnet test PdfRequirementAssignment\xUnitTest\xUnitTest.csproj --no-restore
```

Result:

```text
Passed: 26, Failed: 0, Skipped: 0
```

Remaining warnings are nullable-reference and Windows-only API analyzer warnings in existing DTO/configuration/handshake code. They do not fail the build, but they are worth cleaning in a separate pass.
