# Portal de Comunicados Institucionales

Aplicación web para publicar comunicados, comentarlos con una cuenta y recibir mensajes de contacto. El sitio y la API se sirven desde el mismo servicio.

## Desplegar

1. Cree una base de datos PostgreSQL gratuita, por ejemplo en [Neon](https://neon.tech) o en el propio Render, y copie la URL. Se ve parecida a `postgres://usuario:clave@host/base?sslmode=require`.
2. Suba esta carpeta a un repositorio de GitHub.
3. Cree un Web Service en [Render](https://render.com) (también vale Railway o Fly.io). Elija el repositorio y el tipo **Docker**. El servicio usa el `Dockerfile` de la raíz.
4. En el servicio, defina estas variables de entorno:
   - `DATABASE_URL`: la URL del paso 1.
   - `JWT_SECRET`: una frase larga, de al menos 32 caracteres. Invente una y no la comparta.
   - `ADMIN_EMAIL` y `ADMIN_PASSWORD`: correo y contraseña del administrador. Con ellos se crea la cuenta de administración la primera vez que arranca.
   - `DEMO_USER_EMAIL` y `DEMO_USER_PASSWORD`: correo y contraseña de un usuario normal, para probar sin ser administrador.
5. Espere a que termine el despliegue y abra la URL pública.

La primera vez puede tardar un poco: la aplicación crea las tablas y, si las variables están definidas, carga el administrador, el usuario de prueba y diez comunicados de ejemplo.

En un plan gratuito el servicio puede quedarse dormido. Ábralo un minuto antes de usarlo; la primera respuesta tarda más.

## Direcciones útiles

- Sitio: `https://SU-URL/`
- Salud: `https://SU-URL/health` (responde `OK`)
- Documentación de la API: `https://SU-URL/swagger`
- Definición OpenAPI, para importarla en OWASP ZAP: `https://SU-URL/swagger/v1/swagger.json`

## Variables

Hay un archivo `.env.example` con los nombres. No ponga contraseñas reales en el repositorio. El archivo `.env` está ignorado por git.

`JWT_SECRET`, `ADMIN_PASSWORD` y `DEMO_USER_PASSWORD` no tienen un valor de ejemplo a propósito. Si falta el secreto o la URL de la base, la aplicación no arranca.
