# Estados y acciones administrativas — 15 de diciembre de 2026

El usuario solicitó diferenciar los estados por color y dar apariencia de botón a las acciones de tablas. La causa era un único estilo neutro aplicado a toda reserva y controles de fila con `admin-text-action`, visible solo como texto hasta el hover.

## Implementación

Se reutilizan los tokens de `Styles/tailwind.css` mediante variantes compartidas en `Styles/admin.css`. `ReservationAdminText.StatusClass` relaciona Registrada/ámbar, Revisada/azul, Contratada/verde y Cancelada/rojo. `RentalAdminText.StatusClass` relaciona Confirmada/azul, Completada/verde y Cancelada/rojo, también en el historial del cliente. El fallback desconocido es neutro. Se conservan etiquetas traducidas y punto de estado, evitando depender solo del color.

`admin-row-action` da borde, fondo y altura mínima de 44 px a las acciones de filas de Reservas, Contrataciones, Clientes, Vehículos, Explorar, Categorías, Ubicaciones y Redes sociales. La descarga de versiones previas de documentos usa la misma variante. Se conservan clases anteriores, `href`, eventos, confirmaciones y ARIA. Eliminar mantiene texto/borde rojos. Se eliminan márgenes negativos propios de los antiguos enlaces de fila. Volver, limpiar búsqueda y enlaces informativos conservan su estilo.

Es una corrección de variantes existentes bajo la regla 17 de `AGENTS.md`, sin rediseño de composición, generación nueva de Stitch, nuevas dependencias, cambios funcionales, SQL ni archivos de pruebas. La revisión de accesibilidad utilizó las [Web Interface Guidelines vigentes](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md), además de `Agent.md`, `app.md` y `DESIGN.md`.

## Validación local

- Solución Release: **14,79 s, cero errores y cero advertencias**; Tailwind: **310 ms**. Una compilación previa del mismo ajuste pasó en 25,07 s, 0/0.
- **18 combinaciones**: Reservas, Contrataciones y Clientes × 320/390/1440 px × ES/EN, sin desbordamiento horizontal ni acciones fuera del viewport. Botones de 44 px; «Editar expediente» envuelve a 58 px en la columna estrecha de escritorio.
- Los cuatro estados de reserva y los tres de contratación mostraron sus colores correctos. Filtrado de Revisada observado a 390 px. El detalle reutiliza el mismo azul.
- Tab enfoca «Ver detalle» con contorno de 2 px; Enter navega. La solicitud simulada cambia de Registrada a Revisada mediante su comportamiento existente, sin modificar datos reales.
- Revisión adicional de Vehículos, Categorías y vacíos de Explorar/Ubicaciones/Redes: sin overflow. Editar/Eliminar de Categorías y Editar de Vehículos muestran borde de 1 px y altura de 44 px. No se ejecutaron eliminaciones.
- Contraste sRGB calculado con los colores/fondos renderizados: ámbar **6,37:1**, azul **6,67:1**, verde **6,32:1**, rojo **5,66:1**. Esta medición no certifica toda la aplicación.
- Revisión estática independiente: sin regresiones accionables de especificidad, enlaces, eventos o ARIA. `git diff --check` sin errores, con avisos de normalización CRLF/LF ya presentes en el checkout.

## Evidencia y límites

Capturas en `artifacts/ui-ux/2026-12-15/status-actions/`:

- [Antes en la ejecución principal](../artifacts/ui-ux/2026-12-15/status-actions/before-reservations.jpg).
- [Reservas escritorio, cuatro estados](../artifacts/ui-ux/2026-12-15/status-actions/after-reservations-1440-es.jpg).
- [Reservas móvil](../artifacts/ui-ux/2026-12-15/status-actions/after-reservations-390-es.jpg).
- [Filtro Revisada móvil](../artifacts/ui-ux/2026-12-15/status-actions/after-reservations-filtered-390-es.jpg).
- [Contrataciones](../artifacts/ui-ux/2026-12-15/status-actions/after-rentals-1440-es.jpg).
- [Clientes escritorio](../artifacts/ui-ux/2026-12-15/status-actions/after-customers-1440-es.jpg).
- Matrices de geometría en `responsive-checks.json` y `other-lists-checks.json`.

Las capturas posteriores corresponden a Razor real sobre el adaptador local existente con datos sintéticos en memoria, puerto 5284. El helper original estaba en uso y bloqueó la copia de DLL: se utilizó un directorio de ejecución independiente con el ensamblado recién compilado de `obj`, sin detener el proceso ajeno. Cambios concurrentes de disponibilidad causaron errores transitorios durante intentos intermedios; la compilación final de toda la solución sí pasó. El helper registró avisos de antiforgery por cookies anteriores y claves efímeras; no se enviaron formularios POST ni se acredita ese flujo. Se cerró su pestaña, se restauró el viewport y se detuvo únicamente el host propio. Estas comprobaciones no acreditan persistencia SQL, despliegue ni la carga del nuevo Razor en la instancia de Rider. Se mantiene la ejecución principal y requiere su siguiente recarga de código o reinicio para cargar este conjunto.
