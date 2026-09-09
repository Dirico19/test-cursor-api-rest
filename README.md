\# Dirico.Planner

API REST en .NET 9 con arquitectura limpia para autenticación y usuarios.

## Estado del proyecto

El repositorio se encuentra en una base funcional de la Fase 1 con la solución, proyectos, autenticación JWT, EF Core, middleware de errores y tests unitarios ya implementados.

## Documentación permanente

La documentación viva del proyecto se encuentra en la carpeta `docs/`:

- [docs/README.md](./docs/README.md)
- [docs/project-state.md](./docs/project-state.md)
- [docs/architecture.md](./docs/architecture.md)
- [docs/authentication.md](./docs/authentication.md)
- [docs/adr/README.md](./docs/adr/README.md)

## Estructura principal

- `src/Dirico.Planner.Domain`
- `src/Dirico.Planner.Application`
- `src/Dirico.Planner.Infrastructure`
- `src/Dirico.Planner.WebAPI`
- `tests/Dirico.Planner.Application.UnitTests`

## Notas importantes

- La API usa `Microsoft.AspNetCore.OpenApi` y no `Swagger`.
- La capa Application usa un mediator y un `Result<T>` para errores esperados.
- La arquitectura actual se documenta bajo `docs/` para que futuras sesiones continúen sin depender del historial de la conversación.


