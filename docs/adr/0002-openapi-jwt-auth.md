# ADR-0002: ASP.NET Core OpenAPI y autenticación JWT

- Estado: Aceptada en la implementación actual
- Fecha: 2026-08-23

## Contexto

El proyecto solicitó explícitamente no usar Swagger y en su lugar utilizar `AspNetCore.OpenApi`. Además, la API necesitaba autenticación mediante JWT, acceso a usuarios autenticados y actualización de tokens por refresh token.

## Decisión

Se implementó una configuración basada en:

- `builder.Services.AddOpenApi();`
- `app.MapOpenApi();` en entorno de desarrollo
- `AddAuthentication(JwtBearerDefaults.AuthenticationScheme)`
- validación de issuer, audience, lifetime y signing key
- claims extraídos desde el token para resolver al usuario actual

## Consecuencias

### Positivas

- Se cumple la petición explícita del proyecto de usar OpenAPI en lugar de Swagger.
- La autenticación y autorización quedan integradas con ASP.NET Core de forma estándar.
- La seguridad y la documentación de endpoints tienen una base clara para futuros desarrollos.

### Punto de seguimiento

La solución actual está enfocada en la base funcional del proyecto y no incorpora un modelo de permisos más sofisticado ni una política de autorización compleja por roles y recursos adicionales.

## Comentario de continuidad

Esta decisión se debe considerar una decisión actual del proyecto y no una prohibición de usar Swagger en otra implementación. El repositorio actual necesita mantenerse coherente con su configuración y con la solicitud explicita que ya fue incorporada.
