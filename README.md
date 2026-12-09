\# Unit Converter



A small .NET 6 conversion library with a thin console client. It converts a

value between units of the same quantity — temperature, length, mass, and

pressure — and rejects conversions between incompatible quantities with an

explicit error.



\## Requirements



\- \[.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later.



\## Build, Run, Test



```bash

\# Build the solution

dotnet build ConvertEngine.sln



\# Run the console client

dotnet run --project ConvertEngine/ConvertEngine.csproj



\# Run all tests

dotnet test ConvertEngine.sln



