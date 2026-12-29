# ---------------------------------------------
# Stage 1: Build Frontend (React 19 + Vite)
# ---------------------------------------------
FROM node:22-alpine AS build-frontend
WORKDIR /app
RUN npm install -g pnpm@9
COPY src/AuthCheck.Web/package.json src/AuthCheck.Web/pnpm-lock.yaml ./src/AuthCheck.Web/
WORKDIR /app/src/AuthCheck.Web
RUN pnpm install --frozen-lockfile
COPY src/AuthCheck.Web/ ./
RUN pnpm build

# ---------------------------------------------
# Stage 2: Build C# API & Solution
# ---------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-backend
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AuthCheck.sln", "."]
COPY ["src/AuthCheck.Api/AuthCheck.Api.csproj", "src/AuthCheck.Api/"]
COPY ["src/AuthCheck.Application/AuthCheck.Application.csproj", "src/AuthCheck.Application/"]
COPY ["src/AuthCheck.Domain/AuthCheck.Domain.csproj", "src/AuthCheck.Domain/"]
COPY ["src/AuthCheck.Infrastructure/AuthCheck.Infrastructure.csproj", "src/AuthCheck.Infrastructure/"]
COPY ["src/AuthCheck.ServiceDefaults/AuthCheck.ServiceDefaults.csproj", "src/AuthCheck.ServiceDefaults/"]
COPY ["src/AuthCheck.AppHost/AuthCheck.AppHost.csproj", "src/AuthCheck.AppHost/"]
COPY ["AuthCheck.UnitTest/AuthCheck.UnitTest.csproj", "AuthCheck.UnitTest/"]

RUN dotnet restore "./AuthCheck.sln"
COPY . .

# Copy compiled React frontend assets into the C# wwwroot directory
COPY --from=build-frontend /app/src/AuthCheck.Web/dist ./src/AuthCheck.Api/wwwroot/

RUN dotnet build "./AuthCheck.sln" -c $BUILD_CONFIGURATION -o /app/build

# ---------------------------------------------
# Stage 3: Publish C# Release Bundle
# ---------------------------------------------
FROM build-backend AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./src/AuthCheck.Api/AuthCheck.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ---------------------------------------------
# Stage 4: Run-time base
# ---------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
USER root
RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
USER app
WORKDIR /app
EXPOSE 8080
COPY --from=publish --chown=app:app /app/publish .
ENTRYPOINT ["dotnet", "AuthCheck.Api.dll"]
