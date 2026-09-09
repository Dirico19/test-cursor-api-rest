# ADR-0001: Custom mediator y Result pattern en Application

- Estado: Aceptada en la implementación actual
- Fecha: 2026-08-23

## Contexto

El proyecto requería un patrón de manejo de comandos y queries con validación, logging y control explícito de errores esperados. La implementación inicial se realizó sin depender de MediatR y con una estructura propia para Application.

Además, la capa Application necesitaba diferenciar entre:

- errores esperados del negocio (validación, no autorizado, no encontrado),
- errores inesperados del sistema (excepciones técnicas o condiciones no previstas).

## Decisión

Se implementó un custom mediator con:

- `IMediator`
- `IRequest<T>` / `IRequestHandler<TRequest, TResponse>`
- `IPipelineBehavior<TRequest, TResponse>`
- behaviors para validación y logging

Además, la capa Application usa `Result<T>` para representar fallos esperados del caso de uso.

### Regla actual del proyecto

- `ValidationBehavior` valida antes del handler.
- Cuando la validación falla, el resultado puede devolverse como `Result` de fallo.
- La API transforma este `Result` a HTTP 400, 401 o 404.
- El middleware de excepciones queda como red de seguridad para errores inesperados.

## Consecuencias

### Positivas

- El flujo de aplicación queda explícito y predecible.
- Los fallos esperados dejan de depender de excepciones como mecanismo de control de flujo.
- La API responde de manera coherente en cada endpoint.
- La lógica de validación y logging queda centralizada en behaviours.

### Negativas / puntos a revisar

- El patrón no es el estándar de MediatR sino una implementación propia del repositorio.
- La mezcla entre `Result<T>` y excepciones puede ser difícil de mantener si el proyecto crece.
- La arquitectura actual requiere que futuras sesiones entiendan bien este diseño custom y no lo interpreten como un patrón genérico.

## Observación importante

Esta decisión fue tomada explícitamente en la sesión actual y corresponde al contexto del proyecto. No es una recomendación universal ni una regla que deba aplicarse sin revisión a otra implementación.

## Revisión recomendada

Si el proyecto crece o incorpora más casos complejos, conviene revisar si:

- `Result<T>` debe seguir siendo la base,
- se deberían separar mejor los dominios de validación y negocio,
- la capa WebAPI debe seguir centralizando la traducción de errores esperados.

## Actualización: manejo de excepciones de dominio (2026-08-24)

Se añadió un `DomainExceptionHandlingBehavior` en la capa Application que captura `DomainException` (y sus derivadas) lanzadas desde el dominio y las convierte en `Result.Failure<T>` con códigos estandarizados (`NotFound` / `DomainError`).

Esta decisión mantiene el contrato de la capa Application (siempre `Result<T>`) y evita que el middleware de la API tenga que conocer las reglas de dominio para mapearlas a respuestas HTTP.
