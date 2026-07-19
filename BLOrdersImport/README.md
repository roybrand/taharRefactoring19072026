# BLOrdersImport

Empty .NET 8 console project for the BL orders import process.

## Structure

- `BLOrdersImport.sln` - solution file.
- `BLOrdersImport/BLOrdersImport.csproj` - executable .NET project.
- `BLOrdersImport/Domain` - entities, enums, and domain models.
- `BLOrdersImport/Application` - application services, interfaces, parsing, and validation.
- `BLOrdersImport/Infrastructure` - external systems, file system access, and repositories.
- `BLOrdersImport/Configuration` - configuration option classes.

## Build

```powershell
dotnet build BLOrdersImport.sln
```
