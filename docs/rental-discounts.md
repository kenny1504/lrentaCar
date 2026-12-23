# Descuentos de contratación

Ampliación solicitada el 23 de diciembre de 2026. La administración puede registrar cero o varios descuentos al crear una contratación manual o desde solicitud, editar una contratación no completada y ajustar los descuentos desde el detalle de servicios confirmados o completados. Las canceladas conservan las reglas existentes: edición completa permitida sin reactivarlas; sin ajuste financiero independiente.

## Reglas y persistencia

- Cada descuento contiene concepto libre obligatorio (hasta 500 caracteres) e importe fijo positivo, con hasta dos decimales; máximo 100 filas. No hay descuentos automáticos ni porcentajes.
- Todos los descuentos usan la moneda de la renta. Total del servicio = renta original + recargos − descuentos. Se permite cero; no se permite un resultado negativo.
- El depósito permanece independiente, siempre en USD. El descuento no lo modifica. El total a pagar USD añade el depósito al servicio neto; NIO conserva ambos importes separados.
- Guardar vuelve a validar en el servidor y mantiene la protección `RowVersion`. Editar recargos también revalida los descuentos guardados. Los listados, historial y dashboard consumen el total neto persistido; no representa un cobro.
- El borrador conserva descuentos al abrir el expediente del cliente. Cambiar moneda solicita confirmar la limpieza de los importes de recargos y descuentos, conservando sus conceptos, sin convertirlos.
- Documento y PDF incluyen el desglose negativo y el subtotal de descuentos cuando existen. Las solicitudes públicas y sus snapshots no adquieren descuentos.

La migración aditiva `20261223043317_AddRentalDiscounts` agrega `DiscountsJson` con `[]` y `DiscountsTotal` con cero, conservando los registros anteriores. Ajusta las restricciones del total para admitir servicio cero. `Down` rechaza la reversión mientras existan descuentos o totales cero para evitar perder el detalle financiero. SQL incremental revisable: `.artifacts/rental-discounts.sql`.

**No se aplicó la migración a SQL Server en este incremento.** Antes de activar el código en una instancia con datos, comprobar el destino `rentacar`, preparar y verificar un respaldo, revisar/aplicar la migración por el procedimiento EF existente y validar el esquema. No se reinició Rider ni se publicó Docker.

## Interfaz y referencia

Stitch MCP generó la pantalla `b78dd652949c49edab3d48bbf1b024a7`, sesión `5897083662094165695`, proyecto `10043224681305327462`, con el sistema aprobado `assets/5541116542023207994`. La referencia se descargó a `.stitch/designs/rental-discounts.png` y se inspeccionó con `view_image`.

Se reutilizan el editor compacto de recargos, tabla, iconos, modal nativo, confirmación de eliminación y protección del borrador. El encabezado de grupo incorpora descuentos. El detalle utiliza dos formularios financieros y bloquea el otro mientras hay cambios pendientes para impedir que un guardado descarte cambios ajenos. Un resumen inválido conserva los dos conjuntos guardados conjuntamente y anuncia la revisión pendiente.

Comparación de referencia e implementación en `view_image`:

| Punto | Adaptación verificada |
| --- | --- |
| Composición | Lista compacta a la izquierda, resumen a la derecha en escritorio; bloques apilados en móvil. Se conserva el formulario existente. |
| Modal | Superficie blanca, concepto, importe, cerrar/cancelar/guardar y acento amarillo; contenido desplazable y botones accesibles en móvil. |
| Tabla e iconos | Concepto, importe, edición y eliminación; mismas acciones de 44 px del sistema. |
| Paleta y tipografía | Tokens, fuentes locales y logo reales; no se copian el encabezado del tablero ni sus datos ilustrativos. |
| Importes | Descuentos negativos y total neto, con depósito separado. Se mantiene el formato cultural del sistema (`US$ -25.00`) en vez de la posición de signo del tablero. |
| Copy y responsive | ES/EN, etiquetas existentes Agregar/Guardar, navegación y encabezado de página conservados; solo se añaden textos del descuento. El tablero 2560 × 3504 es una lámina, no un viewport de la aplicación. |

Las diferencias anteriores son deliberadas para adaptar la referencia a los componentes aprobados. No se atribuye una nueva aprobación artística individual ni una réplica exacta del tablero.

## Verificación local

Se utilizó el host aislado existente `.tools/visual-preview`, enlazando Razor, recursos y cálculo Core reales con servicios en memoria. No se invocó el inicializador productivo ni se escribieron datos SQL, AWS o clientes reales.

- Alta nueva: renta USD 160 + recargo 10 − descuento 20 = servicio 150; depósito 100 y total 250. Confirmación, documento automático y recuperación desde el detalle correctos, solo memoria.
- Eliminar: cancelar conserva la fila; confirmar recalcula a servicio 170 y total 270; guardar conserva los recargos y retira el descuento.
- Edición completa: renta USD 105, descuento 20, servicio 85, depósito 100, total 185; revisión, confirmación y recuperación del descuento desde el detalle.
- Ajuste posterior: descuento 106 sobre renta 105 rechazado; resumen conservó el descuento guardado. Descuento 105 guardado con servicio cero y depósito/total USD 100. Ajuste a 25 guardado con servicio 80 y total USD 180.
- Servicio completado en inglés: renta NIO 4.394,91 menos descuento 100 = servicio NIO 4.294,91; depósito USD 100 separado, sin conversión.
- Modal a 390 × 844: 374 px de ancho y 523 px de alto, íntegro dentro de la ventana. Vista EN a 320 px sin desbordamiento horizontal observado.
- Teclado: foco visible de 2 px; Tab desde guardar vuelve al cierre del modal; Escape sin cambios devuelve el foco a Editar descuento.
- PDF real ES/EN: HTTP 200, documento privado descargable de dos páginas; diez comprobaciones de texto acreditan descuento −25, servicio 80, depósito 100 y total 180. La funcionalidad de QR incorporada en paralelo presentó `Image has no valid type.` en esos dos PDF; es un hallazgo ajeno al cálculo de descuentos y no se considera validado el QR. Archivos y resultados en `.artifacts/discounts/`.
- Compilación final del proyecto Web y sus dependencias Release: 15,39 s, cero errores y cero advertencias. Host final Razor real: 19,36 s, cero errores y cero advertencias. Tailwind: 302 ms. Sin errores de consola en el flujo final inspeccionado.
- Paridad y ausencia de claves duplicadas en recursos ES/EN comprobadas. Infrastructure Release y 23 comprobaciones inline de Core, incluidos importes, límites, cero y separación de monedas, correctas. EF no detectó cambios de modelo pendientes tras generar la migración.

Capturas finales: [tabla y resumen](../artifacts/ui-ux/2026-12-23/discounts/charges-discounts-es-1440-final.jpg), [documento del alta](../artifacts/ui-ux/2026-12-23/discounts/created-document-es-1440.jpg). El último modal y la referencia se volvieron a inspeccionar con `view_image`, incluida la corrección del título a Editar descuento; no se detectaron diferencias materiales adicionales en el bloque adaptado.

Capturas del navegador: [detalle escritorio](../artifacts/ui-ux/2026-12-23/discounts/detail-es-1440.jpg), [detalle móvil](../artifacts/ui-ux/2026-12-23/discounts/detail-es-390.jpg), [modal móvil](../artifacts/ui-ux/2026-12-23/discounts/modal-es-390-final.jpg), [modal EN estrecho](../artifacts/ui-ux/2026-12-23/discounts/modal-en-320.jpg).

Esta evidencia no acredita SQL real, concurrencia real, autenticación productiva, publicación o revisión WCAG integral. No se crearon archivos ni proyectos de pruebas automatizadas.
