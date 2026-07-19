# Solution Architecture

## System Boundary

The current solution has two relevant application boundaries:

- `TaharWeb`: legacy ASP.NET WebForms application used by Tahar users.
- `PdfRequirementAssignment`: .NET 8 microservice extracted from the old inline PDF assignment flow.

`TaharWeb` calls the microservice when the user assigns a PDF to a requirement. The microservice performs the assignment workflow and owns the outbox-based OpenText integration.

## High-Level Flow

```text
TaharWeb PDFRequirementsList.aspx.cs
  -> POST /RequirementPdf/assign-pdf
    -> HandShake token validation
    -> RequirementPdfService
      -> load Requirement + PdfFile
      -> SagaRunner
        -> write SagaPdfRqrAssgn outbox row
        -> validate
        -> determine PDF status
        -> move file if needed
        -> update Tbl_PDFlist and requirement relation
        -> queue OpenTextRequest if needed
    -> HTTP response

OutboxProcessor background worker
  -> lock pending OpenTextRequest rows
  -> POST file payload to OpenText REST API
  -> parse positive node id
  -> update Tbl_PDFlist.OT_GUID and OTFileName
  -> update requirement status
  -> mark saga completed
```

## Saga Pattern

The saga is implemented by `SagaRunner` and `IProcessStep` implementations. The saga coordinates a set of local steps where some work touches the filesystem and some work touches SQL Server.

The saga writes a `SagaPdfRqrAssgn` row before running steps. Its `Payload` is a generated GUID string used as the correlation id. `AdditionalInfo` stores JSON with the PDF row id, requirement id, current file path, original file path, and requirement inner status.

On step failure:

- Executed steps are rolled back in reverse order.
- File movement is reversed when possible.
- The saga outbox row is marked `ROLLED_BACK_COMPLETED`.
- Public messages are sanitized before returning to the caller.

## Outbox Pattern

The service uses `OutboxMessages` for two different message types:

- `SagaPdfRqrAssgn`: the main saga tracking row.
- `OpenTextRequest`: the asynchronous upload command.

The outbox worker selects pending `OpenTextRequest` rows and moves them to `PROCESSING` before upload. SQL Server uses row-level locking hints. Unit tests and non-SQL Server providers use an EF fallback with the same status transition.

OpenText request lifecycle:

```text
PENDING -> PROCESSING -> SENT
                         -> COMPLETED on saga row after requirement update
PENDING -> PROCESSING -> PENDING when retryable failure occurs
PENDING -> PROCESSING -> ROLLED_BACK_START -> ROLLED_BACK_COMPLETED after max retries
```

## Consistency Model

The API call is synchronously consistent up to queueing the OpenText upload. OpenText archival and final requirement status update are eventually consistent.

This means:

- The immediate API success does not mean the file is already archived in OpenText.
- `OT_GUID` is written only after OpenText returns a valid positive node id.
- If OpenText fails, the worker retries. After maximum retries it rolls back file and DB state where possible.

## OpenText Identity

The service sends two important identifiers:

- `fileName`: unique physical archive filename.
- `catAttrs.fileExGuid`: stable business id for the PDF assignment.

Current format:

```text
fileName = {RequestID}_{LetterTypeGroup}_{RowID}_{yyyyMMddHHmmssfff}.pdf
fileExGuid = TAHAR-PDF-{RowID}-REQ-{RequirementId}
```

This preserves idempotency for retrying the same PDF assignment while preventing unrelated PDFs in the same request from sharing one external OpenText id.

## Integration Points

Inbound:

- WebForms caller in `TaharWeb/MainSite/PDFRequirementsList.aspx.cs`.
- HandShake token validation through `HandshakeService`.

Outbound:

- SQL Server stored procedures.
- File shares configured by `PdfSettings`.
- OpenText REST API configured by `OpenTextSettings.OpenTextUrl`.

## Deployment Notes

The service has cross-platform adapters for user identity and certificates:

- `IUserIdentityProvider`
- `ICertificateProvider`

Windows can use the certificate store. Linux/OpenShift can load PEM files mounted under configured paths.

The production deployment still needs correct runtime configuration for:

- SQL connection string.
- PDF source and target directories.
- OpenText URL and retry settings.
- HandShake URLs and certificate settings.
