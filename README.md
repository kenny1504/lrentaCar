# L Rent A Car

Sitio público y administración de catálogo de vehículos para renta en Nicaragua. Implementado con .NET 10, Blazor Web App, C#, Tailwind CSS, EF Core con SQL Server y Amazon S3 para fotografías y logotipo.

El catálogo permite compartir enlaces, explorar fotografías y características, y filtrar por categoría y precios. La administración gestiona vehículos, galerías, tarifas por día/hora en USD y NIO, ubicaciones y redes sociales. Las tarifas de cada moneda se registran explícitamente; no se convierten automáticamente.

Desde la administración se habilitan las monedas y modalidades que utilizará el negocio. Debe mantenerse al menos una moneda y una modalidad; las opciones deshabilitadas dejan de aparecer en el catálogo sin borrar los importes guardados.

La administración incorpora [solicitudes, clientes y contrataciones](docs/customer-rentals.md): abrir una solicitud registrada la marca como revisada; se puede convertir en un servicio confirmado o registrar el servicio manualmente. El catálogo de clientes conserva su expediente, documentos e historial. Las fotos de identidad y licencia se guardan en `App_Data/customer-documents` en la raíz local, fuera de Git y de las rutas públicas, con nombres únicos y versiones que no se sobrescriben. [Configuración, acceso y respaldo de documentos](docs/customer-documents.md).

Las decisiones y reglas del proyecto están en [app.md](app.md) y [Agent.md](Agent.md).

El [SEO y la indexación pública](docs/seo.md) incluyen metadatos en el HTML inicial, versiones español/inglés y sitemap dinámico. El origen operativo actual es `https://renta.ksoftech.com`, configurado con `PUBLIC_BASE_URL` en Compose o `Seo__PublicBaseUrl` en ejecución directa. Canonical, Open Graph e imágenes relativas utilizan ese origen HTTPS único; la inferencia desde la petición mediante `ShareOnCurrentOrigin` se retiró. `lrentacar.com` se conserva como dominio definitivo previsto históricamente, pendiente de DNS y HTTPS operativos. La publicación de esta corrección, la tarjeta real al compartir y la verificación de la propiedad en Google/Bing se comprueban por separado. La ejecución local mantiene bloqueada la indexación.

## Ejecución local con Rider

Requisitos: JetBrains Rider compatible con .NET 10, el SDK seleccionado en `global.json` y Node.js 24 con npm. Docker no es necesario para la ejecución local directa.

Este checkout también puede utilizar el SDK local descargado en `.tools/dotnet/dotnet.exe`. La configuración personal `LRentACar.sln.DotSettings.user`, excluida de Git, selecciona el ejecutable y MSBuild del SDK local 10.0.404 en este equipo. Rider conserva el nombre `.sln.DotSettings.user` incluso al abrir una solución `.slnx`; un archivo llamado `.slnx.DotSettings.user` no se carga. Si se cambia de ubicación o de SDK, actualizar esas rutas desde **Build, Execution, Deployment → Toolset and Build**. En otro equipo sin .NET 10 global, seleccionar allí el ejecutable local como **.NET CLI executable path** y su MSBuild. La carpeta `.tools` está excluida de Git y Docker; no debe copiarse al servidor. `global.json` permite el feature band compatible más reciente de .NET 10.

1. Abrir `LRentACar.slnx` en Rider como solución y esperar a que aparezcan sus tres proyectos: Core, Infrastructure y Web. Si la carpeta ya estaba abierta, usar **File → Open** para seleccionar la solución. Una carpeta abierta como solución virtual no carga estos proyectos ni su configuración personal; ejecutar en ese estado produce `Selected project was not found` o `Project is not specified`.
2. Desde la terminal de `src/LRentACar.Web`, instalar y compilar los estilos:

   ```text
   npm ci
   npm run build:css
   ```

3. Configurar `ConnectionStrings:DefaultConnection` en User Secrets del proyecto Web. Utilizar la cadena de Smart TPV Nova cambiando únicamente el nombre de la base a `rentacar`; conservar sus otras opciones y no guardar la cadena en archivos versionados. Como alternativa, suministrar `ConnectionStrings__DefaultConnection` al proceso de Rider.
4. Seleccionar **LRentACar Development**, configuración compartida en `.run/LRentACar Development.run.xml`. Utiliza el perfil `http`, de tipo `Project`, definido en `Properties/launchSettings.json` del proyecto Web, con entorno `Development` y framework `net10.0`.
5. Ejecutar o depurar desde Rider. La configuración compila el proyecto y Tailwind antes de iniciar, por lo que no es necesario compilar manualmente los estilos después de cada cambio para ejecutar. El arranque aplica las migraciones pendientes a `rentacar`. La URL local prevista es [http://localhost:5100](http://localhost:5100).
6. Durante cambios visuales, mantener `npm run dev:css` en una terminal del proyecto Web para regenerar Tailwind.

En este equipo, Rider utiliza el mapa de teclas **Visual Studio 2022**: **Ctrl+F5** ejecuta la configuración seleccionada, **Alt+F5** inicia Debug y **Shift+F5** detiene la ejecución. Los botones **Run** y **Debug** de la barra superior realizan las mismas acciones. La solución real, el toolset local y el perfil **LRentACar Development** quedaron cargados y se comprobaron ambas modalidades desde Rider; ver [la evidencia de ejecución](docs/verification.md#configuración-local-de-rider).

Como alternativa de ejecución desde la raíz:

```text
dotnet run --project src/LRentACar.Web --launch-profile http
```

La primera cuenta administrativa requiere `BootstrapAdmin:Email` y `BootstrapAdmin:Password`. Configurarlos con User Secrets del proyecto Web o variables `BootstrapAdmin__Email` y `BootstrapAdmin__Password` en el proceso de Rider antes del primer arranque. Elegir una contraseña propia robusta de entre 12 y 128 caracteres; el repositorio no incluye credenciales predeterminadas. Retirar la contraseña de arranque del entorno una vez creada la cuenta. Si la cuenta ya existe, estas opciones no deben utilizarse como mecanismo de cambio de contraseña.

Los datos del negocio se guardan en SQL Server, en la base `rentacar`. `Data:Directory`, cuyo valor local predeterminado es `App_Data` respecto al proyecto Web, contiene las claves de Data Protection en `keys`; las fotografías y el logotipo cargado por la administración pertenecen a Amazon S3, sin fallback local. Mantener la carpeta de claves fuera del control de versiones. El SQLite de la etapa anterior se conserva y no se importa automáticamente. La base inicial no publica vehículos ni tarifas inventadas: cargar información real desde la administración.

Para aplicar las migraciones y la inicialización sin levantar el servidor, con la misma configuración secreta del entorno:

```text
dotnet run --project src/LRentACar.Web --launch-profile http -- --migrate
```

El comando debe operar únicamente sobre `rentacar`. Revisar los cambios y respaldar la base antes de futuras actualizaciones con datos. Consultar [la guía de despliegue](docs/deployment.md) para la operación equivalente con Docker.

## Semilla de los vehículos del sitio original

El usuario autorizó importar los nueve vehículos del sitio de referencia mediante el manifiesto `src/LRentACar.Web/Seed/catalogue.json`. La importación aplica primero las migraciones, descarga las fotografías originales y las sube a S3; finaliza sin abrir el servidor HTTP. Se ejecuta explícitamente, con un único operador y las mismas conexiones secretas de la aplicación:

```text
dotnet run --project src/LRentACar.Web --launch-profile http -- --seed-catalogue
```

En Docker: `docker compose run --rm web --seed-catalogue`. No se ejecuta durante un arranque normal. El historial SQL y los identificadores estables evitan duplicados y conservan las ediciones posteriores. Los años, kilometraje y otras especificaciones no publicadas permanecen desconocidos. Consultar [datos de origen y funcionamiento de la semilla](docs/catalogue-seed.md) y [resultados efectivos de verificación](docs/verification.md).

La semilla incluye las cuatro tarifas iniciales autorizadas por vehículo. Según la aclaración del negocio del 14 de diciembre de 2026, el **mínimo de renta es global**, se administra en `/admin/negocio` mediante `BusinessSettings.MinimumRentalDays`, inicia en **dos días** y admite **1–365**. Sustituye las reglas anteriores por vehículo; `Vehicle.MinimumRentalDays` se conserva solo como legado. La modalidad horaria conserva la duración equivalente: N días son N × 24 horas. Los importes NIO se prepararon con 36.6243 NIO/USD oficial de 2026 y los importes USD/hora con diaria / 24, con redondeo a dos decimales; después se guardan y editan de forma independiente, sin conversión automática. Son precios comerciales iniciales basados en referencias, no cotizaciones del sitio anterior ni una oferta de renta independiente por hora comprobada. [Tarifas, fuentes, mínimos y límites](docs/market-pricing.md).

En Negocio también se registran los **años de antigüedad**, inicialmente **13 con referencia 2026**. La aplicación suma la diferencia con el año actual de `America/Managua`: muestra 14 desde enero de 2027 y 15 desde enero de 2028, sin edición anual. Una corrección manual toma como referencia el año vigente; guardar otros datos no debe volver a sumar el incremento. No se infiere una fecha exacta de fundación.

El depósito es obligatorio y **dinámico por cada registro de auto**: el operador guarda un importe USD positivo, con hasta dos decimales, en cada ficha. USD 100 para sedanes/pequeños y USD 200 para camionetas son referencias iniciales; se admiten otros importes y no se calculan ni heredan por categoría. Recategorizar conserva el depósito. Se presenta separado del total de renta, siempre en USD y sin conversión a NIO. El **seguro está incluido en la tarifa sin cargo adicional** y su inclusión se administra en Negocio; coberturas, deducibles, devolución del depósito, impuestos y demás condiciones todavía requieren definición propia.

Repetir una importación completada no actualiza tarifas, mínimos ni depósitos. Las condiciones nuevas requieren revisar su migración específica, verificar el destino `rentacar` y preparar respaldo antes de aplicarla, conservando tarifas y demás información. Las nuevas reservas guardan snapshots de depósito y seguro; los registros históricos no reciben condiciones que no se registraron en ellos. La preparación local y una compilación no acreditan la aplicación de la migración ni la persistencia real, documentadas por separado en [la verificación](docs/verification.md).

## Configurar fotografías y logotipo en S3

El destino confirmado es el bucket compartido `biossoft-mereb-crm`, región `eu-north-1`, con nombres GUID en la raíz, tal como Smart TPV Nova. No se utiliza carpeta exclusiva. Esta selección está configurada para Rider y como valor predeterminado de Compose. Guardar únicamente las referencias de los objetos propios en la base de esta aplicación y no modificar imágenes de otros proyectos.

Configurar la sección `AmazonS3` mediante User Secrets o variables. `UrlBucket` contiene el nombre del bucket, no su URL. `Region` debe coincidir con su región real: `eu-north-1`. `KeyPrefix` queda vacío para cargar en la raíz. `PublicBaseUrl` es opcional para un CDN o dominio público HTTPS y `UsePublicReadAcl=true` reproduce la ACL pública empleada por Smart TPV Nova; el bucket debe admitirla.

Preferir `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY` y, para credenciales temporales, `AWS_SESSION_TOKEN`, o el rol IAM que suministre el entorno. Como compatibilidad con la nomenclatura anterior se admiten `AmazonS3:AwsAccesKey` y `AmazonS3:AwsSecretKey` en User Secrets. El usuario autorizó reutilizar la configuración de Smart TPV Nova para este proyecto; sus secretos deben permanecer en User Secrets o variables, sin colocarlos en `appsettings.json`, logs ni imágenes.

La cuenta requiere las operaciones autorizadas `s3:PutObject`, `s3:GetObject`, `s3:DeleteObject` y `s3:PutObjectAcl` para el esquema actual. La raíz compartida no identifica por sí sola a qué aplicación pertenece un objeto: las eliminaciones deben corresponder a referencias propias de `rentacar`. La lectura de las URL del catálogo debe estar permitida por el bucket o CDN existente; los permisos de la cuenta que sube un objeto no garantizan acceso anónimo. La aplicación no crea buckets ni cambia políticas de acceso público automáticamente.

El usuario solicitó una comprobación real de carga, lectura y eliminación de un objeto creado para esa comprobación. Su resultado efectivo se registra en [docs/verification.md](docs/verification.md); una comprobación anterior con archivos locales no representa una validación de S3.

## Servidor con Docker

La imagen se construye desde el código fuente y compila también Tailwind. El servidor requiere Docker Engine con Compose; no necesita instalar .NET ni Node.js para ejecutar la imagen.

1. Copiar `.env.example` a `.env`, fuera del control de versiones.
2. Completar `SQLSERVER_CONNECTION_STRING`, las variables de la primera cuenta administrativa y las credenciales S3. Configurar expresamente `PUBLIC_BASE_URL=https://renta.ksoftech.com` en el `.env` real; Compose lo transmite como `Seo__PublicBaseUrl`. La cadena SQL debe apuntar a `rentacar`. Los valores vacíos no crean una cuenta utilizable ni habilitan cargas a S3. Si un secreto contiene `$`, utilizar comillas simples en `.env` para conservar el valor literal.
3. Construir e iniciar desde la raíz:

   ```text
   docker compose up -d --build --force-recreate web
   ```

4. Comprobar [http://localhost:8080/health](http://localhost:8080/health), el catálogo y el acceso administrativo.
5. Revisar registros con `docker compose logs --tail=100 web`.
6. Después de crear la cuenta, retirar las credenciales de bootstrap del `.env` y recrear el servicio con `docker compose up -d --force-recreate web`.

Los defaults nuevos y `.env.example` no sustituyen un `.env` ni variables de entorno existentes. Si un despliegue conserva el origen anterior, corregir `PUBLIC_BASE_URL`, revisar overrides del entorno y recrear el servicio; `docker compose restart` no incorpora esos cambios. Si la imagen corregida ya está disponible y solo se actualiza el entorno, basta `docker compose up -d --force-recreate web`. Añadir solo `Seo__PublicBaseUrl` al `.env` no sustituye el mapeo de `PUBLIC_BASE_URL` definido en Compose.

Compose conserva las claves de protección en el volumen `lrentacar-data`; SQL Server y sus respaldos son externos al volumen y las fotografías y el logotipo se almacenan en S3. No utilizar `docker compose down --volumes` sobre claves que se deban conservar. La configuración predeterminada escucha en `127.0.0.1:8080` para utilizar un proxy HTTPS en el servidor. No publicar la administración por HTTP sin protección TLS.

Consultar [despliegue, persistencia y respaldos](docs/deployment.md) y [la activación SEO](docs/seo.md) antes de exponer el sitio. Comprobar en `https://renta.ksoftech.com` el certificado, el proxy y que los metadatos publicados usan el origen HTTPS configurado. Los comandos anteriores no acreditan el despliegue de esta corrección ni que WhatsApp ya genere la vista previa.

## Verificación

Compilar estilos y solución; comprobar por separado el flujo público, la administración, Rider y Docker. No crear archivos de pruebas automatizadas salvo solicitud expresa. Las capturas y una compilación local no prueban el despliegue del servidor.

Los resultados efectivos de build, navegador e imagen Docker se reportan en la entrega correspondiente; esta guía describe el procedimiento y no declara que un servidor de producción ya haya sido desplegado.

Las migraciones EF Core para SQL Server están versionadas y se aplican mediante `MigrateAsync` a `rentacar`. No utilizar `EnsureCreated`, eliminar la base ni borrar el SQLite anterior para resolver cambios de esquema. Las ejecuciones reales de migraciones se distinguen de la compilación en [docs/verification.md](docs/verification.md).
