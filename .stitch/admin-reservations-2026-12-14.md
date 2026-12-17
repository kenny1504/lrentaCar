# Consulta administrativa de reservas

Fecha: 14 de diciembre de 2026, America/Managua.

El usuario pidió una opción administrativa para ver las solicitudes de reserva/cotización guardadas. Alcance: listado autenticado con búsqueda y paginación, detalle de solo lectura del registro y sus snapshots. No se incorporan edición, anulaciones, pagos, envío de mensajes ni disponibilidad garantizada.

## Procedencia Stitch

Se comprobó en vivo `list_design_systems` del proyecto `10043224681305327462` y se reutilizó el sistema aprobado `assets/5541116542023207994`. Las dos llamadas reales a `generate_screen_from_text` emplearon exclusivamente datos sintéticos de ejemplo; no se enviaron datos de cliente, teléfonos reales, captura privada ni secretos.

| Pantalla | Recurso | Sesión | Archivos nativos |
| --- | --- | --- | --- |
| Reservas, escritorio | `40d6051dba264ed18e8734c01ef748cf` | `10357372301362605142` | `designs/admin-reservations-list.html`, `.png`, `-result.json` |
| Detalle de reserva, móvil | `ad85111f1d4a438486666520ce296b3f` | `15924421308259563154` | `designs/admin-reservations-detail.html`, `.png`, `-result.json` |

HTML y PNG se descargaron con `download_file`, sin acceder a URLs privadas de descarga por HTTP. Ambas imágenes se inspeccionaron con `view_image` antes de escribir markup: listado 2560 × 2048 y detalle 780 × 2614 (referencia móvil de 390 CSS px a 2×). Son conceptos nativos; no acreditan autenticación, SQL ni apariencia de la implementación final.

Stitch describió una tabla compacta con búsqueda única, acciones Ver detalle y paginación; el detalle usa encabezado de registro y pares etiqueta/valor con divisores, depósito separado del alquiler y seguro según el snapshot. Sugirió versiones complementarias y ajustes de espaciado: las adaptaciones responsive necesarias se extienden dentro del sistema vigente.

## Inventario y normalizaciones

- Se conserva `AdminLayout` y el logotipo original. Se descarta el logo 'L' y el icono de vehículo que Stitch inventó para la marca.
- La navegación incorpora Reservas con icono de calendario consistente con `AdminIcon`. El estado activo amarillo permanece en el componente existente.
- Se preservan los tokens `surface`, `soft`, `line`, `muted`, `ink`, `brand`, fuentes locales y escala del panel. No se copian los grises azulados, fuentes remotas, CDN Tailwind ni iconos por fuente de la exportación.
- Escritorio presenta tabla; bajo 1280 px, tarjetas compactas para evitar una tabla demasiado estrecha junto al sidebar. El detalle pasa de una columna a dos en escritorio, manteniendo los mismos grupos de datos.
- Campos opcionales vacíos se muestran como Sin especificar; el listado usa Nombre no indicado sin guardar esa etiqueta como dato. WhatsApp se muestra como texto de contacto, sin acciones de envío.
- Se añaden español e inglés con recursos propios `ReservationAdminText(.en).resx`, conservando los datos del negocio, números e identificadores. Buscador, paginación y retorno preservan búsqueda, página e idioma en la URL.
- Fechas de renta son fechas de calendario. La fecha técnica de creación UTC se presenta explícitamente en hora de Managua.
- Total, tarifa y unidades corresponden al snapshot; depósito siempre en USD y separado. Seguro y depósito ausentes en registros históricos no se completan desde la configuración vigente.
- Listado y detalle llevan `[Authorize]`, `AdminLayout` e interactividad localizada; los servicios administran la lectura de persistencia, sin acceso SQL desde Razor.

## Validación de la consulta administrativa

Se cerró el pendiente original de aplicación. Solución Release **14.01 s, 0 errores/0 advertencias**, Tailwind **522 ms**. Paridad de los 69 recursos ES/EN y ausencia de claves duplicadas comprobadas; directrices vigentes de Web Interface Guidelines obtenidas antes de revisar.

La QA de navegador usó Razor y recursos reales con **27 registros sintéticos en memoria**: paginación **25 + 2**, búsquedas, detalle, retorno con búsqueda/página/idioma, datos del cliente omitidos, inexistente **404** y acceso anónimo **401** en el helper. Revisados **1440, 390 y 320 px**, sin overflow observado, foco de **2 px**, menú mediante Enter y movimiento reducido sin animación. La sesión visual del helper no representa clientes reales ni una autenticación del operador contra SQL.

La comprobación independiente del servicio real encontró `LR-000005` en `rentacar`; verificó búsqueda por número, WhatsApp y vehículo, paginación y snapshots. El recuento fue **una reserva antes y después**, y la consulta de migraciones devolvió **ninguna pendiente**. El Web real temporal en **5234** redirigió el acceso anónimo al login (**302**) con `Cache-Control: no-store`; fue detenido al finalizar. Estas comprobaciones son de lectura; no se guardaron, editaron ni eliminaron reservas, ni se enviaron mensajes.

Evidencia final de aplicación: [listado a 1440 px](../artifacts/ui-ux/2026-12-14/admin-reservations-final-1440.jpg) y [detalle a 390 px](../artifacts/ui-ux/2026-12-14/admin-reservation-detail-final-390.jpg). Ambas capturas se inspeccionaron con `view_image` junto a los dos PNG nativos de Stitch. El raster nativo de escritorio es de 2560 px y la referencia móvil de 780 px equivale a 390 CSS px a 2×; la comparación de producto usa los viewports efectivos anteriores, sin atribuir una captura de implementación a 2560 px no realizada.

## Ledger de fidelidad

| Punto | Evidencia conceptual y real | Resultado o normalización deliberada |
| --- | --- | --- |
| Composición | Listado nativo y captura final 1440: navegación lateral, título, buscador, tabla, footer de paginación. | Se conserva el orden y el modelo operativo; se adapta al sidebar real de 240 px y a la escala del panel existente. |
| Copy y acciones | Título Reservas, descripción, etiqueta Buscar reservas, Buscar y Ver detalle están en concepto y aplicación. | Sin métricas ni acciones nuevas de edición/anulación/cobro. Nombre no indicado, hora de Managua e idioma responden a los requisitos de datos opcionales/localización. |
| Paleta | Nativos y aplicación emplean negro, amarillo y superficies claras; la exportación añade grises azulados y estado azul. | Se normalizan a `ink`, `brand`, `soft`, `line` y `muted`; estado Registrada con texto visible y fondo neutral, conforme al sistema aprobado. |
| Tipografía | Jerarquía de título, etiquetas, nombres, metadata e importes comparada en ambos estados. | Se conservan Public Sans y el titular Barlow Condensed del panel real frente a Archivo/recursos remotos de la exportación; cifras tabulares en fechas/importes. |
| Logo e iconos | El concepto inventa una L/cuadro amarillo o un vehículo como marca; las capturas usan el logotipo original configurado. | Se conserva la marca real y el calendario de `AdminIcon`, con trazo consistente; no se copian los iconos por fuente. |
| Densidad y datos | Tabla conceptual de tres filas frente a página final 2 con dos de 27 registros; detalle nativo con campos vacíos frente al caso real del helper solo WhatsApp. | Recuentos, filas y valores provienen del servicio usado en cada QA; etiquetas vacías no inventan datos. La captura móvil de viewport muestra el comienzo del detalle; los grupos restantes se verificaron en el recorrido. |
| Responsive | Referencia de detalle móvil apilada y captura final 390 con pares etiqueta/valor; QA adicional 320. | Estado baja de línea cuando falta ancho, direcciones envuelven y no se cortan; tarjetas bajo 1280 px evitan comprimir la tabla. |
| Importes e historial | Concepto distingue tarifa, unidades, total y depósito; el recorrido comprobó esos snapshots y seguro. | Depósito USD separado y valores históricos desconocidos sin sustitución desde configuración actual. Esta evidencia precede el nuevo Total a pagar descrito abajo. |
| Acceso y estados | Concepto solo muestra un registro disponible; ejecución revisa búsqueda, vacío/inexistente, paginación y acceso. | Los estados se implementan condicionalmente, sin repetir paneles decorativos; la protección real anónima se comprobó aparte del helper. |

La comprobación de copy inicial no detectó texto comercial o acciones fuera del alcance; las diferencias anteriores están declaradas y proceden de datos reales, localización y componentes existentes. La consulta administrativa se verificó fielmente contra la composición aprobada con esas normalizaciones, sin diferencias materiales pendientes de esta fase.

## Incremento posterior: total a pagar validado

El usuario pidió combinar renta y depósito en **Total a pagar** cuando ambos sean USD, manteniendo su desglose; **USD 150 + USD 40 = USD 190** es el ejemplo solicitado. Con renta NIO permanecen dos importes NIO + USD sin conversión. El depósito desconocido de un registro histórico no se trata como cero ni permite anunciar un total completo. Se amplían resumen público, detalle y mensaje preparado con un cálculo derivado de Core, sin alterar el significado del snapshot Total de renta.

Corrección menor dentro de la composición existente, bajo la regla 17: se comprobó en vivo `get_project` de Stitch, sin generar ni atribuir un nuevo concepto. Se trasladó el énfasis de la fila del subtotal a la última fila Total a pagar; tipografía, paleta, divisores y densidad existentes se conservan. Build final Release **17.65 s, 0/0**, Tailwind **246 ms**. Lectura real de LR-000005 confirma **150 + 40 = 190** sin escrituras; WhatsApp ES/EN verificado en memoria. Navegador con datos sintéticos: detalle USD 190, NIO 2,935.68 + USD 40 en inglés y ambos resúmenes públicos USD 190; sin overflow observado a 1440/390/320 px. Solo WhatsApp obligatorio. Capturas finales inspeccionadas: [detalle con total visible](../artifacts/ui-ux/2026-12-14/reservation-payment-admin-1440.jpg) y [resumen público](../artifacts/ui-ux/2026-12-14/reservation-payment-public-1440.jpg). No hay diferencias visuales materiales pendientes del ajuste; no se acredita despliegue.
