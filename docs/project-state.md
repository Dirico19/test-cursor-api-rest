# Estado del proyecto

## Propósito

Este documento describe el estado real del proyecto en el momento actual, sin asumir una arquitectura futura ni reinterpretar decisiones no respaldadas por el código.

## Solución y proyectos

La solución principal es `Dirico.Planner.sln` y contiene estos proyectos:

- `src/Dirico.Planner.Domain`: modelo de dominio, entidades, contratos de repositorio y abstracciones de persistencia.
- `src/Dirico.Planner.Application`: casos de uso, DTOs, validadores, custom mediator, behaviors y Result pattern.
- `src/Dirico.Planner.Infrastructure`: implementación de EF Core, repositorios, DbInitializer, hashing, JWT y configuración.
- `src/Dirico.Planner.WebAPI`: capa HTTP con controllers, middleware de errores, autenticación y OpenAPI.
- `tests/Dirico.Planner.Application.UnitTests`: pruebas unitarias para dominio, validación, login y logout.

## Dependencias entre capas

La dependencia real del proyecto es la esperada en una arquitectura limpia, con la siguiente dirección:

- WebAPI -> Application -> Domain
- WebAPI -> Infrastructure
- Infrastructure -> Application
- Infrastructure -> Domain
- Tests -> Application y Domain

La capa WebAPI no implementa lógica de negocio; adapta el caso de uso a la capa HTTP y delega la ejecución al mediator de Application.

## Estado funcional actual

El proyecto se encuentra en una base funcional de la Fase 1 y en este momento incluye:

- entidades del dominio con auditoría y soft delete,
- repositorios y UnitOfWork,
- custom mediator y pipeline behaviors,
- validadores FluentValidation,
- lógica de login/logout con JWT y refresh tokens,
- renovación explícita de access tokens mediante `POST /api/auth/refresh` con rotación de refresh tokens,
- DbInitializer con roles y usuario administrador de desarrollo,
- migración inicial de EF Core,
- endpoints protegidos para auth y usuarios,
- middleware de manejo de errores,
- Result pattern para fallos esperados y validación,
- tests unitarios para handlers y comportamiento de validación.

## Principales decisiones actuales visibles en el código

- Se usa un mediator propio en lugar de MediatR.
- La capa Application usa `Result<T>` para controlar flujos esperados como validación, no encontrado y no autorizado. Además, se añadió `DomainExceptionHandlingBehavior` que convierte excepciones del dominio (`DomainException`) a `Result.Failure<T>` con mapeo por defecto (`EntityNotFoundException`->`NotFound`, `BusinessRuleViolationException`->`DomainError`).
- Las excepciones personalizadas de la capa Application fueron marcadas como obsoletas y se recomienda eliminarlas en una revisión futura.
- La capa WebAPI convierte esos resultados en respuestas HTTP con códigos correctos.
- La API usa autenticación JWT con bearer token y claims como identificador del usuario.
- El proyecto usa `Scrutor` para escaneo de servicios y handlers.
- El controlador de usuarios expone `GET /api/users` para devolver todos los usuarios excepto el usuario autenticado.
- Los clientes protegidos deben reaccionar a `401` llamando al endpoint de refresh y reintentando una sola vez la solicitud original.

## Validación realizada

La implementación actual fue validada con compilación y pruebas del proyecto de aplicación. El estado reportado es que la solución compila y la suite de tests relevante pasa.

## Archivos clave

- `src/Dirico.Planner.Application/Results/Result.cs`
- `src/Dirico.Planner.Application/DependencyInjection.cs`
- `src/Dirico.Planner.Infrastructure/DbInitializer.cs`
- `src/Dirico.Planner.WebAPI/Program.cs`
- `src/Dirico.Planner.WebAPI/Controllers/AuthController.cs`
- `src/Dirico.Planner.WebAPI/Controllers/UsersController.cs`
- `src/Dirico.Planner.WebAPI/Middleware/ExceptionHandlingMiddleware.cs`

## Observaciones importantes

1. El patrón actual es coherente con la solicitud explícita del proyecto, pero es un diseño específico del repositorio y no un patrón estándar de la industria.
2. La mezcla de `Result<T>` en Application y manejo de excepciones en middleware es una decisión real del proyecto, no una recomendación universal.
3. El estilo actual es suficiente para la Fase 1, pero debe revisarse si la aplicación crece y si la lógica de negocio se vuelve más compleja.
4. No hubo refactorización general del proyecto durante la documentación; este documento solo conserva el contexto actual.

## Siguientes pasos recomendados

- Mantener la separación actual entre Domain, Application, Infrastructure y WebAPI.
- Reforzar la documentación de decisiones de negocio si el proyecto crece.
- Revisar la mezcla entre `Result` y excepciones cuando haya más casos de negocio complejos.
- Continuar con la siguiente fase solo con la arquitectura actual aprobada por esta sesión.
