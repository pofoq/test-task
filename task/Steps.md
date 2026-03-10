dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.13
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.4
dotnet add package EFCore.BulkExtensions.PostgreSql --version 9.0.2

dotnet tool install --global dotnet-ef --version 10.0.3

dotnet ef migrations add InitialCreate
