# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [AuthCheck.UnitTest\AuthCheck.UnitTest.csproj](#authcheckunittestauthcheckunittestcsproj)
  - [src\AuthCheck.Api\AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj)
  - [src\AuthCheck.Application\AuthCheck.Application.csproj](#srcauthcheckapplicationauthcheckapplicationcsproj)
  - [src\AuthCheck.Domain\AuthCheck.Domain.csproj](#srcauthcheckdomainauthcheckdomaincsproj)
  - [src\AuthCheck.Infrastructure\AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 5 | All require upgrade |
| Total NuGet Packages | 14 | 9 need upgrade |
| Total Code Files | 115 |  |
| Total Code Files with Incidents | 11 |  |
| Total Lines of Code | 11008 |  |
| Total Number of Issues | 82 |  |
| Estimated LOC to modify | 66+ | at least 0.6% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [AuthCheck.UnitTest\AuthCheck.UnitTest.csproj](#authcheckunittestauthcheckunittestcsproj) | net9.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [src\AuthCheck.Api\AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj) | net9.0 | 🟢 Low | 3 | 2 | 0 | 2+ | AspNetCore, Sdk Style = True |
| [src\AuthCheck.Application\AuthCheck.Application.csproj](#srcauthcheckapplicationauthcheckapplicationcsproj) | net9.0 | 🟢 Low | 1 | 3 | 0 | 3+ | ClassLibrary, Sdk Style = True |
| [src\AuthCheck.Domain\AuthCheck.Domain.csproj](#srcauthcheckdomainauthcheckdomaincsproj) | net9.0 | 🟢 Low | 1 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [src\AuthCheck.Infrastructure\AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | net9.0 | 🟡 Medium | 6 | 61 | 0 | 61+ | ClassLibrary, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 5 | 35.7% |
| ⚠️ Incompatible | 1 | 7.1% |
| 🔄 Upgrade Recommended | 8 | 57.1% |
| ***Total NuGet Packages*** | ***14*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 45 | High - Require code changes |
| 🟡 Source Incompatible | 19 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 2 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 13100 |  |
| ***Total APIs Analyzed*** | ***13166*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| FluentValidation.AspNetCore | 11.3.1 |  | [AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj) | ⚠️El paquete NuGet está en desuso |
| FluentValidation.DependencyInjectionExtensions | 12.0.0 |  | [AuthCheck.Application.csproj](#srcauthcheckapplicationauthcheckapplicationcsproj) | ✅Compatible |
| Mailjet.Api | 3.0.0 |  | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | ✅Compatible |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.9 | 10.0.8 | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 9.0.9 | 10.0.8 | [AuthCheck.Domain.csproj](#srcauthcheckdomainauthcheckdomaincsproj)<br/>[AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.OpenApi | 9.0.9 | 10.0.8 | [AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.EntityFrameworkCore | 9.0.10 | 10.0.8 | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.EntityFrameworkCore.Design | 9.0.10 | 10.0.8 | [AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj)<br/>[AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.Extensions.Configuration.Abstractions | 9.0.10 | 10.0.8 | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.Extensions.DependencyInjection.Abstractions | 9.0.10 | 10.0.8 | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | Se recomienda actualizar el paquete NuGet |
| Microsoft.Extensions.Identity.Stores | 9.0.9 | 10.0.8 | [AuthCheck.Application.csproj](#srcauthcheckapplicationauthcheckapplicationcsproj) | Se recomienda actualizar el paquete NuGet |
| Npgsql.EntityFrameworkCore.PostgreSQL | 9.0.4 |  | [AuthCheck.Infrastructure.csproj](#srcauthcheckinfrastructureauthcheckinfrastructurecsproj) | ✅Compatible |
| NSwag.AspNetCore | 14.6.1 |  | [AuthCheck.Api.csproj](#srcauthcheckapiauthcheckapicsproj) | ✅Compatible |
| Result.Net | 1.7.0 |  | [AuthCheck.Application.csproj](#srcauthcheckapplicationauthcheckapplicationcsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 43 | 65.2% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler | 10 | 15.2% | Binary Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames | 8 | 12.1% | Binary Incompatible |
| M:System.TimeSpan.FromHours(System.Int32) | 7 | 10.6% | Source Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti | 4 | 6.1% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.#ctor | 3 | 4.5% | Binary Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtSecurityToken | 2 | 3.0% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.WriteToken(Microsoft.IdentityModel.Tokens.SecurityToken) | 2 | 3.0% | Binary Incompatible |
| M:Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions.Configure''1(Microsoft.Extensions.DependencyInjection.IServiceCollection,Microsoft.Extensions.Configuration.IConfiguration) | 2 | 3.0% | Binary Incompatible |
| T:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults | 2 | 3.0% | Source Incompatible |
| F:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme | 2 | 3.0% | Source Incompatible |
| M:Microsoft.AspNetCore.Builder.ForwardedHeadersExtensions.UseForwardedHeaders(Microsoft.AspNetCore.Builder.IApplicationBuilder) | 1 | 1.5% | Behavioral Change |
| P:Microsoft.AspNetCore.Builder.ForwardedHeadersOptions.KnownNetworks | 1 | 1.5% | Source Incompatible |
| M:System.TimeSpan.FromMinutes(System.Int64) | 1 | 1.5% | Source Incompatible |
| T:System.Uri | 1 | 1.5% | Behavioral Change |
| M:System.TimeSpan.FromSeconds(System.Int64) | 1 | 1.5% | Source Incompatible |
| P:System.IdentityModel.Tokens.Jwt.JwtSecurityToken.ValidTo | 1 | 1.5% | Binary Incompatible |
| P:System.IdentityModel.Tokens.Jwt.JwtSecurityToken.Claims | 1 | 1.5% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.ReadJwtToken(System.String) | 1 | 1.5% | Binary Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtHeader | 1 | 1.5% | Binary Incompatible |
| P:System.IdentityModel.Tokens.Jwt.JwtSecurityToken.Header | 1 | 1.5% | Binary Incompatible |
| P:System.IdentityModel.Tokens.Jwt.JwtHeader.Alg | 1 | 1.5% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.ValidateToken(System.String,Microsoft.IdentityModel.Tokens.TokenValidationParameters,Microsoft.IdentityModel.Tokens.SecurityToken@) | 1 | 1.5% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.CreateToken(Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor) | 1 | 1.5% | Binary Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JsonClaimValueTypes | 1 | 1.5% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JsonClaimValueTypes.Json | 1 | 1.5% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Aud | 1 | 1.5% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Iss | 1 | 1.5% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityToken.#ctor(System.String,System.String,System.Collections.Generic.IEnumerable{System.Security.Claims.Claim},System.Nullable{System.DateTime},System.Nullable{System.DateTime},Microsoft.IdentityModel.Tokens.SigningCredentials) | 1 | 1.5% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub | 1 | 1.5% | Binary Incompatible |
| P:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions.TokenValidationParameters | 1 | 1.5% | Source Incompatible |
| T:Microsoft.Extensions.DependencyInjection.JwtBearerExtensions | 1 | 1.5% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.JwtBearerExtensions.AddJwtBearer(Microsoft.AspNetCore.Authentication.AuthenticationBuilder,System.Action{Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions}) | 1 | 1.5% | Source Incompatible |
| T:Microsoft.Extensions.DependencyInjection.IdentityEntityFrameworkBuilderExtensions | 1 | 1.5% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.IdentityEntityFrameworkBuilderExtensions.AddEntityFrameworkStores''1(Microsoft.AspNetCore.Identity.IdentityBuilder) | 1 | 1.5% | Source Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;AuthCheck.Api.csproj</b><br/><small>net9.0</small>"]
    P2["<b>📦&nbsp;AuthCheck.Application.csproj</b><br/><small>net9.0</small>"]
    P3["<b>📦&nbsp;AuthCheck.Domain.csproj</b><br/><small>net9.0</small>"]
    P4["<b>📦&nbsp;AuthCheck.Infrastructure.csproj</b><br/><small>net9.0</small>"]
    P5["<b>📦&nbsp;AuthCheck.UnitTest.csproj</b><br/><small>net9.0</small>"]
    P1 --> P2
    P1 --> P4
    P2 --> P3
    P4 --> P2
    click P1 "#srcauthcheckapiauthcheckapicsproj"
    click P2 "#srcauthcheckapplicationauthcheckapplicationcsproj"
    click P3 "#srcauthcheckdomainauthcheckdomaincsproj"
    click P4 "#srcauthcheckinfrastructureauthcheckinfrastructurecsproj"
    click P5 "#authcheckunittestauthcheckunittestcsproj"

```

## Project Details

<a id="authcheckunittestauthcheckunittestcsproj"></a>
### AuthCheck.UnitTest\AuthCheck.UnitTest.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 0
- **Number of Files with Incidents**: 1
- **Lines of Code**: 0
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["AuthCheck.UnitTest.csproj"]
        MAIN["<b>📦&nbsp;AuthCheck.UnitTest.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#authcheckunittestauthcheckunittestcsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="srcauthcheckapiauthcheckapicsproj"></a>
### src\AuthCheck.Api\AuthCheck.Api.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 13
- **Number of Files with Incidents**: 2
- **Lines of Code**: 763
- **Estimated LOC to modify**: 2+ (at least 0.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["AuthCheck.Api.csproj"]
        MAIN["<b>📦&nbsp;AuthCheck.Api.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#srcauthcheckapiauthcheckapicsproj"
    end
    subgraph downstream["Dependencies (2"]
        P2["<b>📦&nbsp;AuthCheck.Application.csproj</b><br/><small>net9.0</small>"]
        P4["<b>📦&nbsp;AuthCheck.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        click P2 "#srcauthcheckapplicationauthcheckapplicationcsproj"
        click P4 "#srcauthcheckinfrastructureauthcheckinfrastructurecsproj"
    end
    MAIN --> P2
    MAIN --> P4

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 943 |  |
| ***Total APIs Analyzed*** | ***945*** |  |

<a id="srcauthcheckapplicationauthcheckapplicationcsproj"></a>
### src\AuthCheck.Application\AuthCheck.Application.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 67
- **Number of Files with Incidents**: 3
- **Lines of Code**: 1182
- **Estimated LOC to modify**: 3+ (at least 0.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;AuthCheck.Api.csproj</b><br/><small>net9.0</small>"]
        P4["<b>📦&nbsp;AuthCheck.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        click P1 "#srcauthcheckapiauthcheckapicsproj"
        click P4 "#srcauthcheckinfrastructureauthcheckinfrastructurecsproj"
    end
    subgraph current["AuthCheck.Application.csproj"]
        MAIN["<b>📦&nbsp;AuthCheck.Application.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#srcauthcheckapplicationauthcheckapplicationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P3["<b>📦&nbsp;AuthCheck.Domain.csproj</b><br/><small>net9.0</small>"]
        click P3 "#srcauthcheckdomainauthcheckdomaincsproj"
    end
    P1 --> MAIN
    P4 --> MAIN
    MAIN --> P3

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2106 |  |
| ***Total APIs Analyzed*** | ***2109*** |  |

<a id="srcauthcheckdomainauthcheckdomaincsproj"></a>
### src\AuthCheck.Domain\AuthCheck.Domain.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 9
- **Number of Files with Incidents**: 1
- **Lines of Code**: 104
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;AuthCheck.Application.csproj</b><br/><small>net9.0</small>"]
        click P2 "#srcauthcheckapplicationauthcheckapplicationcsproj"
    end
    subgraph current["AuthCheck.Domain.csproj"]
        MAIN["<b>📦&nbsp;AuthCheck.Domain.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#srcauthcheckdomainauthcheckdomaincsproj"
    end
    P2 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 203 |  |
| ***Total APIs Analyzed*** | ***203*** |  |

<a id="srcauthcheckinfrastructureauthcheckinfrastructurecsproj"></a>
### src\AuthCheck.Infrastructure\AuthCheck.Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 1
- **Number of Files**: 32
- **Number of Files with Incidents**: 4
- **Lines of Code**: 8959
- **Estimated LOC to modify**: 61+ (at least 0.7% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;AuthCheck.Api.csproj</b><br/><small>net9.0</small>"]
        click P1 "#srcauthcheckapiauthcheckapicsproj"
    end
    subgraph current["AuthCheck.Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;AuthCheck.Infrastructure.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#srcauthcheckinfrastructureauthcheckinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;AuthCheck.Application.csproj</b><br/><small>net9.0</small>"]
        click P2 "#srcauthcheckapplicationauthcheckapplicationcsproj"
    end
    P1 --> MAIN
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 45 | High - Require code changes |
| 🟡 Source Incompatible | 16 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 9848 |  |
| ***Total APIs Analyzed*** | ***9909*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 43 | 70.5% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |

