# Cantidad de unidades y disponibilidad

Ampliación solicitada el 15 de diciembre de 2026. Una ficha representa uno o varios vehículos equivalentes: por ejemplo, tres Suzuki Alto del mismo año, características, tarifas y condiciones. No se registran placas ni se asigna una unidad física concreta en este incremento.

## Reglas

- `Vehicle.Quantity` es un entero positivo, con valor inicial 1. Administración permite configurarlo al crear o editar la ficha. Es la cantidad total de la flota de esa ficha; las unidades libres se calculan, no se ingresan manualmente.
- Cada contratación `Confirmed` consume una unidad en `[PickupAt, ReturnAt)`. `Completed` y `Cancelled` conservan el comportamiento previo y no ocupan cupo. La devolución en una fecha permite otro retiro ese mismo día.
- La disponibilidad de un rango es `cantidad total - máximo de contrataciones simultáneas dentro del rango`, con mínimo cero. Se procesan las devoluciones antes de los retiros coincidentes. Contar todos los registros que tocan el rango produciría falsos agotamientos cuando ocurren en fechas distintas.
- Con 3 unidades y 2 ocupadas simultáneamente queda 1; con 3 ocupadas no se permite otra solicitud ni contratación para ese rango. Las fichas permanecen visibles en la web. Al cambiar fechas se recalcula el cupo.
- Las solicitudes públicas pendientes no reservan unidades ni prometen una contratación. La disponibilidad se comprueba al cotizar y nuevamente al guardar. La confirmación administrativa es la que consume cupo y lo vuelve a validar bajo bloqueo por vehículo.
- El cambio de cantidad comparte ese bloqueo. Una reducción se rechaza si deja por encima del nuevo límite la ocupación máxima de las contrataciones confirmadas vigentes o futuras. Los servicios que terminaron antes de hoy no impiden corregir la cantidad actual.
- Las tarifas, depósitos, mínimo global, documentos, importes y snapshots históricos conservan sus reglas. Cada solicitud o contratación representa una sola unidad.

## Persistencia y activación

La migración aditiva `20261215195318_AddVehicleQuantity` añade `Vehicles.Quantity`, no anulable, con valor predeterminado 1 y restricción SQL `Quantity >= 1`. No agrupa ni combina fichas existentes, no altera contrataciones o solicitudes y no inventa cantidades superiores a 1. El operador debe configurar la cantidad real de cada ficha. El SQL generado y revisado está en `.artifacts/vehicle-quantity-migration.sql`.

Antes de aplicarla a una base con datos: comprobar `DB_NAME() = rentacar`, revisar el SQL generado, preparar respaldo `COPY_ONLY` con `CHECKSUM` y verificarlo con `RESTORE VERIFYONLY`. Aplicar mediante `MigrateAsync` usando el procedimiento del proyecto; reiniciar el host únicamente después de validar el esquema y el nuevo build. El arranque normal ejecuta migraciones: no utilizarlo como comprobación aislada de interfaz.

## Validación

Validación local realizada el 15 de diciembre de 2026:

- Solución Release y Tailwind: 0 errores y 0 advertencias. Infrastructure, incluida la migración, también compiló con 0/0. EF `has-pending-model-changes` confirmó que el modelo coincide con la migración.
- Ocho comprobaciones directas del ensamblado Core: 3 unidades/2 simultáneas = 1 libre; 3/3 = 0; fuera del rango = 3; servicios adyacentes reutilizan cupo; tres servicios consecutivos no se suman como simultáneos; retiro en la devolución anterior permitido; sobreocupación se limita a cero; sin ocupación queda la cantidad completa. Valor inicial 1 y rechazo de cero comprobados en ES/EN, sin crear archivos de pruebas.
- Navegador sobre Razor real y adaptadores en memoria: Alto con cantidad 3 mostró 1 libre del 16 al 18 de diciembre, agotado del 20 al 22 y 3 libres del 25 al 27. Se comprobó el avance al resumen cuando existe cupo y el botón deshabilitado cuando se agota. Swift con una unidad contratada mostró falta de disponibilidad.
- Escritorio 1440, móvil 390 en inglés y 320 en español: estados inspeccionados visualmente, sin desbordamiento horizontal observado. El campo administrativo mostró cantidad 3; una reducción por teclado a 1 fue rechazada por requerirse 3 unidades simultáneas. El alta administrativa con valor inicial 1 se comprobó mediante SSR. Etiquetas, ayuda, estado anunciado y foco visible conservan los controles del sistema existente.
- Capturas en `artifacts/availability/unavailable-1440.jpg`, `unavailable-390-en.jpg` y `unavailable-320-es.jpg`. Las imágenes muestran escenarios sintéticos de una vista previa aislada.

**SQL real aplicado y verificado a las 20:07 UTC (14:07 de Nicaragua), el 15 de diciembre de 2026:** se confirmó `DB_NAME() = rentacar` y que `AddVehicleQuantity` era la única migración pendiente. Se creó un respaldo `COPY_ONLY` con `CHECKSUM`, comprobado mediante `RESTORE VERIFYONLY`, antes de ejecutar `MigrateAsync`. Las nueve fichas existentes quedaron con cantidad 1. Se verificaron la restricción SQL habilitada y confiable, ausencia de migraciones pendientes y conteos/checksums de las columnas anteriores sin cambios en las quince tablas comparadas. La consulta real de disponibilidad funcionó para las nueve fichas publicadas, sin imprimir datos personales.

Respaldo en el servidor SQL:

`/var/opt/mssql/data/rentacar-before-vehicle-quantity-20261215T200742-38ae6929e89d4b05959b4522d0303381.bak`

Evidencia operativa local: `.tools/runtime/vehicle-quantity-schema.json`. Operación acotada: `.tools/operations/apply-vehicle-quantity.cs`; revisa las migraciones por defecto y solo aplica con `--apply`. No se crearon solicitudes, clientes o contrataciones reales ni se enviaron mensajes.

**Pendiente cargar el nuevo build en Rider:** la lectura HTTP posterior de `localhost:5100/vehiculos/suzuki-alto/reservar` devolvió 200 y no contenía todavía el nuevo bloque de disponibilidad. La aplicación principal no se reinició; debe detenerse e iniciarse su perfil de Rider para utilizar la nueva interfaz y servicios. No se modificó una instancia ajena mediante un PID antiguo.

La prevención de sobreventa concurrente se revisó en código y orden de bloqueos; no se ejecutó una prueba concurrente SQL. Las simulaciones aisladas no demuestran persistencia real, despliegue, Docker ni conformidad WCAG completa. La validación SQL anterior acredita únicamente el esquema, la conservación agregada de datos previos y la lectura del servicio real.
