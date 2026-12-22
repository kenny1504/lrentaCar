# Calculadora administrativa de tarifa

Implementación local del 22 de diciembre de 2026, autorizada por el usuario. Acceso desde **Calculadora de tarifa** en la navegación administrativa de escritorio y móvil, sin abandonar la pantalla ni sus filtros/borradores.

## Uso y alcance

1. Abrir el modal y seleccionar un vehículo mediante el selector con búsqueda.
2. Elegir moneda y modalidad entre las opciones habilitadas por Negocio.
3. Indicar entrega y retorno, escribiendo las fechas o seleccionando primero entrega y luego retorno en el calendario mensual.
4. Consultar duración, tarifa, renta, depósito y total a entregar. El cálculo se actualiza al cambiar cualquier selección.

La herramienta no exige cliente, licencia ni placa y no crea ni modifica solicitudes, contrataciones, cobros o disponibilidad. Incluye vehículos en borrador porque es una consulta administrativa. No verifica ni promete cupo: obtener un precio no aparta una unidad.

## Reglas compartidas

`IAdminRateCalculatorService` obtiene los datos mediante EF Core sin seguimiento y reutiliza `ReservationService.BuildQuoteAsync(requirePublished: false)`. El componente Razor no consulta SQL. No hay esquema nuevo, migración ni dependencia adicional.

- Fechas sin horas, en la zona comercial de Managua. Renta por diferencia de fechas: entrega 22/12 y retorno 25/12 equivalen a tres días. El extremo de retorno se destaca en el calendario pero no suma otro día.
- Se rechazan entrega pasada, retorno igual o anterior y duración menor al mínimo global vigente de Negocio. No se amplía el período ni se impone un cobro mínimo silenciosamente.
- Modalidad diaria: días × tarifa diaria. Modalidad horaria: días × 24 × tarifa horaria registrada, conservando las diferencias existentes de redondeo. Importes `decimal`, dos decimales, `AwayFromZero`.
- Depósito específico del vehículo, una sola vez y siempre en USD. No depende de categoría ni de duración.
- Renta USD: renta + depósito mediante `ReservationPaymentTotals`. Renta NIO: total compuesto NIO + USD, sin conversión.
- Tarifa o depósito sin configurar producen el mensaje de validación vigente; no se reemplazan por cero. El seguro solo se informa incluido cuando así está configurado.
- No se inventan recargos, impuestos ni condiciones de devolución. El resumen avisa que los recargos se valoran al contratar.
- Cualquier cambio invalida inmediatamente la cotización anterior. Solicitudes canceladas/tardías no pueden sustituir la selección actual. Cerrar cancela cargas y cálculos.

## Diseño y adaptación

Google Stitch disponible y utilizado realmente antes de implementar, proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`, sesión `5603770910876853110`.

- Escritorio: `cfa971ac627a403fa97a805acfc9fe4d`, exportado en `.stitch/designs/rate-calculator-desktop.html` y `.png`.
- Móvil: `9f5f283837a842cfa2f895d8ae7bbc0d`, exportado en `.stitch/designs/rate-calculator-mobile.html` y `.png`.

Se adopta el modal con encabezado/cierre, campos, calendario y resumen contiguo en escritorio/apilado en móvil. Se conservan logo, navegación, tipografía, tokens y componentes existentes. No se incorporan shell ficticio, tarifas de ejemplo, notas con importes estáticos ni inconsistencia de días del generador. La modalidad es un control necesario para respetar la configuración existente; el selector de mes/año y los mensajes contextualizados hacen operable el calendario. El ancho máximo es 896 px para conservar legibilidad con selectores buscables y fechas; el cuerpo desplaza y el cierre permanece accesible.

`SearchableSelect`, estilos estructurales de disponibilidad y su interoperabilidad de diálogo nativo se reutilizan. El cambio del módulo JS compartido filtra elementos sin tabulación y días deshabilitados al mover el foco; no contiene cálculos. Los estilos nuevos se importan desde la entrada Tailwind; no se edita CSS generado. Textos nuevos centralizados en recursos ES/EN.

Un único `RateCalculatorHost` se sitúa fuera de los contenedores ocultables de navegación. Los launchers de escritorio y móvil lo abren mediante `RateCalculatorState`, scoped al circuito de Blazor y con desuscripción al eliminar el host. No hay estado estático ni singleton compartido entre usuarios. Esta corrección evita que el modal desaparezca al cambiar entre escritorio y móvil.

## Verificación y límites

- Producto Web/Core/Infrastructure Release final: **0 errores, 2 avisos NU1900**, 14,62 s; Tailwind **305 ms**. Los avisos corresponden al índice de auditoría NuGet inaccesible, no a errores de C#. Helper final con Razor real: **0 errores, 1 NU1900** almacenado, 12,15 s.
- Revisión estática independiente: corregido acceso tardío a `CancellationTokenSource.Token` al cerrar y reabrir durante una carga. Token capturado antes de los `await`.
- Primera revisión IAB sobre Razor real y catálogo en memoria: apertura, búsqueda/selección por teclado, cálculo automático, mínimo de dos días, USD/NIO, modalidad horaria, Escape y retorno del foco. Ejemplo sintético comprobado: tres días × USD 35 + USD 100 = USD 205; las tarifas usadas son las del helper y no acreditan tarifas SQL actuales.
- IAB final: **320/390/768/1440/2560 px**, ES/EN. Sin overflow horizontal observado. Se comprobó el cambio escritorio → móvil con modal abierto y apertura desde el menú del teléfono. Viewport nativo del concepto de escritorio **2560 × 2048** comprobado; la composición operativa también se revisó a **1440 × 900** y móvil **390 × 844 / 320 × 740**.
- Fechas: entrega pasada, retorno igual, mínimo incumplido, selección incompleta sin total obsoleto, calendario entrega/retorno, cambio de mes y febrero bisiesto 2028 (28/02 → 01/03 = dos días). Vehículo sin depósito muestra error y reintento, sin inventar total. Búsqueda sin resultados y recuperación; cambios consecutivos invalidan cálculos previos con demora sintética.
- Cálculos en memoria: USD 105 + USD 100 = USD 205; NIO 3.845,55 + USD 100, sin conversión. Modalidad horaria NIO: 72 × 53,47 = 3.849,84; depósito USD 100 una vez. ES/EN verificados con importes formateados según cultura.
- Teclado: búsqueda por flechas/Enter, Escape del selector conserva el modal, Escape del modal devuelve foco, Tab y Shift+Tab cierran el ciclo dentro del diálogo, flechas entre días habilitados y foco visible de 2 px. A 320 px los días miden 35 × 44 px, conservando siete columnas sin overflow. Filtro «Alto» de la pantalla conservado al usar la calculadora.
- La comprobación adicional de movimiento reducido mediante CDP expiró y **no se acredita**. Se recuperó la sesión para capturar el resultado final y comprobar el viewport nativo; viewport restablecido, pestaña propia cerrada y host temporal detenido. No se mantiene ninguna emulación del navegador. El helper registró cookies antiforgery antiguas al reiniciar sus claves efímeras; no se enviaron formularios ni se modificaron protecciones.

## Comparación visual

Se inspeccionaron con `view_image` ambos conceptos y las capturas finales. La petición pide una interfaz similar; se conserva la composición del modal adaptada a componentes reales, sin afirmar réplica de píxeles ni una auditoría WCAG completa.

| Punto | Referencia y resultado | Ajuste o diferencia deliberada |
| --- | --- | --- |
| Composición | Encabezado/cierre, formulario, calendario y resumen; contiguos en escritorio y apilados en móvil. | Formulario de escritorio en dos filas para incluir la modalidad sin recortar las fechas. |
| Tipografía y controles | Public Sans, etiquetas y controles compactos del sistema vigente. | Se conservan los componentes reales y objetivos de foco/tacto; no se usa texto rasterizado. |
| Paleta | Blanco, tinta y amarillo para extremos/rango; divisores discretos. | Se utilizan tokens aprobados y SVG existentes, sin imágenes ni marcas generadas. |
| Resumen | Renta y depósito separados, divisor fuerte y total destacado. | Valores reales del adaptador/servicio en lugar de los ejemplos del concepto. NIO muestra importes separados únicamente al seleccionarlo. |
| Responsive y cierre | Cuerpo desplazable; encabezado y acción de cierre permanecen accesibles. | Host fuera de la navegación, ancho máximo 896 px y campos en una columna en teléfono para evitar recortes. |
| Texto visible | Título, propósito, vehículo, fechas y resumen se corresponden con la función solicitada. | Se añaden modalidad, mínimo, guía de selección, seguro condicionado y aviso sobre recargos para respetar reglas vigentes. No se incorporan shell ficticio ni nota estática NIO del generador. |

No quedan discrepancias materiales conocidas para la composición autorizada. La implementación se verificó visualmente contra las referencias de Stitch con las adaptaciones anteriores.

Capturas: [ES escritorio](../artifacts/rate-calculator/calculator-es-1440.jpg), [ES móvil](../artifacts/rate-calculator/calculator-es-390-top.jpg), [EN escritorio](../artifacts/rate-calculator/calculator-en-1440.jpg), [EN móvil](../artifacts/rate-calculator/calculator-en-390-top.jpg), [viewport nativo](../artifacts/rate-calculator/calculator-native-2560.jpg).

El helper `.tools/visual-preview` está aislado y no ejecuta el `Program` de producción ni carga sus secretos. Sus adaptadores usan datos en memoria; una revisión visual correcta no prueba SQL, autenticación real, AWS, Docker o publicación. No se reinicia Rider, no se aplica migración, no se despliega y no se envían mensajes. No se crean archivos TEST ni proyectos de pruebas.
