# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade isgasoir.csproj

## Settings

This section contains settings and data used by execution steps.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name    | Current Version | New Version | Description     |
|:-------------------------------------------------|:---------------:|:-----------:|:----------------------------------------------|
| Microsoft.AspNetCore.OpenApi           | 7.0.7  | 8.0.21      | Recommended for .NET 8.0     |
| Microsoft.EntityFrameworkCore         | 7.0.20    | 8.0.21      | Recommended for .NET 8.0  |
| Microsoft.EntityFrameworkCore.SqlServer          | 7.0.20      | 8.0.21      | Recommended for .NET 8.0    |
| Microsoft.EntityFrameworkCore.Tools     | 7.0.20          | 8.0.21      | Recommended for .NET 8.0     |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 7.0.12       | 8.0.7| Recommended for .NET 8.0          |

### Project upgrade details

This section contains details about each project upgrade and modifications that need to be done in the project.

#### isgasoir.csproj modifications

Project properties changes:
  - Target framework should be changed from `net7.0` to `net8.0`

NuGet packages changes:
  - Microsoft.AspNetCore.OpenApi should be updated from `7.0.7` to `8.0.21` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore should be updated from `7.0.20` to `8.0.21` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.SqlServer should be updated from `7.0.20` to `8.0.21` (*recommended for .NET 8.0*)
  - Microsoft.EntityFrameworkCore.Tools should be updated from `7.0.20` to `8.0.21` (*recommended for .NET 8.0*)
  - Microsoft.VisualStudio.Web.CodeGeneration.Design should be updated from `7.0.12` to `8.0.7` (*recommended for .NET 8.0*)