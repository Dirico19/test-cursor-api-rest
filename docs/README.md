# Documentación de Dirico.Planner

Esta carpeta centraliza el conocimiento permanente del proyecto para que futuras sesiones puedan continuar sin depender del historial de la conversación.

## Contenido

- [Estado del proyecto](./project-state.md): resumen del estado real de la solución, proyectos, dependencias, tests y próximos pasos.
- [Arquitectura](./architecture.md): descripción de la arquitectura actual, capas, patrones y decisiones de diseño implementadas.
- [Autenticación y usuarios](./authentication.md): flujo de login, JWT, refresh tokens, roles y endpoints relevantes.
- [ADR](./adr/README.md): decisiones arquitectónicas importantes y reseñas de diseño.

## Estado actual del proyecto

El repositorio se encuentra en una base funcional de la Fase 1, con la estructura de solución y la implementación principal ya realizada:

- Solución con proyectos `Dirico.Planner.Domain`, `Dirico.Planner.Application`, `Dirico.Planner.Infrastructure` y `Dirico.Planner.WebAPI`.
- Capa de dominio con entidades, repositorios y unidad de trabajo.
- Custom mediator con behaviors para validación y logging.
- Result pattern en Application para errores esperados.
- EF Core + SQL Server con migración inicial y seed de roles/admin.
- API con autenticación JWT y endpoints de auth + usuarios.
- Tests unitarios para handlers y validación.

## Regla importante

La documentación de esta carpeta debe entenderse como un punto de continuidad para el proyecto actual, no como un cambio de arquitectura ni como una refactorización aprobada. Si en una fase posterior se desea reformular el diseño, debe hacerse de manera explícita y con revisión.
