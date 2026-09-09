# ADR-0003: Manejo de DomainException en Application

- Estado: Aprobada e implementada
- Fecha: 2026-08-24

## Contexto

Para unificar el contrato de la capa Application y evitar la mezcla entre `Result<T>` y excepciones, se decidió que la capa Application debe siempre devolver `Result<T>`. Además, las excepciones propias de Application fueron marcadas como obsoletas y se introdujeron excepciones específicas en Domain.

## Decisión

Se implementó un `DomainExceptionHandlingBehavior` en la capa Application que captura `DomainException` lanzadas por entidades o lógica del dominio y las convierte en `Result.Failure<T>` con el siguiente mapeo por defecto:

- `EntityNotFoundException` -> `NotFound`
- `BusinessRuleViolationException` -> `DomainError`
- `DomainException` genérica -> `DomainError`

Esta aproximación centraliza la traducción de errores de dominio en un único pipeline y mantiene el contrato Application→WebAPI consistente (siempre `Result<T>`).

## Consecuencias

- La capa Application no lanza excepciones propias para flujos esperados: devuelve `Result.Failure`.
- La capa WebAPI no necesita conocer las excepciones de dominio para mapear respuestas HTTP; solo consume los `Result<T>` y los convierte a HTTP usando `ResultExtensions`.
- El `ExceptionHandlingMiddleware` se mantiene como red de seguridad para errores inesperados (500) y errores técnicos.

## Observaciones

- Si en el futuro se prefiere que el middleware maneje las excepciones de dominio (Opción B), se podría eliminar este behavior y dejar que `DomainException` burbujee hasta el middleware. Actualmente la implementación favorece la coherencia del contrato Application.

- Las excepciones definidas en `src/Dirico.Planner.Application/Exceptions` fueron marcadas como obsoletas y se recomienda refactorizarlas o eliminarlas en una revisión futura.
