# Clientes, solicitudes y contrataciones

**Referencia de entrega (22 de diciembre de 2026):** la nueva contratación admite kilometraje y combustible opcionales y fotografías temporales privadas. El detalle permite consultar cómo se entregó el vehículo; no se añade captura de recepción/devolución. [Alcance, almacenamiento local y retención](rental-evidence.md).

Incremento autorizado el 15 de diciembre de 2026. Amplía las solicitudes públicas con su seguimiento administrativo, un catálogo reutilizable de clientes y la contratación real del servicio. Los registros públicos existentes conservan su información y sus condiciones históricas.

## Solicitud y contratación

Una solicitud pública expresa interés y no ocupa el vehículo. La contratación confirmada es un registro independiente que sí interviene en el control de fechas del vehículo.

| Estado de solicitud | Comportamiento |
| --- | --- |
| `Registered` / Registrada | Estado inicial al guardar desde la página pública. Permanece así mientras no se abra su detalle interactivo. |
| `Reviewed` / Revisada | Se registra cuando el administrador abre deliberadamente el detalle y la interfaz interactiva ejecuta `MarkReviewedAsync`. Se conserva la primera fecha UTC de revisión. |
| `Contracted` / Contratada | Se asigna dentro de la misma transacción que crea la contratación vinculada. El detalle permite abrir ese servicio. |
| `Cancelled` / Cancelada | Puede asignarse únicamente a solicitudes registradas o revisadas. No permite contratar posteriormente esa misma solicitud. |

El listado, las búsquedas, el prerenderizado SSR y `GetReservationAsync` son de solo lectura. Una solicitud ya revisada, contratada o cancelada no cambia al volver a abrirse. La marca de revisión depende de que se establezca la interactividad; una página recibida únicamente como HTML no acredita revisión. La operación de servidor es un `UPDATE` condicionado a `Registered`, por lo que dos aperturas no sustituyen la fecha inicial ni degradan un estado posterior.

La solicitud conserva `Contracted` si su servicio se cancela o completa: registra el hecho histórico de su conversión. No puede convertirse dos veces. Para una nueva operación se registra otro servicio.

## Catálogo y expediente del cliente

La administración ofrece `/admin/clientes`, `/admin/clientes/nuevo` y `/admin/clientes/{id}`. Un cliente puede tener varias contrataciones. El catálogo admite búsqueda por nombre, teléfono, correo, documento o licencia; utiliza páginas de 25 resultados. Las ediciones usan `RowVersion` para detectar cambios simultáneos.

El registro de cliente permite guardar primero nombres, apellidos y WhatsApp válidos. Antes de confirmar una contratación, el servidor exige completar además:

- Cédula o pasaporte y su número.
- Dirección y ciudad.
- Número de licencia, país emisor y vencimiento.
- Fotografía frontal de la licencia cargada en el expediente.

Guardar los datos básicos no acredita que el expediente esté listo para contratar. La ayuda del registro distingue ambos momentos. Pantalla y servidor comparten `CustomerRentalReadiness`: muestran únicamente los campos vacíos, el vencimiento insuficiente y la foto ausente, en una misma respuesta. Los datos ya suministrados no se enumeran como pendientes. Si todo está completo y la licencia cubre la devolución, la contratación muestra **Ver expediente**, con estado preparado; en caso contrario indica **Completar expediente** y detalla los pendientes reales.

La licencia debe continuar vigente hasta la fecha de devolución. La fotografía de identidad, el reverso de los documentos, el correo, la fecha de nacimiento, el contacto de emergencia y las notas son campos adicionales disponibles; no se exige una fotografía de identidad por una regla no suministrada por el negocio. Si se registra fecha de nacimiento, debe ser anterior a hoy. No se ha definido ni implementado una edad mínima de 21/25 años, una política de garantías, un deducible ni una cobertura de seguro adicional.

Los números de identidad se normalizan para impedir duplicados del mismo tipo de documento. El número mostrado conserva lo ingresado por el operador; el sistema no sustituye clientes automáticamente por compartir solo teléfono o nombre. Las direcciones y notas admiten varias líneas.

Al convertir una reserva, la contratación muestra de inmediato los nombres, WhatsApp, correo, dirección y ciudad recibidos. Si hay una única ficha con nombre, apellido y teléfono normalizado coincidentes, la selecciona y carga su información actual. Un teléfono compartido, nombres ausentes o varias coincidencias requieren elección explícita. La búsqueda de esa coincidencia no depende de la primera página del catálogo y no crea ni modifica clientes durante la lectura. Una selección explícita o un borrador compatible tienen prioridad; un borrador de otra reserva se conserva con su identificador original.

Cuando aún no hay ficha seleccionada, **Completar expediente con estos datos** abre el registro ya precargado con los datos de la reserva, para añadir únicamente lo que falte. Se conserva el formulario en ventana incorporado en paralelo. El registro y la selección del cliente no omiten la comprobación de identidad, licencia vigente y fotografía antes de confirmar; los snapshots de la reserva permanecen intactos.

## Documentos privados locales

El usuario indicó expresamente guardar los documentos de clientes localmente dentro de una carpeta del proyecto. En Development, `appsettings.Development.json` configura `CustomerDocuments:Directory = ../../App_Data/customer-documents`, relativo al content root Web, por lo que se utiliza **`App_Data/customer-documents` en la raíz del repositorio**. `CustomerDocuments:Directory` admite también una ruta absoluta; si se omite, se deriva de `Data:Directory` y, si tampoco existe esa configuración, de `App_Data` bajo el content root. La configuración rechaza `wwwroot` y sus subdirectorios. La tabla de entornos está en [customer-documents.md](customer-documents.md).

Esta decisión se aplica a los documentos del cliente. Las fotografías publicables de vehículos y el logotipo conservan su integración S3 existente.

Las cargas admiten JPG/PNG, hasta 8 MiB, con comprobación de tamaño real y firma de formato. Los nombres son GUID generados en servidor. Una carga añade un archivo y metadatos nuevos; no sobrescribe documentos previos y no existe una acción de borrado en este incremento. Las contrataciones conservan los identificadores de los documentos elegidos al confirmar, por lo que una carga posterior no cambia su expediente histórico.

Los archivos no tienen URL pública. Se descargan a través de `/admin/clientes/documentos/{id}`, que exige el rol `Administrator`, con respuesta privada sin caché y cabeceras que evitan indexación e interpretación como HTML. El directorio está excluido de Git. Los archivos privados y los metadatos SQL deben respaldarse y restaurarse de forma coordinada. El Compose existente configura `Data:Directory = /app/data` y monta el volumen persistente `lrentacar-data`, de donde se deriva `/app/data/customer-documents`; App_Data queda excluido del contexto de construcción de Docker. El montaje y los permisos efectivos de ese entorno todavía no están acreditados por una ejecución del contenedor.

La comprobación de firma no constituye análisis antivirus ni acreditación de autenticidad de la licencia. La revisión documental corresponde al operador.

## Confirmación y control de fechas

`/admin/contrataciones/nueva` permite seleccionar un cliente y registrar el servicio manualmente. Desde una solicitud se abre la misma pantalla con `reservation={id}`. En esa conversión se usan las fechas y condiciones guardadas en la solicitud: cambiar posteriormente la tarifa, el depósito o el mínimo global no reescribe sus snapshots. Las solicitudes históricas que carezcan de condiciones necesarias requieren una contratación manual cuyos importes puedan revisarse expresamente.

Desde el 22 de diciembre de 2026, una solicitud registrada o revisada con retiro anterior a hoy en Nicaragua, o con devolución igual o anterior al retiro, muestra **No se puede contratar esta reserva** junto a sus acciones y deshabilita la conversión. El aviso explica el motivo y, en fechas vencidas, muestra el retiro y la fecha actual de Nicaragua. Acceder directamente a la URL de conversión presenta el aviso y un enlace de regreso, sin consultar placas ni mostrar el formulario. Retirar hoy sigue permitido. La comprobación se comparte con el servidor y se repite al revisar y confirmar para cubrir un formulario que permanezca abierto durante el cambio de día. Las solicitudes canceladas y las ya contratadas conservan sus acciones anteriores, sin cambiar estados ni fechas históricas automáticamente.

La contratación manual calcula las condiciones actuales del negocio y admite seleccionar los registros de vehículos desde administración, aunque no estén publicados en la página. La cotización valida fechas, lugares, moneda/modalidad habilitadas, tarifa y depósito configurados y mínimo global. Antes de crear el servicio vuelve a comprobar que los importes y las condiciones coincidan con el resumen revisado.

El resumen de una reserva aparece desde la carga inicial, antes de seleccionar o guardar un cliente, revisar disponibilidad o confirmar. Mostrarlo no lo marca como revisado: confirmar sigue requiriendo la revisión del servicio y las validaciones del expediente. La contratación manual permite revisar tarifa/disponibilidad sin un cliente guardado. Los recargos válidos actualizan el resumen; una fila incompleta conserva la renta y el depósito e informa que sus recargos aún no se incluyen. Cambiar recargos exige revisar de nuevo. Elegir otro cliente conserva la tarifa y reevalúa el expediente; una respuesta tardía de otro cliente no sustituye la selección actual.

Se conservan snapshots independientes de la cotización, datos del cliente y documentos. Las cantidades permanecen en sus monedas explícitas: el depósito se registra en USD y no se convierte automáticamente. El resumen mantiene la distinción entre subtotal de renta, depósito y total a pagar aplicable; guardar una contratación no registra un pago.

La unidad de control es **una ficha `Vehicle` con `Quantity` unidades equivalentes**, inicialmente 1. Cada contratación `Confirmed` ocupa una unidad; se permiten coincidencias hasta alcanzar la cantidad total. Se calcula la ocupación simultánea máxima dentro del rango solicitado, sin sumar servicios que ocurren en momentos distintos. El intervalo es `[retiro, devolución)`: devolver en una fecha permite que otro servicio comience en esa misma fecha. Se mantiene la captura por fechas sin horas, sin inventar una hora de entrega o un margen de preparación. La consulta pública también comprueba el cupo, pero registrar una solicitud no lo consume. Ver [vehicle-availability.md](vehicle-availability.md).

La confirmación usa una transacción SQL y bloqueos de aplicación exclusivos en orden envío, solicitud y vehículo. La clave de envío hace idempotente un reintento con los mismos datos. Un índice único sobre la solicitud de origen evita convertirla dos veces; los servicios manuales tienen origen nulo. Las transiciones del servicio usan el bloqueo del vehículo y `RowVersion`.

| Estado de contratación | Efecto |
| --- | --- |
| `Confirmed` / Confirmada | Estado inicial; interviene en el control de coincidencia de fechas. |
| `Completed` / Completada | El administrador cierra el servicio mediante confirmación. No ocupa fechas para nuevas contrataciones. |
| `Cancelled` / Cancelada | El administrador cancela mediante confirmación. No ocupa fechas para nuevas contrataciones. |

Completada y cancelada son estados finales en este incremento. No hay reactivación, entrega/devolución operativa detallada, cobros, facturación, firma ni generación de un contrato legal en PDF.

## Persistencia y validación realizada

La migración aditiva `20261215190429_AddCustomersAndRentalServices` añade `ReviewedAtUtc` y `CancelledAtUtc` anulables a `Reservations`, y crea `Customers`, `CustomerDocuments` y `RentalServices`, sus claves foráneas, índices y controles de concurrencia. No modifica los datos de solicitudes anteriores. La instantánea EF coincide con el modelo: `has-pending-model-changes` no encontró diferencias.

La aplicación a la base real se realizó solo después de la respuesta explícita del usuario «Sí, autorizar respaldo y migración». La operación verificó primero `DB_NAME() = rentacar`, las ocho migraciones anteriores aplicadas y una única migración pendiente. Después creó un respaldo `COPY_ONLY` con `CHECKSUM`, ejecutó `RESTORE VERIFYONLY` con checksum y aplicó la migración mediante `MigrateAsync`, sin ejecutar semilla ni arrancar HTTP.

Respaldo verificado en el servidor SQL:

`/var/opt/mssql/data/rentacar-before-customer-rentals-20261215T191140-8ddf6df268a6439a8a72958183665d7f.bak`

La verificación posterior del 15 de diciembre de 2026 a las 19:11 UTC confirmó:

- Nueva migración aplicada y ninguna pendiente.
- Conteos y checksums de las nueve tablas existentes comparadas sin cambios: reservas, vehículos, negocio, administradores, categorías, ubicaciones, redes, destinos y fotos de destinos. Los cálculos se realizaron dentro de SQL sin imprimir filas personales.
- Cero clientes, documentos y contrataciones insertados por la migración.

La comprobación de APIs reales de **solo lectura**, a las 19:13 UTC, obtuvo cero clientes, cero contrataciones y dos solicitudes existentes. Pasaron listados, límites de paginado, búsquedas demasiado largas, filtros de los cuatro estados de solicitud y los tres del servicio, `null` para identificadores inexistentes, cotización real, mínimo global y rechazo de retiro pasado. Los errores se comprobaron en español e inglés. Un fingerprint calculado dentro de SQL confirmó que estados y timestamps de las solicitudes permanecieron iguales.

La compilación de Core e Infrastructure pasó con cero errores y cero advertencias antes de la operación. El runner operativo posterior informó `NU1900` al no poder consultar la auditoría de NuGet por red; la operación SQL y la comprobación de APIs finalizaron correctamente. No se crearon archivos ni proyectos de pruebas.

Evidencia local de trabajo, excluida del repositorio: `.tools/runtime/customer-rentals-schema.json`, `.tools/runtime/customer-rentals-readonly.json` y el SQL revisable `.artifacts/contracting-schema.sql`.

La prevención de doble conversión, idempotencia, snapshots y coincidencias de fechas se revisó en código y esquema. **No se ejecutó una prueba concurrente ni se crearon contrataciones o expedientes sintéticos en la base real.** La validación de interfaz y las simulaciones aisladas se registran por separado en `docs/verification.md`; este documento no acredita por sí solo la revisión visual completa, una carga documental real, el arranque Docker ni el despliegue.
