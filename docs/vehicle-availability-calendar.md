# Calendario administrativo de disponibilidad

Función solicitada el 17 de diciembre de 2026. En `/admin`, cada fila de vehículo incorpora Disponibilidad junto a Editar. La ficha existente permite Comprobar disponibilidad desde su encabezado. No aparece en vehículos nuevos sin guardar.

## Comportamiento

El diálogo conserva el listado, filtros y borrador del editor. Abre en el mes actual de `America/Managua`; ofrece mes/año, anterior/siguiente, Este mes y Actualizar. Cada día muestra las unidades disponibles, con Libre para capacidad íntegra, Parcial para ocupación con cupo y Sin cupo para cero unidades. Se puede pulsar cualquier fecha para ver cantidades y las contrataciones confirmadas que la ocupan. Sus enlaces conservan el idioma. No expone datos del cliente en el calendario.

La cantidad utilizada es la guardada en la ficha, aunque el editor tenga un cambio pendiente. La disponibilidad es una consulta puntual y puede cambiar por operaciones de otro administrador; Actualizar vuelve a consultarla. No bloquea fechas, no confirma contrataciones ni modifica solicitudes. Los vehículos borrador también son consultables desde la administración.

`IAdminVehicleAvailabilityService` entrega `VehicleAvailabilityMonth` con capacidad, días y compromisos. Infrastructure realiza una lectura de la ficha y una consulta agrupada de los servicios `Confirmed` que solapan el mes. `RentalCapacity.MonthlyAvailability` reutiliza el cálculo existente de ocupación simultánea, día por día. Se preserva `[retiro, devolución)`: una devolución libera esa unidad para un nuevo retiro ese día. `Completed`, `Cancelled` y las solicitudes públicas no ocupan cupo, siguiendo las reglas existentes. No cambia el servicio de consulta pública ni el esquema SQL.

Los componentes autenticados son el único acceso a la consulta; no se añade endpoint público. Los cambios rápidos/cierre cancelan la lectura y descartan respuestas antiguas. Hay carga, error con reintento y mes vacío con todos los días disponibles. Interfaz y etiquetas accesibles en `.resx` español/inglés; fechas y meses siguen la cultura activa.

## Diseño y comparación

Stitch: proyecto `10043224681305327462`, sistema `assets/5541116542023207994`, pantalla `18288e5beb434ea19bad290f909c7fcd`, sesión `3421800405945775827`. Exportación nativa 2560×2048 inspeccionada con `view_image`: `.stitch/designs/vehicle-availability-month.png`; HTML en la misma carpeta. Es referencia de composición, no una captura de la aplicación ni datos reales.

| Punto | Referencia | Implementación y adaptación |
| --- | --- | --- |
| Composición | Diálogo sobre flota con cabecera, toolbar, calendario y detalle | Mismo orden; se conserva el shell y logo auténticos |
| Paleta | Blanco, negro/amarillo y semánticos verde/ámbar/rojo | Tokens `surface`, `ink`, `brand`, `success`, `warning`, `error`; superficies suaves y símbolos |
| Tipografía | Public Sans y jerarquía operativa compacta | Fuentes locales, controles de 14 px, título de 18/20 px y números tabulares |
| Selección | Borde oscuro/acento amarillo en día activo | `aria-pressed` explícito y borde interior, hoy subrayado |
| Calendario | Siete columnas lunes-domingo y recuento por día | Fechas reales por mes/año; en móvil se abrevia el recuento con etiqueta accesible completa |
| Densidad | Modal amplio de ejemplo | Ancho máximo 768 px, alto limitado a `dvh`, cuerpo desplazable/cierre fijo |
| Contenido | Cifras de demostración y texto explicativo | Datos del servicio; Actualizar, enlaces a servicios y aviso sobre cantidad guardada como extensiones funcionales deliberadas |

No se añaden fotos ni medios generados. El texto añadido respecto al concepto se limita a esas extensiones funcionales y su traducción. El mes no impide consultar fechas anteriores: representa los compromisos que permanecen confirmados, no un historial de ocupación pasada reconstruido a partir de estados anteriores.

## Validación local

Core/Infrastructure Release: 0 errores/0 advertencias. Ocho comprobaciones directas en memoria, sin archivos de pruebas: mes vacío, febrero bisiesto, cruce de mes, cruce de año, ocupación parcial, límite de cero, alquileres adyacentes sin sumar su ocupación y argumentos inválidos.

Build final de Web/Core/Infrastructure en Release: **17,58 s, 0 errores y 0 advertencias**, salida aislada `.tools/availability-web-final`; Tailwind compilado por el target del proyecto, **308 ms**. El helper final compiló todos los Razor y recursos actuales en **11,25 s, 0 errores/0 advertencias**. Las ediciones simultáneas del formulario de clientes/contratación interrumpieron compilaciones intermedias; al completarse esas fuentes se compilaron con normalidad. No se modificó ni excluyó código de otros trabajos en la verificación final.

IAB con Razor y recursos reales en el helper aislado `.tools/visual-preview`, puerto 5250, autenticación sintética y datos solo en memoria. No se cargó configuración SQL/AWS, no se ejecutó el inicializador de producción y no se modificaron contrataciones reales. Las comprobaciones cubrieron:

- Alto con tres unidades: 26 días con cupo y cinco sin cupo en diciembre; del 18 al 21 queda una unidad, del 22 al 26 cero y el 27 vuelven las tres. El detalle del día 22 mostró tres compromisos y el del 18 dos.
- Swift con una unidad y servicio del 18 de diciembre al 17 de enero: enero conserva cero unidades del 1 al 16; el día 17 vuelve a estar libre. Su enlace abrió `Rental PREVIEW-CT-0004` en estado Confirmed y con `lang=en`.
- Selector directo a febrero de 2028: 29 días; anterior/siguiente, Este mes y Actualizar. Mes sin ocupación muestra toda la capacidad.
- Error genérico simulado en la primera consulta de Spark: mensaje localizado, Reintentar y calendario recuperado con 31 días. Se observó también Consultando disponibilidad durante la espera artificial.
- Búsqueda Alto conservada al cerrar; Escape devuelve foco a Disponibilidad. Al abrir desde el editor, cantidad 4 y nombre editado permanecieron sin guardar, mientras el diálogo mostró nombre/cantidad guardados (3) y su ayuda.
- Tab/Shift+Tab permanecen dentro del diálogo; flechas desplazan el foco entre fechas, Enter selecciona y el foco visible mide 2 px. La selección anuncia `aria-pressed=true` y aplica borde negro/acento amarillo. Se reforzó el ciclo de foco tras observar que Shift+Tab podía salir hacia el navegador con el comportamiento nativo.
- ES a 320/390/768/1440/2560 px y EN escritorio/390 px: sin desbordamiento horizontal observado. El selector móvil pasa a dos filas para no recortar el año; números de dos dígitos sin salto de línea a 320 px. Las celdas de esa vista estrecha miden aproximadamente 36×64 px; a 390 px superan 44 px de ancho. Los controles de toolbar y cierre mantienen 44 px.
- Emulación `prefers-reduced-motion: reduce`: transición calculada de 0 s. La emulación y el viewport se restablecieron al terminar.

Capturas finales comprobadas también por dimensiones del archivo: [1440×1000](../artifacts/availability-calendar/calendar-1440.jpg), [390×844](../artifacts/availability-calendar/calendar-390.jpg), [320×844](../artifacts/availability-calendar/calendar-320.jpg), [390×844 inglés](../artifacts/availability-calendar/calendar-390-en.jpg), [2560×2048](../artifacts/availability-calendar/calendar-native-2560.jpg) y [error en inglés](../artifacts/availability-calendar/error-en-1440.jpg). La referencia de Stitch y las capturas finales se inspeccionaron con `view_image`; composición, paleta, tipografía, selección, textos, calendario y reflow concuerdan con la adaptación documentada. El cotejo de texto no añade contenido comercial: solo los controles/ayudas funcionales declarados arriba. No quedan diferencias materiales pendientes dentro de esa adaptación.

Se preservó la ejecución habitual del proyecto y se detuvo únicamente el host de revisión propio al terminar. Este incremento está implementado y verificado localmente; no acredita ejecución de la consulta contra SQL real, autenticación productiva, publicación, Docker ni conformidad WCAG integral. No requiere migración ni contiene cambios de datos. No se crearon archivos ni proyectos de pruebas automatizadas.
