# Nueva contratación: reorganización del formulario

Fecha: 17 de diciembre de 2026.

## Alcance

La petición del usuario reorganiza `/admin/contrataciones/nueva` para reducir la complejidad de captura. La pantalla presenta cuatro grupos consecutivos: cliente, vehículo y fechas, entrega y devolución, y recargos y notas. Registrar cliente pasa al encabezado del primer grupo; abre el diálogo existente sin abandonar el formulario. El resumen financiero y las acciones de revisión y confirmación permanecen juntos a la derecha en escritorio y después de los campos en móvil.

La búsqueda separada y el selector nativo de clientes se sustituyen por un único control con búsqueda integrada. Consulta el servicio de clientes al escribir, con espera breve y descarte de respuestas anteriores; conserva el máximo existente de 25 resultados por búsqueda. Busca nombre, teléfono, identificación, licencia y correo según el contrato del servicio, sin volver a filtrar los resultados remotos por sus etiquetas visibles. El cliente seleccionado conserva su etiqueta aunque quede fuera del resultado posterior.

Vehículo, lugares, moneda y modalidad comparten el mismo selector con búsqueda local. El tipo de identificación del formulario compartido del cliente también lo utiliza; los prefijos telefónicos mantienen su buscador existente. El alcance no reemplaza automáticamente los selectores de otros módulos.

## Referencia de Google Stitch y adaptación

Google Stitch generó la pantalla `6e793d67a9f84026a7ce23d6490e4df5`, sesión `2416260160873099950`, en el proyecto `10043224681305327462`, con el sistema `assets/5541116542023207994`.

- [PNG nativo](../.stitch/designs/rental-form-redesign.png).
- [HTML exportado](../.stitch/designs/rental-form-redesign.html).
- [Proyecto de Stitch](https://stitch.withgoogle.com/projects/10043224681305327462).

La implementación conserva el logotipo real, la navegación lateral original, las fuentes, los colores y los componentes del sistema aprobado. El concepto aporta la agrupación secuencial, la acción de registro junto al cliente y el resumen concentrado; sus datos de ejemplo y cualquier sustitución de marca no son información del negocio. Se mantiene la identidad ya aprobada dentro del alcance solicitado; esta referencia no se presenta como una nueva aprobación artística individual.

El resumen compacto es una variante optativa de `RentalQuoteSummary`, activada para esta pantalla. Mantiene tarifa, unidades, renta, recargos, depósito, seguro y total; los detalles de viaje y recargos siguen disponibles al desplegarlos. Las otras pantallas conservan la variante predeterminada.

## Implementación y reglas conservadas

`SearchableSelect` es un componente Razor reutilizable. C# conserva opciones, filtrado, selección, espera de búsqueda y estado. La interoperabilidad JavaScript se limita al comportamiento del navegador: teclas nativas, composición de texto, foco, cierre exterior, desplazamiento de resultados y geometría del desplegable. No se incorpora jQuery, Select2 ni otra dependencia visual. Los estilos se centralizan en la entrada de Tailwind y los textos nuevos tienen recursos español/inglés.

El control dispone de etiquetas asociadas, estados expandido/seleccionado/carga/error, entrada de búsqueda y lista de opciones. Flechas recorren resultados, Enter selecciona, Escape cierra sin cambiar el valor y Tab permite continuar el formulario. No selecciona automáticamente una coincidencia de búsqueda. El desplegable respeta el área visible y el diálogo desplazable del cliente.

Se conservan las siguientes reglas del proceso:

- Registrar cliente mantiene vehículo, fechas, notas y recargos, y selecciona el registro guardado. El expediente básico puede quedar incompleto; confirmar exige los requisitos y la licencia vigente hasta la devolución, incluida su fotografía frontal.
- La vinculación de un cliente existente desde una solicitud respeta la coincidencia única de nombre completo y teléfono; no identifica a una persona únicamente por compartir número.
- Una contratación desde solicitud conserva el snapshot y bloquea la edición de sus condiciones de viaje. La captura del cliente aprovecha la información existente.
- El borrador sigue ligado al administrador, con vencimiento de 30 minutos y sin datos personales en la URL. Los cambios de los nuevos selectores notifican al `EditContext` para conservar borrador, protección de cambios e invalidación de cotización.
- Revisar disponibilidad y total no guarda la contratación. La confirmación continúa como acción explícita posterior, con validación del servicio.
- Los recargos conservan su tabla y diálogo de alta/edición. Cambiar moneda solicita confirmación cuando corresponde, conserva conceptos y limpia importes sin conversión. Modificar recargos exige revisar de nuevo antes de confirmar.
- El depósito se presenta separado, en USD, y el mínimo global y el seguro siguen las reglas configuradas. No se incorporan nuevas políticas de renta, cobro o devolución.

## Validación local final

- Solución Release: **20,72 s, 0 errores y 2 avisos NU1900**, porque la auditoría de paquetes no pudo consultar `api.nuget.org`. No se deshabilitó la auditoría para ocultarlos. Tailwind: **403 ms**.
- Helper visual final: **11,84 s, 0 errores y 0 advertencias**; Razor, recursos y componentes reales enlazados, con servicios sintéticos en memoria. Host temporal cerrado al terminar.
- Navegador: composición española a **320, 390, 768 y 1440 px**; `scrollWidth == clientWidth` en los cuatro anchos observados, seis selectores buscables y ningún `select` nativo en contratación. Altura mínima de los disparadores: **48 px**; los nombres largos envuelven en móvil.
- Inglés: encabezados, controles, ayuda, estado vacío y búsqueda sin resultados observados en escritorio y a **390 px**. Recursos sin duplicados: RentalAdminText **175/175 claves**, SearchableSelectText **8/8 claves**.
- Cliente: búsqueda por identificación, resultados remotos, selección explícita, alta básica dentro del modal y selección automática, conservando vehículo, fechas y cotización. Expediente pendiente bloquea la confirmación. El error de carga del expediente se conserva junto al selector y restablece la selección para permitir reintentar; protección contra respuestas anteriores revisada en código.
- Selectores: filtro de vehículo, selección con flechas/Enter, búsqueda `leon` → `León`, indicaciones condicionales, Escape sin cambiar selección y retorno de foco. Escape dentro del selector del tipo de documento cierra el desplegable y mantiene abierto el modal de cliente.
- Recargos: alta en diálogo, fila compacta y actualización del subtotal; confirmar queda pendiente de revisar los importes nuevos. Cambiar moneda abre la confirmación y cancelarla conserva USD e importes.
- Solicitud de origen: vehículo, fechas, moneda, modalidad, lugares e indicaciones permanecen bloqueados, con el snapshot y enlace a la solicitud visibles.
- Guardado simulado: se observó la confirmación manual y la vinculada a solicitud. La repetición final en una sesión limpia del puerto 5244 llegó al detalle `PREVIEW-CT-0001`, con estado Confirmada y sin errores de consola.
- Accesibilidad observada: foco sólido de **2 px**, foco en el selector de vehículo ante omisión y búsqueda con teclado. Al emular movimiento reducido, `scroll-behavior: auto` y transiciones de la acción principal de **0 s**. Preferencia temporal y viewport restaurados.
- Referencia Stitch y capturas finales de navegador inspeccionadas con `view_image`: agrupación, superficies, orden, controles y resumen acordes a la composición, conservando el logo y la navegación reales. `git diff --check` sin errores en los archivos de implementación revisados.

### Capturas finales

- [Escritorio 1440 px](../artifacts/ui-ux/2026-12-17/rental-form/desktop-1440.jpg).
- [Buscador abierto en escritorio](../artifacts/ui-ux/2026-12-17/rental-form/desktop-search-1440.jpg).
- [Buscador abierto en móvil 390 px](../artifacts/ui-ux/2026-12-17/rental-form/mobile-390.jpg).

### Límites

Sin archivos ni proyectos de pruebas automatizadas, SQL, migraciones, AWS, datos reales o despliegue. Las cargas privadas de documentos, persistencia real, dispositivos físicos y auditoría WCAG integral quedan fuera de estas comprobaciones. No se reinició Rider.

Un intento previo de QA en una sesión que había sobrevivido al reinicio del helper terminó con errores de interoperabilidad. Se cerraron esas pestañas y se repitieron guardado y navegación en una sesión limpia, con el resultado final descrito arriba. El helper también registró un token antiforgery antiguo no descifrable al reutilizar cookies con claves efímeras; los flujos finales descritos sí completaron. Estas incidencias de la vista previa no acreditan el comportamiento de producción.
