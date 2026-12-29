# 02-actualizacion-soluccion: Actualizar toda la solución

Elevar los cinco proyectos de la solución a net10.0 y aplicar las actualizaciones de paquetes recomendadas por el análisis. Esta tarea concentra los cambios funcionales y de compatibilidad detectados, con especial atención a AuthCheck.Infrastructure por su volumen de incidencias en APIs y dependencias de identidad/EF Core. El objetivo es dejar toda la solución alineada con .NET 10 antes de la validación final.

## Scope Inventory
- **Proyectos afectados**: `src/AuthCheck.Api`, `src/AuthCheck.Application`, `src/AuthCheck.Domain`, `src/AuthCheck.Infrastructure`, `AuthCheck.UnitTest`.
- **Concerns**: cambio de TFM, actualización de paquetes, y correcciones/justificaciones para APIs con cambios de comportamiento en .NET 10.
- **Change signals**: Infrastructure concentra la mayoría de las incidencias (IdentityModel/JWT y EF Core); Api y Application tienen cambios menores de API y paquetes; Domain y UnitTest solo requieren retargeting más una actualización puntual de paquete en Domain.

## Research Findings
- Todos los proyectos ya son SDK-style y están en net9.0, así que el upgrade es una sustitución directa de TFM a net10.0.
- No hay `Directory.Packages.props`; las versiones se administran en cada `.csproj`.
- Paquetes actualizados en esta tarea: `Microsoft.AspNetCore.OpenApi`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.Extensions.Identity.Stores`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.EntityFrameworkCore`, `Microsoft.Extensions.Configuration.Abstractions`, `Microsoft.Extensions.DependencyInjection.Abstractions`.
- Archivos de código con incidencias relevantes: `src/AuthCheck.Api/Program.cs`, `src/AuthCheck.Application/UseCases/GenerateTokens/Generic/GenerateGenericTokenUseCase.cs`, `src/AuthCheck.Application/UseCases/User/Login/CreateQrLoginSessionUseCase.cs`, `src/AuthCheck.Infrastructure/Services/PurposeTokenService.cs`.
- `FluentValidation.AspNetCore` aparece como paquete obsoleto en el análisis, pero todavía no se ha retirado porque el impacto funcional debe verificarse con build antes de decidir su reemplazo.

**Done when**: Todos los proyectos apuntan a net10.0, los paquetes necesarios están actualizados y las incidencias de compatibilidad detectadas por el análisis están corregidas o justificadas.
