# .NET 8.0 Upgrade Report

## Project target framework modifications

| Project name    | Old Target Framework | New Target Framework | Commits            |
|:----------------|:--------------------:|:--------------------:|:-------------------|
| isgasoir.csproj | net7.0         | net8.0     | aa1b8e42        |

## NuGet Packages

| Package Name         | Old Version | New Version | Commit Id  |
|:-------------------------------------------------|:-----------:|:-----------:|:-----------|
| Microsoft.AspNetCore.OpenApi                | 7.0.7       | 8.0.21   | 9fba9f6b   |
| Microsoft.EntityFrameworkCore          | 7.0.20      | 8.0.21      | 9fba9f6b   |
| Microsoft.EntityFrameworkCore.SqlServer   | 7.0.20      | 8.0.21      | 9fba9f6b   |
| Microsoft.EntityFrameworkCore.Tools     | 7.0.20      | 8.0.21      | 9fba9f6b   |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 7.0.12      | 8.0.7       | 9fba9f6b   |

## All commits

| Commit ID | Description   |
|:----------|:--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 4390b536  | Commit upgrade plan          |
| aa1b8e42  | Update isgasoir.csproj to target .NET 8.0 - Changed the target framework in isgasoir.csproj from net7.0 to net8.0, upgrading the project to use .NET 8.0. No other changes were made.     |
| 9fba9f6b  | Update package versions in isgasoir.csproj to 8.x - Upgraded Microsoft.AspNetCore.OpenApi, Microsoft.EntityFrameworkCore, Microsoft.EntityFrameworkCore.SqlServer, Microsoft.EntityFrameworkCore.Tools, and Microsoft.VisualStudio.Web.CodeGeneration.Design package references from version 7.x to 8.x in isgasoir.csproj. Swashbuckle.AspNetCore remains at version 6.5.0. This ensures compatibility with the latest .NET 8 features and improvements. |

## Summary

The upgrade to .NET 8.0 has been successfully completed for the isgasoir project. The target framework was updated from net7.0 to net8.0, and all related NuGet packages were upgraded to their .NET 8-compatible versions. No breaking changes or feature upgrades were required.

## Next steps

- Review and test the application thoroughly to ensure all functionality works as expected with .NET 8.0
- Consider updating Swashbuckle.AspNetCore to the latest version compatible with .NET 8.0 if needed
- Merge the upgrade-to-NET8 branch into your main branch after testing