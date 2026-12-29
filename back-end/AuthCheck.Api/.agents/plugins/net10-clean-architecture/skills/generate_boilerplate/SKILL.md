\# Skill: Generación de Boilerplate .NET 10 Clean Architecture



Este skill instruye al agente sobre cómo estructurar y escribir los comandos de la CLI de .NET (`dotnet cli`) para crear la solución base perfecta.



\## Flujo de Trabajo para Inicializar la Solución



Cuando el usuario pida inicializar un nuevo proyecto o API, genera un script en Bash o PowerShell que realice lo siguiente:



1\. \*\*Crear la Solución:\*\*

&#x20;  ```bash

&#x20;  dotnet new sln -n NombreProyecto
2. Crear los Proyectos de las Capas:



Bash

dotnet new classlib -n NombreProyecto.Domain -f net10.0

dotnet new classlib -n NombreProyecto.Application -f net10.0

dotnet new classlib -n NombreProyecto.Infrastructure -f net10.0

dotnet new Api -n NombreProyecto.Api -f net10.0



3\. Configurar las Referencias entre Proyectos:



Bash

\# Application depende de Domain

dotnet add NombreProyecto.Application/NombreProyecto.Application.csproj reference NombreProyecto.Domain/NombreProyecto.Domain.csproj



\# Infrastructure depende de Application

dotnet add NombreProyecto.Infrastructure/NombreProyecto.Infrastructure.csproj reference NombreProyecto.Application/NombreProyecto.Application.csproj



\# Api depende de Infrastructure y Application

dotnet add NombreProyecto.Api/NombreProyecto.Api.csproj reference NombreProyecto.Application/NombreProyecto.Application.csproj

dotnet add NombreProyecto.Api/NombreProyecto.Api.csproj reference NombreProyecto.Infrastructure/NombreProyecto.Infrastructure.csproj



4\. Agregar a la Solución:



Bash

dotnet sln NombreProyecto.sln add \*\*/\*.csproj

