# PDF Requirement Assignment Service

## Purpose

`PdfRequirementAssignment` is a .NET 8 microservice that owns the workflow of assigning an existing PDF medical-record file to a Tahar requirement.

The legacy `TaharWeb` WebForms application still owns the user screen and calls this service from `TaharWeb/MainSite/PDFRequirementsList.aspx.cs`. The microservice owns the transactional assignment workflow, file movement, outbox tracking, and asynchronous OpenText upload.

## Business Context

Third-party requesters ask Tahar for patient medical records by patient identity and medical specialty. A Tahar user selects a generated PDF and assigns it to a requirement. Depending on requester group and delivery option, the PDF is routed to one of these outcomes:

- OpenText archive, mainly self-patient + Clalit Online.
- National Insurance folder, under the relevant order row.
- Other requester-specific ready statuses, such as lawyers, government, courts, and companies.
- Transfer status when no special route is needed.

## Public API

Endpoint:

```http
POST /RequirementPdf/assign-pdf
Content-Type: application/json
```

Body:

```json
{
  "requirementId": 123,
  "pdfId": 456,
  "token": "handshake-token",
  "innerStatus": 4
}
```

The controller validates the HandShake token through `IHandShakeService`. If valid, it calls `RequirementPdfService.AssignPdfToRequirement`.

If `innerStatus` is `0`, the service falls back to the current `Requirements.InnerStatus` value from the database.

## Main Components

- `RequirementPdfController`: validates token and exposes the HTTP endpoint.
- `RequirementPdfService`: loads `Requirement` and `PdfFile`, creates `PdfContext`, and starts the saga.
- `SagaRunner`: creates a saga tracking outbox row and runs ordered process steps.
- `ValidationFieldsStep`: validates IDs and allowed requirement inner statuses.
- `DeterminePdfStatusStep`: maps requester group and print option to `EPdfStatus`.
- `MoveFileStep`: moves the PDF when the target status requires a physical folder move.
- `UpdatePdfStep`: persists the new file path and calls `spUpdatePDFListData`.
- `RunOtProcessStep`: builds an `OpenTextPayload` and inserts an `OpenTextRequest` outbox row.
- `OutboxProcessor`: background worker that uploads pending OpenText requests, writes `OT_GUID`, and closes the saga.

## Saga Steps

The steps are registered in order in `Program.cs`:

1. `ValidationFieldsStep`
2. `DeterminePdfStatusStep`
3. `MoveFileStep`
4. `UpdatePdfStep`
5. `RunOtProcessStep`

This order is part of the behavior. Changing registration order changes the workflow.

## OpenText Upload

OpenText upload is asynchronous. The synchronous HTTP call only prepares the PDF assignment and queues an outbox message.

`RunOtProcessStep` uses `spGetMedDocPDFToOT` to get the final OpenText metadata row. It now sends:

- A unique upload filename built from request id, document type, PDF row id, and UTC timestamp.
- A unique OpenText `fileExGuid` in this format:

```text
TAHAR-PDF-{PdfRowId}-REQ-{RequirementId}
```

This prevents multiple PDFs in the same request from sharing the same OpenText external id.

## Persistence

Main tables used by the service:

- `Requirements`
- `Tbl_PDFlist`
- `OutboxMessages`

Main stored procedures:

- `spUpdatePDFListData`
- `spGetMedDocPDFToOT`
- `spChangeRequirementStatus`

## Operational Notes

- The service is designed to run on Windows and Linux. Windows EventLog registration is guarded by OS checks.
- File paths are environment-specific through `PdfSettings`.
- OpenText retries are controlled by `OpenTextSettings.MaximumRetryNum`.
- `OutboxMessages` is the primary audit trail for in-progress, completed, failed, and rolled-back work.
