# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0

## Strategy
**Selected**: All-At-Once
**Rationale**: 5 proyectos ya están en .NET moderno (net9.0) y la solución es pequeña; conviene una actualización atómica para aplicar el salto de TFM, paquetes y correcciones de API en una sola pasada.

### Execution Constraints
- Actualizar todos los proyectos juntos; no usar orden por capas ni fases.
- Mantener el alcance en cambios de TFM, paquetes y correcciones funcionales derivadas del salto a .NET 10.
- Validar la solución completa al final con restauración, compilación y pruebas.
- Tratar Infrastructure como el área de mayor riesgo por volumen de incidencias API.

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## Build Tool Decisions
- **AuthCheck.Api.csproj**: dotnet build
- **AuthCheck.Application.csproj**: dotnet build
- **AuthCheck.Domain.csproj**: dotnet build
- **AuthCheck.Infrastructure.csproj**: dotnet build
- **AuthCheck.UnitTest.csproj**: dotnet build
