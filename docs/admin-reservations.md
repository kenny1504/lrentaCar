# Consulta administrativa de reservas y cotizaciones

Alcance solicitado el 14 de diciembre de 2026: permitir que el operador identifique y consulte los registros guardados por el flujo público, incluido el número comunicado por WhatsApp. El acceso se incorpora como **Reservas** dentro de la administración autenticada.

## Recorrido

- `/admin/reservas`: listado con búsqueda por número, cliente, WhatsApp o vehículo. Las solicitudes más recientes aparecen primero; la paginación consulta 25 registros por página.
- `/admin/reservas/{id}`: detalle del registro con número, creación en hora de Nicaragua, estado guardado, datos personales disponibles, vehículo, retiro/devolución, duración, tarifa y total. El depósito USD se muestra separado y el seguro respeta el snapshot de la solicitud.

Los datos proceden de `Reservations`; no dependen de que el catálogo o la ficha del vehículo sigan iguales. Los registros anteriores a los snapshots de depósito/seguro muestran la ausencia de información histórica en lugar de atribuirles las políticas actuales.

El nombre, apellidos, correo, dirección, ciudad y notas del cliente son opcionales. **Su WhatsApp es obligatorio** al crear una solicitud nueva. Los campos omitidos se muestran como no indicados; no se inventa una identidad para completar el detalle.

## Límites y acceso

Ambas páginas requieren autenticación, siguen el layout y los componentes administrativos existentes y presentan textos en español e inglés. La búsqueda se limita a 120 caracteres y utiliza consultas LINQ parametrizadas con contexto por operación. Los componentes Razor consumen `IAdminReservationService`, sin consultar SQL directamente.

Estas pantallas son de consulta. No agregan confirmación de disponibilidad, edición, anulación, cobro ni envío de mensajes. El estado `Registered` indica una solicitud guardada para revisión, sin asignación automática del vehículo. No se crean tablas ni se modifican registros para incorporar esta opción.

## Validación local de la consulta

Solución Release **14.01 s, cero errores y cero advertencias**; Tailwind **522 ms**. Navegador con los Razor reales y **27 registros sintéticos en memoria**: paginación de **25 + 2**, búsqueda, detalle, retorno conservando búsqueda/página/idioma, datos opcionales, inexistente **404** y acceso anónimo **401** del helper. Revisados **1440/390/320 px**, sin overflow observado, foco de **2 px**, menú con Enter y movimiento reducido sin animación. [Listado](../artifacts/ui-ux/2026-12-14/admin-reservations-final-1440.jpg) · [Detalle móvil](../artifacts/ui-ux/2026-12-14/admin-reservation-detail-final-390.jpg). [Procedencia Stitch y comparación visual](../.stitch/admin-reservations-2026-12-14.md).

Por separado, el servicio de lectura real encontró `LR-000005` en `rentacar` y comprobó búsqueda por número/WhatsApp/vehículo, paginación y snapshots. **Una reserva antes y después** y **sin migraciones pendientes**. El Web real temporal de **5234** devolvió **302 al inicio de sesión** para el acceso anónimo con `Cache-Control: no-store`; después se detuvo. No se modificaron registros ni se enviaron mensajes. La QA visual usa autenticación sintética; no acredita una sesión visual autenticada del operador contra SQL, ni despliegue.

## Total a pagar validado

La nueva solicitud añade un **Total a pagar** derivado de renta más depósito cuando los dos importes sean USD, conservando su desglose (ejemplo **USD 150 + USD 40 = USD 190**). Si la renta es NIO, se presentan los dos importes NIO + USD sin conversión. Un depósito histórico desconocido no se interpreta como cero ni se completa desde el catálogo actual. El dato persistido Total sigue representando renta; la suma es una presentación derivada compartida con el resumen público y mensaje preparado.

Build final de este ajuste: solución Release **17.65 s, 0 errores/0 advertencias**, Tailwind **246 ms**. Lectura real de `LR-000005`: renta **USD 150**, depósito **USD 40**, total a pagar **USD 190**; recuento **1/1**, sin escrituras ni migraciones. Formateador de WhatsApp verificado en memoria en ES/EN, sin abrir ni enviar mensajes. Navegador con ejemplos sintéticos: USD 190 en detalle y resúmenes públicos; NIO 2,935.68 + USD 40 en inglés; 1440/390/320 px sin overflow observado. Solo `customer-phone` permanece marcado obligatorio. [Total administrativo, datos simulados](../artifacts/ui-ux/2026-12-14/reservation-payment-admin-1440.jpg) · [Resumen público simulado](../artifacts/ui-ux/2026-12-14/reservation-payment-public-1440.jpg). Host propio 5228 detenido; los demás se preservaron. No se desplegó.
