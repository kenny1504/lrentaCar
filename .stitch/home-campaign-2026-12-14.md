# Inicio comercial con contenido real

Fecha de trabajo: 14 de diciembre de 2026, America/Managua.

El usuario rechazó el inicio institucional anterior por ser demasiado básico y reiteró la referencia https://ecrentacar.com/ni y el uso de redes configuradas en BD. Se conserva la identidad vigente y se sustituye la composición anterior; la separación de `/` y `/vehiculos` sigue vigente. La nueva composición está implementada y comprobada localmente, sin atribuir una nueva aprobación visual del usuario.

## Fuentes y límites de contenido

Las URL se obtuvieron del contacto público servido por la aplicación real en localhost:5100, que consume ICatalogService/SQL. No se consultaron clientes, credenciales ni cuentas publicitarias para redactar el contenido.

| Fuente real | Material verificado y utilizado |
| --- | --- |
| [Instagram](https://www.instagram.com/l.rent.a.car.nic/) | Bio pública: «Tu auto ideal te espera aquí», «Tu viaje, tu ritmo, Alquila y conduce con libertad» y «Asesoría personalizada». Se editó capitalización y puntuación sin añadir servicios. |
| [Facebook](https://www.facebook.com/lrentacarnicaragua) | Rentadora ubicada en Managua, Nicaragua; imagen pública actual de perfil con logotipo auténtico, gorro navideño y fondo de luces. |
| [TikTok](https://www.tiktok.com/@l.rent.a.car.nic) | Perfil público verificado; se conserva su enlace configurado. No se publican seguidores, años de trayectoria ni métricas variables. |
| [Sitio propio anterior](https://lrentacarni2023.web.app/) | Renta según presupuesto y viajes de placer y negocios. |
| Contenido público vigente de la aplicación | Categorías y fotografías de vehículos publicados; redes/WhatsApp/correo/oficina configurados; artículos y fotos publicados de Explorar. |

No se obtuvieron permalinks verificables de publicaciones individuales; la sección representa los perfiles reales, sin simular un feed, fechas, likes, promociones, testimonios ni disponibilidad. Los perfiles públicos se leyeron mediante HTTP sin sesión; los bloqueos/challenges de espejos no se eludieron. No se trasladaron seguros, sucursales, servicios interpaís ni condiciones de EC.

La imagen de Facebook se descargó sin editar sus bytes y se almacenó con ImageStorageService en el bucket configurado, nombre GUID propio: `https://biossoft-mereb-crm.s3.amazonaws.com/a16457f1dbf941d9a51a1c6abc5bfcb0.jpg`. 720 × 720, 37 484 bytes, SHA256 `04C04A073472ADCE96D709B7CC9B529CB5A52227CC569B52C5DBAA98A35F37CF`. GET público 200, bytes idénticos y metadata application=LRentACar confirmados. Journal idempotente `.tools/runtime/home-social-image.json`; no se cambió el logotipo configurado, SQL ni ningún objeto anterior. Se muestra este arte únicamente mientras esté configurado el Facebook exacto verificado; para otros perfiles se usa el logotipo del negocio.

## Referencia de Google Stitch

Edición real del proyecto `10043224681305327462`, sistema `assets/5541116542023207994`, sesión `18431032434008111697`, pantalla nueva `2a824d3e3fe94203acba320bb274937e`, «L Rent A Car — Inicio (Landing Comercial)».

- [PNG nativo](designs/home-campaign-stitch.png), 2560 × 7066.
- [HTML nativo](designs/home-campaign-stitch.html).
- [JPEG de inspección](designs/home-campaign-review.jpg), reducción del PNG solo para poder inspeccionarlo; original conservado.
- Exportados con download_file: HTML `projects/10043224681305327462/files/c268276a45854790a45a5586b6a35b89`, PNG `projects/10043224681305327462/files/42d71e2d9104407e9205fe10d090e6a2`.

Antes de codificar se definieron seis superficies: campaña hero; entrada por categoría; servicios editoriales asimétricos; spotlight social con arte real; destinos publicados; oficina/contacto. Se aplican Archivo/Public Sans, tokens existentes, controles de 44 px o más, encabezado 65 px y transición decorativa breve de 8 px. No se restaura la sombra negra larga rechazada. No se introducen fuentes, dependencias ni JavaScript.

## Implementación

`Home.razor` compone HomeServices, HomeSocialSpotlight y HomeDestinations. ICatalogService e IExploreService proporcionan datos públicos mediante sus contratos existentes, sin SQL en Razor; cada operación utiliza su propio contexto. La consulta conserva el retorno temprano de enlaces heredados con parámetros de catálogo. El formulario es GET nativo a `/vehiculos#catalogo`, con categorías que tienen vehículos publicados; no simula fechas ni disponibilidad.

Servicios usa fotografías existentes del catálogo únicamente como material ilustrativo, sin precios, fichas de inventario o promesas nuevas. HomeVehicleImage reutiliza el recorte ya validado para las URL originales exactas; reemplazos mantienen el encuadre completo. ArrowIcon centraliza el SVG repetido. La imagen social se presenta completa. Destinos toma hasta tres regiones con lugares publicados válidos, fotografía, título y enlaces actuales, conservando autor/fuente/licencia. Las versiones EN vienen de los datos de Explorar y los recursos existentes.

Los 25 textos nuevos de interfaz se agregaron a PublicText ES/EN. Tagline/descripción administrables existentes tienen prioridad; cuando no hay traducción registrada conservan su valor, con fallback localizado si están vacíos. Redes, oficina y categorías se actualizan desde sus servicios; no se escribieron datos comerciales.

## Comparación visual

Se inspeccionaron con view_image la referencia de Stitch y la captura completa real del resultado a 1440 px, además de la captura EN de 320 px. La fidelidad corresponde a la composición adaptada al sistema y a los recursos reales; no a reproducir recursos inventados por el generador.

| Punto | Referencia | Resultado y adaptación deliberada |
| --- | --- | --- |
| Apertura | Campaña oscura, mensaje social, vehículo grande y dos CTA | Composición conservada; auto/logotipo originales, Palacio oficial vigente y segunda línea amarilla dentro de la identidad. |
| Conversión | Selector de categoría y botón | GET real, categorías actuales, 50 px de alto mínimo observado en el botón; sin formulario de reserva ficticio. |
| Servicios | Panel grande y dos secundarios | Retícula asimétrica conservada. Hilux/Swift auténticos sustituyen el Toyota repetido y los huecos generados. Panel de asesoría amarillo para legibilidad y ritmo, sin claims añadidos. |
| Social | Arte de marca y accesos a perfiles | Foto auténtica de Facebook sustituye el logotipo inventado por Stitch; enlaces en filas accesibles, sin feed falso. |
| Destinos | Foto grande y dos pequeñas | Lugares y S3 de la BD actual, títulos/regiones reales y créditos visibles; no imágenes genéricas de Granada/León/Managua. |
| Tipografía y controles | Archivo/Public Sans y amarillo/negro | Fuentes locales, caja de oración, foco de 2 px y header de 65 px en todos los anchos revisados. |
| Footer | Cierre comercial | Se conserva el footer fotográfico y datos vigentes; el de Stitch era una simplificación con logotipo inventado. |
| Móvil | Apilado de superficies | Una columna, CTA que envuelven sin recorte, menús y categoría alcanzables a 390/320 px. |

Copy de apertura contrastado: «Tu auto ideal / te espera aquí.», «Alquila y conduce con libertad. Tu viaje, a tu ritmo.», «Explorar la flota», «Recibir asesoría». Coincide con el brief normalizado; navegación y WhatsApp usan sus textos vigentes ES/EN. Se omiten etiquetas promocionales adicionales inventadas por Stitch. No quedan discrepancias visuales pendientes respecto a estas adaptaciones documentadas.

## Verificación local

- Build final Web/Core/Infrastructure Release: **13.24 s, 0 errores y 0 advertencias**; Tailwind **290 ms**. Hubo un fallo anterior por espacio de disco que se resolvió retirando exclusivamente salidas temporales propias; no se silenció ningún diagnóstico. La salida de build aislada se retiró después de validar para recuperar espacio.
- Helper propio `.tools/home-campaign-preview`, Razor/Presentation/recursos reales, proveedores en memoria sin referencia al ensamblado Infrastructure ni inicializador productivo. Build final **9.24 s, 0/0**, puerto loopback 5217. Contacto y tres destinos/nueve fotos copiados por GET público de la app real; no nuevas consultas SQL ni escrituras en la QA. Tarifas/reservas del helper siguen siendo datos de memoria, no una validación productiva.
- IAB a **1440/390/320 px**, ES/EN: sin overflow observado; header **65 px**, hero desktop **510.11 px**, controles y reflow revisados. Menú móvil por Enter, foco de **2 px** y botón de entrada **50 px**. Preferencia reducida por CDP: scroll-behavior auto y hero sin animación; emulación retirada.
- Entrada SUV → catálogo con un resultado → ficha Chevrolet Tracker y enlace Reservar conservados. El primer clic del wrapper no produjo navegación observable; Enter en el título la completó y se comprobó el DOM de la ficha. No se guardaron reservas ni se abrieron WhatsApp/redes.
- Legado `/?category=4x4&currency=NIO&period=hour&sort=name&lang=en` redirigió al catálogo manteniendo todos los parámetros y fragmento; un Hilux. Idioma inglés persistió al volver a raíz sin lang. «View vehicles» se comprobó tras corregir la clave faltante hallada por la revisión independiente.
- Enlace de destino → artículo de Puerto Salvador Allende, título real comprobado tras terminar la navegación mejorada. Enlaces de redes y asesoría verificados por href, sin enviar mensajes.
- Capturas finales en Chrome porque IAB no permitió capturar esta página completa. El helper inicial usaba miniaturas de Commons de semilla que no cargaron en Chrome; se reemplazó solo su snapshot por las URL S3 publicadas de la BD. Antes de capturar se activó el lazy loading con navegación por teclado y se verificaron todas las imágenes de main cargadas.
- Captura completa de escritorio con CDP Page.captureScreenshot tras timeout del wrapper: **1425 × 3823**, viewport 1440 y scrollbar. Primera vista **1425 × 990**, móvil ES **375 × 812**, EN estrecho **305 × 763**, tamaños de captura reales del proveedor. A **2560 px** se verificaron columnas/header y ausencia de overflow; screenshot agotó 20 s, por lo que no se declara una captura nativa 2560 inexistente.
- Consola Chrome retuvo errores de negociación Blazor durante reinicios del host con claves efímeras; no se declara una sesión sin errores ni autenticación/circuitos productivos acreditados. Los recorridos SSR y la navegación comprobados funcionaron. No hay JavaScript nuevo en Home.
- Revisión independiente sin hallazgos pendientes; recursos presentes ES/EN, rutas, créditos, perfil verificado y concurrencia de contextos revisados. Reglas web-design-guidelines consultadas; git diff --check sin errores, con avisos CRLF de archivos ya existentes del checkout.

Evidencia: [completa](../artifacts/ui-ux/2026-12-14/home-campaign/home-1440.jpg), [apertura](../artifacts/ui-ux/2026-12-14/home-campaign/home-desktop.jpg), [móvil ES](../artifacts/ui-ux/2026-12-14/home-campaign/home-390.jpg), [EN 390](../artifacts/ui-ux/2026-12-14/home-campaign/home-en-390.jpg), [EN 320](../artifacts/ui-ux/2026-12-14/home-campaign/home-en-320.jpg).

Viewports restaurados, pestañas propias cerradas y host 5217 detenido. Sin archivos de pruebas nuevos, migraciones, cambios SQL, contratos de reserva, envíos o despliegue. Se subió únicamente el recurso social descrito; Rider existente se preserva y necesita reiniciar su ejecución para cargar la composición actual.
