# SEO e indexación pública

Base técnica del 17 de diciembre de 2026, con corrección del origen público el 22 de diciembre. El origen operativo actual es **`https://renta.ksoftech.com`**. El negocio había previsto **`https://lrentacar.com`** como dominio definitivo; no resolvió en la comprobación y no debe configurarse como origen hasta disponer de DNS y HTTPS operativos. La verificación externa posterior se registra a continuación; no acredita indexación en Google o Bing. No hay cambios de esquema ni migraciones SQL para este incremento.

## Verificación posterior en Coolify, Meta y WhatsApp — 22 de diciembre de 2026

Por solicitud del usuario se inspeccionó Coolify en su sesión existente, sin modificar variables ni reiniciar o desplegar la aplicación. El historial mostraba el commit `348f181` («Corrige origen HTTPS de metadatos SEO») con despliegue satisfactorio y el recurso en ejecución mediante Dockerfile. Los dominios raíz y `www` tenían redirección de HTTP a HTTPS. La variable pública examinada era `PUBLIC_BASE_URL=https://www.renta.ksoftech.com/`, disponible en runtime; al tratarse de un Dockerfile directo, no existe el mapeo de Compose y el nombre consumido por ASP.NET Core es `Seo__PublicBaseUrl`. El build vigente ya incluye el valor correcto en `appsettings.json`; las respuestas públicas confirmaron su origen efectivo `https://renta.ksoftech.com`. La variable genérica no debe confundirse con una comprobación de la configuración efectiva de .NET.

Nueve solicitudes anónimas comprobaron Inicio/Catálogo con identificadores de WhatsApp y Facebook y `Range`, las URL canónicas, el logo y `robots.txt`: todas devolvieron 200. Canonical y `og:url` coincidieron en HTTPS; `og:image` y `secure_url` apuntaron al mismo PNG válido de 1200 × 630 px y 208 953 bytes. HTML gzip, respuestas entre 0,18 y 0,91 s y metadatos dentro del head inicial; robots permitía acceso. Esta comprobación acredita que la corrección anterior ya está publicada.

Se solicitó **Recuperar nueva información** en el depurador oficial de Meta para Inicio y Catálogo. El lector real devolvió 200 y mostró ambas tarjetas con logo, título y descripción correspondientes. En WhatsApp Web, **Desactivar vistas previas de enlaces** estaba apagado; no se modificó. Los borradores temporales inicialmente mostraron solo el dominio, también con enlaces de comparación. Durante la revisión posterior se observó una tarjeta del catálogo con título y descripción completos en un mensaje existente de la conversación activa. El agente no envió mensajes ni reemplazó los borradores que el usuario estaba editando. No se atribuye una causa única al comportamiento inicial ni se afirma que las tarjetas históricas se actualicen automáticamente. Inicio quedó verificado con el lector real de Meta; la tarjeta del catálogo también se observó en WhatsApp.

## Vista previa al compartir Inicio y Catálogo — 22 de diciembre de 2026

El usuario autorizó identificar ambos enlaces con título, descripción y el logo real de L Rent A Car. Se reutiliza `SeoHead` y el renderizado SSR existente: las etiquetas HTML, Open Graph y Twitter están en el `<head>` inicial, sin depender de JavaScript. Los recursos ES/EN distinguen las páginas:

| Página | Título ES | Descripción ES |
| --- | --- | --- |
| `/` | L Rent A Car \| Renta de autos en Nicaragua | Renta de autos en Nicaragua con L Rent A Car. Conoce nuestra flota, consulta tarifas y condiciones y planifica tu próximo viaje. |
| `/vehiculos` | Catálogo de vehículos \| L Rent A Car | Explora el catálogo de vehículos de L Rent A Car en Nicaragua. Consulta fotos, características y tarifas para elegir el auto de tu próximo viaje. |

Los títulos EN son `L Rent A Car | Car rental in Nicaragua` y `Vehicle catalog | L Rent A Car`, con descripciones traducidas en `SeoText.en.resx`. El nombre utiliza la configuración del negocio. Se evita atribuir disponibilidad para fechas sin seleccionarlas.

Ambas páginas comparten `images/social-logo.png`: PNG opaco de 1200 × 630 px y 208 953 bytes, derivado del logotipo original completo y centrado sobre `#151515`, sin deformarlo ni modificar `images/logo.png`. La referencia mediante `Assets[...]` incorpora fingerprint; se declaran MIME, dimensiones y texto alternativo localizado. Si cambia la identidad del negocio, regenerar este derivado desde el arte aprobado. [Propiedades de imagen de Open Graph](https://ogp.me/#structured).

La primera adaptación utilizó `ShareOnCurrentOrigin` para resolver los enlaces sociales contra la petición. La inspección pública posterior, anterior a esta corrección, confirmó los títulos nuevos de Inicio y Catálogo, pero encontró canonical en `https://lrentacar.com` y `og:url` / `og:image` en **`http://renta.ksoftech.com`**, aunque el visitante entraba por HTTPS. El logo solicitado explícitamente por HTTPS respondió **200**. El navegador no resolvió `lrentacar.com`.

Una solicitud pública con el identificador de Meta y `Range` obtuvo **200**, **gzip**, **0,89 s** y aproximadamente **9,3 KB comprimidos**; las propiedades Open Graph aparecieron a unos **6 KB**, dentro de un head de unos **8 KB**. Esa muestra acredita acceso al HTML y descarta en esa respuesta la ausencia de metadatos, el exceso de tamaño del head y la falta de compresión. Confirma enlaces incoherentes, pero no demuestra una causa única de la vista previa ausente en WhatsApp ni el funcionamiento de su tarjeta final.

La implementación corregida retira `ShareOnCurrentOrigin` y utiliza un único origen HTTPS explícito, `Seo:PublicBaseUrl`, para canonical, `hreflang`, sitemap, `og:url` y las imágenes relativas. Con `https://renta.ksoftech.com`, los metadatos dejan de heredar el HTTP interno del proxy. La imagen HTTPS incluye también `og:image:secure_url`. Se conservan idioma, paginación y exclusión de filtros o seguimiento. Los encabezados reenviados y los proxies confiables siguen siendo necesarios para el funcionamiento general de la aplicación; no se habilita confianza global.

Validación local histórica de la primera adaptación, ahora retirada: Release **15,92 s, 0 errores/0 advertencias**, Tailwind **367 ms**; host existente con Razor real y datos en memoria **11,02 s, 0/0**, sin SQL/AWS. Doce solicitudes HTTP a las dos páginas en ES/EN con identificadores de WhatsApp, Facebook y navegador comprobaron metadatos en el `<head>` inicial, títulos únicos, descripción, imagen, dimensiones y equivalencia Open Graph/Twitter. Imagen versionada: **200, image/png**. Se comprobó la exclusión de filtros, el respeto al host de la petición y que Explorar conservaba su comportamiento; canonical anterior preservado. Navegador: ES/EN a 320/390/1440 px sin desbordamiento, títulos correctos y logo abierto e inspeccionado. Evidencia de esa versión: `artifacts/social-sharing/2026-12-22/metadata-verification.json`; no valida la corrección posterior del origen único.

Validación local de la corrección del origen único: Release final **5,08 s, 0 errores/0 advertencias**, Tailwind **373 ms**; compilación completa inicial **25,57 s, 0/0**. El helper existente se restauró desde la caché global local y compiló en **17,20 s, 0/0**. Doce solicitudes SSR a Inicio y Catálogo, ES/EN y tres identificadores de navegador/crawler incluidos WhatsApp y Facebook, con `Range`, se ejecutaron contra un backend HTTP y `Host: backend-container`: canonical y `og:url` usaron `https://renta.ksoftech.com`, la imagen HTTPS coincidió con `og:image:secure_url` y no aparecieron el dominio anterior ni URL HTTP en esos metadatos. Las propiedades aparecieron antes de los **3 129 caracteres**, los filtros quedaron fuera de la identidad y el logo local devolvió **200**. Explorar utilizó también el origen configurado. El navegador local confirmó las mismas URL HTTPS en ambas páginas. Evidencia: `artifacts/social-sharing/current-diagnosis/fixed-origin-verification.json`. El host propio se detuvo; estas comprobaciones no modificaron el servidor remoto.

La corrección del origen único requiere publicación y comprobación del HTML remoto con la configuración efectiva. No se enviaron mensajes durante esta revisión. La tarjeta final de WhatsApp/Facebook y sus cachés deben comprobarse después; el HTML y los recursos correctos no acreditan por sí solos una vista previa real. [Herramientas de comprobación de Meta](https://developers.facebook.com/documentation/sharing/webmasters).

## Páginas públicas y metadatos

Inicio, catálogo, contacto, guía Explorar, fichas de vehículos publicados y artículos publicados incorporan título, descripción, canonical, alternancias `hreflang`, Open Graph y Twitter en el HTML generado por el servidor. Los datos estructurados utilizan la información pública del negocio y del contenido; no añaden reseñas, puntuaciones, horarios, coberturas o disponibilidad inventados.

Contacto entrega sus metadatos y contenido sin esperar las redirecciones externas del mapa: únicamente el iframe se resuelve en un componente con streaming. Conserva el enlace directo al mapa y no introduce JavaScript propio ni otra dependencia. [Renderizado con streaming de ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/rendering?view=aspnetcore-10.0#streaming-rendering).

Cada idioma tiene una URL explícita con `?lang=es` o `?lang=en`, además de su canonical correspondiente. Las alternancias `es`, `en` y `x-default` relacionan las versiones; el fallback es español. `/ubicaciones` conserva su ruta y utiliza `/contacto` como canonical del contenido compartido. Los parámetros de retorno, fotografía y seguimiento no generan nuevas fichas canónicas. La paginación sin filtros del catálogo conserva `page` a partir de la segunda página. [Criterios de canonical de Google](https://developers.google.com/search/docs/crawling-indexing/consolidate-duplicate-urls) y [versiones localizadas](https://developers.google.com/search/docs/specialty/international/localized-versions).

`/sitemap.xml` se construye desde los servicios públicos actuales: inicio, catálogo y sus páginas, contacto, Explorar, vehículos publicados y artículos publicables. Incluye las versiones español e inglés y omite borradores, búsquedas, combinaciones de filtros, reservas y administración. Publicar o retirar una ficha se refleja al solicitar de nuevo el sitemap, sin editar un XML manual. Las fechas de modificación solo se incluyen cuando el contenido dispone de una fecha registrada. Las URL son absolutas y dependen del origen HTTPS configurado. [Guía oficial de sitemaps](https://developers.google.com/search/docs/crawling-indexing/sitemaps/build-sitemap).

Administración, autenticación, reserva, endpoints técnicos y errores no deben aparecer en los resultados. El encabezado `X-Robots-Tag` y los metadatos de las páginas correspondientes aplican `noindex`; la autenticación sigue siendo el control de acceso. En producción indexable, `robots.txt` permite rastrear para que el buscador pueda leer estas instrucciones y anuncia el sitemap. Bloquear una URL en robots por sí solo no garantiza retirarla del índice. [Comportamiento oficial de `noindex`](https://developers.google.com/search/docs/crawling-indexing/block-indexing).

## Configuración del servidor

La aplicación solo permite indexación si se cumplen **las tres condiciones**: entorno `Production`, origen público HTTPS válido y `Seo:IndexingEnabled=true`.

| Opción ASP.NET Core | Variable directa | Variable de `.env` para Compose | Valor inicial |
| --- | --- | --- | --- |
| `Seo:PublicBaseUrl` | `Seo__PublicBaseUrl` | `PUBLIC_BASE_URL` | `https://renta.ksoftech.com`, origen operativo actual. |
| `Seo:IndexingEnabled` | `Seo__IndexingEnabled` | `SEO_INDEXING_ENABLED` | `true`; usar `false` en staging. |
| `Seo:GoogleSiteVerification` | `Seo__GoogleSiteVerification` | `GOOGLE_SITE_VERIFICATION` | Vacío; opcional para verificación por meta. |
| `Seo:BingSiteVerification` | `Seo__BingSiteVerification` | `BING_SITE_VERIFICATION` | Vacío; opcional para verificación por meta. |

`PUBLIC_BASE_URL=https://renta.ksoftech.com` es el origen del sitio y no la URL de S3. Debe utilizar HTTPS y no incluir credenciales, ruta, parámetros ni fragmentos; no se admite loopback. Un valor no vacío inválido provoca un error de configuración.

En Compose, actualizar expresamente el `.env` real:

```dotenv
PUBLIC_BASE_URL=https://renta.ksoftech.com
```

Compose transmite esa variable como `Seo__PublicBaseUrl` al contenedor. Añadir solamente `Seo__PublicBaseUrl` al `.env` no sustituye ese mapeo. Para ejecutar ASP.NET Core directamente, sin Compose, suministrar `Seo__PublicBaseUrl=https://renta.ksoftech.com` al proceso.

Los nuevos defaults de `appsettings.json`, Compose y `.env.example` **no sustituyen overrides existentes**. Revisar el `.env` privado y las variables del entorno que puedan prevalecer, retirar o corregir cualquier origen anterior y recrear el servicio. Cambiar `.env.example` no modifica el `.env` real; `docker compose restart` tampoco incorpora una configuración nueva. Con el código actualizado, aplicar desde la raíz:

```text
docker compose config --quiet
docker compose up -d --build --force-recreate web
```

Si la imagen corregida ya está disponible y solo cambia el entorno, basta `docker compose up -d --force-recreate web`. Los comandos describen la operación pendiente; no acreditan su ejecución ni el despliegue de esta corrección.

Si falta el dominio, el entorno no es Production o el interruptor está deshabilitado, `/robots.txt` devuelve `Disallow: /`, las respuestas llevan `X-Robots-Tag: noindex, nofollow` y `/sitemap.xml` responde 404. Este es el estado esperado en desarrollo. En staging, configurar expresamente `SEO_INDEXING_ENABLED=false`, incluso si la imagen conserva el entorno Production.

En el servidor real, completar estas variables en el `.env` excluido de Git y recrear el servicio conforme a [despliegue y proxy](deployment.md). Mantener DNS y certificado válidos para `renta.ksoftech.com` y comprobar la redirección de HTTP a HTTPS. El canonical no configura redirecciones ni provisiona el dominio. Verificar que el proxy conserva el host y el esquema original únicamente desde las direcciones confiables configuradas. Migrar al dominio definitivo previsto `lrentacar.com` solo cuando estén operativos su DNS y HTTPS, actualizando entonces el origen único y sus redirecciones.

## Google Search Console

1. Abrir [Google Search Console](https://search.google.com/search-console) con la cuenta propietaria. Si se dispone del control DNS necesario, añadir el dominio actual como propiedad **Dominio**, copiar el registro de verificación que indique Google y completar **Verificar**; este método no utiliza el token meta de la aplicación.
2. Como alternativa, añadir una propiedad **Prefijo de URL** con `https://renta.ksoftech.com/`. Elegir **Etiqueta HTML**, copiar únicamente el valor de `content` del meta `google-site-verification` a `GOOGLE_SITE_VERIFICATION`, recrear el servicio y comprobar su presencia en el código fuente de Inicio antes de pulsar **Verificar**. Conservar el token mientras se utilice ese método. [Métodos y requisitos de verificación](https://support.google.com/webmasters/answer/9008080?hl=es).
3. En **Sitemaps**, enviar [https://renta.ksoftech.com/sitemap.xml](https://renta.ksoftech.com/sitemap.xml); comprobar que el informe la procesa sin errores. Inspeccionar Inicio y una ficha o artículo mediante **Inspección de URLs**, ejecutar la prueba de URL publicada y solicitar indexación cuando la prueba sea correcta. Revisar ambas versiones de idioma y el canonical que Google selecciona. [Envío de sitemaps](https://developers.google.com/search/docs/crawling-indexing/sitemaps/build-sitemap).
4. Revisar después el informe de indexación para resolver exclusiones inesperadas, 404 o bloqueos. La solicitud y el sitemap ayudan al descubrimiento; Google determina cuándo rastrear, qué indexar y en qué posición mostrarlo. No existe una garantía de inclusión o posición. [Preguntas oficiales de rastreo e indexación](https://developers.google.com/search/help/crawling-index-faq).

## Bing Webmaster Tools

1. Abrir [Bing Webmaster Tools](https://www.bing.com/webmasters/). Importar la propiedad ya verificada en Search Console si la cuenta dispone de esa opción, o añadir `https://renta.ksoftech.com/` manualmente y seguir el método de verificación ofrecido.
2. Si se elige la etiqueta meta, copiar solo el valor `content` de `msvalidate.01` a `BING_SITE_VERIFICATION`, recrear el servicio y comprobarlo en el HTML de Inicio; después completar **Verify**. Si se elige DNS, aplicar el registro exacto indicado por Bing en el proveedor DNS. [Alta y verificación oficial](https://www.bing.com/webmasters/help/add-and-verify-site-12184f8b).
3. En **Sitemaps**, enviar [https://renta.ksoftech.com/sitemap.xml](https://renta.ksoftech.com/sitemap.xml) y comprobar el resultado del procesamiento. La importación desde Search Console puede traer sitemaps existentes; revisar los importados antes de repetir el envío. [Ayuda oficial de sitemaps de Bing](https://www.bing.com/webmasters/help/sitemaps-3b5cf6ed).

## Comprobación posterior al despliegue

Comprobar desde Internet, sin sesión administrativa, que `/robots.txt` permite rastreo y anuncia el sitemap correcto; que `/sitemap.xml` devuelve HTTP 200 y XML; y que todas sus URL usan el origen HTTPS configurado, actualmente `https://renta.ksoftech.com`. Abrir Inicio, contacto, una segunda página del catálogo, una ficha y un artículo en español e inglés, verificando título, descripción, canonical, alternancias y datos estructurados en el HTML inicial. En Inicio y Catálogo, comprobar además que `og:url`, canonical, `og:image` y `og:image:secure_url` usan ese mismo origen HTTPS y que la imagen devuelve 200 con el MIME correcto. Los slugs inexistentes deben devolver 404 y las rutas privadas conservar `noindex`.

Comprobar también recursos, imágenes, enlaces, navegación móvil y el funcionamiento de los filtros; una compilación no demuestra accesibilidad desde Internet, rendimiento real ni indexación. Los resultados ejecutados deben quedar registrados por separado en [verificación](verification.md). Registrar allí el dominio comprobado, las respuestas HTTP y el estado de Search Console/Bing sin incluir credenciales ni datos de clientes.

Antes de afirmar que está indexado, consultar los informes de las cuentas verificadas. El código puede dejar el sitio preparado para rastreo; la publicación real y las decisiones del buscador son etapas separadas.
