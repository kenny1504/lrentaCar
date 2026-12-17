# Recargos adicionales — referencia y adaptación

Fecha: 15 de diciembre de 2026.

La aclaración del usuario amplía la contratación a **cero o varios recargos opcionales por cualquier concepto**, también cuando el retiro y la devolución son en local. La empresa registra concepto e importe de cada cargo, por ejemplo entrega especial u objeto perdido. No existe un recargo obligatorio ligado a la ubicación. La composición administrativa existente se conserva.

La reserva pública informa que la entrega o el retiro fuera del local **puede generar un recargo**, sin publicar un importe. La empresa lo evalúa al contratar; ese aviso no precarga ni obliga a registrar un cargo.

## Referencia inicial de Google Stitch, sustituida

Google Stitch MCP confirmó la pantalla base de contratación y generó una adaptación funcional mediante `edit_screens`:

- Proyecto: `10043224681305327462`.
- Sistema de diseño: `assets/5541116542023207994`.
- Pantalla base: `7f3cae96198c4d278cdbde9c6e907140`.
- Pantalla generada: `043c8aac72104eeb8069f79bb5acb94e`.
- Sesión: `2629280129404038019`.
- [PNG nativo](../.stitch/designs/rental-location-charge-2026-12-15.png) · [HTML nativo](../.stitch/designs/rental-location-charge-2026-12-15.html) · [Metadatos](../.stitch/rental-location-charge-2026-12-15.json).

HTML y PNG se descargaron mediante `download_file`; el PNG se inspeccionó con `view_image`. No se compartieron datos reales de clientes ni secretos.

La referencia anterior, limitada a un recargo por ubicación, queda sustituida por la aclaración funcional de recargos genéricos múltiples. No debe utilizarse para atribuir obligatoriedad a los cargos ni impedir cargos de otro concepto.

## Composición vigente y límites

La corrección se generó realmente en Stitch mediante una nueva edición de la referencia anterior:

- Pantalla vigente: `7269a05f5d1e4012a63fe8be7601fd3c`.
- Sesión: `4656494811795309418`.
- Mismos proyecto y sistema de diseño.
- [PNG vigente](../.stitch/designs/rental-additional-charges-2026-12-15.png) · [HTML vigente](../.stitch/designs/rental-additional-charges-2026-12-15.html) · [Metadatos](../.stitch/rental-additional-charges-2026-12-15.json).

Los archivos se descargaron con `download_file` y el PNG se inspeccionó con `view_image`. La referencia incorpora el bloque genérico vacío, su acción de agregar y el total de recargos; el comportamiento de filas se implementa en C# y se valida por separado.

El bloque **Recargos adicionales** está disponible después de los lugares/fechas y antes de las notas, con independencia de la ubicación elegida. Su lista empieza vacía y permite agregar o quitar filas. Cada fila contiene concepto e importe en la moneda de renta. Una lista vacía permite contratar; las filas agregadas deben completarse con concepto e importe positivo válido. En móvil los campos se apilan sin desbordar.

El resumen muestra por separado subtotal de renta, los conceptos e importes adicionales, suma de recargos, depósito y total. La renta guardada en la reserva permanece intacta. La implementación reutiliza controles, retículas y tokens existentes; los botones conservan etiquetas visibles y foco de teclado.

El usuario confirmó además que los recargos se pueden agregar o editar **después de contratar**, por ejemplo al registrar un objeto perdido. El detalle de servicios confirmados o completados reutiliza el mismo editor, con acción de guardar, validación y confirmación del nuevo total. Los servicios cancelados mantienen sus recargos en consulta. Esta es una autorización funcional del usuario; no se presenta como una aprobación artística individual nueva.

Se descartan el logotipo ficticio «L», la promesa de depósito reembolsable, los indicadores estáticos de disponibilidad y expediente, los identificadores técnicos de documentos y los ceros de ejemplo de la referencia. El depósito conserva exclusivamente sus condiciones ya definidas por el negocio. No se muestran tarifas automáticas por aeropuerto, casa o frontera.

La moneda de todos los recargos sigue a la renta. Una renta en NIO y el depósito en USD permanecen separados, sin conversión. La referencia no constituye aprobación artística adicional ni acredita implementación, persistencia o revisión en navegador. Las comprobaciones efectivas se documentan en `docs/verification.md`.

## Revisión estática de la adaptación

La revisión independiente siguió las [Web Interface Guidelines vigentes](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md). Se revisaron el editor compartido, el modelo de entrada, la contratación nueva, el resumen y el detalle editable. La lista utiliza identificadores estables, conserva el texto de cada fila al quitar otra, mueve el foco al agregar/quitar y relaciona etiquetas, ayudas y errores. El cambio de moneda exige volver a definir los importes. El borrador conserva copias de los conceptos y valores; los cambios invalidan la revisión antes de confirmar.

El detalle protege cambios pendientes de navegación y bloquea las acciones de estado hasta guardar o descartar. La confirmación identifica el nuevo total del servicio y mantiene separado el depósito. Los recursos administrativos ES/EN contienen 124 claves en cada idioma, sin claves duplicadas ni diferencias entre ambos conjuntos. Esta revisión no acredita ejecución en navegador, persistencia ni compilación; dichas comprobaciones corresponden al registro de verificación del incremento.
