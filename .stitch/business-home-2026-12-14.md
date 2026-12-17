# Inicio institucional separado de flota

Solicitud del 14 de diciembre de 2026, America/Managua: inicio que presente el negocio, inspirado en https://ecrentacar.com/ni; Flota/Catálogo abre el catálogo existente. La identidad ya estaba aprobada; este incremento no reabre la elección artística ni añade servicios comerciales.

## Procedencia y estructura

- Proyecto Stitch `10043224681305327462`, sistema `assets/5541116542023207994`.
- Sesión `5900234732166255487`, pantalla `2c4ba185e3034891af85b817b7f70f91`.
- HTML: `designs/business-home-stitch.html`.
- PNG: `designs/business-home-stitch.png`, exportación nativa 2560 × 4852; descargado con `download_file`.
- Recursos remotos: HTML `projects/10043224681305327462/files/516ea715303a4588b729d1b2558014bd`; PNG `projects/10043224681305327462/files/e73f6ded5560450e880087ab2877e396`.
- Herramienta de diseño principal: Google Stitch. La adaptación respeta la prioridad expresa del proyecto sobre los defaults de Image Gen de frontend-app-builder.

Inventario antes de implementar: encabezado existente con Inicio activo; hero oscuro, título «Nicaragua, a tu ritmo.», párrafo de presentación, «Explorar la flota» y «Conócenos»; sección #nosotros en dos columnas con descripción y fotografía de Granada; proceso en tres columnas con nota de disponibilidad y CTA; footer existente. No buscador, tarjetas, precios ni paginación en `/`. Archivo/Public Sans y tokens existentes, sin nuevos colores, dependencias, JavaScript ni fotografías.

## Adaptaciones deliberadas a las reglas vigentes

Stitch inventó un logotipo, sustituyó fotografías e incluyó «Flota verificada». Ninguno se implementa. Se usan logotipo, hero-car.png, Palacio Nacional y Granada auténticos ya presentes en el checkout. El halo permanece gris según la instrucción posterior; el amarillo de Stitch no prevalece. Se conserva el fondo fotográfico y contenido configurado del footer. La navegación dice Catálogo, como antes; Inicio se agrega en escritorio/móvil sin aumentar el encabezado. La escala se adapta al contenedor existente de 1280 px y a una apertura útil, sin copiar los grandes espacios vacíos del raster.

Los textos de interfaz nuevos están en ambos recursos .resx. La descripción/tagline administrables existentes conservan su valor cuando no tienen traducción; hay fallback ES/EN para valores vacíos. No se añaden campos comerciales nuevos ni se inventan traducciones de registros del negocio.

## Implementación y verificación

- `Home.razor` solo `/`; `Catalog.razor` solo `/vehiculos`. Código de filtros, tarifas y paginación comparado y preservado salvo retirar IsHome y renombrar la propiedad DI para evitar colisión con la clase Catalog.
- Query heredada `/?category=suv&currency=NIO&period=hour&sort=name&lang=en` redirigió realmente a `/vehiculos` con la misma query y `#catalogo`; un resultado Chevrolet Tracker, inglés conservado.
- Solución Release: 19.83 s, 0 errores/0 advertencias. Tailwind: 201 ms.
- Helper existente `.tools/i18n-preview`, Razor/recursos reales, datos de semilla y servicios solo en memoria, sin SQL/AWS ni entry point productivo. Build 8.76 s, 0 errores, NU1900 por consulta de auditoría NuGet sin conectividad. Host temporal propio en 5215, cerrado al terminar.
- Navegador integrado (IAB), capturas JPEG mediante screenshot: 1440 × 1000, 390 × 844 y 320 × 800; ES/EN, sin overflow observado. Encabezado 65 px; hero desktop 497.83 px y móvil ES 478 px. A 2560 × 1440 se verificaron layout/encabezados sin overflow; screenshot falló en la herramienta, por lo que la comparación visual se realiza a 1440 px y no se declara captura nativa 2560.
- Teclado: Conócenos por Enter desplaza a #nosotros; menú móvil abre por Enter, foco 2 px, Catálogo navega. Selector ES/EN comprobado por teclado; cookie mantiene inglés al navegar a raíz sin lang. Se repitió apertura del selector tras hidratarse el componente: primer intento inmediato no dejó el menú abierto; después funcionó sin cambiar código.
- Inicio→catálogo→ficha; paginación 6 + 3; filtro SUV con un resultado; ficha con enlace Reservar al recorrido existente. No se guardó solicitud ni se abrió WhatsApp.
- Movimiento reducido por emulación CDP: media query activa, scroll-behavior auto y hero sin animación. Emulación retirada, viewport restaurado y pestaña propia cerrada. Sin errores de consola en la consulta final.
- Revisión independiente de fuentes: 21 textos PublicText.Get de Home presentes en ambos recursos, rutas únicas, imágenes con dimensiones/alt, jerarquía h1/h2/h3, iconos decorativos ocultos y enlaces nativos. Reglas web-design-guidelines consultadas desde su fuente vigente. `git diff --check` sin errores, avisos de normalización CRLF del checkout.

## Contraste visual de referencia y resultado

La referencia nativa y las capturas de implementación se inspeccionan con view_image. La fidelidad se refiere a la composición adaptada y al sistema vigente, no a una réplica de recursos ficticios o del espaciado excesivo de Stitch.

| Punto | Referencia | Resultado y decisión |
| --- | --- | --- |
| Composición | Hero → negocio → tres pasos → footer | Orden conservado, catálogo separado. |
| Textos | Título, dos CTA, presentación y proceso | Copy nuevo conservado y localizado; configuración comercial real tiene precedencia. Sin nuevas etiquetas sobre el título. |
| Tipografía | Archivo y Public Sans | Fuentes locales existentes; escala 44 px en hero desktop y 30 px móvil, lectura natural. |
| Paleta y transición | Negro/amarillo/blanco y difuminado | Tokens existentes y halo gris vigente; sin amarillo sobre blanco ni nuevos degradados. |
| Imágenes | Ciudad, auto rojo y Granada | Recursos reales de la app, hero sin marco inventado, imagen de destino 3:2 y leyenda. |
| Contenedores | Presentación abierta y pasos con divisores | Sin tarjetas anidadas, CTA de 44 px o más y espaciado adaptado al sitio. |
| Responsive | Apilado móvil | Una columna en presentación/pasos; acciones envuelven sin recorte a 320 px, menú/idioma alcanzables. |

Comparación del texto visible de apertura: título y CTA coinciden; adaptación documentada Catálogo frente a Flota en nav, WhatsApp con su texto ya establecido y descripción configurable con fallback. Se descartaron logo/claims/fotos inventados. No quedaron discrepancias visuales pendientes respecto a esta adaptación.

Capturas en `artifacts/ui-ux/2026-12-14/business-home/`: `home-desktop.jpg`, `home-1440.jpg`, `home-390.jpg`, `home-en-390.jpg`, `home-en-320.jpg`, `home-en-1440.jpg`, `catalog-1440.jpg`. Las capturas completas del helper contienen ubicaciones/WhatsApp simulados y no constituyen datos comerciales de producción. Para la entrega se muestra la apertura real renderizada.

No se crean archivos de pruebas ni se ejecutan migraciones, escrituras SQL/S3, mensajes externos, pagos o despliegue. El proceso existente de Rider se preserva; necesita reiniciarse para cargar el Razor actual.
