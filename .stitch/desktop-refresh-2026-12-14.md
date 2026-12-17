# Revisión pública de escritorio — 14 de diciembre de 2026

**Estado de esta entrega histórica: dirección implementada rechazada expresamente por el usuario.** Este archivo conserva sus verificaciones funcionales, builds y capturas, sin presentarlas como aceptación visual o de usabilidad. Después el usuario eligió A con tarjetas de dos columnas; su integración pública ya está implementada y validada localmente, con evidencia propia en el registro enlazado. No se declara producción.

## Rechazo y siguiente paso

El usuario indicó: «No me gusta se ve aun mas chafa de como estaba» y cuestionó que se hubiese atendido su referencia de UX/usabilidad. Se mantiene el hero oscuro por petición expresa. El [nuevo registro de UX](ux-rework-2026-12-14.md) documenta A con tarjetas de dos columnas y su adaptación Stitch. La integración Razor tiene build y QA pública local propios cerrados, incluidos recorridos finales y limpieza. Los HTML anteriores siguen siendo demostrativos y no hay despliegue acreditado.

Sobre el primer prototipo posterior, el usuario respondió «La usabilidad mejora, pero falta impacto visual». Luego eligió A y pidió sustituir la lista por tarjetas de dos en dos conservando su organización. La preferencia A/B queda resuelta; el rechazo de la entrega histórica aquí documentada no se revoca. La QA estática A/B a 320/390/1440 no acredita por sí sola la nueva retícula Blazor.

Los datos técnicos que siguen describen la entrega rechazada del 14 de diciembre, no una validación de la siguiente propuesta.

El alcance de esta revisión es inicio/catálogo y sus componentes/cierre públicos compartidos. No representa otra modernización de las 15 rutas ni nuevas pruebas de administración.

## Solicitud y restricción confirmada

El usuario considera que la página actual, aunque le gusta, todavía se siente genérica, básica y poco llamativa en escritorio. Aportó [KAYAK Autos](https://www.es.kayak.com/cars) como referencia de una experiencia moderna, fresca y atractiva. El navegador integrado pudo mostrarla y el root observó su buscador protagonista, titular con fuerza, agrupación de controles y bloques de descubrimiento con imagen. La lectura web inicial encontró una verificación de usuario; la inspección visual posterior sí se realizó en el navegador, sin resolver un CAPTCHA.

El usuario respondió expresamente **«Conservar el hero oscuro»**. Se mantienen el encabezado y el hero con el vehículo rojo, su recurso auténtico y el degradado ambiental. El root contrastó el markup del hero con el respaldo previo y resultó idéntico byte a byte. Esa preferencia confirma la restricción de la apertura; no acredita aprobación de toda la nueva pantalla ni autoriza cambios de negocio.

## Referencias y autenticidad

| Evidencia | Ubicación y alcance |
| --- | --- |
| Referencia KAYAK, escritorio | [Captura](../artifacts/ui-ux/2026-12-14/kayak-reference-1440.jpg), observada por el root en el navegador. Inspira composición y jerarquía; no se copia su marca ni sus funciones de reserva. |
| Inicio anterior | [Captura previa](../artifacts/ui-ux/2026-12-14/before-home-1440.jpg), baseline de UI en host aislado. |
| Generación real de Stitch | Pantalla `projects/10043224681305327462/screens/c7a1a5e033d74432ad96dc253e1f7a23`, sistema `assets/5541116542023207994`; [resultado MCP](kayak-desktop-result.json), [HTML](designs/kayak-desktop.html), [PNG](designs/kayak-desktop.png) y [descriptor](designs/kayak-desktop-screen.json). Raster 2560 × 5762, no un viewport CSS acreditado de ese tamaño. |
| Corrección exportada de Stitch | Pantalla `projects/10043224681305327462/screens/7a3ccb7708394b468186199b4f9ddf8b`; [resultado](kayak-desktop-corrected-result.json), [HTML](designs/kayak-desktop-corrected.html), [PNG](designs/kayak-desktop-corrected.png) y [descriptor](designs/kayak-desktop-corrected-screen.json). Raster 2560 × 6948. |
| Referencia corregida inspeccionada | [Captura de revisión](designs/kayak-desktop-corrected-review.jpg), comparada por el root mediante `view_image` con la implementación. Sigue conteniendo imágenes sintéticas/de stock; no es una fuente válida de autenticidad. |
| Implementación nueva | Capturas reales enlazadas más abajo, generadas sobre Razor/Presentation reales en la vista aislada. |

La exportación original sustituyó fotografías por escenas de otros vehículos, carreras y un autobús, e introdujo Suzuki Jimny/Hyundai H1 y tarifas que no pertenecen al catálogo. La corrección de Stitch aún contiene recursos `aida` sintéticos/de stock y su feedback describe Spark como «Mecánica», frente a «Automática» en los datos reales. **Se rechazan esas imágenes, registros y características**. El producto usa las nueve fotografías auténticas de los servicios y el mapa de recortes revisado; Spark conserva Automática. No se presentan imágenes generadas como flota real.

La API MCP nativa de Stitch se utilizó para consultar el proyecto/sistema, generar y corregir la pantalla. Un intento anterior de edición devolvió argumento inválido y no se considera aplicado. Los activos se descargaron mediante el helper del endpoint MCP oficial después de una restricción de red local, sin publicar credenciales. La composición de Stitch orienta la adaptación; sus datos y recursos no sustituyen a los del negocio.

La captura auxiliar `before-catalog-1440.jpg` se conserva en disco, pero **no se usa como comparación antes/después**, porque el estado de navegación capturado no quedó confirmado.

## Implementación realizada

1. **Buscador integrado:** un único formulario con búsqueda, categoría, moneda, modalidad y Buscar; rango de dos controles, montos exactos, orden y limpieza integrados. Se elimina la columna lateral de 208 px.
2. **Descubrimiento fotográfico:** categorías con vehículos publicados y fotografías auténticas de la categoría. El selector mantiene todas las opciones configuradas. En móvil, las categorías usan desplazamiento local, sin ensanchar el documento.
3. **Flota para comparar:** tres columnas en escritorio, nombre y tarifa con jerarquía clara, especificaciones confirmadas y mínimos/totales visibles. Sin insignias de disponibilidad, descuento o popularidad inventadas.
4. **Firma de marca:** gesto de esquina/diagonal contenido sobre una composición clara y espaciada. No se copia el naranja, el logotipo ni las funciones de KAYAK; tampoco se adopta una estética de carreras.
5. **Cierre público:** banda amplia con «Tu próximo viaje, a tu manera.» y enlaces reales de catálogo/contacto, seguida del pie con el logotipo auténtico.

La adaptación comprende `Home.razor`, `CatalogFilters.razor`, `CatalogCategories.razor`, `CatalogPhotos.cs`, `VehicleCard.razor`, `MainLayout.razor` y estilos importados desde la entrada Tailwind. No se modifican reglas de Core/Infrastructure ni se amplía el alcance administrativo. Se conservó el cambio externo `StreamRendering(false)` de Home para mantener el catálogo mientras llega la respuesta SSR filtrada.

Se mantienen `search`, `category`, `currency`, `period`, `min`, `max` y `sort`, precios independientes por moneda/modalidad, mínimo opcional y validación C#. Los sliders no sustituyen los campos numéricos enviados. Sin reservas, calendarios, pagos, destinos ni políticas nuevas. El formulario conserva su contrato GET; esta revisión no acredita un recorrido adicional con JavaScript deshabilitado.

## Compilación y evidencia de navegador

| Comprobación actual | Resultado |
| --- | --- |
| Build productivo Release | **0 errores, 0 advertencias; 7.63 s**, después del ajuste final de enlaces. Incluye el target real de Tailwind, finalizado en **138 ms**. |
| Build de vista aislada | **0 errores, 0 advertencias; 5.66 s**, después del ajuste final de enlaces. |
| Entorno de UI | Host `127.0.0.1:5203` con Razor/Presentation reales y datos en memoria, sin SQL/AWS ni autenticación real. |
| Viewports | 320, 390, 768 y 1440 px. `scrollWidth = clientWidth`: **305 / 375 / 753 / 1425 px**, respectivamente; no hubo overflow de documento observado. |
| Escritorio | Tres columnas de **437.66 px** en el recorrido a 1440. El arreglo `flow-root` restableció la altura de hero medida de **543 px** y el inicio del dock a **511 px**: superposición de **32 px**, sin desplazar el fondo del hero. |
| Compactación móvil | Alto de formulario **714.25 → 577.75 px** y zona de categorías **587 → 197 px** en el recorrido móvil. El desplazamiento de categorías es local. |
| Controles móviles | Texto **16 px**, alturas **48–50 px** y zona de rango **44 px**. Menú móvil abre/cierra. |

Las cifras anteriores pertenecen a esta revisión del 14 de diciembre; las compilaciones y recorridos del 2 de diciembre se conservan como historia y no se usaron como prueba actual.

### Recorridos funcionales comprobados

| Recorrido de UI | Resultado observado en datos en memoria |
| --- | --- |
| Categoría 4x4 | Devuelve Toyota Hilux. |
| Contexto al navegar categorías | Tras el ajuste final de dos enlaces, comprobación HTTP/SSR siguiendo el enlace real desde inicio con `currency=NIO&period=hour&sort=name`: 4x4 conserva esos parámetros, queda seleccionada y devuelve solo Hilux. Ver toda la flota conserva NIO/hora/nombre y devuelve nueve unidades. |
| Categoría SUV | Devuelve Chevrolet Tracker. |
| Precio exacto 40–40 | Devuelve Suzuki Swift. |
| Teclado y foco de rango | Valores 39.99–40.01; foco en `range-max` con contorno sólido visible. |
| Arrastre con puntero | Rango 42.49–64.87 y cinco vehículos resultantes. |
| Moneda/modalidad | NIO por hora muestra límites 53.47–114.63; sin convertir tarifas automáticamente. |
| Búsqueda y orden | Búsqueda `toyota` con orden por nombre devuelve Corolla, Hilux. |
| Error de rango | 80–20 conserva error, `aria-invalid` y foco en `catalog-min` al corregir. |
| Limpieza | Restaura nueve vehículos. |
| Ficha desde la tarjeta | Suzuki Alto conduce a `/vehiculos/suzuki-alto`; nombre, tarifas por día/hora en USD/NIO y mínimo real de tres días presentes. |
| Contacto desde el cierre nuevo | Conduce a `/contacto`, con el encabezado esperado y vacíos de canales/ubicaciones coherentes con la semilla; sin enviar mensajes ni formularios. |
| Revisión final del error | 80–20 vuelve a mostrar el mensaje esperado, `aria-invalid=true` y foco en `catalog-min` al pulsar Buscar. |

Los recorridos de navegador verifican componentes, bindings, validaciones y navegación de la UI en el host aislado. El control final de conservación de query se efectuó adicionalmente por HTTP/SSR sobre los enlaces reales, después del último ajuste de dos href; no modificó el aspecto. La observación ad hoc inicial buscaba encabezados h3, pero la jerarquía del catálogo usa h2: se corrigió el parser de observación y la comprobación terminó correctamente. Fue una incidencia del verificador, no un defecto de la interfaz, y no se creó ningún archivo de pruebas.

Estas comprobaciones no prueban persistencia ni resultados actuales de la base real.

### Capturas de la implementación

- [Vista de entrega de escritorio](../artifacts/ui-ux/2026-12-14/after-desktop-preview.jpg), recorte de navegador de 1425 × 1980 que incluye encabezado y primera fila de tres tarjetas.
- [Inicio completo, 1440](../artifacts/ui-ux/2026-12-14/after-home-1440.jpg).
- [Primer viewport, 1440](../artifacts/ui-ux/2026-12-14/after-viewport-1440.jpg).
- [Catálogo, 1440](../artifacts/ui-ux/2026-12-14/after-catalog-1440.jpg).
- [Inicio móvil, 390](../artifacts/ui-ux/2026-12-14/after-home-390.jpg).
- [Móvil estrecho, 320](../artifacts/ui-ux/2026-12-14/after-mobile-320.jpg).
- [Catálogo tablet, 768](../artifacts/ui-ux/2026-12-14/after-catalog-768.jpg).

## Comparación visual y adaptaciones deliberadas

El root inspeccionó lado a lado mediante `view_image` la captura completa de implementación y `kayak-desktop-corrected-review.jpg`. Se comparó la **composición adaptada**, no una réplica literal del mockup: los recursos sintéticos y datos incorrectos de Stitch se excluyen expresamente.

| Punto | Diferencia o riesgo del concepto | Ajuste aplicado y evidencia actual |
| --- | --- | --- |
| Hero y encabezado | El dock con margen negativo podía alterar el flujo y mover el fondo de la apertura. | `flow-root` conserva el encuadre; hero de 543 px, dock en 511 px, superposición de 32 px. El markup del hero es idéntico al respaldo y mantiene el mismo encabezado, imagen roja, texto y degradado. |
| Buscador y rango | El diseño previo separaba título, categorías, toolbar y rail. El mockup sitúa el orden fuera del formulario. | Formulario único y rango horizontal integrado; orden dentro del mismo formulario para evitar duplicar estado. Categoría, moneda, modalidad, exactos, arrastre, teclado y limpieza comprobados. |
| Categorías y activos | Stitch aún presenta escenas sintéticas/de stock, carreras/autobús y asociaciones de imágenes no fiables. | Fotografías reales de la categoría; 4x4 conduce a Hilux y SUV a Tracker. Desplazamiento local móvil de 197 px de alto, sin overflow del documento. |
| Tarjetas y datos | El mockup inventó unidades, tarifas y datos como Spark Mecánica; también muestra orden por precio. | Nueve fotos y datos de servicios, Spark Automática, todos los precios/mínimos reales. Tres columnas de 437.66 px a 1440. Se conserva el orden recomendado del servicio y las categorías reales. |
| Tipografía, marca y cierre | El mockup utiliza Barlow Condensed en encabezados y no es autoridad para cada recurso/copy. | Encabezados de sección con Public Sans para la dirección fresca, hero original intacto, firma de esquina y cierre de marca. Esta elección tipográfica es deliberada y se distingue del concepto. |
| Responsive y accesibilidad | La propuesta desktop no acredita un colapso móvil correcto ni foco operativo. | 320/390/768/1440 sin overflow observado; campos de 16 px/48–50 px, rango de 44 px, foco visible de `range-max`, recuperación al error y menú móvil comprobados. Formulario y categorías compactados. |

No se declara coincidencia exacta con todas las imágenes, textos o datos del HTML de Stitch. Las diferencias anteriores son intencionales para conservar la identidad elegida, los recursos auténticos y los contratos de la aplicación.

## Cierre y límites

El root cerró el barrido de enlaces y foco con los recorridos anteriores. La consulta final de errores capturados en consola, posterior a las 16:56 UTC, resultó vacía. El historial de las 16:55 UTC contiene una carga fallida de Blazor asociada a la detención/reinicio del host de vista previa; se resolvió al recargar. No se declara una consola histórica sin errores.

Se revisó el código de movimiento reducido: la regla global desactiva transiciones, animaciones y smooth scroll; descubrimiento retira el transform en reduce. El foco sólido del rango se observó por teclado. No se realizó emulación de preferencia reduce en ejecución ni auditoría WCAG completa.

El root restauró el viewport, cerró las pestañas de revisión y detuvo el host temporal al terminar. Los datos en memoria se descartan; la instancia habitual 5100 no se reinició. Las capturas mantienen el aspecto actual: el último cambio posterior a su toma solo conserva la query en dos enlaces y no altera el diseño. No hubo nuevos cambios de fuente después del build final de 7.63 s; la revisión independiente final no dejó regresiones funcionales conocidas en los recorridos descritos antes del rechazo; eso no acredita la calidad o aceptación de la UX. `git diff --check` terminó sin errores de whitespace (los avisos CRLF existentes se distinguen de errores).

- La dirección de esta entrega fue rechazada. «Conservar el hero oscuro» sigue siendo la preferencia confirmada; no implica aprobación de la siguiente propuesta.
- Sin nuevos recorridos administrativos ni validación de login real, persistencia SQL, operaciones AWS, Docker o producción.
- No se midieron Core Web Vitals ni se certifica conformidad WCAG completa; la evidencia actual cubre las verificaciones de UI descritas.
- No se crearon archivos de pruebas ni se enviaron formularios/mensajes reales de contacto.

El registro se conserva como evidencia de una entrega pública local con controles funcionales comprobados, pero rechazada en su dirección de experiencia/diseño. No convierte el mockup en datos del negocio ni presenta la vista aislada como despliegue real. La siguiente propuesta requiere su propia valoración y, si se implementa, su propia evidencia.
