# Autenticación y usuarios

## Objetivo

Este documento conserva la lógica actual de autenticación del proyecto y el comportamiento actual del módulo de usuarios para futuras sesiones.

## Modelo de autenticación actual

La autenticación usa:

- `BCrypt.Net-Next` para password hashing,
- `JwtBearer` para validación de tokens,
- `JwtSettings` para configuración del servicio,
- `RefreshToken` para flujo de acceso renovado,
- claims del token para identificar al usuario autenticado.

## Flujo de login

El flujo de login se ejecuta por `AuthController` a través del mediator:

- `POST /api/auth/login`
- El request recibe `username` y `password`.
- El handler valida la entrada y revisa si el usuario existe.
- Si existe, compara el hash con la contraseña usando BCrypt.
- Si es válido, genera un JWT y devuelve el payload con la información del login.

La implementación actual usa el modelo `LoginCommand` / `LoginCommandHandler` y `LoginResponseDto`.

## Flujo de logout

El logout del proyecto se implementa como revocación del refresh token:

- `POST /api/auth/logout`
- El request recibe `refreshToken`.
- El handler valida el token y lo marca como revocado o inválido.
- La lógica no depende de una sesión del servidor; la invalidación se hace sobre el token persistido en base de datos.

## Flujo de renovación del access token

La renovación se realiza mediante `POST /api/auth/refresh`, que no requiere un access token vigente:

1. El cliente invoca un endpoint protegido con el access token.
2. Si recibe `401` porque el access token caducó, invoca `/api/auth/refresh` con el refresh token.
3. Application valida que el refresh token exista, no esté revocado y no haya expirado.
4. El refresh token presentado se revoca y se genera otro refresh token junto con un nuevo access token.
5. El cliente reemplaza ambos tokens y reintenta la solicitud original una sola vez.

El servidor no renueva tokens dentro del middleware ni automáticamente en cada endpoint protegido. La aplicación cliente debe centralizar este comportamiento en un interceptor o mecanismo equivalente y evitar bucles de reintento.

La rotación impide reutilizar el refresh token presentado. Un refresh token revocado, expirado o inexistente devuelve un `Result` no autorizado.

## Refresh tokens y persistencia

El dominio incluye `RefreshToken` y su repositorio asociado. El comportamiento actual del sistema considera:

- creación del token asociado al usuario,
- validación del token,
- revocación del token,
- uso de expiración temporal,
- persistencia para permitir validación posterior.
- rotación durante la renovación del access token.

## Usuarios y roles

Los usuarios del dominio se modelan con `User`, `Role` y `UserRole`.

### Roles semilla

`DbInitializer` crea los roles:

- `Administrator` con código `ADMIN`
- `User` con código `USER`

Asimismo, si el proyecto está configurado con un usuario administrador de desarrollo, se crea el usuario inicial y se le asigna el rol administrador.

## Endpoint de usuario autenticado

`UsersController` expone:

- `GET /api/users/me`

Este endpoint recupera el identificador del usuario desde `sub` o `NameIdentifier` en el JWT y devuelve el usuario actual.

## Endpoint de listado de usuarios

El proyecto también implementa:

- `GET /api/users`

Este endpoint devuelve todos los usuarios registrados excepto el usuario autenticado, filtrando por el `userId` presente en el token.

## Configuración JWT

La configuración actual está en `JwtSettings` y se carga desde la configuración de la aplicación. Incluye:

- issuer,
- audience,
- secret,
- expiration minutes para access token,
- expiration days para refresh token.

La validación del token se realiza en `Program.cs` con `AddAuthentication(JwtBearerDefaults.AuthenticationScheme)` y `TokenValidationParameters`.

## Reglas actuales del proyecto

- La autenticación se hace con JWT y claims.
- La identidad del usuario actual se extrae del token.
- Los errores esperados se devuelven como `Result<T>` desde Application.
- Los errores inesperados se manejan con `ExceptionHandlingMiddleware`.
- La API usa `OpenAPI` y no `Swagger`.

## Observaciones

La lógica actual es suficiente para la base funcional del proyecto, pero no representa un sistema de permisos avanzado ni un modelo de autorización completo. El alcance actual se centra en autenticación y usuario básico con roles semilla.
