# Arquitectura del proyecto

## Visión general

El proyecto sigue una estructura de Clean Architecture con separación entre capa de dominio, aplicación, infraestructura y presentación. La intención es que el dominio concentre el negocio y la infraestructura implemente detalles técnicos como bases de datos, hashing y JWT.

## Capas y responsabilidades

### Domain

Ubicación: `src/Dirico.Planner.Domain`

- Define entidades y agregados del negocio.
- Contiene `BaseEntity`, `User`, `Role`, `UserRole`, `RefreshToken`.
- Declara contratos de repositorios y `IUnitOfWork`.
- No depende de ASP.NET Core ni de infraestructura.

### Application

Ubicación: `src/Dirico.Planner.Application`

- Define casos de uso con comandos y queries.
- Contiene validadores, DTOs, handlers, behaviors y Result pattern.
- Declara contratos abstractos para hashing y generación de tokens.
- No conoce detalles de EF Core ni de ASP.NET Core.

### Infrastructure

Ubicación: `src/Dirico.Planner.Infrastructure`

- Implementa persistencia con EF Core.
- Define repositorios concretos y `UnitOfWork`.
- Implementa `BcryptPasswordHasher`, `JwtTokenGenerator`, `DateTimeProvider` y configuración de JWT.
- Inicializa roles y usuario administrador con `DbInitializer`.

### WebAPI

Ubicación: `src/Dirico.Planner.WebAPI`

- Expone endpoints HTTP.
- Usa controllers para adaptar la aplicación a la Web.
- Traduce `Result<T>` a respuestas HTTP correctas.
- Configura autenticación JWT, OpenAPI y middleware de errores.

## Patrones actuales del proyecto

### Custom mediator

El repositorio usa un mediator propio con estas piezas:

- `IMediator`
- `IRequest<TResponse>`
- `IRequestHandler<TRequest, TResponse>`
- `IPipelineBehavior<TRequest, TResponse>`
- `Mediator` concreto

La inyección de dependencias hace escaneo con Scrutor para registrar handlers y behaviors.

### Result pattern

La capa Application usa `Result<T>` para errores esperados, como:

- validación,
- not found,
- unauthorized,
- errores de negocio previstos
a la capa de aplicación.

Esta decisión fue incorporada para evitar que excepciones de flujo esperadas se conviertan en un mecanismo de control de flujo principal.

### Validación y logging como pipeline

El proyecto usa behavior pipelines para:

- `ValidationBehavior`: ejecuta validadores FluentValidation antes del handler y devuelve `Result.Failure<T>` en caso de validación fallida.
- `LoggingBehavior`: centraliza logs del flujo del caso de uso.
- `DomainExceptionHandlingBehavior`: captura `DomainException` lanzadas por el dominio y las convierte en `Result.Failure<T>` con un mapeo por defecto (p.ej. `EntityNotFoundException` -> `NotFound`).

Los behaviors se registran con Scrutor en la capa Application.

## DDD y decisiones del dominio

El dominio refleja una implementación simple pero clara de DDD dentro del alcance actual:

- `User` como entidad principal de identidad.
- `Role` y `UserRole` como modelado de permisos y relación entre usuarios y roles.
- `RefreshToken` como entidad colaboradora del flujo de autenticación.
- `BaseEntity` como base común para auditoría y soft delete.

No se observan bounded contexts complejos ni subdominios con modelado más avanzado. El diseño actual es un primer nivel de modelado de dominio para autenticación y usuarios, no una estructura enterprise completa.

## Manejo de errores

El proyecto usa dos niveles de manejo:

1. `Result<T>` para flujos esperados dentro de Application.
2. `ExceptionHandlingMiddleware` para errores inesperados durante la ejecución HTTP.

Esto significa que la capa API no intenta convertir todo en excepción; solo los errores inesperados pasan por el middleware global.

## OpenAPI y documentación HTTP

La API no usa Swagger; usa `Microsoft.AspNetCore.OpenApi` según lo pedido por el proyecto. El arranque de la aplicación realiza `AddOpenApi()` y configura endpoints con `MapOpenApi()` en entorno de desarrollo.

## Decisiones relevantes para futuras sesiones

- El custom mediator es una decisión de implementación del proyecto y debe mantenerse mientras siga siendo el patrón activo del repositorio.
- El Result pattern es una decisión vigente y está integrado en la capa Application.
- El manejo de errores esperados y no esperados está dividido de manera explícita.
- Aunque la solución sigue una estructura limpia, este módulo actual es una base de trabajo para construir más funcionalidades y no una arquitectura completamente madura para dominios complejos.

## Observaciones / puntos a revisar en una siguiente fase

- La mezcla entre `Result<T>` y middleware de excepciones puede requerir una revisión más formal si el proyecto crece.
- El dominio actual es funcional y adecuado para la Fase 1, pero aún no presenta un modelado más amplio de casos de negocio.
- El comportamiento de soft delete y filtros globales debe revisarse si el proyecto gana entidades y relaciones más complejas.
