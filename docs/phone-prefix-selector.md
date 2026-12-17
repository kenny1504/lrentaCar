# Teléfonos con prefijo separado — 15 de diciembre de 2026

La solicitud del usuario se implementa en las cinco entradas de teléfono existentes. Cada una usa `PhoneInput`, con bandera y prefijo independientes del número nacional; Nicaragua (`+505`) es la selección inicial. La persona puede buscar por país, código ISO o prefijo y elegir entre 245 países y territorios. El catálogo y las banderas son locales, sin consulta a una API ni dependencia nueva al abrir el formulario.

| Pantalla | Campo |
| --- | --- |
| Contacto y alias Ubicaciones público | WhatsApp o teléfono de la consulta |
| Reserva, paso Tus datos | WhatsApp del cliente |
| Administración → Negocio | Teléfono |
| Administración → Negocio | WhatsApp receptor |
| Administración → Ubicaciones | Teléfono de la ubicación |

## Comportamiento e integridad

Se conservan IDs, bindings, nombres, asociación de errores, obligatoriedad y eventos de los formularios. `InputBase` participa en el `EditContext`: editar el número invalida el mensaje preparado de Contacto y activa la protección de cambios administrativos. Abrir un registro existente separa visualmente su número sin modificar el modelo ni marcar cambios pendientes. Editar/cancelar una ubicación reinicia el campo con el modelo correspondiente.

Los contratos y columnas siguen guardando el teléfono completo como una cadena, por ejemplo `+50588880000`. Los enlaces WhatsApp existentes continúan extrayendo sus dígitos. No hay cambios de esquema ni migración; tampoco actualización masiva de números existentes. Un teléfono opcional vacío continúa vacío, sin guardar únicamente `+505`.

Se admite pegar un número con `+` o `00` y se reconoce un prefijo repetido del país elegido cuando las longitudes permiten distinguirlo. El campo vuelve a mostrar solo el número nacional. Al introducir dígitos locales se conserva la selección manual, incluidos países con prefijos compartidos como Estados Unidos y Canadá. La carga inicial identifica el territorio cuando el plan lo permite; un código compartido ambiguo no acredita por sí solo la nacionalidad.

La validación de Contacto y `ReservationCustomer` reutiliza el catálogo de longitudes nacionales y el máximo internacional de 15 dígitos. Sustituye la restricción anterior de ocho dígitos mínimos, incompatible con teléfonos cortos válidos de Niue y otros territorios. No se verifica asignación, acceso a WhatsApp ni recepción de llamadas. Los prefijos de marcación nacional se normalizan según los metadatos: Alemania/Australia/Francia/Reino Unido retiran el cero de marcación cuando corresponde; Italia conserva su cero significativo.

Datos, atribuciones y límites geográficos: [catálogo de países y banderas](phone-country-data.md).

## Referencia visual y adaptación

Stitch MCP estaba disponible y se usó realmente con el proyecto `10043224681305327462` y el sistema aprobado `assets/5541116542023207994`. Generó la pantalla `f829ea10bdb54527ad85f881955781f5`, sesión `9767472973676964437`, con campo cerrado, modal, búsqueda sin resultados y detalle de escritorio. Se conservan el [tablero PNG](../.stitch/designs/phone-prefix.png), su [HTML](../.stitch/designs/phone-prefix.html) y la respuesta original en `.stitch/phone-prefix-result.json`. No se atribuye una nueva aprobación artística individual.

| Aspecto | Aplicación |
| --- | --- |
| Composición | Botón compacto con bandera/prefijo a la izquierda y número a la derecha. Se integra en las retículas existentes, sin rediseñar páginas. |
| Contenido | Etiquetas actuales; ayuda para escribir solo el teléfono, búsqueda, cierre y vacío ES/EN en `.resx`. El tablero de estados no se publica como contenido de producto. |
| Tipografía | Public Sans existente para controles de 16 px; ayuda de 12 px para mantener la densidad de los formularios. |
| Paleta | Tokens existentes `ink`, `brand`, `soft`, `line`, `muted`, `error`; selección amarilla tenue con check y `aria-pressed="true"`. |
| Medios | Banderas SVG locales de flag-icons; se preservan logo y medios de las páginas. |
| Responsive | Campos de al menos 48 px y modal limitado por `dvh`/áreas seguras, lista con scroll interno. Las tarjetas de documentación del tablero no se añaden al formulario. |

No se copian el framework, CDN, anotaciones de diseño ni contenidos ficticios del HTML generado. Los estilos se centralizan mediante `Styles/phone-input.css`, importado en la entrada Tailwind. El JavaScript nuevo se limita al diálogo nativo, cierre, scroll y foco; países, búsqueda y validación permanecen en C#.

## Validación efectuada

Compilación final de solución Release y Tailwind: **20,99 s, cero errores**, CSS **336 ms**. Persisten **dos avisos NU1900** por no poder consultar la auditoría de vulnerabilidades de NuGet; no hay avisos de compilador del cambio. La vista auxiliar final compiló en **14,22 s, cero errores/avisos**; su comando omitió únicamente la auditoría NuGet de la herramienta local, sin alterar los proyectos ni sus dependencias.

El navegador integrado ejecutó los Razor reales con adaptadores y snapshots públicos **en memoria**, en el puerto loopback 5262. No se utilizó el inicializador de producción, SQL ni S3.

- Contacto, Negocio, Ubicaciones y el paso de datos de Reserva: **320/390/768/1440 px**, sin overflow del documento observado. El campo nacional más estrecho conservó aproximadamente 102 px en 320 px.
- Catálogo completo de 245 opciones y banderas; búsqueda sin acentos (`mexico`), por prefijo (`+506`), inglés (`United States`, `United Kingdom`) y búsqueda sin resultados.
- Teclado: apertura con Enter, búsqueda enfocada, Tab a la opción, foco visible de 2 px, Escape y cierre con retorno de foco. Enter en el buscador conserva el diálogo y no envía el formulario. El componente no añade animación; duración observada `0s`.
- Estados ARIA finales comprobados en DOM: `aria-expanded="true"` y `aria-pressed="true"`; selección con fondo e indicador. Los nombres y mensajes nuevos tienen claves equivalentes ES/EN.
- Contacto preparó, sin abrir ni enviar mensajes, números sintéticos de México, Costa Rica, Estados Unidos, Nicaragua, Niue, Alemania y Australia. Los enlaces contenían una sola copia del prefijo. Letras y teléfonos incompletos mostraron error e invalidaron el mensaje preparado anterior.
- Negocio: montaje sin cambios pendientes, teléfono opcional vacío, error de teléfono incompleto y guardado posterior únicamente en memoria. Ubicaciones: editar el teléfono legado sin marcar cambios y cancelar/restablecer el editor. Reserva: teléfono inválido → resumen → datos → número corregido, sin error de parsing residual.
- Comprobación directa de Core y DataAnnotations: Niue `+6835123` válido; normalización Alemania `+493012345678`, Australia `+61412345678`, Italia `+390212345678`. También se comprobaron prefijos compartidos y ceros de Francia/Reino Unido/Rusia/Bielorrusia.
- Inspección estática independiente corrigió la duplicación visual al pegar números sin `+`, la eliminación del prefijo nacional y la disposición heredada de `InputBase`. No quedaron hallazgos concretos abiertos en esa revisión. `git diff --check` correcto.

Referencias de Stitch y capturas reales finales se inspeccionaron con `view_image`: [antes desktop](../artifacts/ui-ux/2026-12-15/phone-prefix/before-contact-1440.jpg), [después desktop](../artifacts/ui-ux/2026-12-15/phone-prefix/after-contact-1440.jpg), [campo móvil](../artifacts/ui-ux/2026-12-15/phone-prefix/after-contact-390.jpg), [selector móvil](../artifacts/ui-ux/2026-12-15/phone-prefix/selector-390.jpg), [vacío](../artifacts/ui-ux/2026-12-15/phone-prefix/empty-390.jpg), [inglés 320](../artifacts/ui-ux/2026-12-15/phone-prefix/selector-en-320.jpg).

La consola conserva errores de negociación/reconexión del reinicio intencionado del host efímero; las páginas se recargaron y los recorridos finales respondieron. No se declara una consola histórica libre de errores, prueba integral WCAG, zoom 200 %, dispositivo físico, autenticación real, guardado SQL de reserva, envío externo ni despliegue.

La lectura final de `http://localhost:5100/contacto?lang=es` devolvió 200 **sin el selector nuevo**: la ejecución principal de Rider sigue con código anterior. No se reinició, para no activar el inicializador/migraciones ajenos a esta tarea. Este incremento no aplica ni acredita las operaciones de base de datos pendientes documentadas en el proyecto. La entrega es código local compilado y verificado en vista aislada.

Al terminar se restauró el viewport y se detuvo únicamente el proceso propio de la vista auxiliar, comprobando PID/ruta/puerto. Se retiraron su helper y builds temporales; se preservan las capturas, la referencia de Stitch y el build final de la solución. Los demás procesos quedaron intactos.

## Registro de acciones

Se inventariaron las cinco entradas y sus contratos para conservar la persistencia existente; se obtuvo la referencia de Stitch dentro de la identidad vigente; se creó un único componente y catálogo local para evitar comportamientos distintos; se sustituyeron los campos y alinearon las validaciones de frontera; se corrigieron los casos detectados por revisión y navegador; se compiló, revisó ES/EN y responsive y se documentaron los límites. Sin archivos/proyectos de pruebas, dependencias nuevas, cambios SQL/S3 ni publicación.
