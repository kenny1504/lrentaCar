# Estado del vehículo y evidencia temporal

Al registrar la contratación se pueden guardar el kilometraje y el nivel de combustible con que se entrega el vehículo; ambos datos son opcionales. Más adelante, el detalle permite consultarlos en modo de solo lectura como referencia para la revisión física del vehículo. Esta ampliación no incorpora un registro de devolución, comparaciones calculadas ni recargos automáticos, y no cambia el kilometraje del catálogo. Los servicios históricos conservan valores desconocidos, sin datos inventados.

## Fotografías privadas en disco

La evidencia de entrega es opcional. Cada contratación admite hasta seis fotografías, suficientes para registrar tres vistas y detalles adicionales. Se aceptan JPG, PNG y WebP de hasta 5 MiB por archivo, con comprobación de contenido y tamaño en el servidor. El límite de almacenamiento de los originales es 30 MiB por contratación; no se generan copias ni miniaturas persistentes.

Por instrucción expresa del usuario, estas fotografías se guardan **localmente**, fuera de `wwwroot`, sin usar Amazon S3. La excepción se limita a la evidencia de contratación: las fotografías del catálogo y el logotipo mantienen su servicio existente.

| Entorno | Carpeta |
| --- | --- |
| Development | `App_Data/rental-evidence` en la raíz del repositorio, configurada desde `src/LRentACar.Web/appsettings.Development.json`. |
| Docker/Production con Compose | `/app/data/rental-evidence`, dentro del volumen persistente existente `lrentacar-data`, a partir de `Data__Directory=/app/data`. |
| Ruta propia | `RentalEvidence:Directory` / `RentalEvidence__Directory`; si es relativa, se resuelve desde el ContentRoot de la aplicación. |

Las carpetas `App_Data` y `data` ya están excluidas de Git y de la imagen Docker. No publicar su contenido con archivos estáticos ni agregarlo a `wwwroot`. La cuenta que ejecuta la aplicación necesita lectura, escritura y eliminación en esta carpeta. En Linux los archivos nuevos se crean con permisos de usuario. La ruta debe disponer de almacenamiento persistente; la capa escribible del contenedor no conserva evidencia al recrearlo.

El endpoint administrativo exige el rol `Administrator`, comprueba que la fotografía pertenece a la contratación indicada y nunca expone la clave de almacenamiento como ruta. Usa `private, no-store`, `nosniff` y exclusión de indexación. Una fotografía ajena, ausente o vencida responde como no disponible. No existen URL públicas ni enlaces S3 para esta evidencia.

## Retención de dos meses

Cada fotografía vence **dos meses de calendario después del registro de la contratación**, usando `CreatedAtUtc.AddMonths(2)`; cargarla o reintentar su carga no prolonga el plazo. Por ejemplo, un servicio registrado el 22 de diciembre vence el 22 de febrero a la misma hora UTC. Los meses cortos siguen la regla habitual de `AddMonths` (31 de diciembre → último día de febrero).

Al vencer, el servicio deja de listar o servir las fotos inmediatamente. La limpieza física se ejecuta al iniciar el host y cada hora mientras la aplicación esté encendida. Elimina primero el archivo y después su fila en SQL. Si el disco rechaza la eliminación, mantiene la fila para reintentar; un error no detiene el sitio ni vuelve accesible una fotografía vencida. Si el host está apagado, la limpieza se reanuda al volver a arrancar. La indisponibilidad de SQL o los permisos insuficientes pueden retrasar la liberación efectiva de espacio.

El proceso también revisa archivos huérfanos de más de un día, únicamente con el prefijo propio `evidence-` seguido de un GUID y extensión admitida en esta carpeta, y verifica que no tengan referencia SQL antes de eliminarlos. No recorre subcarpetas ni toca documentos de clientes o archivos de S3. Esta demora protege escrituras en curso tras una interrupción. Los registros de contratación, sus lecturas y demás snapshots se conservan al vencer las fotos.

## Guardado y reintentos

Primero se guarda la contratación; las fotos se cargan después. Una carga fallida no revierte un servicio ya confirmado. El identificador estable por archivo permite reintentar la misma selección sin duplicarla. El límite de seis fotos se comprueba dentro de una transacción con bloqueo SQL por contratación, incluyendo llamadas concurrentes. Los archivos usan nombres propios sin el nombre original suministrado por el navegador.

Las escrituras nuevas interrumpidas intentan retirar el archivo parcial. Si falla el guardado SQL, se comprueba el resultado de la transacción antes de retirar el archivo: una pérdida de conexión puede dejar el resultado del commit incierto. Los archivos que no se pueden comprobar quedan sujetos a la revisión diferida de huérfanos. Antes del vencimiento, el detalle permite consultar, añadir y eliminar fotografías de evidencia de entrega, con reintento de cargas fallidas; una contratación cancelada no admite fotografías nuevas. Esta gestión de fotos no modifica las lecturas de kilometraje y combustible guardadas al contratar ni constituye un registro de recepción del vehículo.

## Operación y publicación

El esquema final conserva las dos lecturas anulables de entrega y la tabla de metadatos `RentalEvidencePhotos`; no copia imágenes a SQL. Antes de aplicar las migraciones a una base existente, verificar el catálogo `rentacar`, revisar el SQL, preparar respaldo y comprobarlo, según `Agent.md`. La implementación local y una compilación no acreditan migraciones aplicadas, permisos del volumen ni limpieza real en el servidor.

Respaldar evidencia y SQL juntos si es necesario recuperar las fotos todavía vigentes. La limpieza de la aplicación no borra las copias externas de los respaldos: su retención debe configurarse por separado si también se requiere eliminarlas a los dos meses. Una restauración no vuelve a habilitar archivos vencidos; al iniciar el host, la limpieza revisa su vencimiento original. Para varias réplicas se requiere un directorio persistente compartido y la arquitectura de sesiones del proyecto; un disco privado distinto por réplica no sirve esta evidencia de forma coherente.

## Esquema aplicado

Se aplicaron `20261222182051_AddRentalVehicleConditionAndEvidence` y `20261222183520_KeepRentalHandoverReadingsOnly` en `rentacar`. La segunda retira únicamente las dos columnas de devolución añadidas inicialmente fuera del alcance solicitado; verifica que no contengan valores y mantiene un bloqueo de tabla dentro de la transacción para impedir una escritura concurrente. El resultado final conserva solo `HandoverOdometerKm`, `HandoverFuelPercent` y los metadatos de evidencia.

Ambas operaciones crearon respaldos `COPY_ONLY/CHECKSUM` comprobados con `RESTORE VERIFYONLY`. La comprobación final conservó los datos de las 17 tablas mediante huellas de las columnas retenidas y conteos; permanecen nueve vehículos, una unidad, un cliente, un documento, cero contrataciones y cero evidencias. Sin migraciones pendientes, con ambas restricciones de entrega, límite de archivo, índice único de almacenamiento y relación restrictiva verificados. No se crearon registros de muestra en SQL. Evidencias operativas locales y rutas de respaldo: `.tools/runtime/rental-condition-evidence-schema.json` y `.tools/runtime/rental-handover-only-schema.json`, excluidas de Git.

## Diseño y comprobaciones locales

Compilación final de Web/Core/Infrastructure en Release: **8,06 s, 0 errores/0 advertencias**; Tailwind **288 ms**. Host auxiliar con Razor reales: **2,12 s, 0/0**. Sin nuevas dependencias.

La referencia de Stitch corregida es `aadcf58bc8a747aca49560457976d13a` (sesión `15124368391442829300`, proyecto y sistema aprobados existentes). Se verificó que la edición persistió. Exportaciones locales en `.stitch/designs/rental-handover-only.html` y `.png`. La referencia inicial con devolución queda descartada para ese bloque; la implementación no conserva esa función.

| Punto de comparación | Adaptación final |
| --- | --- |
| Contenido | Dos campos opcionales al contratar y dos valores de referencia al consultar; sin captura de recepción. |
| Composición | Grupo compacto entre lugares y recargos; se conservan shell, resumen y flujos anteriores. |
| Tipografía y paleta | Fuentes locales, superficies blancas, divisores y botones negros/amarillos existentes. |
| Fotografías | Miniaturas completas en retícula 3 columnas escritorio/2 móvil; no imágenes ficticias de flota. Los pendientes muestran nombres, sin duplicar originales. |
| Estados | Vacío válido, carga, reintento sobre el mismo servicio, eliminación confirmada y evidencia vencida. |
| Responsive y foco | ES/EN, 320/390/1440 px; sin desbordamiento observado, campos vacíos y cero válidos, nivel 101 bloqueado con foco en combustible, contorno de 2 px por teclado. |

El navegador IAB ejecutó las Razor reales sobre el host de memoria existente. Se recorrió contratación con tres imágenes locales de muestra, confirmación, persistencia en memoria y consulta; después de acotar el alcance se volvió a verificar que el detalle no contiene entradas de lecturas y que un histórico sin datos muestra «No registrado». Se comprobó el estado de fotos vencidas y que no aparecen cálculos de combustible o distancia. Las fotos de muestra son recursos públicos/sintéticos, no evidencia real de vehículos. Capturas locales finales: `artifacts/rental-evidence/handover-detail-es-1440.jpg`, `handover-detail-es-390.jpg`, `handover-detail-en-320.jpg` y `handover-new-en-320.jpg`. Se compararon con la referencia mediante `view_image`; el copy de la apertura existente se conserva y las variaciones intencionales se limitan al bloque solicitado y a los controles nativos de archivo.

Comprobaciones manuales del almacenamiento real local: firmas de JPG/PNG/WebP, rechazo de formato/ruta pública/traversal, escritura y lectura, cancelación parcial, colisión sin sobrescritura, limpieza de archivos propios y conservación de archivos ajenos. No se añadieron archivos de pruebas. El host de memoria usa claves efímeras y puede registrar un token antiforgery anterior al reiniciarlo; no representa una regresión del host real.

Estas evidencias no acreditan la carga con SQL y disco juntos en producción, limpieza ejecutada durante dos meses, permisos del volumen remoto, Docker ni publicación. La instancia principal debe recompilarse/reiniciarse desde Rider para cargar el nuevo código; no se detuvo un proceso del usuario.
