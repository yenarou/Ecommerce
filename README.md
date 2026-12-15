# Hilo y Alma

E-commerce de crochet con front en Astro y backend en C#.

## Requisitos

Docker Desktop.

## Configuración

Crea un archivo `.env` en la rama principal con:

    ADMIN_PASSWORD=...
    MERCADOPAGO_ACCESS_TOKEN=... (credencial de PRUEBA)
    PUBLIC_MP_PUBLIC_KEY=... (clave pública de PRUEBA, de la misma app)

La facturación CFDI usa por defecto un adaptador de simulación. Para conectar un servicio propio que integre un PAC, configura `CFDI_PROVIDER=Http`, `CFDI_ENDPOINT=https://<tu-servicio-de-facturacion>` y `CFDI_API_KEY=<secreto>`. El servicio debe aceptar `POST /issue` con el contrato JSON normalizado enviado por la API, devolver los campos de `CfdiIssueResult` y respetar `Idempotency-Key` (un valor estable por orden). La llave solo debe configurarse como secreto del entorno, nunca en el frontend ni en el repositorio.

La simulación aplica IVA del 16% incluido en el precio como supuesto de demostración, configurable mediante `CFDI_SIMULATION_IVA_RATE`. Valida localmente el formato, la fecha y el dígito verificador del RFC, pero no lo consulta contra el SAT; tampoco genera XML ni UUID, no timbra y no tiene validez fiscal. Antes de emitir CFDI reales hay que mapear el contrato al PAC elegido y confirmar régimen, claves SAT, impuestos, forma de pago y datos del emisor con contabilidad. La aplicación todavía no persiste el XML/PDF ni el estado de emisión; antes de producción conviene guardar el resultado para que el cliente pueda recuperarlo y conciliarlo. El servicio puente debe aplicar la idempotencia por orden para que reintentar no emita comprobantes duplicados.

Si cambias las claves, reconstruye: `docker compose up -d --build`.

## Deploy automático en Fly.io

Al hacer push o merge a `main`, los cambios en `Backend/` o `Frontend-astro/` ejecutan CI y, si las pruebas y el build pasan, despliegan únicamente la app modificada. Los cambios en otras rutas no publican las apps.

Configura estos secretos en **GitHub → Settings → Secrets and variables → Actions**:

- `FLY_API_TOKEN_API`: token de deploy de `hilo-y-alma-api`.
- `FLY_API_TOKEN_FRONTEND`: token de deploy de `hilo-y-alma`.

Genera un token independiente para cada app desde una terminal donde `flyctl` tenga sesión iniciada:

```bash
flyctl tokens create deploy --app hilo-y-alma-api --expiry 8760h
flyctl tokens create deploy --app hilo-y-alma --expiry 8760h
```

Copia cada valor completo (incluido el prefijo `FlyV1 `) en el secreto correspondiente. No guardes los tokens en el repositorio ni los compartas; renuévalos al expirar.

En producción, configura en el servicio del backend `Cors__AllowedOrigins` con el origen exacto del frontend (incluye `https://`, sin ruta ni `/` final). Para permitir más de uno, sepáralos por comas. Por ejemplo: `https://tu-tienda.example`.

En Railway, configura además `ApiBaseUrl=https://<dominio-backend>` en el backend y `PUBLIC_API_URL=https://<dominio-backend>/graphql` en el frontend. El primero debe ser el origen público de la API, sin `/graphql`; el segundo es una variable de build del frontend. Si montas un volumen persistente para las imágenes subidas, usa `/app/wwwroot/images`.

Para iniciar sesión con Google en Railway, configura `Google__ClientId`, `Google__ClientSecret`, `Google__WebRedirectUri` y `Google__ApiRedirectUri` en el backend. `Google__WebRedirectUri` debe ser `https://<dominio-backend>/api/v1/auth/google/callback` y registrarse exactamente como URI de redirección autorizada en Google Cloud. `Google__ApiRedirectUri` debe ser `https://<dominio-frontend>/api/auth/callback`.

Para la verificación de correo con SendGrid configura `SENDGRID_API_KEY`, `SENDGRID_FROM_EMAIL`, `SENDGRID_FROM_NAME` y la URL pública del frontend. En Docker Compose se usa `FRONTEND_BASE_URL` (por ejemplo `https://tu-tienda.example`, sin `/` final); en Fly.io/Railway configura `SendGrid__FrontendBaseUrl` o `FRONTEND_BASE_URL` en el backend. Si no se define, el backend usa `SITE_URL` y, en su defecto, el primer origen de `Cors__AllowedOrigins`. Las cuentas creadas con correo y contraseña quedan pendientes hasta abrir el enlace de verificación; las cuentas de Google se consideran verificadas automáticamente. Si SendGrid no está configurado, la verificación se omite y se registra un aviso en los logs del backend.

## Arranque

Desde esta carpeta ejecuta:

```bash
docker compose up --build
```

La primera vez tarda varios minutos. Después abre `http://localhost:15174`. La API GraphQL queda en `http://localhost:14001/graphql`.

## Puertos

Los puertos por defecto son `15174` para Astro y `14001` para GraphQL. Se pueden cambiar en PowerShell:

```powershell
$env:BACKEND_PORT="24001"
$env:FRONTEND_PORT="25174"
$env:PUBLIC_API_URL="http://localhost:24001/graphql"
docker compose up --build
```

## Borrar los datos

Para eliminar los datos de las bases (PostgreSQL y MongoDB):

```bash
docker compose down -v
docker compose up --build
```

## Pruebas
- Tienda: http://localhost:15174
- Admin: http://localhost:15174/admin (usuario admin23@gmail.com)
- Tarjetas de prueba: nombre del titular APRO (aprueba), FUND (fondos insuficientes), SECU (código de seguridad inválido).
---

## P3-1 Auditoría de calidad (accesibilidad, rendimiento y SEO) - Diego Beniel

### Cómo levantar el proyecto
1. Instalar Docker Desktop.
2. Crear un archivo `.env` en la raíz con, al menos, `ADMIN_PASSWORD=<una contraseña>`.
   (`POSTGRES_PASSWORD`, `GOOGLE_CLIENT_ID`, `GOOGLE_CLIENT_SECRET` y `MERCADOPAGO_ACCESS_TOKEN` solo hacen falta para el login con Google y los pagos, no para las páginas auditadas.)

3. Ejecutar:

    docker compose up -d --build

4. Abrir el frontend en http://localhost:15174 (backend GraphQL en http://localhost:14001/graphql).

### Páginas a auditar (Chrome, DevTools, Lighthouse, Mobile, Navigation)
- Home: http://localhost:15174/
- Categoría: http://localhost:15174/categoria/llaveros
- Detalle de producto: entrar desde la lista a cualquier producto.

Recomendado: ventana de incógnito.

### Mejoras aplicadas
Ver `reporte-p31.md` (tabla antes/después y checklist de arreglos).
