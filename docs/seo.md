# SEO e indexación pública

Preparación técnica del 17 de diciembre de 2026. El negocio confirmó **`https://lrentacar.com`** como origen público. Esta guía describe la configuración y la comprobación posterior a la publicación; no acredita un despliegue ni que Google o Bing ya hayan indexado el sitio. Comprobar por separado DNS, certificado, proxy y publicación efectiva del código. No hay cambios de esquema ni migraciones SQL para este incremento.

## Vista previa al compartir Inicio y Catálogo — 22 de diciembre de 2026

El usuario autorizó identificar ambos enlaces con título, descripción y el logo real de L Rent A Car. Se reutiliza `SeoHead` y el renderizado SSR existente: las etiquetas HTML, Open Graph y Twitter están en el `<head>` inicial, sin depender de JavaScript. Los recursos ES/EN distinguen las páginas:

| Página | Título ES | Descripción ES |
| --- | --- | --- |
| `/` | L Rent A Car \| Renta de autos en Nicaragua | Renta de autos en Nicaragua con L Rent A Car. Conoce nuestra flota, consulta tarifas y condiciones y planifica tu próximo viaje. |
| `/vehiculos` | Catálogo de vehículos \| L Rent A Car | Explora el catálogo de vehículos de L Rent A Car en Nicaragua. Consulta fotos, características y tarifas para elegir el auto de tu próximo viaje. |

Los títulos EN son `L Rent A Car | Car rental in Nicaragua` y `Vehicle catalog | L Rent A Car`, con descripciones traducidas en `SeoText.en.resx`. El nombre utiliza la configuración del negocio. Se evita atribuir disponibilidad para fechas sin seleccionarlas.

Ambas páginas comparten `images/social-logo.png`: PNG opaco de 1200 × 630 px y 208 953 bytes, derivado del logotipo original completo y centrado sobre `#151515`, sin deformarlo ni modificar `images/logo.png`. La referencia mediante `Assets[...]` incorpora fingerprint; se declaran MIME, dimensiones y texto alternativo localizado. Si cambia la identidad del negocio, regenerar este derivado desde el arte aprobado. [Propiedades de imagen de Open Graph](https://ogp.me/#structured).

La inspección del sitio publicado `https://renta.ksoftech.com` encontró `og:url` en `https://lrentacar.com` para ambas páginas, y el logo del catálogo también dependía de ese dominio. El navegador no resolvió `lrentacar.com` en la comprobación. Inicio y Catálogo activan `ShareOnCurrentOrigin`: únicamente su `og:url` y la imagen social se resuelven sobre el origen actual, manteniendo idioma y página, sin filtros ni seguimiento. Así, compartir `renta.ksoftech.com` no requiere resolver el dominio definitivo para obtener estos datos. El proxy debe conservar correctamente el host y esquema HTTPS mediante la configuración existente de proxies confiables.

El canonical, `hreflang`, sitemap, indexación y metadatos de otras páginas conservan su configuración anterior. La decisión histórica sobre `Seo:PublicBaseUrl` permanece separada: esta corrección social no configura DNS ni acredita que ese dominio esté operativo.

Validación local: Release **15,92 s, 0 errores/0 advertencias**, Tailwind **367 ms**; host existente con Razor real y datos en memoria **11,02 s, 0/0**, sin SQL/AWS. Doce solicitudes HTTP a las dos páginas en ES/EN con identificadores de WhatsApp, Facebook y navegador comprobaron metadatos en el `<head>` inicial, títulos únicos, descripción, imagen, dimensiones y equivalencia Open Graph/Twitter. Imagen versionada: **200, image/png**. Se comprobó la exclusión de filtros, el respeto al host actual y que Explorar conserva su comportamiento; canonical anterior preservado. Navegador: ES/EN a 320/390/1440 px sin desbordamiento, títulos correctos y logo abierto e inspeccionado. Evidencia local: `artifacts/social-sharing/2026-12-22/metadata-verification.json`.

No se publicaron cambios ni se enviaron mensajes. La tarjeta final de WhatsApp/Facebook y sus cachés requieren comprobación después de publicar; estas pruebas acreditan el HTML y los recursos locales, no una vista previa real en esos servicios. [Herramientas de comprobación de Meta](https://developers.facebook.com/documentation/sharing/webmasters).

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
| `Seo:PublicBaseUrl` | `Seo__PublicBaseUrl` | `PUBLIC_BASE_URL` | `https://lrentacar.com`, confirmado por el negocio. |
| `Seo:IndexingEnabled` | `Seo__IndexingEnabled` | `SEO_INDEXING_ENABLED` | `true`; usar `false` en staging. |
| `Seo:GoogleSiteVerification` | `Seo__GoogleSiteVerification` | `GOOGLE_SITE_VERIFICATION` | Vacío; opcional para verificación por meta. |
| `Seo:BingSiteVerification` | `Seo__BingSiteVerification` | `BING_SITE_VERIFICATION` | Vacío; opcional para verificación por meta. |

`PUBLIC_BASE_URL=https://lrentacar.com` es el origen del sitio y no la URL de S3. Debe utilizar HTTPS y no incluir credenciales, ruta, parámetros ni fragmentos; no se admite loopback. Un valor no vacío inválido provoca un error de configuración.

Si falta el dominio, el entorno no es Production o el interruptor está deshabilitado, `/robots.txt` devuelve `Disallow: /`, las respuestas llevan `X-Robots-Tag: noindex, nofollow` y `/sitemap.xml` responde 404. Este es el estado esperado en desarrollo. En staging, configurar expresamente `SEO_INDEXING_ENABLED=false`, incluso si la imagen conserva el entorno Production.

En el servidor real, completar estas variables en el `.env` excluido de Git y recrear el servicio conforme a [despliegue y proxy](deployment.md). Configurar DNS, certificado válido y redirecciones permanentes desde HTTP y la variante `www` hacia `https://lrentacar.com`. El canonical no configura por sí mismo estas redirecciones ni provisiona el dominio. Verificar que el proxy conserva el host y el esquema original únicamente desde las direcciones confiables configuradas.

## Google Search Console

1. Abrir [Google Search Console](https://search.google.com/search-console) con la cuenta propietaria y añadir `lrentacar.com` como propiedad **Dominio**. Copiar al proveedor DNS el registro de verificación que indique Google y completar **Verificar**; este método no utiliza el token meta de la aplicación.
2. Como alternativa, añadir una propiedad **Prefijo de URL** con `https://lrentacar.com/`. Elegir **Etiqueta HTML**, copiar únicamente el valor de `content` del meta `google-site-verification` a `GOOGLE_SITE_VERIFICATION`, recrear el servicio y comprobar su presencia en el código fuente de Inicio antes de pulsar **Verificar**. Conservar el token mientras se utilice ese método. [Métodos y requisitos de verificación](https://support.google.com/webmasters/answer/9008080?hl=es).
3. En **Sitemaps**, enviar [https://lrentacar.com/sitemap.xml](https://lrentacar.com/sitemap.xml); comprobar que el informe la procesa sin errores. Inspeccionar Inicio y una ficha o artículo mediante **Inspección de URLs**, ejecutar la prueba de URL publicada y solicitar indexación cuando la prueba sea correcta. Revisar ambas versiones de idioma y el canonical que Google selecciona. [Envío de sitemaps](https://developers.google.com/search/docs/crawling-indexing/sitemaps/build-sitemap).
4. Revisar después el informe de indexación para resolver exclusiones inesperadas, 404 o bloqueos. La solicitud y el sitemap ayudan al descubrimiento; Google determina cuándo rastrear, qué indexar y en qué posición mostrarlo. No existe una garantía de inclusión o posición. [Preguntas oficiales de rastreo e indexación](https://developers.google.com/search/help/crawling-index-faq).

## Bing Webmaster Tools

1. Abrir [Bing Webmaster Tools](https://www.bing.com/webmasters/). Importar la propiedad ya verificada en Search Console si la cuenta dispone de esa opción, o añadir `https://lrentacar.com/` manualmente y seguir el método de verificación ofrecido.
2. Si se elige la etiqueta meta, copiar solo el valor `content` de `msvalidate.01` a `BING_SITE_VERIFICATION`, recrear el servicio y comprobarlo en el HTML de Inicio; después completar **Verify**. Si se elige DNS, aplicar el registro exacto indicado por Bing en el proveedor DNS. [Alta y verificación oficial](https://www.bing.com/webmasters/help/add-and-verify-site-12184f8b).
3. En **Sitemaps**, enviar [https://lrentacar.com/sitemap.xml](https://lrentacar.com/sitemap.xml) y comprobar el resultado del procesamiento. La importación desde Search Console puede traer sitemaps existentes; revisar los importados antes de repetir el envío. [Ayuda oficial de sitemaps de Bing](https://www.bing.com/webmasters/help/sitemaps-3b5cf6ed).

## Comprobación posterior al despliegue

Comprobar desde Internet, sin sesión administrativa, que `/robots.txt` permite rastreo y anuncia el sitemap correcto; que `/sitemap.xml` devuelve HTTP 200 y XML; y que todas sus URL usan el host HTTPS elegido. Abrir Inicio, contacto, una segunda página del catálogo, una ficha y un artículo en español e inglés, verificando título, descripción, canonical, alternancias y datos estructurados en el HTML inicial. Los slugs inexistentes deben devolver 404 y las rutas privadas conservar `noindex`.

Comprobar también recursos, imágenes, enlaces, navegación móvil y el funcionamiento de los filtros; una compilación no demuestra accesibilidad desde Internet, rendimiento real ni indexación. Los resultados ejecutados deben quedar registrados por separado en [verificación](verification.md). Registrar allí el dominio comprobado, las respuestas HTTP y el estado de Search Console/Bing sin incluir credenciales ni datos de clientes.

Antes de afirmar que está indexado, consultar los informes de las cuentas verificadas. El código puede dejar el sitio preparado para rastreo; la publicación real y las decisiones del buscador son etapas separadas.
