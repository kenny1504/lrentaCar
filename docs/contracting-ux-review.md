# Contratación: recargos compactos y revisión de uso

Fecha: 15 de diciembre de 2026, America/Managua.

## Problema y alcance

La captura del usuario muestra dos recargos como dos formularios expandidos: cada uno repite concepto, importe y acción. El espacio requerido aumenta con cada cargo y aleja las notas y el cierre del servicio. La revisión comprende alta manual, alta desde solicitud y edición posterior de recargos, dentro de la identidad vigente.

Se conserva la arquitectura Blazor/C#/Tailwind, los servicios, las validaciones, los snapshots, las rutas y el control de concurrencia. No se modifican SQL, S3, pagos, políticas ni disponibilidad. No se crean archivos de pruebas.

## Revisión y decisiones

| Observación | Resolución |
| --- | --- |
| Un formulario completo por recargo | Tabla de concepto, importe y acciones; agregar y editar en un único modal. |
| Importes borrados sin aviso al cambiar moneda | Confirmación explícita; cancelar conserva selección, conceptos, importes y cotización. Confirmar conserva conceptos y solicita los importes nuevos, sin convertir. |
| Resumen de servicio existente con importes anteriores durante la edición | Vista previa de los cargos de la lista, identificada como pendiente de guardar. |
| Resumen fuera de vista y espacio lateral vacío al bajar | Columna lateral sticky en escritorio y acciones de revisión/confirmación junto al resumen. |
| Lugares e indicaciones podían ocupar columnas diferentes | Cada lugar contiene sus propias indicaciones condicionales. |
| Enter en búsqueda podía revisar el servicio completo | Búsqueda con formulario asociado independiente, sin anidar formularios. |
| Retirada o descarte inmediatos | Confirmación de eliminación, de descarte del borrador del modal y del conjunto de cambios de recargos. |
| Resumen muy extenso | Importes económicos prioritarios; recorrido y desglose individual consultables mediante details nativos. Incluye servicios cancelados. |

El modal trabaja sobre una copia y agrega o sustituye una fila solo cuando supera la validación. Cerrar o Escape no cambia los recargos confirmados en la lista. Los borradores del modal participan en la protección de navegación de la contratación. La edición posterior sigue requiriendo revisar y guardar para aplicar sus cambios al servicio.

Los recargos siguen siendo opcionales, libres, positivos, con dos decimales y máximo 100; usan la moneda de la renta. Renta original, recargos y depósito se distinguen. El depósito permanece USD y se suma una vez en rentas USD; NIO conserva NIO + USD sin conversión. Confirmar sigue comprobando los requisitos del cliente y la disponibilidad en el servidor.

## Referencia de Google Stitch

Stitch MCP generó realmente la pantalla `fd987f9593584f10824cc052d34e9d6b`, sesión `9834900212506659872`, proyecto `10043224681305327462`, con el sistema vigente `assets/5541116542023207994`. Se descargaron mediante `download_file` el [HTML](../.stitch/designs/rental-charges-compact.html) y el [PNG](../.stitch/designs/rental-charges-compact.png). El PNG se inspeccionó con `view_image`.

El tablero de 2560 × 3812 contiene escritorio y detalles de modal/móvil, no una única pantalla de producto de ese tamaño. Se adapta a las dimensiones y componentes reales. Se conservan logo, navegación completa, idioma y acciones reales de revisar/confirmar; se descartan el logo de texto sustituto, cifras cero ficticias, cliente ilustrativo y la acción única de registrar sin revisión del generador. No se atribuye una aprobación artística individual adicional.

Stitch propuso revisar estado vacío, vista móvil completa y otra pantalla administrativa. La validación de este incremento incluye vacío y móvil de contratación; otra pantalla queda fuera de este alcance.

## Validación ejecutada

Solución Release final: **4,77 s, 0 errores y 0 advertencias**, con Tailwind generado en **290 ms**. Host de revisión con Razor y recursos reales: **11,17 s, 0 errores y 0 advertencias**; el último cambio posterior fue CSS y se observó en navegador, incluidos el relleno de 6 px del resumen y sus columnas. Sintaxis del módulo JavaScript y paridad de las **160 claves ES/EN** comprobadas. No se crearon archivos de pruebas.

Se utilizó IAB sobre el helper aislado existente, con identidad y servicios de memoria; nunca el inicializador SQL de la aplicación. No fue necesario un fallback de Playwright externo. Los recorridos observaron:

- Alta de dos recargos, Enter desde importe, edición, errores de concepto/importe vacíos y foco en el primer error.
- Escape con borrador modificado, confirmación de descarte, lista original intacta y retorno de foco al botón de apertura. Tab desde la última acción y Shift+Tab desde cerrar permanecen en el modal; esta prueba detectó y motivó añadir el ciclo explícito de foco.
- Cancelar eliminación conserva dos filas; confirmar elimina una y recalcula el subtotal.
- Cambiar USD a NIO requiere confirmación. Cancelar conserva USD, sus importes y el foco del selector. Confirmar conserva conceptos y deja los importes pendientes; se pudieron completar uno por uno.
- USD: renta 70 + recargos 25 = servicio 95; depósito 100; total 195. Al editar un recargo, el resumen pasó a 197 y conservó el desglose, con aviso de revisión requerida antes de confirmar.
- NIO: renta 2.563,70 + recargos 500 = servicio 3.063,70, más depósito USD 100 separado, sin conversión.
- Búsqueda por «Expediente completo» con Enter filtra el selector sin revisar ni perder la cotización. Cada lugar conserva su campo de indicaciones dentro del mismo grupo.
- Alta desde solicitud: fechas y condiciones originales siguen bloqueadas por su fieldset; dos recargos nuevos aparecen en el resumen sin cambiar el snapshot. No se confirmó una contratación nueva durante esta revisión.
- Servicio completado en inglés: agregar USD 8 muestra inmediatamente servicio USD 88 y total USD 188 como vista previa. Revisar y guardar actualiza el servicio **solo en memoria**. Editar a 9 y cancelar el descarte conserva 9; confirmar descarte restaura el 8 guardado.

Geometría ES a **320/390/768/1280/1440 px**, sin overflow horizontal observado. Acciones de fila de **44 px** de alto. La sección con dos recargos mide **331 px** a 1440; no se calcula una reducción porcentual contra la captura del usuario porque sus dimensiones y estado son distintos. Modal a 390 × 844 totalmente dentro del viewport; a 320 × 480 mantiene encabezado y acciones alcanzables y desplaza su cuerpo. EN se observó en escritorio de 1280 y móvil de 390, sin overflow en esa lectura móvil; no representa todas las combinaciones de idioma y ancho.

La prueba adicional de movimiento reducido/foco visible se interrumpió por expiración de la herramienta de navegador, sin resultado acreditable. No se añadieron animaciones nuevas; no se declara comprobación de movimiento reducido ni conformidad WCAG integral. Se restauró el viewport y se cerraron las pestañas propias. El helper propio se detuvo, preservando Rider y las demás ejecuciones. Los avisos del helper sobre cookies antiforgery de una ejecución anterior corresponden a su Data Protection efímero y no acreditan un fallo de autenticación del producto.

## Comparación visual y límites

Se inspeccionaron con `view_image`, en la misma revisión final, el PNG nativo de Stitch, la captura real de escritorio y el modal móvil. El tablero de 2560 × 3812 no se reproduce como viewport único; se verifican sus composiciones adaptadas a 1440 × 1000 y 390 × 844.

| Punto | Referencia y resultado observado |
| --- | --- |
| Tabla compacta | Concepto, importe, editar/eliminar y subtotal conservados; no hay campos expandidos. |
| Modal | Diálogo blanco con dos campos, cancelar/guardar y backdrop; móvil conserva las acciones. |
| Tipografía y controles | Fuente local y tamaños del sistema existente, botones de fila de 44 px y cifras tabulares. |
| Paleta y marca | Blanco real, negro/amarillo y logo auténtico; se descarta el logo sustituto del generador. |
| Responsive | Tabla en escritorio y filas con importe/acciones en móvil, sin overflow observado. |
| Resumen y textos | Desglose monetario visible y recorrido secundario; acciones reales Revisar → Confirmar. Se conservan las etiquetas existentes en vez de copiar encabezados, datos y promesas ficticios del tablero. |

La adaptación de tabla, modal y resumen se verificó contra la referencia; no se afirma una réplica pixel a pixel del tablero. Diferencias deliberadas: sidebar completo y logo real, paneles existentes, etiquetas ES/EN del producto, botones de acción con borde, móvil por filas con divisores y condiciones reales. El inventario de copy mantiene el h1 y navegación existentes; se agregan solo ayudas y acciones del flujo documentadas en los recursos. No quedan discrepancias materiales detectadas en las vistas inspeccionadas; la prueba interrumpida conserva el límite anterior.

Capturas: [escritorio](../artifacts/ui-ux/2026-12-15/contracting-ux/charges-1440-final.jpg), [lista móvil](../artifacts/ui-ux/2026-12-15/contracting-ux/charges-390-final.jpg), [modal móvil](../artifacts/ui-ux/2026-12-15/contracting-ux/modal-390-final.jpg), [modal inglés](../artifacts/ui-ux/2026-12-15/contracting-ux/modal-390-en.jpg).

No se acredita persistencia SQL, login real, concurrencia real, documentos, Docker ni despliegue. La instancia principal no se reinició; si conserva Razor anterior, volver a ejecutar desde Rider para cargar las fuentes compiladas. La revisión no amplía el alcance a firma, facturación ni cobros.
