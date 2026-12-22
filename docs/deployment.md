# Ejecución en Rider y despliegue Docker

## Configuración por entorno

| Configuración | Rider / Development | Docker / Production |
| --- | --- | --- |
| Entorno ASP.NET Core | `Development`, en el perfil local. | `Production`, establecido en la imagen y Compose. |
| Puerto | `http://localhost:5100`, perfil `http`. | HTTP interno 8080; enlace del host configurable. |
| Base de datos | SQL Server `rentacar`; `ConnectionStrings:DefaultConnection` en User Secrets o variables. | SQL Server externo; `SQLSERVER_CONNECTION_STRING` transmitida como `ConnectionStrings__DefaultConnection`. |
| Claves de protección | `Data:Directory`, carpeta local excluida de Git. | `Data__Directory=/app/data`, volumen persistente para `keys`. |
| Fotografías y logotipo | Bucket S3 configurado mediante User Secrets o variables. | El mismo proveedor S3, fuera del contenedor y su volumen. |
| Cuenta inicial | User Secrets o variables de Rider. | `BOOTSTRAP_ADMIN_EMAIL` y `BOOTSTRAP_ADMIN_PASSWORD` en `.env`, transmitidas como opciones de bootstrap. |
| Estilos | `npm ci`, `npm run build:css` y observación opcional con `npm run dev:css`. | Compilación dentro de la etapa Node del Dockerfile. |
| SEO e indexación | Bloqueada por entorno; no publicar la ejecución de Rider a buscadores. | `PUBLIC_BASE_URL=https://renta.ksoftech.com` y `SEO_INDEXING_ENABLED=true`; ver [activación SEO](seo.md). |
| Aviso de reserva por correo | Opciones `Smtp` mediante User Secrets o variables `Smtp__...`. | Variables `SMTP_...` del `.env` privado, transmitidas como `Smtp__...`; desactivado inicialmente. |

No configurar secretos en `launchSettings.json` ni en archivos de configuración versionados. La cuenta inicial debe crearse únicamente con datos suministrados por el operador. Cuando ya exista una cuenta, retirar los valores de bootstrap; no son un mecanismo de recuperación o cambio de contraseña.

La cadena de conexión reutiliza, por instrucción del usuario, la de Smart TPV Nova cambiando únicamente el catálogo a `rentacar`. Conservar sus otras opciones sin imprimir el valor completo. Verificar la base de destino antes de ejecutar migraciones. El servidor SQL debe ser accesible desde el contenedor; `localhost` en Docker apunta al propio contenedor. Esta guía no provisiona un servidor SQL ni modifica la base de Smart TPV Nova.

Los avisos de reservas públicas utilizan la cuenta SMTP empresarial suministrada por el operador y tienen como destinatario el correo guardado en **Negocio**. Completar `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD` y el modo TLS antes de activar `SMTP_ENABLED=true`; la dirección remitente puede configurarse con `SMTP_FROM_ADDRESS`. Conservar `PUBLIC_BASE_URL` como origen HTTPS válido para el enlace administrativo. [Configuración, activación y límites de los avisos](reservation-email.md). La aplicación requiere conectividad saliente hacia el servidor SMTP y no modifica políticas de Google ni reglas de red automáticamente.

## Construcción y ejecución de la imagen

El Dockerfile contiene etapas separadas para estilos, publicación .NET y runtime. El resultado final usa ASP.NET Core 10 y ejecuta con UID/GID 1654. No contiene el SDK ni Node/npm. La carpeta `/app/data` tiene permisos de escritura para ese usuario; los directorios montados manualmente deben conservar permisos compatibles.

La construcción toma los proyectos y el lockfile de npm del repositorio. `.dockerignore` excluye archivos de IDE, secretos, certificados, bases locales, `bin`, `obj` y `node_modules` para evitar que el servidor dependa de artefactos de Rider.

El proyecto Web declara `RequiresAspNetWebAssets=true`: la capa de restauración copia únicamente los proyectos, antes de disponer de los componentes `.razor`. En .NET 10, omitir esta declaración puede excluir el paquete implícito de recursos Blazor y producir una imagen que responde correctamente al HTML, pero devuelve 404 para `/_framework/blazor.web.js`. El Dockerfile exige que el script publicado exista y no esté vacío antes de crear la imagen final. [Caso documentado en ASP.NET Core](https://github.com/dotnet/aspnetcore/issues/69341).

Después de reconstruir y desplegar, comprobar que `/_framework/blazor.web.js` responde **200 con contenido JavaScript** y que «Ver resumen» avanza al paso Resumen sin convertir los campos en una navegación GET. Comprobar también Continuar con mis datos, sin guardar solicitudes reales durante la verificación. Una recarga del navegador no añade recursos omitidos de la imagen; hace falta reconstruirla. [Diagnóstico y comprobaciones locales del 17 de diciembre](verification.md#ver-resumen-no-avanza-en-la-reserva-pública--17-de-diciembre-de-2026).

Procedimiento desde la raíz:

```text
docker compose config --quiet
docker compose build
docker compose up -d
docker compose logs --tail=100 web
```

Completar previamente `SQLSERVER_CONNECTION_STRING` en el `.env` real; Compose rechaza una cadena ausente. `docker compose config --quiet` valida sintaxis sin imprimir las variables resueltas que puedan contener secretos. La ruta `/health` permite la comprobación externa de disponibilidad. No se incorpora una instrucción HEALTHCHECK que dependa de herramientas ausentes de la imagen; si el servidor necesita un sondeo interno, escoger e instalar explícitamente su mecanismo.

Un cambio de imagen se aplica con construcción y recreación del servicio, conservando el volumen. Para detener sin borrar datos, utilizar `docker compose stop web` o `docker compose down` sin `--volumes`. `restart: unless-stopped` controla reinicios del proceso y no sustituye la supervisión del servicio.

## HTTPS y proxy

Compose enlaza el puerto del host a `127.0.0.1` de forma predeterminada. El proxy del servidor termina HTTPS y reenvía el tráfico a `127.0.0.1:8080`. Cambiar `HTTP_BIND_ADDRESS` solo cuando la topología lo requiera y limitar la exposición mediante la red del servidor.

El origen operativo actual es `https://renta.ksoftech.com`. Mantener su DNS y certificado válidos, la conservación del encabezado Host y el reenvío del esquema original. `lrentacar.com` se conserva como dominio definitivo previsto históricamente; no debe usarse en la configuración hasta disponer de DNS y HTTPS operativos. Establecer `TRUSTED_PROXY_IP` en `.env` con la IP de origen que observa la aplicación; Compose la transmite como `Proxy__KnownProxies__0`. En una red Docker, la IP del proxy observada por la aplicación puede ser la puerta de enlace y no la dirección loopback del host. Para varias direcciones, extender la lista `Proxy:KnownProxies` con índices consecutivos.

La aplicación debe procesar encabezados reenviados solo desde proxies autorizados. No habilitar confianza global en encabezados provenientes de Internet. Si el proxy está en otro contenedor, su dirección de origen y conectividad deben configurarse según esa red; `localhost` dentro de un contenedor no identifica a otro servicio.

`Seo:PublicBaseUrl` es el origen HTTPS único para canonical, Open Graph, imágenes relativas, alternancias y sitemap. La adaptación `ShareOnCurrentOrigin` se retiró porque inferir el origen de la petición podía publicar HTTP detrás del proxy. En el `.env` real de Compose, configurar expresamente:

```dotenv
PUBLIC_BASE_URL=https://renta.ksoftech.com
```

Debe ser un origen sin ruta, consulta ni fragmento. Compose mapea `PUBLIC_BASE_URL` a `Seo__PublicBaseUrl`; añadir solo `Seo__PublicBaseUrl` al `.env` no cambia ese mapeo. En ejecución directa de ASP.NET Core, suministrar `Seo__PublicBaseUrl=https://renta.ksoftech.com` al proceso.

Los defaults nuevos y `.env.example` **no sustituyen un override existente**. Revisar el `.env` privado y las variables del entorno que puedan prevalecer; corregir el valor anterior y recrear el servicio. Con el código actualizado:

```text
docker compose config --quiet
docker compose up -d --build --force-recreate web
```

Si la imagen corregida ya está disponible y solo cambia el entorno, usar `docker compose up -d --force-recreate web`. `docker compose restart` no incorpora variables nuevas. Estos pasos conservan el volumen y no acreditan que se hayan ejecutado en producción.

Mantener `SEO_INDEXING_ENABLED=false` en staging. Sin dominio configurado, fuera de Production o con indexación deshabilitada, el sitio sirve `robots.txt` con `Disallow: /`, añade `X-Robots-Tag: noindex, nofollow` y no publica el sitemap. La [guía de SEO](seo.md) detalla la evidencia anterior a esta corrección, los tokens opcionales, las verificaciones de Google/Bing y la comprobación del HTML y de `/sitemap.xml` después del despliegue.

Para los componentes `InteractiveServer` de Blazor, permitir WebSockets y tiempos de conexión adecuados. Comprobar conexión y reconexión después del despliegue. Las conexiones activas pueden interrumpirse durante una recreación; el cliente debe mostrar su estado y permitir recuperarse.

La persistencia del negocio utiliza SQL Server y las fotografías pertenecen al almacenamiento externo S3. Antes de activar varias réplicas, diseñar las claves compartidas de Data Protection y la afinidad de conexiones de Blazor. Mantener una operación controlada de migraciones durante actualizaciones del esquema.

## Fotografías y logotipo en Amazon S3

Destino confirmado: bucket `biossoft-mereb-crm`, región `eu-north-1`, sin prefijo exclusivo. Las cargas generan nombres GUID en la raíz, siguiendo Smart TPV Nova. El 2 de diciembre de 2026 se confirmó la región mediante una petición HEAD sin credenciales y su cabecera `x-amz-bucket-region`; el estado 403 de esa petición no prueba permisos sobre objetos. El resultado de las comprobaciones reales posteriores se registra por separado en `docs/verification.md`.

No se almacenan las cargas en `/app/data`, en `wwwroot` ni en la capa escribible de Docker. La región configurada debe corresponder al bucket real. La aplicación no crea buckets, no aplica políticas y no modifica restricciones de acceso público de manera automática.

| Opción | Variable de aplicación | Valor en `.env` de Compose |
| --- | --- | --- |
| Nombre de bucket | `AmazonS3__UrlBucket` | `S3_BUCKET` |
| Región | `AmazonS3__Region` | `S3_REGION`, inicialmente `eu-north-1`. |
| Prefijo de objetos | `AmazonS3__KeyPrefix` | `S3_KEY_PREFIX` vacío: raíz del bucket. |
| URL pública/CDN HTTPS opcional | `AmazonS3__PublicBaseUrl` | `S3_PUBLIC_BASE_URL` |
| ACL pública | `AmazonS3__UsePublicReadAcl` | `S3_USE_PUBLIC_READ_ACL`, inicialmente `true` como Smart TPV Nova. |

Preferir el proveedor estándar de credenciales de AWS: `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY` y `AWS_SESSION_TOKEN` si las credenciales son temporales. En un entorno compatible se puede utilizar un rol IAM sin claves estáticas. El SDK necesita acceso a su proveedor de credenciales desde el contenedor. No copiar el directorio personal `.aws` ni secretos a la imagen.

Los nombres de compatibilidad `AmazonS3:AwsAccesKey` y `AmazonS3:AwsSecretKey` se reservan para configuración secreta, por ejemplo User Secrets en Rider. El usuario autorizó reutilizar la configuración de Smart TPV Nova para este proyecto. No colocar los valores en `appsettings.json`, en logs, en argumentos visibles ni en la imagen.

Las operaciones requieren `s3:PutObject`, `s3:GetObject`, `s3:DeleteObject` y `s3:PutObjectAcl` para el esquema actual. Al compartir la raíz no hay aislamiento por carpeta: comprobar que cada eliminación corresponde a una referencia propia de `rentacar`. No listar, limpiar ni modificar objetos ajenos. No se requiere conceder creación de buckets o modificación de sus políticas para el uso normal de imágenes.

La URL HTTPS pública o del CDN debe poder leerse desde el navegador del visitante. Tener permisos IAM de lectura como operador no permite por sí solo el acceso anónimo. El uso de `PublicRead` requiere un bucket que admita ACL. Si la configuración del bucket impide esa operación, informar el error y revisar el esquema existente; no cambiar sus políticas ni Object Ownership automáticamente. La aplicación informa errores de carga y no guarda los archivos en disco como sustituto de S3.

El usuario solicitó validar carga, lectura y eliminación reales en AWS con la configuración autorizada. La comprobación debe generar un objeto propio, verificar su lectura pública y retirar únicamente ese objeto. Registrar el resultado en `docs/verification.md` y no confundir una compilación correcta con una operación real comprobada.

## Datos y respaldo

El volumen `/app/data` conserva las claves de Data Protection en `keys`. Los datos del negocio residen en SQL Server `rentacar`; las fotografías y el logotipo administrable pertenecen a S3. Conservar las claves en cada actualización para evitar invalidar innecesariamente datos protegidos al recrear el contenedor. Restringir su acceso y no publicar la carpeta como archivos estáticos.

Para una copia coherente de toda la información:

1. Preparar un respaldo consistente de `rentacar` mediante el procedimiento autorizado del servidor SQL. Definir destino, retención y permisos con el operador de ese servidor.
2. Identificar el volumen de claves de este proyecto mediante `docker volume ls` o la configuración del despliegue y copiar su contenido a una ubicación con acceso restringido.
3. Proteger por separado los objetos S3 vinculados a esta aplicación utilizando los mecanismos ya autorizados del bucket compartido.
4. Verificar `/health`, acceso administrativo y lectura de imágenes después de las operaciones de mantenimiento.
5. Comprobar una restauración de base, claves y referencias de imágenes en un entorno separado antes de considerar fiable el respaldo.

El respaldo del volumen Docker no incluye SQL Server ni fotografías. Mantener coherencia entre las referencias de imágenes de la base y los objetos al restaurar. No ejecutar respaldos, restauraciones ni cambios sobre la base de Smart TPV Nova como parte de esta aplicación.

Los **documentos privados de clientes** se almacenan aparte de las fotografías públicas: en Docker utilizan `/app/data/customer-documents`, dentro del volumen `lrentacar-data`. Ese volumen debe conservar también sus archivos GUID y permisos al actualizar o recrear el contenedor. En desarrollo, `CustomerDocuments:Directory` apunta a `App_Data/customer-documents` en la raíz del repositorio, excluida de Git. Respaldar estos documentos junto con sus metadatos SQL; no utilizar limpieza de archivos ignorados ni eliminación del volumen sobre expedientes que deban conservarse. [Detalles de almacenamiento y restauración](customer-documents.md).

El archivo SQLite de la etapa inicial y sus archivos auxiliares se conservan. No se importan automáticamente a SQL Server ni deben eliminarse al cambiar de proveedor. Cualquier importación futura requiere revisar los datos y definir su correspondencia con `rentacar`.

### Actualizaciones del esquema de datos

Las migraciones EF Core de SQL Server están versionadas y se aplican mediante `MigrateAsync` a `rentacar`. El arranque aplica las migraciones pendientes y la inicialización del negocio. Revisar los cambios y contar con respaldo antes de modificar una base con datos. La cuenta SQL debe disponer de los permisos de esquema necesarios; la aplicación no sustituye la administración de permisos del servidor.

Para ejecutar únicamente las migraciones y la inicialización, sin abrir el servidor HTTP:

```text
dotnet run --project src/LRentACar.Web --launch-profile http -- --migrate
docker compose run --rm web --migrate
```

El segundo comando requiere una imagen construida y el `.env` real configurado. Utiliza la misma cadena de conexión de la aplicación y no ejecuta cargas S3. Coordinar una única operación de migración durante un despliegue. La ejecución repetida no debe volver a aplicar migraciones ya registradas en `__EFMigrationsHistory`.

No utilizar `EnsureCreated`, borrar la base, tablas o historial de migraciones, recrear el volumen ni eliminar `rentals.db` para evitar un error de esquema. El resultado efectivo de la ejecución remota se documenta en `docs/verification.md`; disponer de estos comandos no demuestra que las migraciones se hayan ejecutado.

## Comprobación de entrega

Verificar por separado la compilación .NET, los estilos, el arranque local con perfil de Rider, la construcción Docker y el arranque en Production. En el contenedor, revisar el endpoint de salud, navegación pública, filtros de moneda/período, administración autenticada, cargas de imágenes y persistencia después de una recreación.

La verificación de cambios administrativos debe usar información autorizada y no publicar datos de demostración como flota real. Las comprobaciones de carga local anteriores quedan obsoletas tras adoptar S3; no representan una validación de la nueva integración. No enviar mensajes o formularios a terceros durante la revisión sin autorización.

El sitio inspeccionado públicamente utiliza `https://renta.ksoftech.com`. Antes de acreditar que esta corrección está publicada, comprobar la configuración efectiva, proxy, certificados, direcciones confiables y recursos, y verificar que canonical, `og:url` y la imagen social de Inicio y Catálogo usan el mismo origen HTTPS. Mantener por separado las comprobaciones de respaldos y retención. La configuración del repositorio no acredita el despliegue de la versión corregida ni una tarjeta real de WhatsApp. El traslado al dominio definitivo previsto `lrentacar.com` requiere primero DNS y HTTPS operativos.

### Estado de la comprobación Docker del 2 de diciembre de 2026

`docker compose config --quiet` validó la configuración. Se inició Docker Desktop y se confirmó el motor 28.3.3. La construcción de `lrenta-car:local` descargó las imágenes oficiales, pero se interrumpió al guardar capas con errores `input/output error` y `read-only file system` del almacenamiento de Docker. En esa comprobación, la unidad C: tenía aproximadamente 0.01 GB libres.

La imagen no quedó construida y no se comprobó el arranque del contenedor. Antes de reintentar, liberar espacio de manera controlada y comprobar la recuperación del almacenamiento de Docker. No eliminar contenedores, volúmenes o imágenes existentes de otros proyectos como parte de esa operación.

## Referencias

- [Perfiles de ejecución con Rider](https://www.jetbrains.com/help/rider/Running_LaunchSettings.html).
- [ASP.NET Core en contenedores Docker](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0).
- [Configuración de Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0).
- [Proxy y encabezados reenviados](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0).
- [Resolución de credenciales del SDK de AWS para .NET](https://docs.aws.amazon.com/sdk-for-net/v4/developer-guide/creds-assign.html).
- [Control de acceso y ACL de S3](https://docs.aws.amazon.com/AmazonS3/latest/userguide/acl-overview.html).
- [Permisos para operaciones S3](https://docs.aws.amazon.com/AmazonS3/latest/userguide/using-with-s3-policy-actions.html).
