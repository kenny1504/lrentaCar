# Reservas públicas — composición Stitch

Fecha: 14 de diciembre de 2026, America/Managua.

El usuario autorizó un flujo nuevo desde **Reservar**: retiro y devolución, fechas/horas, mínimo por vehículo, resumen calculado, datos del cliente, registro SQL y apertura de WhatsApp con el número y resumen. Esta autorización amplía el alcance funcional anterior de cotización. No crea un motor de disponibilidad, seguros, cargos, pagos ni políticas.

Se reutilizó el proyecto `10043224681305327462` y se verificó mediante `list_design_systems` el sistema aprobado `assets/5541116542023207994`. No se modificó la identidad ni el sistema remoto. Google Stitch MCP generó las pantallas reales; los recursos nativos se descargaron con `download_file`, sin acceder directamente a sus URLs privadas.

## Recursos nativos

| Estado | Pantalla | Sesión | Recursos |
| --- | --- | --- | --- |
| Tu viaje, escritorio | `fe2eeac3e6a94aeca3e7abd609fddba2` | `1951699391777007825` | `designs/reservation-desktop-trip.html`, `.png`, `-result.json` |
| Resumen, escritorio | `90f6c6334b9349ccaa3844ee597f9665` | `4298120375855362067` | `designs/reservation-desktop-summary.html`, `.png`, `-result.json` |
| Tus datos, móvil | `2cca345bff49475e834f0ec7268abd28` | `13033638673435715062` | `designs/reservation-mobile-customer.html`, `.png`, `-result.json` |

Los tres PNG nativos fueron inspeccionados con `view_image`: ambos escritorios 2560 × 2048; móvil 780 × 2834, equivalente a la referencia móvil de 390 CSS px a escala 2×. Son referencias de composición y no acreditan una implementación Blazor.

## Inventario para implementación

- Cabecera pública compacta y logo real existentes; retorno al vehículo.
- Progreso de tres pasos: **Tu viaje → Resumen → Tus datos**.
- Escritorio: contenido principal en dos tercios, resumen de selección en un tercio; superficies blancas, fondo `soft`, bordes `line`, controles `control` y CTA amarillo/carbón.
- Campos de retiro/devolución con selectores de ubicaciones configuradas, fechas y horas, moneda/modalidad habilitadas. Controles de al menos 44 px.
- Resumen: foto auténtica, nombre y características conocidas, tarifa registrada, unidades cobradas y total en una sola moneda. Mínimo por vehículo siempre explícito cuando esté configurado.
- Cliente: nombre, apellidos, correo, móvil, dirección y ciudad, notas opcionales. En móvil se apilan los campos; el resumen va debajo y el CTA ocupa el ancho disponible.
- Acciones: **Ver resumen**, **Confirmar reserva** (pasa a cliente), **Guardar reserva**. El guardado exitoso precede la apertura de WhatsApp.
- Mensaje de contexto: **La disponibilidad será validada por la rentadora.** La nota de WhatsApp explica lo que ocurrirá tras guardar; no se afirma envío automático.
- Foco visible, etiquetas vinculadas, errores C# accesibles y movimiento reducido. Reutilizar fuentes y componentes existentes.

## Normalizaciones deliberadas

1. Stitch dibujó un logo tipográfico de reemplazo; se descarta y se conserva el original de la aplicación.
2. Los placeholders de medios y ubicación solo evitan inventar contenido en el concepto; producción debe usar fotos y ubicaciones disponibles en los servicios.
3. El pie nativo de escritorio añadió **Términos y Condiciones** sin respaldo; se descarta ese enlace inventado.
4. La exportación móvil introdujo `Recursive`, `Archivo` y `Source Code Pro` pese al sistema enviado; se descartan. Se preservan Public Sans de UI y Barlow Condensed para titulares seleccionados según `DESIGN.md`.
5. No copiar CDN Tailwind, fuentes remotas, iconos por fuente ni JavaScript de demostración. Adaptar a Razor/C#/Tailwind local con SVG existente cuando haga falta.
6. Los valores Swift/US$ 40.00/tres días son datos de referencia del catálogo, no un snapshot comprobado de SQL ni una política global; el producto siempre consulta la configuración actual.
7. El resumen nativo introduce un fondo cálido `background-light` y una composición algo más ancha del panel lateral. Conservar el fondo frío `soft` #F3F5F6 y la cuadrícula 2/3 + 1/3 del paso inicial para continuidad; no adoptar otra paleta por deriva de exportación.

Stitch describió los mismos grupos de formulario/resumen y sugirió completar los estados siguientes. Se solicitaron los estados necesarios dentro del alcance actual. La validación final de fidelidad y del flujo real corresponde a las capturas de la aplicación, que deben registrarse por separado.
