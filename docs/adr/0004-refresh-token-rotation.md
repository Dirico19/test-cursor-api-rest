# ADR 0004: renovación y rotación de refresh tokens

## Estado

Aceptado.

## Contexto

El proyecto ya emitía y persistía refresh tokens, pero solo los utilizaba para logout. Un access token caducado no podía renovarse.

## Decisión

Se añade el caso de uso `RefreshTokenCommand` y el endpoint anónimo `POST /api/auth/refresh`. La capa Application devuelve `Result<LoginResponseDto>` y la WebAPI conserva el mapeo centralizado a HTTP.

Cada renovación revoca el refresh token presentado y genera uno nuevo junto con el access token. La operación se persiste como una única unidad de trabajo.

La renovación se activa desde el cliente al recibir `401` en un endpoint protegido. El cliente actualiza los tokens y reintenta la solicitud original una sola vez. No se implementa renovación automática dentro del middleware ni de los controllers protegidos.

## Consecuencias

- Se evita reutilizar el refresh token después de una renovación exitosa.
- El endpoint de refresh puede usarse aunque el access token haya caducado.
- Los clientes deben implementar un interceptor o flujo equivalente.
- Los refresh tokens continúan almacenándose como valores persistidos comparables directamente; el hash de refresh tokens queda como mejora de seguridad futura que requeriría migración y adaptación de logout/consulta.
