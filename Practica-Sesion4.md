# Práctica — Sesión 4: Hello API + Arquitectura en capas

## Objetivo

- Crear una Web API mínima en .NET 8.
- Implementar arquitectura por capas:
  - Domain
  - Application
  - Infrastructure
  - Api
- Exponer endpoints:
  - GET /api/health
  - GET /api/version
- Crear pruebas unitarias para:
  - HealthService
  - VersionService

## Resumen de pasos

1. Crear solución `HelloApi.sln` y proyectos:
   - HelloApi.Api
   - HelloApi.Domain
   - HelloApi.Application
   - HelloApi.Infrastructure
   - HelloApi.Tests
2. Configurar referencias entre capas.
3. Definir modelos de dominio (`HealthDto`, `VersionDto`).
4. Definir interfaces en `Application` (`IHealthService`, `IVersionService`).
5. Implementar servicios en `Infrastructure` (`HealthService`, `VersionService`).
6. Registrar servicios en `Program.cs`.
7. Crear `HealthController` y `VersionController`.
8. Probar manualmente `GET /api/health` y `GET /api/version`.
9. Crear pruebas unitarias:
   - `HealthServiceTests`
   - `VersionServiceTests`
10. Ejecutar `dotnet test`.