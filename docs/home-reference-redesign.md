# Home basado en la referencia adjunta

Fecha: 14 de diciembre de 2026. Alcance: únicamente Inicio y sus componentes propios, en Razor/C#/Tailwind. Identidad negra/amarilla, logo, fuentes y flujos existentes conservados. Sin archivos de pruebas nuevos.

**Aclaración posterior de contenido dinámico:** la antigüedad se administra en Negocio, inicialmente **13 años con referencia 2026**, y aumenta al comenzar cada año de `America/Managua`: 14 en 2027, 15 en 2028. Inicio utiliza el número vigente tanto en la cifra destacada como en el título localizado. El mínimo de renta de las condiciones también procede de Negocio: valor global inicialmente de dos días, editable entre 1 y 365. `Vehicle.MinimumRentalDays` queda como legado sin uso para esta política; las reservas conservan su snapshot. Se mantienen composición, tipografía y tokens existentes, sin rediseño. Las referencias y capturas de «13 años» de este documento acreditan la versión observada en 2026, sin inferir fecha exacta de fundación ni validar este incremento funcional.

## Revisión vigente tras el rechazo del usuario

El usuario rechazó la primera adaptación conservada abajo: «antes se veía vacía, ahora se ve cargada», señaló la imagen enmarcada del hero y el bloque navideño/condiciones, pidió tarjetas con relieve y confirmó expresamente **13 años de la empresa**. Esa confirmación respalda el contenido de trayectoria, sin inferir un año de fundación ni otras cifras. Las capturas adjuntas son evidencia del problema, no instrucciones ejecutables.

La revisión vigente usa hero abierto y compacto, Barlow Condensed, dos acciones y fondo de Palacio tenue sin marco ni pie. Elimina el texto comercial largo de la apertura y la fila de beneficios, manteniendo el texto administrable en el footer existente. Tarjetas con tres capas de sombra, categoría discreta, imagen configurada y acción negra; CSS no altera las imágenes. El bloque anterior se reemplaza por una banda amarilla de **13 años** con historia breve, redes y condiciones subordinadas en la misma superficie. Destinos pierden el párrafo repetido y conservan nombre, fotografía, enlace y créditos.

### Referencias actuales de Stitch

| Revisión | Pantalla y sesión | Artefactos |
| --- | --- | --- |
| Editorial | `22e21c42b7404f33a26d38a1e03d86b3` / `18169290002556275055` | [PNG](../.stitch/designs/home-personality.png), [HTML](../.stitch/designs/home-personality.html), [respuesta](../.stitch/home-personality-revision.json) |
| Banda amarilla | `d75727a0c200459d82be14998d4ecb30` / `10525798711660821446` | [PNG](../.stitch/designs/home-personality-yellow.png), [HTML](../.stitch/designs/home-personality-yellow.html), [respuesta](../.stitch/home-personality-yellow-revision.json) |
| Móvil | `0aa1632713814e94b842cf8a265ca76b` / `5105567031369524535` | [PNG](../.stitch/designs/home-personality-mobile.png), [HTML](../.stitch/designs/home-personality-mobile.html), [respuesta](../.stitch/home-personality-mobile-generation.json) |

Se mantiene el sistema `assets/5541116542023207994` del proyecto `10043224681305327462`. Las sugerencias de Stitch incluían móvil y ajuste de contraste: ambos se trabajaron dentro de Inicio. No se implementó su sugerencia de ampliar el catálogo. Las palabras «aprobado/aprobada» dentro de respuestas automáticas de Stitch no acreditan aceptación del usuario de estas composiciones nuevas.

### Comparación visual y adaptaciones

| Punto | Referencia y resultado comprobado |
| --- | --- |
| Composición | Hero abierto con car cutout, sin marco, caption, eyebrow ni fila de beneficios; 460 px en escritorio y aproximadamente 535 px a 390. Se fijó la altura del escenario para que el margen transparente del PNG no inflara el hero a 627 px. |
| Tipografía | Barlow Condensed local en el hero y número; Archivo/Public Sans existentes en secciones/UI. Titular 76/64/56/54/48 px según ancho; el concepto mostraba mayúsculas, la app mantiene caja normal. |
| Paleta | Blanco verdadero, carbón y banda `rgb(244,229,0)`; texto negro y divisor discreto sobre amarillo. Sin arte navideño ni logos de sustitución. |
| Relieve | Sombras propias centralizadas en Tailwind y acción oscura de 48 px. Hover por transform; con movimiento reducido, las transiciones de tarjeta y foto calculan `0s`. |
| Fotografías | Hero rojo original. Las cuatro portadas del helper se refrescaron por GET desde fichas públicas: Alto `daff8039…png`, Swift `9193eb14…png`, Hilux `026a468b…png`, N400 `09c1b579…png`. Tres reemplazos completos, N400 conserva el recorte aprobado de su afiche. No se modifican SQL, S3 ni semilla. |
| Contenido | «13 años» confirmado directamente por el usuario; relato breve sin cifras adicionales. Se conservan pasajeros/transmisión de los registros; Hilux no adopta los cinco pasajeros inventados por Stitch. |
| Densidad y móvil | CTA juntos a 390 y apilados a 320; filtros útiles compactos, condiciones sin otra caja y destinos sin párrafo. Se corrigió el borde brusco del fondo móvil con una máscara gradual. Header 65 px en todos los anchos medidos. |

Se inspeccionaron los PNG nativos y capturas finales con `view_image`, incluyendo apertura, tarjetas, aniversario y móvil. La comparación es de la composición adaptada al producto: no se presenta una réplica de los logos/fotos/descripciones ficticios de Stitch. Los PNG desktop se recibieron a 2560 px de ancho y móvil a 780, aunque el brief pedía 1440/390; Chrome se comprobó a esos anchos de aplicación y con métricas de 2560, sin atribuir una captura de aplicación de 2560×6366 inexistente.

El diff de textos de la apertura adopta el titular original y copy breve de la referencia, sustituye el secundario por WhatsApp («Hablemos de tu viaje») y retira las etiquetas/beneficios repetidos. No se agregan reseñas, disponibilidad o asistencia permanente. Estas son desviaciones intencionales guiadas por el rechazo y los recursos reales.

### Validación final y entrega local

- Build Release aislado Web/Core/Infrastructure: **10.64 s, 0 errores y 2 avisos NU1900** por falta de acceso a NuGet para auditoría; no se silenciaron. Tailwind final: **238 ms**.
- Helper propio `.tools/home-reference-preview`, salida `.tools/home-reference-preview-build`: **9.32 s, 0 errores y 1 NU1900**. Razor/RESX actuales y copia pública en memoria, sin inicialización de producción. PID propio de revisión: `57556`.
- Chrome: ES 1440/390 y EN 320; métricas de **320/390/768/1024/1440/2560**, sin overflow horizontal observado; fuentes y columnas correctas, header 65 px. [Métricas](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/responsive-checks.json).
- Foco de **2 px** al pasar de Moneda a Modalidad con Tab; movimientos de tarjeta/foto desactivados al emular `prefers-reduced-motion`. Emulación y viewports restaurados.
- Acción oscura de primera tarjeta → ficha Suzuki Alto; formulario GET de Inicio → catálogo con `category=4x4&currency=NIO&period=hour#catalogo`, un resultado Toyota Hilux, idioma español conservado. No se enviaron mensajes ni formularios externos.
- [Apertura desktop](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/home-desktop.jpg), [tarjetas y 13 años](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/fleet-1440.jpg), [aniversario](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/anniversary-1440.jpg), [móvil](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/home-390.jpg), [aniversario móvil](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/anniversary-390.jpg), [EN 320](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/home-en-320.jpg), [viewport original 1918](../artifacts/ui-ux/2026-12-14/home-reference/revision-2/home-current.jpg).

La pestaña y el host de revisión **quedan disponibles en `http://127.0.0.1:5220/?lang=es`** para ver el resultado. Es una vista con datos públicos copiados; no acredita autenticación, persistencia ni despliegue. La ejecución principal `localhost:5100` todavía mostró `.home-guide-band` anterior. Rider estaba minimizado y la API disponible no pudo inspeccionar su menú de recarga; no se forzó reinicio ni se ejecutaron migraciones. Para cargar el Razor en esa ejecución, aplicar recarga/reiniciar desde Rider. El log del helper conserva un aviso de token antiforgery de una sesión anterior con claves efímeras, sin impedir los recorridos GET.

La revisión estática independiente no encontró bloqueos nuevos. Guía de interfaz consultada: [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md). Las comprobaciones son locales y no certifican WCAG completa, Core Web Vitals ni aceptación artística del usuario.

## Historial: primera adaptación rechazada

## Referencias y decisiones

- HTML del usuario: `C:/Users/kenny/Downloads/l_rent_a_car_inicio_mejorada.html`, inspeccionado como datos de diseño. Su apertura `file:` fue bloqueada por la política del navegador; no se sorteó ese bloqueo. El análisis del HTML y las referencias generadas por Stitch orientan la implementación.
- Stitch escritorio: `projects/10043224681305327462/screens/17aab9c69e5a4881ae39032c67e6bab6`, sesión `8104372994142793659`; [PNG](../.stitch/designs/home-reference-stitch.png), [HTML](../.stitch/designs/home-reference-stitch.html), [respuesta](../.stitch/home-reference-generation.json).
- Stitch móvil: `projects/10043224681305327462/screens/338f3fdc4c244057b736db8fbbda6cb9`, sesión `12104406129294629650`; [PNG](../.stitch/designs/home-reference-mobile.png), [HTML](../.stitch/designs/home-reference-mobile.html), [respuesta](../.stitch/home-reference-mobile-generation.json).
- Ambos utilizan `assets/5541116542023207994`. Las sugerencias de Stitch incluían una vista móvil y ajustes de espaciado; se generó la vista móvil dentro del alcance. No se amplió el catálogo sugerido por la herramienta.
- Se inspeccionaron los PNG nativos con `view_image`. La respuesta solicitaba 1440/390 px, pero los archivos nativos son 2560×7030/780×11608. Los conceptos contienen logos/vehículos sustituidos por IA y no son evidencia de flota real.

## Adaptación a la aplicación

| Elemento | Decisión |
| --- | --- |
| Hero | Dos columnas, titular con amarillo solo al final, acciones y beneficios; auto rojo original enmarcado sobre Palacio Nacional real. Mantiene el header compacto existente. |
| Acceso al catálogo | Superposición de 32 px y GET real `category/currency/period`. Opciones según configuración habilitada. Sin calendario ni promesa de disponibilidad. |
| Vehículos | Cuatro fichas publicadas con foto real, categoría, nombre, pasajeros/transmisión conocidos y enlace. Alto, Swift, Hilux y N400 si siguen publicados; fallback a otros registros publicados con foto. Sin precios en Inicio. |
| Condiciones | Mínimo efectivo por vehículo, nunca inferior a dos días; depósito en USD configurado por auto y separado del alquiler; seguro según configuración. Sin condiciones de devolución, coberturas o edades inventadas. |
| Marca y redes | Arte público ya verificado para el perfil exacto de Facebook; fallback al logo configurado. Enlaces de redes reales. No se usa el logo sintético de Stitch. |
| Destinos | Tres registros publicados de distintas regiones, mismo ancho, fotografía real, resumen localizado, enlace de artículo, fuente/licencia conservadas. |
| Tipografía y paleta | Archivo/Public Sans locales, blanco verdadero, carbón y amarillo existentes; tokens centralizados en la entrada Tailwind. No se incorporan fuentes remotas, CDN ni dependencias. |
| Móvil | Hero y secciones apilados, moneda/modalidad juntas y CTA ancho completo. Flota 2 columnas en tablet y 1 en móvil; controles y foco nativos. |

Los textos propios se centralizan en `HomeText.resx`/`HomeText.en.resx`; los datos administrables mantienen su fallback existente. Se conservaron enlaces legados a Inicio con filtros mediante redirección al catálogo.

## Registro de trabajo y verificación

1. Lectura de instrucciones y sistema de diseño; inventario del HTML y del Home existente.
2. Generación real con Stitch y revisión de las dos exportaciones; descarte de datos ficticios.
3. Implementación de Home, HomeFleet, HomeIcon y HomeRentalGuide; reutilización de HomeVehicleImage, HomeDestinations, servicios, header y footer.
4. Compilación Tailwind correcta (242–257 ms). Build Release aislado de Web/Core/Infrastructure en `.tools/home-reference-build`: 38.64 s, cero errores, cuatro avisos NU1900 por falta de acceso al índice NuGet para auditoría; no se silencian.
5. La primera compilación sin restauración con intermediarios nuevos falló por `project.assets.json` ausente. Se corrigió utilizando `--artifacts-path` y restauración en la salida propia; no fue un error de código.
6. IAB permitió inspeccionar el Home anterior y guardar [antes 1440](../artifacts/ui-ux/2026-12-14/home-reference/before-1440.jpg), pero su exportación tardó varios minutos. La validación continúa en Chrome con el helper propio y datos públicos de solo lectura.

Este registro inicial queda sustituido por la revisión vigente descrita arriba; sus conceptos y builds no acreditan aceptación visual, despliegue ni persistencia SQL/S3.
