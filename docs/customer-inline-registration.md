# Registro de cliente desde una contratación

Incremento del 15 de diciembre de 2026. La acción de alta de cliente en `/admin/contrataciones/nueva` abre un diálogo en la misma pantalla. Al guardar correctamente, el nuevo cliente queda seleccionado sin cambiar la URL ni reiniciar el formulario de contratación.

## Flujo y componentes

`RentalEditor.razor` sustituye la navegación de alta por `CustomerCreateDialog.razor`. El modal reutiliza `CustomerFormFields.razor`, también empleado por la página de expediente, y los recursos ES/EN existentes. Contiene identidad/contacto, domicilio, licencia, emergencia, notas y documentos privados. La edición de un cliente ya registrado conserva su acceso a la página de expediente.

Cuando se abre desde una solicitud, el diálogo toma como valores iniciales los datos disponibles de su cliente. El operador revisa y completa esa información. La solicitud y sus snapshots no se reescriben por esta precarga. Las fechas, vehículo, condiciones y demás estado de la contratación permanecen en el componente padre.

La acción **Guardar y seleccionar** llama al servicio de clientes existente y después procesa los documentos seleccionados. Solo tras finalizar correctamente comunica el identificador al editor de contratación. Este incorpora el registro al selector, carga su resumen y conserva el borrador de la contratación. Guardar un cliente sigue admitiendo los datos básicos definidos por el producto; la confirmación de una contratación mantiene sus requisitos de expediente completo, licencia vigente y fotografía frontal.

`CustomerDocuments.razor` incorpora un modo optativo `DeferUploads`. Permite seleccionar JPEG/PNG de hasta 8 MiB antes de disponer de un identificador de cliente. Conserva cada archivo pendiente junto a su selector independiente; **Quitar** permite cambiarlo y devuelve el foco al selector. `SavePendingAsync(customerId)` carga secuencialmente y retira únicamente los éxitos de la cola. Un fallo conserva los archivos pendientes y muestra feedback para reintentar. El modelo mantiene el identificador ya guardado, de modo que el siguiente intento actualiza ese cliente en vez de crear otro. La página de expediente conserva las cargas inmediatas por defecto.

Los formularios de cliente y contratación son independientes, sin formularios HTML anidados. El guard de cambios se reutiliza para cerrar o navegar con datos pendientes. La interoperabilidad de `customer-dialog.js` se limita al diálogo nativo, Escape, aislamiento modal y retorno de foco; validación y guardado permanecen en C#. Durante el guardado se bloquean las acciones de cierre y repetición.

No se añaden migraciones, reglas de negocio, dependencias ni archivos de pruebas. Los documentos conservan el servicio privado existente y su control administrativo. El incremento no cambia el almacenamiento de fotografías públicas en S3.

## Referencia de Google Stitch y adaptación

Se generó realmente la pantalla `bbb7bbf069044775a19467e48ba99c2c`, sesión `14042907337319055014`, en el proyecto `10043224681305327462`, con el sistema vigente `assets/5541116542023207994`.

Referencia local: [PNG](../.stitch/designs/customer-create-modal.png) · [HTML](../.stitch/designs/customer-create-modal.html). La generación y estos archivos no representan una aprobación artística individual adicional.

| Punto de comparación | Adaptación al producto y estado de evidencia |
| --- | --- |
| Diálogo blanco centrado sobre la administración | Se conserva la composición mediante `dialog`, ancho máximo de 4xl y backdrop oscuro. La apertura real se observó en navegador. |
| Encabezado y acciones alcanzables | Header y footer no se contraen; el desplazamiento pertenece al cuerpo. Se observaron título, cerrar, Cancelar y Guardar y seleccionar a 390 × 844 en inglés. No se acredita una matriz de alturas móviles. |
| Formulario extenso con cuerpo desplazable | Altura máxima basada en `100dvh`, cuerpo con scroll y contención del desplazamiento; la página de contratación permanece detrás. Se recorrieron campos del formulario real en escritorio. |
| Retícula de campos | Se reutiliza la retícula existente: dos columnas desde `sm` y una por debajo. Se observaron dos columnas a 1280 × 720 y una a 390 × 844, sin desbordamiento horizontal del documento en esas lecturas. |
| Identidad, tipografía y controles | Se conservan negro/amarillo, fuentes locales, tokens, etiquetas, validaciones y componentes del sistema vigente. No se adoptan badges ficticios, progreso simulado, datos personales del generador ni insets decorativos como parte de la interfaz productiva. |
| Acción y documentos | Se adapta funcionalmente el concepto a un único Guardar y seleccionar, con adjuntos diferidos y reintento. Esta es una adaptación explícita a los servicios reales; la carga efectiva desde el modal sigue pendiente de observación. |

El copy del prototipo no sustituye las etiquetas ni los contratos del producto. Los textos del diálogo y los estados de documentos se centralizan en los recursos ES/EN. La comparación precedente distingue decisiones implementadas de comprobaciones efectivamente observadas; no certifica fidelidad visual integral ni WCAG completa.

## Validación ejecutada

La solución Release final compiló en **14,83 s, cero errores y cero advertencias**, después de las correcciones de espaciado y guard. Tailwind se generó en **305 ms**. El host de revisión con Razor real compiló en **14,33 s, cero errores y cero advertencias** antes de esas últimas dos correcciones. La sintaxis del módulo JavaScript, la igualdad de claves ES/EN y el diff de los archivos versionados afectados se comprobaron sin errores. Son resultados locales del incremento, independientes de un despliegue o de un reinicio de la instancia principal.

La revisión se ejecutó en el helper aislado existente: componentes y recursos reales con servicios de clientes, contratación y documentos en memoria. No utilizó SQL, credenciales reales ni almacenamiento privado productivo.

- IAB observó la apertura del diálogo y la validación, incluido el foco en el primer campo erróneo. Su operación de rellenado no transmitió de forma fiable el evento de cambio al modelo C#; ese intento no acredita un alta.
- Con controles nativos de Chrome se registró el cliente ficticio **VISTA NATIVA / Registro simulado**, con prefijo `+505` y número ficticio. Se observó el cierre, la selección automática, la misma URL de contratación y el retorno de foco al botón de apertura. Este resultado corresponde solo a memoria del helper.
- El segundo cliente ficticio también se guardó y quedó seleccionado. Se observaron intactos Suzuki Alto, las fechas de retiro/devolución y la nota de la contratación introducida antes de abrirlo. [Captura de selección a 1440 × 1000](../artifacts/ui-ux/2026-12-15/customer-modal/selected-1440.jpg). No se confirmó una contratación ni se probó la conservación de recargos modificados en ese recorrido.
- El intento de adjuntar mediante `chooser.setFiles` permaneció bloqueado durante diez minutos y perdió la continuación. No se dispone de una observación final de selección, subida o reintento de documentos desde ese recorrido. La compilación y revisión del código no sustituyen esta evidencia.

## Revisión visual y pendientes

Se inspeccionaron la referencia PNG completa de Stitch y la captura de selección mediante `view_image`; el modal real se observó mediante capturas de IAB/Chrome a 1280 × 720 y 390 × 844. La referencia es un tablero de 2560 × 2964 con estados e insets, no una captura 1:1 del viewport del producto; no se reprodujo ese tamaño nativo como pantalla funcional. Se compararon composición, paleta, tipografía, grupos/etiquetas, controles y reflow. El título, introducción y acciones proceden de la referencia adaptada; las etiquetas y ayudas de expediente se mantienen del producto. Se excluyeron los estados ficticios simultáneos y los insets del tablero. No se afirma fidelidad integral verificada.

El foco inicial permaneció en el título para no abrir el teclado móvil, el error dirigió al primer campo inválido y el guardado devolvió foco al botón Registrar cliente. La prueba móvil detectó que el foco podía desplazar el diálogo exterior con `overflow: hidden`; se cambió a `overflow: clip` y se observó el encabezado dentro del viewport, con scroll exterior cero y footer accesible a 390 px. Después se trasladó la normalización de paneles a la capa `utilities` para que las utilidades de espaciado de la ficha no duplicaran el relleno del modal; esta última corrección está compilada y pendiente de una nueva captura.

La revisión automática detuvo el control de navegador al no poder establecer con suficiente confianza la URL de la ventana de Chrome durante la recuperación del selector nativo. No se continuó por otra vía. La extensión también indicó que las cargas necesitan habilitar Allow access to file URLs; no se cambiaron permisos. El host propio se detuvo, sin reiniciar Rider ni otras ejecuciones.

Pendientes de comprobación:

- Nueva captura del espaciado final, 320/768 px y diferentes alturas útiles; el override de viewport no pudo restablecerse tras la detención del control.
- Escape, ciclo completo de Tab, confirmación al descartar, navegación con ambos formularios modificados y movimiento reducido. La coordinación de guards se revisó estáticamente y compiló, pero su última corrección de orden no se ejecutó en navegador.
- Selección de varios tipos de documento, retirada sin perder los demás pendientes, carga al guardar y reintento después de fallo parcial.
- Confirmación de que la fotografía frontal y la vigencia de licencia continúan exigidas al contratar.

Hasta incorporar esas evidencias no se afirma validación móvil completa, carga documental observada, persistencia SQL real, seguridad integral, Docker, despliegue ni conformidad WCAG completa. La instancia principal y el helper de revisión se consideran ejecuciones separadas. Para cargar el conjunto compilado en la ejecución principal, volver a ejecutar desde Rider; no se acredita que su proceso actual haya incorporado estos cambios.
