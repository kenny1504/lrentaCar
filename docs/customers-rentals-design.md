# Clientes, solicitudes y contrataciones — referencias visuales

Fecha: 15 de diciembre de 2026.

El usuario autorizó implementar el catálogo de clientes, expediente y documentos, contratación manual o desde solicitud y los estados de solicitud. Se extiende la identidad administrativa ya aprobada; estas referencias no representan una aprobación artística individual nueva.

## Generación real de Stitch

Proyecto `10043224681305327462`, sistema `assets/5541116542023207994`. El listado de sistemas y las cuatro generaciones se ejecutaron mediante Google Stitch MCP. Se descargaron HTML y PNG con `download_file`; todas las referencias PNG se inspeccionaron con `view_image`. No se enviaron datos de clientes reales ni documentos personales.

| Referencia | Pantalla | Sesión | Exportación nativa |
| --- | --- | --- | --- |
| [Expediente de cliente](../.stitch/designs/customer-editor-2026-12-15.png) | `91391acf4b87447e859be14d64023d60` | `601445016571069272` | 2560 × 3702 |
| [Contratación](../.stitch/designs/rental-editor-2026-12-15.png) | `7f3cae96198c4d278cdbde9c6e907140` | `13714442846014101479` | 2560 × 2710 |
| [Referencias de listados](../.stitch/designs/customers-requests-lists-2026-12-15.png) | `b81809557ec84bab9790ed7e365373e4` | `9173353902716661123` | 2560 × 2048 |
| [Expediente móvil](../.stitch/designs/customer-editor-mobile-2026-12-15.png) | `77cc1d65069d49698c8d25a82dd56063` | `10278501900391344714` | 780 × 4398 |

Los HTML correspondientes comparten el mismo nombre de archivo. El metadata está en `.stitch/customer-rentals-2026-12-15.json` y en la sección `customerRentals20261215` de `.stitch/metadata.json`.

## Composición aplicada

- Listados con título, introducción corta, acción principal, filtros, filas compactas y vacío claro. La tabla se convierte en registros con etiquetas cuando el ancho disponible no permite leer todas las columnas. Solicitudes, clientes y contrataciones conservan rutas independientes; el tablero doble de Stitch es un tablero de referencias.
- Expediente de cliente agrupado por identidad/contacto, domicilio, licencia, contacto de emergencia y notas. En escritorio el estado del expediente utiliza un rail secundario; en móvil sigue al formulario. Se reutilizan `PhoneInput`, validación, guardia de cambios y feedback existentes.
- Documentos privados con filas para frente/reverso de identidad y licencia, carga inmediata, límite real de 8 MiB JPEG/PNG y descarga autenticada. Las nuevas cargas agregan versiones y permiten consultar las anteriores. El cliente se guarda antes de habilitar las cargas.
- Contratación con formulario de cliente y renta a la izquierda y origen/resumen de importes a la derecha. Fechas sin horas, lugares y direcciones según las reglas existentes. La solicitud conserva sus importes históricos. El depósito se presenta separado con las reglas de moneda ya implementadas.

## Adaptaciones deliberadas

Se conserva el logotipo real y la navegación administrativa existente. Se descartan el logo inventado «L», iconos decorativos de usuario/notificaciones, errores estáticos, el progreso ficticio del 65 %, disponibilidad confirmada ficticia, nombres técnicos como `LicenseFront` y condiciones de devolución de depósito inferidas por el generador.

Nombre y apellidos siguen separados según el contrato real. No se agregan nacionalidad, país de residencia ni categoría de licencia solo porque aparecieron en la propuesta. El contrato requiere identidad, domicilio y licencia vigente con fotografía frontal de licencia para contratar; fecha de nacimiento, emergencia y documentos adicionales permanecen disponibles según su validación efectiva. Los marcadores visuales distinguen los datos básicos obligatorios al guardar y los requisitos posteriores de contratación.

Los campos se emparejan desde `sm` para conservar legibilidad a 320 px. El guardado del expediente precede al panel de carga, porque cada documento se guarda de inmediato y de forma independiente. No se incorpora un segundo framework, pagos, facturación ni firma o PDF legal.

## Revisión y estado

Revisión estática realizada sobre los componentes nuevos siguiendo las Web Interface Guidelines vigentes: etiquetas y `name`, ayudas/errores relacionados, entradas de teléfono compartidas, parsing de fecha localizado, semántica de tabla/lista, anuncios de carga/resultado, búsqueda por GET, enlaces de navegación, protección de cambios y objetivos táctiles existentes. Las rutas de retorno se limitan a `/admin/contrataciones/nueva` y reconstruyen solo `reservation`, `customer`, `draft` e idioma, validando identificadores antes de conservarlos.

Este registro acredita diseño real e implementación de componentes, no acredita por sí solo compilación final, persistencia, validación visual en navegador, integración del almacenamiento ni despliegue. Las comprobaciones efectivas y sus límites se registran por separado en `docs/verification.md`.

### Validación completada del incremento

Se compararon las referencias de Stitch con las capturas de Razor real en escritorio y móvil, preservando logo/tokens y adaptando datos funcionales según las decisiones descritas arriba. Se verificaron 46 combinaciones de ruta, tamaño e idioma sin desbordamiento observado; foco de 2 px, retorno de foco y movimiento reducido de 0 s. Las capturas y el registro de los flujos están en `artifacts/ui-ux/2026-12-15/customer-rentals`. La primera captura del helper no contenía banderas: se completaron sus recursos estáticos, se comprobó lectura 200 y se reemplazaron las capturas del expediente. No se requirió cambiar los SVG productivos.

El listado real de clientes y el vacío real de contrataciones abrieron en la sesión administrativa de localhost:5100. Conversión, contratación manual, requisitos de expediente, borrador, versiones y estados se ejercitaron con adaptadores de memoria para no crear registros de negocio. La migración de clientes/contrataciones se aplicó con respaldo verificado y lectura real; no se acredita concurrencia de escritura, carga documental real, Docker ni despliegue. Los recargos de otro incremento concurrente se conservaron y tienen una validación independiente. [Registro completo](verification.md#reservas-clientes-y-contrataciones--15-de-diciembre-de-2026).
