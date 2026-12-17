# Reservas — comparación de concepto e implementación

Referencias: `designs/reservation-desktop-trip.png`, `designs/reservation-desktop-summary.png` y `designs/reservation-mobile-customer.png`. Google Stitch real, sistema aprobado. Los tres raster se inspeccionaron mediante `view_image`, junto a las capturas finales de la aplicación. Los escritorios nativos son 2560×2048 y el móvil 780×2834; son raster de referencia, no una especificación de viewport CSS a esa escala. La aplicación se comprobó en IAB a 1440×1000 y 390×844, más 320/768, sin afirmar identidad píxel a píxel con el raster.

| Punto | Concepto y render comparados | Resultado/adaptación |
| --- | --- | --- |
| Composición | Dos paneles desktop y campos apilados móvil | Mismo recorrido y proporción; resumen móvil antes del CTA. Filas del resumen corregidas a etiqueta/valor en escritorio para mantener acciones visibles. |
| Copy y pasos | Tu viaje, Resumen, Tus datos; Ver resumen, Confirmar reserva, Guardar reserva | Acciones conservadas. Los textos auxiliares explican mínimo, fracciones completas, datos y apertura WhatsApp; no añaden políticas ficticias. |
| Paleta | Amarillo/carbón, blanco y superficies suaves | Tokens aprobados #F4E500/#151515/#FFFFFF/#F3F5F6. Se descartó fondo cálido de exportación. |
| Tipografía | Titulares condensados y UI legible | Public Sans y Barlow Condensed calculados en navegador. Se rechazaron fuentes diferentes del móvil nativo para mantener DESIGN. |
| Medios | Placeholder de vehículo y logo tipográfico nativos | Logo y afiche auténticos completos; no se generó flota ni dirección comercial. |
| Controles/foco | Campos nativos, radios discretos y CTA amarillo | Controles 48–50 px, foco visible, errores vinculados al flujo C# y primera entrada errónea enfocada. |
| Responsive/movimiento | Apilado móvil y resumen compacto | 320/390/768/1440 sin overflow observado; emulación de movimiento reducido con botón en 0 s, retirada al finalizar. |
| Contenido de lugares | Concepto: ubicaciones disponibles | El usuario precisó En local/departamentos. Lista validada en servidor; regiones autónomas agrupadas por separado, sin cargos ni cobertura inventada. |

Capturas finales: `../artifacts/ui-ux/2026-12-14/reservation-summary-final-real-1440.jpg` (aplicación SQL real), `reservation-summary-nio-hour-1440.jpg` y `reservation-customer-final-390.jpg` (host aislado con guardado en memoria). El render final y los conceptos se revisaron con `view_image`. El último resumen real se capturó con el título de la reserva al inicio de la vista; el logo/layout se verificaron en las capturas previas de viaje/resumen con cabecera.

Diff de copy sobre la apertura: se preservan título y tres pasos; son adaptaciones intencionales la cabecera/pie reales, la nota de horarios y días completos, y En local/departamentos aportado por el usuario. Se descartaron términos/condiciones y medios ficticios de Stitch. No quedan desajustes materiales de composición sin resolver; la fidelidad se verificó sobre el sistema aprobado con esas adaptaciones documentadas, sin declarar una réplica exacta del HTML exportado.

QA funcional completa en el host aislado: registro PREVIEW-0001 y redirección local sin terceros. SQL real: quote, esquema y operaciones de persistencia dentro de rollback; cero reservas ficticias. Tras configurar el WhatsApp real se comprobó Guardar reserva habilitado en el formulario SQL, sin enviar el formulario. Ver `../docs/reservations.md` para evidencia y límites.
