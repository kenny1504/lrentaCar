# Verificación del incremento inicial

## Referencia de entrega y evidencia local — 22 de diciembre de 2026

La contratación incorpora únicamente kilometraje y combustible de entrega opcionales; el detalle los conserva como referencia de solo lectura. Evidencia opcional de hasta seis fotografías locales privadas, 5 MiB por archivo, con vencimiento a dos meses del registro y limpieza al iniciar/cada hora. Se retiró el alcance inicial de captura de devolución y comparaciones conforme a la aclaración del usuario.

La compilación Release, Tailwind, revisión estática, almacenamiento local manual y navegador con Razor real/memoria se verificaron por separado. ES/EN y 320/390/1440 px, campos vacíos/cero, límite de combustible, foco, tres imágenes, consulta y vencimiento. Las dos migraciones se aplicaron en `rentacar` después de respaldos verificados; sin pendientes, datos de 17 tablas conservados, sin crear contrataciones o fotos de muestra en SQL. Pendientes reinicio/recompilación de Rider, publicación y validación del volumen/limpieza en servidor. [Detalle y límites](rental-evidence.md).

## Guardado flotante de vehículos — 22 de diciembre de 2026

El alta y la edición comparten una única acción de guardado persistente al pie del formulario, con los mismos eventos y validaciones existentes. Estilos limitados a esta vista, área segura móvil, márgenes para el foco y textos de la barra localizados en ES/EN. Sin cambios de servicios, esquema, dependencias ni archivos de pruebas.

- Solución completa Release con SDK local 10.0.404: **20,33 s, 0 errores y 0 advertencias**; Tailwind **294 ms**. El primer intento fue cancelado por el entorno; la compilación completa pasó con servidores de compilación deshabilitados y un único proceso MSBuild, sin suprimir advertencias. Host auxiliar existente con Razor real: **11,70 s, 0/0**; actualización de sus recursos estáticos y compilación incremental final **2,02 s, 0/0**.
- Navegador sobre el host de memoria en loopback: capturas inspeccionadas a **320/390/768/1440 px**, sin desbordamiento horizontal observado. Guardar permanece visible y recibe clic al inicio, durante el desplazamiento y al final del formulario; al editar, también se comprobó el acceso por teclado a Eliminar vehículo, después del formulario. Los botones conservan un único submit y foco visible; las etiquetas pueden ocupar dos líneas a 320 px.
- Alta de un vehículo sintético mediante la barra móvil y posterior edición guardada con Enter; el valor actualizado se comprobó al abrir una vista nueva. Un envío incompleto muestra las validaciones y no crea el registro. Se comprobó la apertura de la confirmación al descartar, la navegación por Tab, campos enfocados por encima de la barra y los textos Save vehicle / Save changes / Discard changes. Se revisó la disposición con movimiento reducido emulado y se restauró esa preferencia.
- Revisión estática con [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md): botones semánticos, submit vinculado al formulario existente, estado de carga, márgenes de foco, áreas seguras y recursos localizados. No se añadió JavaScript ni se modificó la contratación.

Los guardados de revisión afectan únicamente memoria y se descartan al detener el host; no acreditan persistencia SQL ni operaciones S3. Pestañas de revisión cerradas, viewport restaurado y host temporal detenido. Sin migraciones, datos reales, reinicio de Rider, Docker ni publicación. La comprobación responsive no equivale a una revisión en dispositivos físicos.

## Aviso de reservas con fechas inválidas — 22 de diciembre de 2026

Aviso prominente en el detalle y bloqueo del acceso directo a conversión para retiro pasado o devolución no posterior al retiro. Mensajes ES/EN con fecha de retiro y fecha actual de Nicaragua cuando corresponde; botón Contratar deshabilitado y enlace para regresar desde el acceso directo. Regla compartida entre Core, Razor y servidor. Conserva solicitudes, snapshots y estados; sin cambios de esquema.

- Web/Core/Infrastructure Release final: **12,70 s, 0 errores y 2 avisos NU1900** por falta de acceso al índice de NuGet para su auditoría de vulnerabilidades. Tailwind **276 ms**. SDK local 10.0.404 y salida aislada `.tools/reservation-conversion-build`; no se suprimieron avisos. Helper existente con Razor y recursos reales: **1,60 s, 0 errores y 1 aviso NU1900**, salida `.tools/reservation-conversion-preview`.
- Navegador sobre semilla sintética en memoria: retiro pasado, retiro hoy, rango futuro, devolución igual al retiro, devolución anterior, solicitud cancelada y ya contratada, ES/EN. Las tres variantes inválidas muestran el motivo y deshabilitan convertir; hoy y futuro mantienen el acceso al formulario. La ya contratada conserva Abrir contratación y la cancelada no muestra un aviso de conversión.
- Acceso directo inválido en ES/EN: aviso y regreso a la reserva, sin formulario ni selector de placa. Contratación manual y acceso desde reserva vigente conservan el formulario. Doce comprobaciones de disposición entre detalle/acceso directo, ES/EN y **320/390/1440 px**, sin overflow horizontal observado; capturas inspeccionadas de escritorio, móvil ES y acceso directo EN a 320 px. Tab/Shift+Tab y Enter permiten volver al detalle, con foco visible de 2 px y conservación de idioma.
- Revisión estática con [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md): alerta con título, motivo y siguiente paso, control deshabilitado asociado al mensaje, enlaces de navegación y recursos localizados. Sin nuevos estilos ni animaciones; reutiliza los componentes existentes. Revisión independiente de los casos límite y de las validaciones al revisar/confirmar.

No se crearon archivos ni proyectos de pruebas. La vista previa no registra Infrastructure ni ejecuta el inicializador real: sin SQL, migraciones, S3, clientes o contrataciones reales. Host temporal detenido y viewport restaurado. No acredita publicación, reinicio de Rider, Docker ni validación de persistencia en producción.

## SEO técnico y dominio público — 17 de diciembre de 2026

Origen confirmado por el negocio: `https://lrentacar.com`. Metadatos compartidos ES/EN en SSR, canonical por idioma, alternancias, Open Graph/Twitter, datos estructurados y sitemap dinámico implementados. Las rutas administrativas, autenticación, solicitudes de reserva y errores conservan `noindex`; los slugs ausentes devuelven 404 y `/error` devuelve 500. No se crearon archivos ni proyectos de pruebas, dependencias o migraciones.

- Web/Core/Infrastructure en Release y Tailwind compilados con el SDK local 10.0.404, sin errores ni advertencias, con salida aislada `.tools/seo-build`. Compose se validó con `docker compose config --quiet` y una cadena sintética únicamente para interpolación; no se conectó SQL ni se arrancó un contenedor.
- Host auxiliar existente con Razor, recursos y código SEO actuales, enlazado a semilla pública en memoria: **48 URL únicas** del sitemap (9 vehículos, 10 destinos, rutas base y segunda página del catálogo, ES/EN). Todas respondieron HTTP 200 con canonical igual a la URL del sitemap, una descripción no vacía, alternancias completas y un H1. Las referencias de `hreflang` pertenecen al sitemap. JSON-LD válido como JSON, con tipos WebSite, AutoRental, WebPage, Car, Article y BreadcrumbList; esto no sustituye la evaluación de resultados enriquecidos en Google.
- Comprobados filtros y fotografía sin duplicar canonical, alias `/ubicaciones` hacia `/contacto`, persistencia del idioma elegido, errores 404/500, y `noindex` en inicio de sesión y reserva. Development, Production con indexación deshabilitada y Production sin origen bloquean robots, aplican `noindex` y responden 404 al sitemap.
- Contacto conserva sus metadatos y contenido en SSR; solo la resolución del iframe está aislada con streaming. Con un mapa sintético y handler local que espera tres segundos y devuelve 502, el head con canonical/descripción y el H1 llegaron en **0,467 s**; la respuesta terminó en **3,395 s**. Sin peticiones externas durante esa medición. La espera del mapa no retuvo el contenido SEO.
- Navegador: cambio ES/EN y navegación/paginación conservan idioma y metadatos. Catálogo a 390 px con estilos compilados actuales, sin overflow horizontal observado; Contacto en escritorio conserva estilo, H1 y canonical. El primer intento de captura usó un helper sin Static Web Assets en Production; se corrigió únicamente ese host y se repitió la observación. No atribuir ese fallo al producto ni la vista previa a producción. Viewport restaurado.
- Comprobación externa: `lrentacar.com` y `www.lrentacar.com` no resolvieron desde este equipo; consultas de control a `example.com` y `google.com` sí resolvieron. La herramienta web tampoco pudo acceder al dominio, robots o sitemap. No se acredita publicación, DNS global, certificado ni indexación efectiva. No se accedió a cuentas de Search Console/Bing ni se enviaron solicitudes a buscadores.

La verificación HTTP utilizó datos de semilla en memoria y conexión loopback; no ejecutó el inicializador de la aplicación, SQL, migraciones, S3, formularios reales ni un despliegue. Los cinco procesos propios se detuvieron y las dos fuentes auxiliares se restauraron con igualdad SHA-256; el puerto ajeno 5241 no se modificó. Los cambios concurrentes de Dockerfile y del proyecto Web no forman parte de este incremento SEO y se conservaron. Procedimiento pendiente de publicación y verificación del dominio en [la guía de SEO](seo.md).

## Ver resumen no avanza en la reserva pública — 17 de diciembre de 2026

Reproducido en Chrome sobre `https://renta.ksoftech.com/vehiculos/suzuki-swift/reservar`: «Ver resumen» recargaba el mismo formulario mediante GET con los campos en la URL. La inspección de red confirmó **404, `text/html`, para `/_framework/blazor.web.js`**; Blazor no iniciaba y no podía ejecutar `ShowSummaryAsync`. No se registraron solicitudes ni se enviaron mensajes.

La causa corresponde al orden del Dockerfile: restaurar solo los `.csproj`, copiar después los componentes Razor y publicar con `--no-restore`. Se declaró `RequiresAspNetWebAssets=true` en Web y se añadió una comprobación de archivo no vacío al Dockerfile. No se modificaron formularios, reglas de negocio, esquema, configuración del servidor ni secretos. [Explicación del equipo ASP.NET Core y caso reproducible](https://github.com/dotnet/aspnetcore/issues/69341).

- Reproducción local del orden de Docker en una carpeta aislada: restauración original sin Razor, **sin** `Microsoft.AspNetCore.App.Internal.Assets`; restauración corregida aún sin Razor, **con** `Microsoft.AspNetCore.App.Internal.Assets/10.0.15`.
- Copiados después los fuentes actuales y ejecutado `dotnet publish -c Release --no-restore -p:SkipTailwindBuild=true`: publicación correcta, script de **200.645 bytes**, rutas normal y con fingerprint presentes en el manifiesto. Tailwind compilado en **256 ms**. Sin ejecutar el punto de entrada real ni su inicialización SQL.
- Visor existente con Razor/recursos/Core actuales y adaptadores en memoria: compilación **17,37 s, 0 errores/0 advertencias**; runtime local **HTTP 200, `text/javascript`, 200.645 bytes**. Navegador: pasos viaje → resumen → datos, volver a resumen/editar, conservación de lugar y fechas, cambio a tres días y rechazo nativo de un rango inferior al mínimo. Enter y foco en el encabezado comprobados; ES/EN y vistas **1440/390/320 px**, sin overflow horizontal observado. Un intento inmediato tras navegación ocurrió antes de iniciar la interactividad; repetido después del inicio avanzó correctamente. No se afirma protección adicional durante esa ventana inicial.
- Capturas locales: `artifacts/reservation-runtime-2026-12-17/summary-local-1440.jpg` y `summary-local-en-390.jpg`. Datos de semilla en memoria, sin autenticación/persistencia real, SQL, S3, guardado ni WhatsApp. Tamaño del navegador restaurado y visor propio detenido al terminar.

El visor informó una cookie antiforgery anterior no descifrable con sus claves efímeras. Los pasos interactivos anteriores finalizaron correctamente; no se probó el guardado ni se atribuye ese aviso al servidor publicado.

**Pendiente de producción:** reconstruir y desplegar la imagen, comprobar script y circuito Blazor y repetir el recorrido público. Docker Desktop no tiene motor Linux activo en este equipo; no se construyó ni arrancó una imagen Docker. La publicación local y el visor no acreditan un despliegue. Se preservaron los cambios SEO ajenos ya presentes y no se crearon archivos ni proyectos de pruebas.

## Resumen inicial y pendientes reales del expediente — 15 de diciembre de 2026

Corregidos los dos problemas indicados por el usuario y el aviso de su captura: el resumen dependía únicamente de una cotización revisada y el enlace pedía siempre completar el expediente; la validación de servidor enumeraba todos los requisitos, aunque parte ya estuviera cumplida. El resumen usa ahora el snapshot de la reserva desde el inicio, separado de la revisión necesaria para confirmar. Cliente y servidor comparten una evaluación pura de campos pendientes, vigencia hasta la devolución y fotografía frontal. Se mantiene el guardado con datos básicos y los requisitos adicionales existentes para contratar, con ayuda explícita ES/EN.

- Release Web/Core/Infrastructure y Tailwind compilados sin errores/advertencias. Helper existente con Razor/recursos/Core reales, **14,87 s, 0 errores/0 advertencias**. Recursos Core/Web ES/EN válidos, sin duplicados y con paridad. Revisión independiente de confirmación, recargos y respuestas de cliente fuera de orden; estas últimas se descartan si cambió la selección. No se crearon archivos ni proyectos de pruebas.
- Chrome, host propio **5251**, adaptador desconectado en memoria: resumen de reserva visible sin cliente y antes de revisar, sin Confirmar prematuro. Expediente completo muestra ayuda de preparación y **Ver expediente**, y permite abrir la confirmación. Expediente básico muestra solo identificación, domicilio, licencia/vencimiento y foto pendientes; nombre, apellidos y WhatsApp ya registrados no aparecen en el aviso. Mensaje ES/EN y foco del error comprobados.
- Servicio manual sin reserva ni cliente guardado: revisión en inglés muestra renta USD 80, depósito USD 100 y total USD 180. Reserva NIO: fila incompleta mantiene resumen base con aviso; recargo válido de NIO 27 actualiza el total del servicio a NIO 2.962,68 y mantiene depósito USD 100 separado, sin nueva revisión ni guardado. Editar retira Confirmar hasta revisar de nuevo.
- Se editó solo en memoria la licencia sintética para vencer el 19 de diciembre con devolución el 20: el aviso resultante pide únicamente vigencia hasta la devolución. Regresar del expediente conserva el concepto, NIO 27 y resumen del borrador. No se inventan datos ni se rebajan requisitos.
- ES/EN a **320/390/1440 px**, sin overflow horizontal observado. Componentes/estados existentes, foco en el error, sin animaciones nuevas. Capturas inspeccionadas: `.artifacts/reservation-summary/ready-summary-1440.jpg` y `missing-only-390.jpg`. Viewport restaurado y host propio detenido. Revisión con Web Interface Guidelines vigentes.

El helper informó una cookie antiforgery de otra ejecución no descifrable con sus claves efímeras; los flujos interactivos terminaron correctamente. El navegador usa datos ficticios y reglas Core reales: no acredita guardado/concurrencia SQL, documentos reales o despliegue. No se ejecutaron migraciones ni se reinició Rider. No hay cambios de esquema para esta corrección.

## Registro de cliente desde contratación — 15 de diciembre de 2026

Alta en modal, expediente compartido y selección automática implementados. Release final **14,83 s, 0 errores/0 advertencias**, Tailwind **305 ms**. Chrome con Razor real/memoria aislada comprobó dos altas y selección sin cambiar URL, vehículo/fechas/notas conservados, foco inicial/error/retorno y vista EN a 390 × 844 sin overflow horizontal observado. No se ejecutó una contratación real. La carga documental, el descarte/teclado completo y la captura del espaciado final siguen pendientes: el control de navegador se detuvo al no poder verificar la URL durante la recuperación de archivos. Sin migraciones, SQL/S3, archivos de pruebas, reinicio de Rider ni despliegue. [Referencia Stitch, comparación, captura y límites](customer-inline-registration.md).

Fecha: 2 de diciembre de 2026. Proyecto local L Rent A Car.

## Eliminación del sistema aunque falle S3 — 15 de diciembre de 2026

Por autorización expresa del usuario, fotografías individuales y eliminación completa de vehículos/destinos confirman primero el borrado SQL y después intentan la limpieza física con `TryDeleteAsync`. Un 403 de AWS ya no revierte las referencias eliminadas. Se conservan las validaciones de publicación y el esquema de cargas en la raíz, sin prefijo. Diálogos actualizados en ES/EN; no se crearon archivos de pruebas, migraciones, dependencias ni cola de limpieza.

- Solución Release con salida aislada `.tools/image-detach-runtime`: **23.35 s, cero errores y advertencias**; Tailwind **346 ms**. El primer intento con un directorio de intermedios nuevo y `--no-restore` no encontró assets; se corrigió usando los intermedios existentes y una salida aislada, sin tocar la instancia del operador.
- Comprobación directa de los servicios compilados mediante F# interactivo en memoria, sin archivo de pruebas, contra `DB_NAME() = rentacar` confirmado: destino temporal en borrador con dos referencias al objeto propio histórico, eliminación de una foto, consulta de la referencia restante, eliminación del destino y repetición de ambos borrados. **Todos esos recorridos pasaron** aunque ambas limpiezas S3 devolvieron 403 `AccessDenied` (solicitudes `J5MZSXSD2PCAH9A8` y `72P3HK8GYF57YHX5`). Verificación final: **cero filas temporales restantes**; ningún objeto S3 nuevo ni fotografía del negocio eliminada.
- La comprobación SQL de vehículos no pudo completarse: el modelo actual incluye `Vehicles.Quantity`, pero la base consultada aún no tiene esa columna, de otro cambio pendiente del checkout. El intento terminó con SQL 207 y se confirmó cero residuos temporales. No se aplicó esa migración ajena. Compilación y revisión del orden SQL/limpieza del módulo correctas; no atribuirles persistencia de vehículos ya comprobada.
- Navegador en helper aislado `127.0.0.1:5257`, Razor y RESX actuales con datos en memoria: confirmaciones de fotos de vehículos ES/EN, foto de destino ES y destino completo EN; recorrido a **390 y 1440 px**, sin overflow observado, Escape cancela y devuelve foco al botón de origen. La revisión acotada con Web Interface Guidelines no encontró regresiones en los textos/eventos modificados. El helper no acredita autenticación ni borrado SQL desde la interfaz real. Viewport restaurado y pestaña propia cerrada.

El archivo físico rechazado por AWS puede seguir accesible por su URL anterior; no se promete limpieza automática posterior. Cambio local pendiente de cargar en la aplicación habitual, sin reinicio de Rider ni despliegue. [Alcance y límites](image-deletion-permissions.md).

## Datos del cliente al convertir una reserva — 15 de diciembre de 2026

Corregida la carga inicial de `/admin/contrataciones/nueva?reservation=…`: antes solo usaba el teléfono para una búsqueda y dejaba el cliente vacío. Ahora muestra los datos de la solicitud y selecciona una ficha existente únicamente si coinciden nombre, apellido y teléfono normalizado con un solo resultado. No escribe en la carga, no depende del paginado y respeta cliente explícito/borrador compatible. Si hay que completar un expediente, conserva la precarga del formulario en ventana incorporado en paralelo y aclara la acción en ES/EN. Un borrador de otra reserva se descarta del formulario sin sobrescribirlo.

- Compilación final Release Web/Core/Infrastructure **56,61 s**, Tailwind **264 ms**, **0 errores y 0 advertencias**; revisión independiente de matching, selección y borradores. No se crearon archivos ni proyectos de pruebas.
- Chrome con Razor/recursos/Core reales y adaptador existente en memoria, puerto propio **5247**: datos completos de reserva visibles; expediente precargado, guardado y seleccionado; recarga selecciona la coincidencia única; dos fichas coincidentes no se seleccionan automáticamente; teléfono compartido con otros nombres tampoco basta. Una reserva con solo WhatsApp conserva ese dato y los campos no suministrados se muestran sin inventarlos.
- Cliente explícito conservado y datos actuales de su ficha mostrados; revisión de tarifa y confirmación hasta **PREVIEW-CT-0001**, con cliente, vehículo, documentos y condiciones de origen en el detalle. Este servicio es sintético y desaparece al detener el host.
- ES/EN, **320/390/1440 px**, sin desbordamiento horizontal observado. Mensaje específico al intentar revisar sin expediente y foco en el error comprobados en inglés; se reutilizan controles/estilos y no se añaden animaciones. Revisión de los cambios con [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md).
- Capturas locales inspeccionadas: `.artifacts/reservation-customer/selected-1440.jpg`, `source-390.jpg` y `converted-1440.jpg`. La vista temporal restauró el viewport y su host propio fue detenido; no se reinició Rider ni se desplegó. El helper registró avisos por cookies antiforgery de otras ejecuciones con claves efímeras y por el recurso `customer-dialog.js` incorporado en paralelo después de generar su manifiesto; el formulario y la conversión interactivos terminaron correctamente. No se ejecutaron SQL, migraciones, cargas documentales reales ni mensajes externos. El matching SQL se compiló y revisó; su integración con datos reales no se acredita por el adaptador en memoria. La corrección no requiere una migración de esquema.

## Recargos adicionales genéricos y posteriores — 15 de diciembre de 2026

La aclaración del usuario se implementa como una lista opcional de conceptos e importes, independiente de los lugares de retiro/devolución. La empresa puede agregar, quitar o ajustar recargos al contratar y desde el detalle de un servicio confirmado o completado. Los cancelados conservan consulta. La reserva pública y WhatsApp preparado avisan de un posible costo por ubicación, sin importe ni cargo obligatorio.

- Web/Core/Infrastructure Release final: **14,37 s, 0 errores y 0 advertencias**, Tailwind **289 ms**. Helper final con Razor/RESX/Core reales: **21,11 s, 0/0**. Restauración desde la caché local, sin auditoría NuGet en línea. Recursos ES/EN válidos, sin duplicados ni diferencias de claves; `git diff --check` correcto.
- **148 comprobaciones inline** contra los ensamblados reales: colección vacía, conceptos arbitrarios y múltiples, límites de importe/precisión, conceptos de 500/501 caracteres y 100/101 filas; mensajes reales en 16 combinaciones ES/EN, USD/NIO y lugares; totales, fingerprint anterior compatible y rechazos previos al acceso a datos del método de actualización. No se crearon archivos ni proyectos de pruebas.
- Chrome sobre adaptador en memoria, puertos propios **5265–5267**: reserva local sin aviso; retiro o devolución en aeropuerto con aviso ES/EN sin monto; resumen con costo «A valorar al contratar» y total antes de posibles recargos. La reserva no incluye campos de importe de recargo.
- Contratación fuera del local con **cero recargos** aceptada en revisión. Lista con dos conceptos: renta USD 80 + cargos USD 10 y USD 20 + depósito USD 100 = **USD 210**. Una tercera fila vacía bloquea por validación nativa; quitarla permite revisar sin perder las otras. Agregar enfoca el nuevo concepto; quitar mueve el foco a la fila vecina o al botón Agregar.
- Servicio sintético completado: se añadió después un cargo de USD 15 por objeto perdido; renta USD 80 + recargos USD 45 + depósito USD 100 = **USD 225**, conservando el estado completado. En la compilación final también se guardó un cargo posterior de USD 15: renta USD 80, servicio USD 95 y total con depósito **USD 195**. El foco volvió al mensaje visible de éxito después de cerrar la confirmación.
- Servicio manual con retiro/devolución en local admite un concepto ajeno a entrega: accesorio USD 5. Cambiar USD→NIO conserva el concepto y vacía su importe; no reinterpreta ni convierte el valor. En inglés: renta **NIO 2.935,68 + recargo NIO 50 = NIO 2.985,68**, con depósito **USD 100** separado.
- Formulario, detalle y resumen público a **320/390/1440 px**, sin overflow horizontal del documento observado. Datos sintéticos identificados, confirmaciones y conservación del borrador al completar el expediente. Los cambios de recargos pendientes deshabilitan Completar/Cancelar hasta guardar o descartar. Referencia Stitch vigente y capturas reales inspeccionadas; se reutilizan retículas, controles, tipografía y tokens existentes.

La migración aditiva **`20261215193243_AddRentalAdditionalCharges`** agrega la colección JSON y su suma con valores históricos `[]`/cero y restricciones. SQL incremental revisado en `.artifacts/rental-additional-charges.sql`; EF informa que el modelo no tiene cambios pendientes de migración. La escritura real usa la cotización original para recalcular el total, actualiza recargos/suma/fecha en un solo `SaveChangesAsync` y protege con `RowVersion`. Esto acredita implementación y revisión, **no ejecución de la migración ni guardado/concurrencia real en SQL**.

Los helpers no cargaron secretos, SQL, AWS, inicializador ni autenticación real. Se observaron tokens antiforgery de otra ejecución con claves efímeras al compartir el host loopback; las páginas recargadas y los flujos interactivos terminaron correctamente. Viewport restaurado, pestañas propias cerradas y hosts propios detenidos. No se reinició Rider, no se escribieron datos reales ni se enviaron mensajes o se desplegó. Para activar esta versión en la ejecución habitual, deben aplicarse las migraciones pendientes a `rentacar` con el respaldo y las verificaciones del proyecto y después volver a ejecutar desde Rider.

Evidencia: [detalle final escritorio](../artifacts/ui-ux/2026-12-15/location-surcharge/additional-charges-final-1440.jpg), [detalle final móvil](../artifacts/ui-ux/2026-12-15/location-surcharge/additional-charges-final-390.jpg), [dos conceptos en formulario](../artifacts/ui-ux/2026-12-15/location-surcharge/additional-charges-form-390.jpg), [NIO/inglés](../artifacts/ui-ux/2026-12-15/location-surcharge/additional-charges-nio-en-390.jpg) y [reserva pública](../artifacts/ui-ux/2026-12-15/location-surcharge/public-summary-320.jpg). [Referencia y decisiones](surcharge-design.md).

## Aeropuerto y direcciones de reserva — 15 de diciembre de 2026

Se añade Aeropuerto a retiro y devolución y se permiten indicaciones opcionales independientes en el primer paso. `ReservationSelection.PickupAddress`/`ReturnAddress` admiten hasta 500 caracteres; el servidor normaliza/valida antes de cotizar y guardar. Local ignora el borrador y conserva la oficina. Se reutilizan los snapshots de dirección existentes, sin migración ni cambios en reservas históricas. Resumen, sidebar, administración y WhatsApp muestran las direcciones; los saltos de línea se conservan y el texto del cliente no se traduce. Las notas generales y dirección de residencia siguen independientes.

- Release Web/Core/Infrastructure con salida aislada `.tools/airport-build`: **22.48 s, 0 errores y 0 advertencias**. Tailwind **779 ms**. Revisión estática independiente y cuatro XML de recursos válidos, sin duplicados; doce claves Web nuevas con paridad ES/EN. `git diff --check` sin errores; advertencias de finales de línea en archivos preexistentes.
- Infrastructure: **16 comprobaciones inline por reflexión**, sin archivos de pruebas ni SQL: normalización, 500/501 caracteres, controles, oficina con/sin ubicación, mensajes ES/EN y snapshots; huellas históricas con/sin políticas compatibles cuando las direcciones están vacías; cambio de cualquiera de las direcciones distingue un reintento; WhatsApp traduce Aeropuerto/etiquetas y conserva el contenido ingresado. Ningún mensaje fue enviado.
- Helper existente de Contacto con Razor/RESX/Core reales y servicio en memoria actualizado, salida `.tools/airport-preview-build`, puerto **5263**: **10.52 s, 0 errores y un aviso NU1900** por no estar disponible la auditoría de NuGet. No registra Infrastructure/EF, conexión SQL, AWS, inicializador ni cuenta real. El puerto 5262 estaba ocupado y se dejó intacto. Se observó un token antiforgery previo no descifrable, propio de claves efímeras compartiendo host; el flujo interactivo terminó correctamente.
- Chrome: **320/390/768/1024/1440 px**, documento sin desbordamiento horizontal observado. Selectores nativos, textarea con etiqueta/ayuda, máximo 500, ambos opcionales. Tab desde retiro llega a sus indicaciones con foco de **2 px**. No se añaden animaciones; se reutilizan los estilos vigentes. Revisión según las [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md) sin hallazgos nuevos en los controles del incremento.
- Aeropuerto con indicaciones de vuelo y Managua con barrio/casa: ambos aparecen completos y multilínea en resumen y sidebar. Editar viaje conserva los valores; alternar Local/Aeropuerto conserva el borrador sin usarlo para la oficina. En inglés, retiro Managua y devolución Airport con indicaciones vacías permiten continuar. Etiquetas, placeholders y ayuda traducidos; la dirección escrita permanece intacta.
- WhatsApp vacío rechazado con foco en el teléfono. Reserva sintética **PREVIEW-0001** guardada únicamente en memoria y redirigida a confirmación local; `/admin/reservas/1` mostró ambas direcciones y la nota general independiente. Cambio ES/EN del detalle conserva sus snapshots. Esto acredita el flujo de UI con adaptador, **no persistencia SQL ni apertura/envío real de WhatsApp**.
- Comparación visual mediante `view_image` de la referencia Stitch y capturas finales: agrupación, labels, alturas, jerarquía, composición y orden móvil correctos dentro del diseño existente. Se descartan horas, logo sustituto y datos ficticios del concepto; no se atribuye una aprobación adicional. Capturas: [formulario 1440](../artifacts/ui-ux/2026-12-15/reservation-addresses/form-1440.jpg), [390](../artifacts/ui-ux/2026-12-15/reservation-addresses/form-390.jpg), [inglés 390](../artifacts/ui-ux/2026-12-15/reservation-addresses/form-en-390.jpg), [resumen](../artifacts/ui-ux/2026-12-15/reservation-addresses/summary-1440.jpg) y [administración simulada](../artifacts/ui-ux/2026-12-15/reservation-addresses/admin-1440.jpg).

La comprobación final de la aplicación principal **localhost:5100** encontró **cero opciones Aeropuerto** después de cargar su formulario: aún ejecuta la versión anterior y requiere volver a ejecutar desde Rider. No se reinició una instancia ajena, no se aplicaron migraciones ni se escribieron datos reales. Sin despliegue, archivos de pruebas o dependencias nuevas. Viewport restaurado; host propio 5263 detenido al terminar.

## Entrada suave de tarjetas — 15 de diciembre de 2026

Por solicitud expresa, las tarjetas de Explorar (incluido el destacado), los cuatro vehículos y los tres destinos de Inicio comparten revelado de 240 ms con `ease-out`, opacidad y desplazamiento de 16 px. Marcadores en los tres componentes Razor, interop de viewport/foco en `scroll-reveal.js`, inicialización desde `LRentACar.Web.lib.module.js` y tokens/reglas en la entrada Tailwind. Se conserva SSR, contenido, consultas, enlaces y hover; no se crean archivos de pruebas ni se incorporan dependencias.

- Compilación Release final del proyecto Web y sus referencias con el SDK local 10.0.404, salida aislada `.tools/scroll-reveal-build`: **10.95 s, 0 errores y 0 advertencias**. Tailwind **243 ms**; sintaxis de ambos módulos comprobada con `node --check`. `git diff --check` sin errores de whitespace.
- Helper existente de Explorar enlazado con los Razor/RESX/Core actuales, snapshots públicos y activos actualizados: build final **1.65 s, 0 errores/advertencias**; revisión en `127.0.0.1:5250`, sin inicializar SQL/S3 ni ejecutar servicios de escritura reales. El log registró un token antiforgery anterior que no se pudo descifrar, coherente con las claves efímeras del helper; las páginas públicas y su filtro GET respondieron correctamente. No se acredita autenticación ni envío de formularios protegidos.
- Chrome real: Inicio y Explorar a **320/390/1440 px**, ES/EN; sin overflow horizontal observado. Tarjetas fuera del viewport en `pending`, visibles al entrar y conservadas después. Muestreo móvil durante scroll: `pending` → `revealed` con `scroll-reveal 0.24s`, opacidad 0 → 0.113 → 0.506 → 0.916 → 1 y translate 16 → 14.19 → 7.90 → 1.34 → 0 px, final `complete`. [Muestras](../artifacts/ui-ux/2026-12-15/scroll-reveal/explore-animation-samples.json).
- Navegación mejorada de Explorar a Inicio y filtro Rivas en inglés comprobados: **2 places to explore**, tarjetas visibles, región/idioma/anchor conservados. Inicio móvil comienza con siete tarjetas pendientes; los tres destinos quedan visibles al recorrer la página. Tab sobre una tarjeta pendiente la muestra inmediatamente, conserva enlace activo y foco de **2 px**.
- Emulación real de `prefers-reduced-motion: reduce` durante la sesión: cero tarjetas ocultas o pendientes. Se retiró la emulación. Los fallbacks sin JavaScript/API y de impresión se revisaron en código; no se declaran probados mediante impresión o navegador sin JavaScript. No hay hallazgos nuevos en los archivos de la animación al aplicar las Web Interface Guidelines vigentes.
- La comprobación HTTP final en la ejecución habitual **localhost:5100** devolvió 200 para `/` y `/explorar`, pero **cero marcadores nuevos**: esa instancia aún ejecuta los Razor anteriores y requiere reinicio desde Rider. No se reinició la ejecución del operador, no se desplegó ni se modificaron datos. La validación visual corresponde al helper aislado.

Capturas locales: [Inicio móvil](../artifacts/ui-ux/2026-12-15/scroll-reveal/home-390.jpg), [Explorar móvil](../artifacts/ui-ux/2026-12-15/scroll-reveal/explore-390.jpg) y [destinos de Inicio en escritorio](../artifacts/ui-ux/2026-12-15/scroll-reveal/home-destinations-1440.jpg). Viewport restaurado y host temporal detenido al terminar.

## Revalidación de eliminación de imágenes — 15 de diciembre de 2026

El usuario autorizó corregir el permiso y aclaró posteriormente que todas las cargas deben seguir en la **raíz del bucket, sin carpetas ni prefijo**. Se confirmó que `AmazonS3:KeyPrefix` efectivo permanece vacío; no se había aplicado ningún cambio antes de esa corrección. Se descartó la alternativa `lrentacar/` y se retiró únicamente su JSON local propuesto.

La inspección real con STS e IAM confirmó el usuario **kenny** y las políticas `SystemAdministrator` v12 (`Allow s3:*`) y `AWSCompromisedKeyQuarantineV2` v5 (`Deny s3:DeleteObject`, entre otras acciones). `iam:SimulatePrincipalPolicy` devolvió **`s3:PutObject = allowed`** y **`s3:DeleteObject = explicitDeny`**, señalando la política de cuarentena. Añadir otro permiso `Allow` no corrige esta denegación. AWS indica seguir el caso de seguridad correspondiente y no retirar esa política. [Referencia oficial](https://docs.aws.amazon.com/aws-managed-policy/latest/reference/AWSCompromisedKeyQuarantineV2.html).

El servicio real volvió a confirmar propiedad, lectura HTTP 200 y SHA-256 del objeto temporal histórico y reprodujo **403 `AccessDenied`** al ejecutar `DeleteObject` (solicitud `FSZQ4B5F59RDGZ0M`). Antes se comprobó `DB_NAME() = rentacar` y se regeneró la propuesta de permisos mínimos con **69 referencias propias actuales y el objeto temporal**: 70 ARN únicos, sin comodines, solo `s3:DeleteObject`. El JSON se conserva como referencia, sin aplicarlo como solución de la cuarentena. Evidencia de IAM local sin secretos: `.tools/runtime/image-delete-identity-inspection.json`.

Sin escrituras SQL, cargas nuevas, borrado de imágenes del negocio, cambios de configuración o permisos AWS. No se intentó retirar la cuarentena. No hubo cambios de código de aplicación ni nueva comprobación de interfaz o despliegue. La eliminación **todavía no está resuelta**: requiere resolver el caso de seguridad y disponer de una identidad legítima habilitada antes de repetir carga/lectura/borrado reales. [Diagnóstico y pasos concretos](image-deletion-permissions.md).

## Bloqueo de eliminación de imágenes — 14 de diciembre de 2026

Se reprodujo con el servicio real: el objeto temporal histórico `1d7dff14f18c411e89040955e347a4fd.png` conserva su metadato propio y SHA-256 documentado; lectura pública HTTP 200, pero `DeleteObject` responde **403 `AccessDenied`**. No se borraron imágenes del negocio. El navegador confirmó apertura y cancelación del diálogo de eliminación de fotografías del vehículo, sin ejecutar el borrado de una fotografía real.

Se confirmó `DB_NAME() = rentacar` y se verificaron las 44 referencias distintas de fotografías y logotipo contra el almacenamiento propio. Se generó una propuesta IAM local con ARN exactos para esas 44 imágenes y el objeto temporal, sin comodines, cambios SQL, listado del bucket ni permisos aplicados. JSON validado; `git diff --check` sin errores. No hay cambios en código de aplicación ni nueva validación de despliegue. La eliminación continúa pendiente del permiso efectivo `s3:DeleteObject` en AWS. [Diagnóstico y procedimiento manual](image-deletion-permissions.md).

## Refinamiento de artículos de Explorar — 14 de diciembre de 2026

Carrusel con miniaturas, flechas, teclado, swipe, créditos activos y estados de error/reintento; cabecera editorial y actividades en panel negro responsive. Dirección generada realmente en Stitch sobre el sistema aprobado, con capturas y comparación documentadas. Release **12.01 s, 0 errores/0 advertencias**, Tailwind **235 ms**; sintaxis JS válida. Chrome **320–2560 px**, ES/EN, foco de 2 px, swipe y movimiento reducido comprobados; bloqueo fotográfico y recuperación con Retry a 320 px. Diez rutas HTTP 200 con tres fotos y cuatro actividades mediante el helper existente y copia pública en memoria. Helper **8.27 s**, cero errores y NU1900 por auditoría NuGet sin conectividad. Sin cambios SQL/S3, archivos de pruebas ni despliegue; no acredita autenticación/persistencia reales nuevas. Viewport/emulaciones restaurados y pestaña/host propios cerrados. Rider se preserva y requiere reiniciar su ejecución. [Evidencia y límites](explore.md#refinamiento-del-artículo-carrusel).

## Incremento de reservas — 14 de diciembre de 2026

Flujo Reservar, En local/departamentos, fechas/mínimo, resumen y cliente implementado; dos migraciones aplicadas a `rentacar` con respaldos verificados y WhatsApp **+505 8404 1463** configurado. Release final **0 errores/0 advertencias, 12.66 s**, Tailwind 190 ms; preview 0/0. Navegador IAB revisado a 320/390/768/1440, teclado/foco y movimiento reducido. Cotización real comprobada; persistencia SQL verificada dentro de rollback y recorrido completo con guardado en memoria. Cero reservas ficticias persistidas y cero mensajes enviados. [Detalle, capturas y límites](reservations.md). Hosts temporales cerrados; sin nueva comprobación de despliegue, Docker ni Rider Run/Debug.

Las capturas y los conceptos de `docs/design/` son evidencia local excluida de Git. Los enlaces a esos archivos solo están disponibles en el equipo donde se generaron; el repositorio conserva los resultados documentados sin incluir esas imágenes de trabajo.

## Implementación entregada

- Solución .NET 10 con Core, Infrastructure y Web; Blazor y Tailwind.
- Catálogo, búsqueda, categorías, rango de precio, moneda, modalidad y orden en URL compartible; ficha y contacto.
- Administración autenticada de vehículos, fotografías, tarifas, negocio, ubicaciones, redes y categorías.
- USD/NIO y renta diaria/por hora habilitables, con importes independientes conservados al desactivar opciones.
- Persistencia SQL Server `rentacar` mediante EF Core 10.0.15 y migraciones versionadas.
- Fotografías y logotipo mediante el SDK oficial de Amazon S3, con nombres GUID en la raíz del bucket compartido, validación y errores controlados. Sin almacenamiento local alternativo.
- Notificaciones, confirmaciones de estilo Swal, spinners, skeletons y animaciones con movimiento reducido.
- Perfiles de Rider, compilación de Tailwind, Dockerfile por etapas y Compose con datos persistentes.

## Configuración local de Rider

- Rider instalado: versión real 2025.3.3, confirmada en `product-info.json`; su carpeta conserva el nombre de la instalación 2025.1.3.
- SDK global: .NET 8 y 9. La configuración personal `LRentACar.sln.DotSettings.user`, ignorada por Git, selecciona `.tools/dotnet/dotnet.exe` y MSBuild del SDK 10.0.404 para esta solución. Se corrigió el nombre anterior `.slnx.DotSettings.user`, que Rider no carga incluso para soluciones `.slnx`.
- Perfil compartido `.run/LRentACar Development.run.xml`: proyecto Web, `net10.0`, runtime .NET y perfil `http` de `launchSettings.json`, con `Development` y `http://localhost:5100`. Compila el proyecto y Tailwind antes de ejecutar.
- Compilación con el SDK local: `dotnet build LRentACar.slnx --no-restore --disable-build-servers -m:1 -v minimal`, con cero errores y advertencias, incluida la generación de Tailwind.
- Una consulta SQL de solo lectura confirmó el catálogo `rentacar` y las tres migraciones aplicadas, incluida `20261202224934_ConfigureVehicleMinimumRentalDays`. El arranque posterior informó que no había migraciones pendientes.
- El perfil `http` inició correctamente desde CLI con el SDK local. `/health`, `/`, `/vehiculos`, `/admin/iniciar-sesion` y `/css/site.css` devolvieron HTTP 200. Se cerró la instancia previa de esta aplicación que ocupaba el puerto y después la ejecución temporal; el puerto 5100 quedó libre para Rider.
- El intento inicial desde Rider falló: los registros confirmaron una solución virtual con cero proyectos cargados, `No project found by location` y `Project is not specified`. El error secundario de `MSBuild.rsp` provino de intentar compilar sin proyecto; no se modificó ningún archivo de respuesta de MSBuild. Se abrió `LRentACar.slnx` mediante el lanzador oficial de Rider y el usuario aceptó su aviso de confianza. La solución real creó `.idea/.idea.LRentACar/.idea`, cargó los tres proyectos y mantuvo seleccionado **LRentACar Development**. Los registros confirmaron el uso del SDK local 10.0.404.
- Rider informó también falta de espacio al copiar un analizador Razor. Se liberaron aproximadamente 85 MB eliminando únicamente `bin` y `obj` de `.tools/navigation-loader-build`, salidas regenerables sin procesos que las utilizaran. No se eliminaron SDK, paquetes, datos de la aplicación ni archivos ajenos al proyecto. Las compilaciones posteriores desde el IDE finalizaron correctamente.
- **Run desde Rider verificado:** a las 17:34 se inició `src/LRentACar.Web/bin/Debug/net10.0/LRentACar.Web.exe`, PID 39304, hijo directo del proceso `rider64.exe` PID 14172. `/health`, `/`, `/vehiculos`, `/admin/iniciar-sesion` y `/css/site.css` respondieron HTTP 200. Se había detenido la instancia Release previa que ocupaba el puerto 5100. Después se detuvo Run mediante el atajo del IDE para comprobar Debug.
- **Debug desde Rider verificado:** a las 17:35 se inició el mismo proyecto, PID 17092, hijo de `JetBrains.Debugger.Worker.exe` PID 46768. Los registros de Rider confirmaron `debug=true` y `Receiving debugger session info, target process pid is 17092`. Salud, inicio, catálogo y acceso administrativo respondieron HTTP 200; el navegador volvió a cargar el catálogo con sus nueve vehículos. La aplicación se dejó activa bajo Debug en `http://localhost:5100`.
- El mapa de teclas activo **Visual Studio 2022** usa **Ctrl+F5** para Run, **Alt+F5** para Debug y **Shift+F5** para Stop. La verificación final se inició con estos atajos en la ventana de Rider; no se sustituyó por una ejecución CLI.

## SQL Server y S3: comprobación real posterior

El usuario cambió la selección inicial: la conexión debe reutilizar la de Smart TPV Nova cambiando únicamente el catálogo a `rentacar`, y las imágenes deben seguir su esquema en la raíz de `biossoft-mereb-crm`, sin carpeta exclusiva. La conexión y las dos claves S3 se guardaron en User Secrets de Web; no se incorporaron a los archivos versionados.

| Comprobación | Evidencia |
| --- | --- |
| SQL previo a migrar | Una conexión nueva confirmó `DB_NAME() = rentacar`, 0 tablas de usuario y ningún historial EF. |
| Migraciones aplicadas | `--migrate` completó `20261202221459_InitialSqlServer`. Una conexión nueva confirmó siete tablas de aplicación, `__EFMigrationsHistory`, un negocio y seis categorías; cero vehículos y cero administradores. |
| Tarifas SQL | Las cuatro columnas de tarifas son `decimal(18,2)`. |
| Reejecución | El arranque posterior informó que la base ya está actualizada, sin volver a aplicar migraciones. `has-pending-model-changes` no detectó diferencias pendientes. |
| Compilación final | Release y Tailwind: 0 advertencias y 0 errores. Auditoría NuGet con dependencias transitivas: ningún paquete vulnerable conocido en los orígenes consultados. |
| Aplicación reiniciada | SQL Server activo en `http://localhost:5100`; `/health`, `/`, `/vehiculos`, `/contacto` y `/admin/iniciar-sesion` respondieron 200. |
| Subida S3 real | El servicio de la aplicación cargó el logotipo original con `PublicRead`, metadato `application=LRentACar` y nombre GUID directamente en la raíz. |
| Lectura pública S3 | HEAD y GET anónimos respondieron 200. Los 19 641 bytes descargados y su SHA-256 coincidieron con el original. |
| Propiedad del objeto | La validación de la aplicación reconoció el metadato propio mediante HEAD anónimo al endpoint regional, sin redirecciones. |
| Eliminación S3 | AWS rechazó `DeleteObject` con HTTP 403 `AccessDenied`. No se modificaron permisos, políticas, ACL del bucket ni objetos ajenos para eludirlo. |

Objeto creado por la comprobación, **pendiente de retirar por falta de permiso de eliminación**:

- Bucket: `biossoft-mereb-crm`, región `eu-north-1`.
- Clave: `1d7dff14f18c411e89040955e347a4fd.png`.
- [Logotipo de verificación en S3](https://biossoft-mereb-crm.s3.amazonaws.com/1d7dff14f18c411e89040955e347a4fd.png).
- SHA-256: `3431CAE50E9362D9CFFD8BE33FA9D886584DF14B54D1D5B4546E877CE87BD38F`.

Las credenciales de Smart permiten la carga pública pero rechazaron la consulta de metadatos firmada. Se ajustó la comprobación de imágenes para consultar el endpoint público regional autorizado, manteniendo la validación del nombre, origen y propiedad antes de eliminar. HTTP 403 no se interpreta como ausencia. La eliminación administrativa conserva la referencia en la base cuando AWS rechaza el borrado; se necesita permiso `s3:DeleteObject` para completar esa operación y retirar el objeto de verificación.

La comprobación usó el servicio real de almacenamiento mediante una herramienta operativa temporal, sin publicar un vehículo ficticio ni alterar el logotipo del negocio en SQL. No constituye una prueba de carga a través del formulario del navegador ni un despliegue Docker. El SQLite anterior se conserva sin importación automática. La ejecución SQL requirió el proceso normal de Windows: el entorno restringido impedía usar su cifrado; no se redujo la seguridad de la cadena de conexión.

## Logotipo suministrado por el usuario

El PNG adjunto por el usuario sustituyó el recurso de marca inicial. Se conservan sus bytes y transparencia, sin recortarlo ni modificarlo: 1774 × 887 píxeles y 667 613 bytes. El recurso incluido en `wwwroot/images/logo.png` coincide con el original.

Se cargó mediante el servicio real a `a461724ec3fb4f16990fef225a527e0e.png`, en la raíz del bucket. La lectura pública devolvió HTTP 200 y SHA-256 `71C81CC6BD5314FAEA161EF784E8866C2C4B0DD7A68C84DB58E45105DC3D4FEF`, coincidente con el archivo suministrado. El servicio administrativo guardó la URL como `BusinessSettings.LogoPath` en `rentacar`; una lectura posterior comprobó ese valor y que los demás ajustes del negocio se conservaron.

Los layouts público y administrativo utilizan el logotipo configurado con `object-contain`, dimensiones proporcionales y fondo oscuro para sus letras blancas. La vista previa de configuración también utiliza fondo oscuro. No se eliminó ningún logotipo anterior ni se interpretó esta carga permanente como objeto temporal.

## Semilla real del catálogo de referencia

Se revisaron las nueve piezas publicadas en `https://lrentacarni2023.web.app/`, `carro-1.png` a `carro-9.png`. El manifiesto versionado es `src/LRentACar.Web/Seed/catalogue.json`; [la procedencia y clasificación](catalogue-seed.md) documenta todos los registros.

La ejecución real de `--seed-catalogue` aplicó también `20261202223409_CatalogueSeedAndOptionalSpecifications`, creó nueve vehículos, completó nueve importaciones y cargó nueve fotografías. Todos quedaron publicados. Una conexión nueva confirmó ambas migraciones en el historial, nueve vehículos y nueve fotografías, con la siguiente distribución:

| Categoría | Vehículos |
| --- | --- |
| Sedán | Suzuki Alto, Toyota Corolla, Hyundai Elantra. |
| Compacto | Suzuki Swift, Suzuki Baleno, Chevrolet Spark. |
| SUV | Chevrolet Tracker. |
| 4x4 | Toyota Hilux. |
| Microbús | Chevrolet N400. |

Las nueve fotografías públicas de S3 respondieron 200 y sus bytes y SHA-256 coincidieron con los originales descargados del sitio. Todas utilizan nombres GUID en la raíz del mismo bucket. La semilla conserva transmisión, plazas, equipaje y aire acondicionado publicados; año, kilometraje, combustible y las cuatro tarifas permanecen sin datos porque la fuente no los confirma. No se dedujo la tracción técnica a partir de la categoría.

Una segunda ejecución completó con **0 vehículos creados, 9 omitidos y 0 fotos cargadas**. El registro SQL `CatalogSeedImports` permite reanudar importaciones incompletas y omitir las completadas sin sobrescribir las ediciones posteriores del negocio. La importación es explícita; el arranque habitual no vuelve a cargar la flota ni requiere conectarse al sitio de referencia.

El año y el aire acondicionado admiten valores desconocidos. El catálogo omite esos datos cuando no están confirmados; el editor permite año vacío y aire acondicionado sin información. Las imágenes se muestran completas mediante `object-contain`. La compilación final de Web y Tailwind terminó con 0 avisos y 0 errores; EF no detectó cambios de modelo pendientes.

En navegador se comprobó el logotipo nuevo servido desde S3, los nueve vehículos y ausencia de desbordamiento horizontal a 320, 390 y 1440 píxeles. Los filtros mostraron tres sedanes, una Hilux en 4x4 y un N400 en Microbús. La ficha de Suzuki Alto conservó sus especificaciones sin inventar año ni precios. Se restableció el viewport normal y se dejó el catálogo abierto en `http://localhost:5100/vehiculos`.

Capturas posteriores a la importación: [catálogo con vehículos](design/previews/catalogue-seeded-desktop.jpg) y [logotipo en móvil](design/previews/brand-logo-mobile.jpg). La administración autenticada con el nuevo esquema no se ha recorrido: todavía debe configurarse la cuenta inicial. La limitación de eliminación S3 descrita arriba continúa vigente; las nueve fotos de flota y el nuevo logotipo son datos permanentes del negocio.

## Tarifas iniciales y restricción opcional por vehículo

El usuario autorizó establecer tarifas iniciales a partir del mercado nicaragüense y precisó que el mínimo de días debe poder activarse o desactivarse **por vehículo**. Las fuentes y los 36 importes elegidos se detallan en [market-pricing.md](market-pricing.md). Son precios iniciales propios, sin asumir seguros o impuestos incluidos ni cotizaciones confirmadas para estas unidades.

Se aplicó `20261202224934_ConfigureVehicleMinimumRentalDays`, que añade únicamente `Vehicles.MinimumRentalDays` nullable, sin mínimo global. `null` significa sin restricción; los valores informados se validan entre 1 y 365. El editor incorpora una casilla y el campo de días. Las tarjetas y fichas muestran el mínimo y su total por moneda; en modalidad horaria lo expresan también como días × 24 horas.

Una lectura previa confirmó nueve vehículos sin tarifas. La carga inicial completó los 36 importes y asignó tres días a esos nueve vehículos mediante una transacción SQL por sus identificadores y slugs exactos, guardando antes los valores originales fuera de Git. No modificó nombre, categoría, fotos, características, monedas habilitadas ni modalidades. Una conexión nueva confirmó coincidencia de los 36 importes y nueve mínimos con el manifiesto; el historial contiene las tres migraciones aplicadas. Una segunda invocación de la carga inicial no cambió tarifas ni restricciones.

La conversión inicial utilizó C$36.6243 por USD, publicada por el BCN para 2026, con dos decimales. Los importes horarios son un prorrateo comercial de la tarifa diaria entre 24, no una oferta independiente por hora encontrada en el mercado. Se mantienen como importes editables e independientes después de registrarlos; no hay conversión automática ni actualización desde competidores.

Comprobaciones del incremento:

- Web y Tailwind compilaron en Release con 0 advertencias y 0 errores. EF no detectó cambios de modelo pendientes.
- El filtro público USD/día de 40 a 45 devolvió Swift, Baleno, Corolla y Elantra: cuatro vehículos.
- Suzuki Alto mostró US$35 por día y un mínimo de tres días: US$105. Por hora mostró US$1.46 y 72 horas mínimas: US$105.12. La diferencia se debe al redondeo del importe horario almacenado, documentado en la regla inicial.
- Se cambió temporalmente solo el mínimo del Alto de tres a `null`: desaparecieron el aviso y el total mínimo, y la tarifa siguió visible. Un bloque de restauración devolvió el mínimo a tres y se comprobó nuevamente la ficha. No se alteraron los otros vehículos.
- Ficha comprobada en navegador a 320, 390 y 1440 píxeles, sin desbordamiento horizontal. Se restableció el viewport y se dejó el catálogo con los nueve vehículos abierto en localhost.
- Durante la revisión hubo modificaciones de estilos posteriores al primer build. Se recompiló conservando esas modificaciones y se verificó la carga de estilos y el estado oculto del aviso de error de Blazor antes de capturar la ficha final.

Capturas: [ficha con tarifas y mínimos](design/previews/vehicle-market-rates-desktop.jpg) y [ficha móvil](design/previews/vehicle-market-rates-mobile.jpg). La comprobación de quitar la restricción fue un cambio controlado del dato y su resultado público; no se declara una sesión administrativa autenticada con la nueva casilla. No se crearon archivos ni proyectos TEST.

## Comprobaciones del incremento anterior

| Comprobación | Resultado |
| --- | --- |
| SDK local | .NET SDK 10.0.404 disponible en `.tools/dotnet`; no se cambió el SDK global. |
| Compilación Release | Correcta, sin errores ni advertencias. Incluye compilación de Tailwind. |
| `dotnet publish` Release | Correcto. Se arrancó la DLL publicada y se comprobaron recursos y navegación. |
| Auditoría NuGet, incluidas dependencias transitivas | Sin paquetes vulnerables conocidos en los orígenes consultados. |
| `docker compose config --quiet` | Correcto. |
| HTTP de la publicación local | `/`, `/vehiculos`, `/contacto`, `/ubicaciones`, `/health` y `/robots.txt`: 200. Ficha inexistente: 404. |
| Autenticación | Inicio y cierre de sesión comprobados. Administración sin sesión redirige a inicio de sesión. |
| Configuración comercial | Activar/desactivar monedas y modalidades aplica al catálogo. Se rechaza dejar ambos grupos sin ninguna opción. |
| Filtros móviles | NIO, modalidad por hora y rango 290–300 conservados en la URL tras enviar el formulario. Identificadores HTML únicos. |
| Ubicaciones y redes | Alta administrativa y aparición en contacto comprobadas con registros temporales. No se visitaron ni enviaron mensajes a esos enlaces. |
| Mensajes | Notificación de guardado y error de S3 sin configuración comprobados. El error no afecta al catálogo ni crea una imagen local. |
| Confirmaciones | Modal con foco inicial en Cancelar, cierre mediante Escape y retorno de foco al botón de origen comprobados. |

La comprobación negativa inicial de S3 utilizó deliberadamente un bucket vacío en el proceso de revisión. En esa etapa no se subió ni eliminó ningún objeto AWS. La comprobación real posterior y su limitación de eliminación figuran arriba. El catálogo puede arrancar sin configurar el almacenamiento; una carga administrativa informa la configuración faltante.

Antes de sustituir el almacenamiento local inicial por S3 se comprobó el recorrido de alta de un vehículo temporal, fotografía, publicación, ficha y cuatro tarifas. Esa comprobación anterior no acredita una carga real a S3. Los datos de revisión se alojaron en un directorio separado de la carpeta normal de datos de la aplicación y se retiraron al finalizar, junto con las credenciales temporales y la publicación de revisión. No constituyen inventario del negocio.

No se crearon archivos ni proyectos de pruebas automatizadas. No se emitieron reservas, pagos ni comunicaciones externas. La ejecución se comprobó por CLI con los artefactos publicados; no se declara una sesión de depuración ejecutada desde la interfaz de Rider.

## Revisión responsive y visual

Navegador: ChatGPT in-app browser. Capturas mediante la API de screenshot del navegador en JPEG, con viewport explícito. Se restableció el viewport al terminar.

Se revisaron inicio, catálogo, contacto, negocio, editor de vehículo y categorías a **320 y 390 px**: ninguna de las doce combinaciones presentó desbordamiento horizontal del documento. Se revisaron también catálogo y administración a **1440 × 1050 px**.

Los filtros permanecen abiertos en escritorio y se despliegan mediante un control nativo en móvil para dar prioridad a los vehículos. Sus dos presentaciones reutilizan un componente y tienen identificadores distintos.

Se inspeccionaron con `view_image` los conceptos y las capturas finales en una misma revisión:

| Punto comparado | Resultado y decisión |
| --- | --- |
| Paleta | Blanco, negro y amarillo, con bordes y superficies neutras consistentes. |
| Composición | Inicio de dos columnas en escritorio y una en móvil; administración con navegación lateral y paneles separados. |
| Tipografía y controles | Jerarquía, tamaños, etiquetas y campos coherentes; navegación y controles implementados en Razor. |
| Texto inicial | Titular, descripción y acción principal conservados. Sin etiquetas decorativas añadidas sobre el titular. |
| Marca e imágenes | Logotipo y automóvil del sitio de referencia conservados, frente a las recreaciones de los conceptos. |
| Catálogo | Estado vacío real hasta cargar inventario; los vehículos y tarifas conceptuales no se publican como flota real. |
| Filtros | Desde/hasta son importes, corrigiendo los controles de fecha dibujados en el concepto. Se respetan moneda y modalidad activas. |
| Estados | Toasts, confirmaciones, loading y skeletons incorporados como estados solicitados del mismo sistema visual. |

La estructura y las superficies disponibles se comprobaron visualmente frente a los conceptos. No se declara una reproducción literal de sus vehículos. La revisión visual inicial no utilizó imágenes reales de inventario en S3; posteriormente se comprobó por HTTPS público únicamente el logotipo usado en la verificación descrita arriba. Estas diferencias responden a los datos reales, la identidad existente y las instrucciones posteriores del usuario.

## Capturas

- [Administración y configuración](design/previews/admin-desktop.jpg).
- [Editor de vehículos](design/previews/admin-editor.jpg).
- [Notificación de éxito](design/previews/admin-success.jpg).
- [Confirmación tipo Swal](design/previews/admin-confirmation.jpg).
- [Error controlado de S3](design/previews/admin-s3-error.jpg).
- [Inicio y catálogo de escritorio](design/previews/catalogue-desktop.jpg).
- [Inicio y catálogo móvil](design/previews/catalogue-mobile.jpg).

Conceptos generados con Image Gen integrado: [catálogo](design/catalogue-concept.png), [administración](design/admin-concept.png) y [ficha](design/vehicle-concept.png). Los briefs de interfaz completa solicitaron identidad negra/amarilla, fondo blanco, controles nativos para Blazor/Tailwind, catálogo filtrable, editor y tarifas independientes, sin métricas comerciales inventadas. Son referencias de diseño y no fotografías de inventario.

## Ajuste de especificaciones del vehículo

Se retiró aire acondicionado del editor y de las especificaciones públicas, conservando su información histórica en SQL Server. La ficha muestra siempre Año y Combustible; cuando faltan datos, indica «Sin especificar». El selector administrativo ofrece Gasolina, Diésel y la opción sin especificar. Las tarjetas incorporan el combustible cuando está informado y conservan el año registrado.

La solución y Tailwind compilaron con 0 advertencias y 0 errores. Se verificó la ficha de Suzuki Alto a 320, 390 y 1440 px, sin desbordamiento horizontal, con Año y Combustible visibles y sin la especificación de aire acondicionado. También se comprobó el foco mediante teclado y el regreso al catálogo con sus nueve vehículos. Se restableció el viewport al terminar.

La revisión se ejecutó temporalmente en `localhost:5101` con la compilación nueva. Una consulta previa de solo lectura confirmó las tres migraciones aplicadas y la configuración existente; el arranque informó que no había migraciones pendientes. No se modificaron vehículos ni se inventaron años o combustibles. El editor se comprobó en código y compilación; su recorrido autenticado continúa pendiente porque no hay una cuenta administrativa configurada. La instancia anterior de `localhost:5100` requiere reiniciarse para cargar los cambios. No se crearon archivos TEST.

## Visor de fotografías del vehículo

La ficha incorpora `VehicleGallery` con interactividad de servidor localizada; el resto de la página conserva SSR. Pulsar la imagen abre un diálogo de pantalla completa con zoom de 100 % a 400 %, restablecimiento, anterior/siguiente e indicador de posición. Las miniaturas seleccionan la fotografía y se conserva la selección inicial mediante `?photo=`. Con una sola imagen se oculta la navegación; sin imágenes se conserva la columna de la ficha.

C# mantiene selección y comandos de zoom. El módulo de navegador encapsula el diálogo nativo, foco, bloqueo de scroll y gestos de puntero: pellizco, arrastre y deslizamiento. Las flechas del teclado cambian de fotografía al 100 % y desplazan la imagen ampliada. Escape cierra y devuelve el foco al disparador. Se respetan las áreas seguras y la preferencia de movimiento reducido existente.

Validación local del 2 de diciembre de 2026:

- Web y Tailwind compilaron en Release con salida aislada: **0 advertencias y 0 errores**. El módulo JavaScript pasó la comprobación de sintaxis.
- Se utilizó el componente compilado real en un host temporal sin servicios de base de datos, con casos de ninguna, una y dos fotografías, selección inicial y error de carga/reintento. El caso múltiple usó la misma fotografía pública original del Alto desde sus dos URL existentes; no representa fotos nuevas incorporadas al inventario.
- El navegador integrado comprobó apertura, zoom, desplazamiento por teclado, cambio de imagen y cierre con retorno de foco. Chrome permitió simular los gestos táctiles que el navegador integrado no admite: pellizco al 200 %, arrastre sin cambiar de foto y deslizamiento al 100 % para avanzar.
- Se revisaron **320 × 640**, **390 × 844** y **1440 × 1000 px**. A 320 px, todos los botones permanecieron visibles, con área mínima de 44 × 44 px y sin desbordamiento horizontal. Al cambiar de fotografía se restableció el zoom.
- Se comprobaron las regresiones de avanzar con una sola imagen y seleccionar miniaturas A → B → A antes de reabrir: ninguna dejó el indicador de carga permanente. Se corrigió además la sincronización para que una respuesta de servidor pendiente no interrumpa un pellizco posterior.
- Revisión con las [directrices de interfaz vigentes](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md): controles semánticos y etiquetados, foco visible, alternativas a gestos y estados de carga/error. Se inspeccionaron con `view_image` la ficha móvil previa y las capturas nuevas: identidad, tipografía, fotografía original, encuadre completo al 100 %, controles y adaptación móvil conservados dentro del ajuste funcional. No se realizó un rediseño ni se generó otro concepto.

Evidencia del componente aislado: [visor de escritorio](design/previews/vehicle-gallery-desktop.jpg) y [zoom móvil al 200 %](design/previews/vehicle-gallery-mobile.jpg). Se cerraron las pestañas temporales, se restauraron los viewports y se retiró el host de revisión. No se crearon archivos de pruebas automatizadas ni se modificaron datos del catálogo.

La revisión automática rechazó arrancar la aplicación completa porque su inicializador ejecuta migraciones SQL sobre la conexión configurada. La alternativa anterior no ejecuta ese inicializador. La instancia existente en `localhost:5100` conserva su versión anterior y necesita reiniciarse desde Rider para cargar este incremento; no se declara un recorrido integrado de esa instancia ni un despliegue.

## Categorías sin salto al inicio — 14 de diciembre de 2026

Se reprodujo el problema en la instancia existente de `localhost:5100`: cambiar de categoría mediante navegación mejorada reducía temporalmente la altura del contenido y desplazaba la posición de 487 a 162 px. `Home.razor` sustituía portada y catálogo por `CatalogSkeleton` durante el renderizado en streaming. Se desactivó streaming únicamente en este componente; se conserva SSR, el contenido anterior hasta completar la respuesta, el indicador global de carga y los enlaces con filtros compartibles. No se añadieron scripts, estilos ni dependencias.

La solución y Tailwind compilaron en Release con **0 errores y 0 advertencias**. El host aislado existente de `127.0.0.1:5203`, compilado con los Razor reales y datos de semilla en memoria, permitió comprobar escritorio de 1440 px y móviles de 390 y 320 px. Con clic nativo, Todos → SUV y los cambios entre categorías conservaron `scrollY=487` en escritorio; a 390 px se conservó `scrollY=617`, también al pasar a Compacto con Tab y Enter y movimiento reducido. La red registró una solicitud `Fetch` y ninguna navegación `Document` para el cambio medido. Pickup mostró el vacío sin volver al inicio; su menor altura final limitó el scroll de 487 a 472 px, el máximo disponible. Atrás/Adelante recuperaron las categorías. En `/vehiculos` se conservaron búsqueda, NIO/hora, rango 50–100 y orden descendente al seleccionar Sedán a 320 px, sin desbordamiento del documento.

Se restauraron viewport y movimiento al terminar. No se crearon archivos de pruebas ni se modificaron datos. La comprobación del código corregido corresponde al host aislado: la instancia de Rider en `localhost:5100` se dejó intacta y debe reiniciarse para cargar el cambio. Sin despliegue ni validación nueva de SQL/S3.

## Pendientes operativos

- Habilitar el permiso de eliminación S3 con una cuenta autorizada y retirar únicamente el objeto de verificación identificado arriba. Carga y lectura pública ya están comprobadas; el borrado sigue rechazado por AWS.
- Construir y arrancar la imagen Docker. El intento falló por falta de espacio y errores de almacenamiento de Docker Desktop; ver `deployment.md`. No se publicó un servidor.
- Completar años, kilometrajes y canales del negocio. Las tarifas iniciales ya están registradas; definir seguros, impuestos y condiciones definitivas. Confirmar las capacidades de seis pasajeros publicadas para Tracker e Hilux antes de utilizarlas como límite operativo de renta.
- Configurar la primera cuenta administrativa con credenciales suministradas por el operador; SQL Server todavía no contiene administradores.

## 14 de diciembre de 2026 — inicio institucional y catálogo independiente

Se separó `/` (presentación del negocio) de `/vehiculos` (catálogo actual), con referencia real de Google Stitch y recursos ES/EN. Solución Release: 19.83 s, cero errores/advertencias; Tailwind 201 ms. Helper visual existente: 8.76 s, cero errores y NU1900 por consulta de auditoría NuGet sin conectividad. Navegador integrado a 1440/390/320 px: presentación, menú/teclado, idioma persistente, enlaces heredados, paginación 6+3, categoría SUV y acceso a ficha/Reservar verificados. No se envió ni guardó solicitud. Revisión de movimiento reducido satisfactoria. No overflow observado; encabezado 65 px. A 2560 px se comprobaron dimensiones pero la herramienta no capturó screenshot. Comparación visual y límites en [registro Stitch](../.stitch/business-home-2026-12-14.md) y [DESIGN.md](../DESIGN.md).

La QA usa Razor real y semilla en memoria sin SQL/AWS ni autenticación productiva. Capturas en `artifacts/ui-ux/2026-12-14/business-home/`; contactos/ubicaciones de esa vista previa son simulados. Host/pestaña propios cerrados, viewport y emulación restaurados. Sin archivos de pruebas nuevos ni despliegue. Reiniciar la ejecución habitual de Rider para cargar los componentes actualizados.

## EXPLORAR — 14 de diciembre de 2026

Implementado `/explorar`, artículo por slug y administración autenticada. Diez lugares publicados (tres de Managua), artículos ES/EN y treinta fotos de 1920 px importadas realmente a S3. Migración `20261214225402_AddExploreDestinations` aplicada después de respaldo COPY_ONLY/CHECKSUM y RESTORE VERIFYONLY; nueve vehículos y cero reservas conservados. Repetición de semilla: diez omitidos y cero nuevas fotos/registros. Treinta lecturas S3 HTTP 200, propiedad LRentACar y SHA-256 coincidente; diez artículos HTTP 200 con tres fotos, artículo y actividades; 404 real para inexistente.

Release 16.79 s, cero errores/advertencias; Tailwind 275 ms. Navegador público real SQL/S3 y Chrome 320/390/768/1024/1440/2560 sin overflow observado, ES/EN, foco/teclado y movimiento reducido. CRUD administrativo comprobado en memoria con Razor real: no acredita autenticación ni carga/eliminación S3 desde el panel. Helper compiló sin errores y con NU1900 por auditoría NuGet sin conectividad. Sin archivos de pruebas ni despliegue. [Procedimiento, capturas, comparación con Stitch y límites](explore.md).


## Depósitos, seguro incluido y mínimo de renta — 14 de diciembre de 2026

Reglas confirmadas por el negocio: depósito obligatorio por vehículo, con USD 100/200 como referencias iniciales editables; seguro incluido en la tarifa sin cargo adicional; mínimo de dos días (48 horas). La aclaración posterior exige un importe propio por registro, sin cálculo ni herencia por categoría. El editor administra el depósito en USD y el mínimo obligatorio de 2–365 días por vehículo. Negocio administra la inclusión del seguro. Se reutilizan los controles y superficies actuales, sin nueva dirección visual ni cambios de tokens: ajuste funcional bajo la regla 17 de `AGENTS.md`. Nuevos textos y validaciones en recursos ES/EN; el contenido administrativo anterior fuera de estos controles conserva su estado previo.

Ficha y resumen muestran depósito separado del total de renta, siempre en USD aunque la renta sea NIO, sin multiplicarlo por días. La reserva conserva depósito e inclusión del seguro como snapshots, comprueba que coincidan con las condiciones revisadas y los incorpora al mensaje preparado. Las reservas anteriores conservan ambos valores desconocidos; no se les atribuyen condiciones nuevas. No se definieron coberturas, deducibles ni condiciones de devolución del depósito.

La migración `20261215002659_ConfigureRentalPolicies` está generada y revisada, **sin aplicar**: columnas de depósito y snapshots, seguro incluido inicialmente, mínimos existentes a dos días y depósitos iniciales de USD 100 únicamente para los seis identificadores de semilla que ya tienen ese importe explícito. No consulta categorías ni aplica un valor automático a camionetas. Tracker, Hilux y N400 conservan depósito pendiente de configuración manual desde sus fichas, sin requerir otra confirmación por tipo. El manifiesto los marca explícitamente con `depositPending`; el importador admite únicamente esa ausencia declarada y mantiene las demás validaciones. La reserva real rechaza vehículos sin depósito configurado. No se modificaron SQL Server, S3 ni la instancia de Rider. Antes del siguiente arranque real, verificar destino `rentacar`, preparar respaldo y revisar la migración: el inicializador aplica `MigrateAsync` automáticamente.

Validación local:

- Solución Release y Tailwind con el SDK del proyecto: **0 errores y 0 advertencias**, compilación final normal de **5.15 s**. El primer intento falló al copiar dependencias por espacio insuficiente; se retiraron únicamente artefactos propios y se repitió con éxito. La salida y los intermediarios fueron aislados del proceso de Rider.
- Infrastructure y comprobación EF del modelo realizadas por separado: sin cambios de modelo pendientes; script de migración revisado, nunca ejecutado.
- Host manual basado en el helper existente, con Razor, recursos y Core reales, datos sintéticos en memoria y sin inicialización SQL/AWS. Compilación final del host: **0 errores/0 advertencias**, **11.86 s**. No se crearon archivos de pruebas automatizadas.
- Chrome a **1440, 390 y 320 px**, sin desbordamiento horizontal en las superficies revisadas. Controles y condiciones nuevos ES/EN; teclado y foco de **2 px**. Se verificaron los límites HTML (`min=2`, depósito obligatorio positivo), guardado de depósito en memoria y recuperación tras recargar; se restauraron USD 100 y dos días. El seguro se desactivó, guardó y mostró como consulta de condiciones; después se restauró a incluido. Una reserva de dos días en NIO mostró **C$ 2,563.70** de renta y **US$ 100.00** de depósito separado. No se guardaron clientes ni se abrió/envió WhatsApp.
- Revisión estática de dominio, persistencia, snapshots, coherencia del importador y recursos: sin hallazgos accionables. Los recursos nuevos tienen claves ES/EN coincidentes y sin duplicados. No se añadieron animaciones.

Evidencia de la revisión inicial (la ayuda de depósito fue sustituida posteriormente por el texto de configuración individual): [editor de escritorio](../artifacts/rental-policies/admin-1440.jpg), [editor inglés móvil](../artifacts/rental-policies/admin-en-390.jpg), [seguro en Negocio](../artifacts/rental-policies/business-1440.jpg), [ficha de escritorio](../artifacts/rental-policies/details-1440.jpg), [condiciones en inglés a 320 px](../artifacts/rental-policies/details-en-320.jpg).

Límites: el host manual no acredita autenticación ni persistencia reales, validación SQL, carga de Docker o despliegue. Registró avisos propios del helper por manifiesto estático de sus archivos enlazados y un token antiforgery previo incompatible con sus claves efímeras; no impidieron los recorridos observados y no se cambiaron protecciones productivas. Viewport restaurado, pestaña y host propios cerrados y artefactos de compilación temporales retirados; se conservan capturas y registro de compilación local.

## 14 de diciembre de 2026 — portada comercial con redes reales

Se sustituyó la presentación institucional rechazada por campaña, entrada por categoría, servicios, spotlight social, destinos y oficina. Textos públicos de Instagram y arte auténtico del Facebook configurado; un objeto S3 nuevo verificado por GET/hash/metadata, sin cambios SQL ni de logotipo. Build final Release13.24s0/0, Tailwind290ms; helper final9.24s0/0. IAB/Chrome1440/390/320, ES/EN, teclado/foco/movimiento reducido, selectorSUV→catálogo→ficha/enlaceReservar, legado con filtros y acceso al artículo de Explorar. Fotos S3 y créditos de los destinos publicados comprobados. Evidencia y límites en [.stitch/home-campaign-2026-12-14.md](../.stitch/home-campaign-2026-12-14.md).

La QA usa Razor real con contenido público copiado a memoria; no valida persistencia, autenticación o circuitos productivos. Consola retuvo errores de negociación Blazor al reiniciar el host efímero. Captura completa Chrome1425×3823; a2560 solo métricas, screenshot sin completar. Viewports/emulación restaurados y host/pestañas propios cerrados. Sin archivos de pruebas, mensajes ni despliegue. Rider requiere reiniciar su ejecución para cargar esta composición.


## Aclaración: depósito dinámico por auto — 14 de diciembre de 2026

El usuario confirmó que el importe se administra por cada registro de auto. `Vehicle.DepositUsd` es independiente: guardar un auto actualiza solamente su identificador, cambiar categoría conserva su depósito y la cotización toma el importe de ese vehículo. No hay una regla automática ni una lista cerrada de USD 100/200. Se ajustó la ayuda ES/EN y se retiró el relleno inicial por categoría de la migración aún no aplicada; solo permanecen los seis importes explícitos de USD 100 vinculados a sus identificadores estables de semilla. Los demás importes los configura el operador en cada ficha; ya no se requiere confirmar tipos de vehículo.

Validación de esta aclaración: solución Release y Tailwind **0 errores**, **4 avisos NU1900** por falta de conexión al índice de NuGet para consultar vulnerabilidades, **40.23 s**. Revisión estática del guardado por identificador, cotización y recursos ES/EN, sin hallazgos; `git diff --check` correcto. No se modificaron controles, composición, datos SQL ni procesos de Rider; la comprobación visual previa corresponde al mismo campo individual, con la ayuda anterior identificada en sus capturas. La migración sigue pendiente de aplicación con revisión de destino y respaldo.


## Renovación de las treinta fotografías de Explorar — 14 de diciembre de 2026

Aplicada la sustitución autorizada en SQL Server `rentacar` y S3: 10 destinos, 30 archivos nuevos de 2400–3840 px, 30 SHA-256 diferentes, 36 503 759 bytes. Respaldo `COPY_ONLY` con checksum y `RESTORE VERIFYONLY`; todos los objetos se verificaron públicamente antes del commit. Artículos, orden, publicación e identificadores conservados; objetos anteriores retenidos para recuperación. No se aplicaron migraciones de esquema como parte de la operación.

Compilación final Release Web/Core/Infrastructure y Tailwind: 16.21 s, 0 errores y 0 advertencias, Tailwind 610 ms. Navegador sobre la ejecución existente de Rider en 5100: listado 1440/390 px, galería de Apoyo 390/320 px, ES/EN, foco de 2 px, cambio mediante botones/teclado y movimiento reducido; sin overflow observado. Diez artículos HTTP 200 con las tres fotografías nuevas de cada destino. No se reinició Rider ni se desplegó el código. La mejora del formateo de enlaces de licencia queda compilada para la próxima ejecución; las fotografías ya se ven al recargar.

Procedencia individual, límites y evidencias: [renovación fotográfica](explore-photo-refresh.md). Sin archivos de pruebas ni envío de mensajes. La migración concurrente `ConfigureRentalPolicies` fue registrada por otro trabajo y no se atribuye a esta sustitución.

Verificación posterior de esta renovación: `--verify` correcto para las 30 imágenes; segunda ejecución `--apply` con `AlreadyApplied`, 0 subidas, 0 cambios y 30 hashes públicos comprobados. Procesos de operación finalizados; no se inició un host temporal.

## Consulta administrativa de reservas — 14 de diciembre de 2026

Se cierra la validación local pendiente del listado `/admin/reservas` y detalle `/admin/reservas/{id}`, de solo lectura y protegidos por autenticación. Solución Release **14.01 s, 0 errores/0 advertencias**; Tailwind **522 ms**. Recursos propios ES/EN comprobados y Google Stitch real documentado en el [registro de composición y fidelidad](../.stitch/admin-reservations-2026-12-14.md).

La QA de navegador usa los Razor reales y **27 registros sintéticos en memoria**, sin escrituras SQL: paginación **25 + 2**, búsqueda, detalle/retorno con búsqueda/página/idioma, cliente con solo WhatsApp, inexistente **404** y rechazo anónimo **401** del helper. Verificados **1440/390/320 px**, sin overflow observado; foco **2 px**, menú por Enter y movimiento reducido sin animación. [Listado final](../artifacts/ui-ux/2026-12-14/admin-reservations-final-1440.jpg) · [Detalle final 390](../artifacts/ui-ux/2026-12-14/admin-reservation-detail-final-390.jpg). Referencias y capturas inspeccionadas con `view_image`; normalizaciones de logo, paleta, tipografía, densidad y responsive declaradas en el ledger.

El servicio real se comprobó mediante consultas de lectura en `rentacar`: encontró `LR-000005`, búsqueda por número/WhatsApp/vehículo, snapshots y paginación; **recuento antes/después: 1/1**, **migraciones pendientes: ninguna**. El Web real temporal en **5234** respondió **302 al login** para la administración anónima y `Cache-Control: no-store`; se detuvo al terminar. Estos resultados distinguen la protección HTTP y lectura SQL reales de la sesión autenticada sintética utilizada para la QA visual. No se atribuye un recorrido visual autenticado del operador contra SQL, escritura de reservas, envío de mensajes ni despliegue.

**Total a pagar validado posteriormente:** cálculo compartido en Core, detalle administrativo, resumen público y mensaje preparado, preservando el subtotal de renta y los snapshots. Build Release **17.65 s, 0 errores/0 advertencias**, Tailwind **246 ms**. Lectura real de LR-000005: renta USD 150 + depósito USD 40 = **USD 190**; una fila antes/después, sin escrituras ni migraciones pendientes. Comprobaciones manuales: USD 80 + 100 = 180; renta 300 + depósito 40 = 340 sin multiplicar depósito; NIO y USD separados; histórico sin depósito desconocido. Formateador de WhatsApp real invocado en memoria en español/inglés, sin abrir ni enviar mensajes. QA de navegador con datos sintéticos: detalle administrativo USD 190; NIO 2,935.68 + USD 40 en inglés; resumen y cliente públicos USD 190; 1440/390/320 px sin overflow observado. Solo `customer-phone` marcado obligatorio. [Detalle simulado](../artifacts/ui-ux/2026-12-14/reservation-payment-admin-1440.jpg) · [Resumen simulado](../artifacts/ui-ux/2026-12-14/reservation-payment-public-1440.jpg). Vista previa propia 5228 detenida, pestañas cerradas y viewport restaurado; otros hosts preservados. Sin despliegue ni archivos de pruebas nuevos.

## Mínimo global y antigüedad del negocio — 14 de diciembre de 2026

Implementación local: Negocio administra `BusinessSettings.MinimumRentalDays` (1–365, inicialmente 2) y antigüedad editable. `YearsInBusiness` conserva la cantidad base y `YearsInBusinessReferenceYear` el año asociado; la cifra pública se calcula por año de `America/Managua`. La migración aditiva `20261215023417_ConfigureBusinessRentalSettings` prepara 2 días y 13 años en 2026. El mínimo por vehículo queda como almacenamiento legado, sin validación ni consumo operativo. Catálogo, fichas, cálculo de mínimos y nuevas cotizaciones usan Negocio; las reservas registradas conservan su snapshot.

Compilación final de solución Release y Tailwind: **9.19 s, 0 errores y 0 advertencias**, CSS **341 ms**. EF confirma modelo sin cambios pendientes respecto a la migración versionada. Comprobaciones locales de Core: 13/2026 → 14/2027 → 15/2028; frontera de año a las 06:00 UTC (medianoche Managua); mínimos 1/2/3/4 en USD/NIO y día/hora, ignorando un mínimo legado distinto; rechazo de 0 y 366 días y validaciones ES/EN. Evidencia operativa local ignorada por Git: `.tools/runtime/business-settings-local-verification.json`. Sin archivos ni proyectos de pruebas nuevos.

Navegador sobre Razor real y adaptador **en memoria**, puerto propio 5224: guardar 1, 3 y 4 días actualiza Inicio; 3 días actualiza catálogo, ficha (72 horas), fechas iniciales y resumen de reserva; editar antigüedad se refleja en número/título público. Campos y mensajes nuevos ES/EN, error de mínimo 0 en inglés, teclado y foco de 2 px en antigüedad. Negocio 1440/390/320 e Inicio móvil sin overflow observado. [Configuración final en español](../artifacts/business-settings/2026-12-14/business-desktop-es.jpg), [móvil en inglés](../artifacts/business-settings/2026-12-14/business-mobile-en.jpg). Se restauraron 2 días y 13 años en memoria antes de cerrar; pestaña, viewport y host propio limpiados. El helper necesitó restauración desde la caché local: el intento inicial no pudo consultar NuGet; esto no equivale a una auditoría vigente de dependencias. Sin mensajes externos, reservas nuevas ni validación de autenticación real o Docker.

**Aplicación SQL pendiente de autorización explícita:** lectura verificada de `DB_NAME()` = `rentacar` y única migración pendiente `20261215023417_ConfigureBusinessRentalSettings`. La revisión automática rechazó primero un script que contemplaba extraer filas completas de reservas; se sustituyó esa comprobación por conteos/checksums calculados dentro de SQL y se autorizó únicamente la lectura de identidad/historial. Posteriormente bloqueó aplicar la migración por faltar autorización explícita para modificar la base real. **No se ejecutaron migración, respaldo ni cambios de configuración SQL en este incremento.** Queda preparada la operación con respaldo COPY_ONLY/CHECKSUM y RESTORE VERIFYONLY previo a `MigrateAsync`, y verificaciones transaccionales revertidas. No iniciar/reiniciar el host real para intentar sortear ese bloqueo: el arranque normal aplica migraciones. Estas comprobaciones y el despliegue requieren completarse por separado tras la autorización.

## Revisión responsive integral y footer — 15 de diciembre de 2026

Corregidos footer compartido, búsqueda tablet, contracción de fichas/formularios/resúmenes, trayectoria de Inicio, acciones de administración y retículas de tarifas/fotos. Stitch móvil real `0be3e9271315436f8fd3864e1bdf4e56`, sistema aprobado conservado. Footer a 390 px: 1612,50 → 1193,88 px, con todos sus enlaces.

Release final 3,70 s, 0 errores/0 advertencias; Tailwind 247 ms. Chrome sobre Razor real en helper loopback aislado: 23 rutas × 8 anchos (320/390/640/768/1024/1280/1440/2560) × ES/EN = 368 comprobaciones sin overflow del documento observado. Capturas móviles/escritorio inspeccionadas con view_image; foco de 2 px, enlaces del footer de 44 px, movimiento reducido, menú bajo, galería y pasos de reserva 1–3 observados. El envío final fue rechazado por revisión automática y no se reintentó; zoom al 200 % no acreditado.

CSS del footer nuevo observado también en localhost:5100. Esa ejecución mantiene Razor anterior; los ajustes de marcado quedan compilados para la siguiente recarga/ejecución conforme al procedimiento del proyecto. No se reinició el host real ni se aplicaron migraciones. Helper propio detenido y fuentes auxiliares restauradas. Sin archivos de pruebas, mensajes externos, cambios SQL/S3 ni despliegue. [Registro detallado, evidencias y límites](responsive-review.md).

## Teléfonos con prefijo separado — 15 de diciembre de 2026

Implementadas las cinco entradas con selector compartido de país/bandera/prefijo y número nacional. Catálogo local de 245 países y territorios, Nicaragua +505 inicial, búsqueda, recursos ES/EN y normalización compatible con los contratos existentes. Contacto y Reserva validan longitudes del país seleccionado; se conserva la obligatoriedad de cada formulario. Sin migración ni actualización masiva de números.

Solución Release final 20,99 s, cero errores y dos avisos NU1900 por auditoría NuGet sin conexión; Tailwind 336 ms. Navegador integrado sobre Razor real y adaptador en memoria: Contacto, Negocio, Ubicaciones y datos de Reserva a 320/390/768/1440, sin overflow observado; búsqueda/banderas/vacío, pegado de números, país compartido, teléfono opcional, errores/corrección, retorno de pasos y teclado/foco de 2 px. Revisión final de ARIA y números cortos de Niue, más ceros nacionales DE/AU e italiano significativo. Capturas finales y concepto Stitch inspeccionados con view_image. Helper final 14,22 s, 0/0; sin SQL/AWS, reserva real ni mensajes externos.

HTTP 5100/contacto respondió 200 sin el selector nuevo: el runtime principal conserva código anterior y no se reinició para evitar inicializador/migraciones fuera de alcance. Sin despliegue ni archivos de pruebas. Consola histórica del helper con errores de reconexión durante su reinicio; páginas recargadas y recorridos finales correctos. [Registro completo, fuentes y capturas](phone-prefix-selector.md).

## Reservas, clientes y contrataciones — 15 de diciembre de 2026

Alcance solicitado en este chat: solicitudes Registrada → Revisada al abrir su detalle interactivo → Contratada al confirmar el servicio; cancelación de solicitudes; clientes reutilizables con expediente y documentos privados; contratación manual o desde solicitud, historial de cliente/cotización/documentos y estados Confirmada/Completada/Cancelada. Ver [funcionamiento y validación SQL](customer-rentals.md) y [archivos privados](customer-documents.md).

**Código y estilos:** solución Release verificada con cero errores y cero advertencias, último build de este alcance 18.54 s y Tailwind 355 ms, mediante SDK local y salida aislada `.artifacts/contracting-runtime`. Compilaciones anteriores reportaron NU1900 al consultar la auditoría de NuGet sin acceso a red; ese aviso no se ocultó. El primer intento con un nuevo ArtifactsPath sin restauración falló por ausencia de project.assets.json; se corrigió usando OutputPath aislado y los assets existentes. Se conservaron las ejecuciones ajenas. `git diff --check` sin errores de whitespace. No se crearon archivos ni proyectos de pruebas.

**SQL Server real:** tras autorización explícita del usuario, se verificó el destino `rentacar`, se creó un respaldo COPY_ONLY/CHECKSUM y se ejecutó RESTORE VERIFYONLY. Aplicada `20261215190429_AddCustomersAndRentalServices` mediante MigrateAsync. Conteos/checksums de nueve tablas anteriores sin cambios; no se insertaron clientes, documentos ni contrataciones. Las APIs reales de lectura verificaron listados, estados, límites de búsqueda/paginación, inexistentes, cotización, mínimo global y fechas pasadas; las dos solicitudes originales conservaron sus estados. Evidencia `.tools/runtime/customer-rentals-schema.json` y `.tools/runtime/customer-rentals-readonly.json`. La ausencia de migraciones pendientes en esa evidencia corresponde a las 19:11 UTC, antes del trabajo paralelo de recargos; no acredita migraciones posteriores de ese otro incremento.

**Navegador con Razor real y memoria aislada:** Chrome, host local 5255 sin configuración SQL, AWS ni cuentas reales. Se verificaron conversión de solicitud, rechazo de expediente incompleto, alta manual, resumen y confirmación, guardado/consulta del servicio, completar y cancelar, estados al abrir detalle y conservación de solicitudes no abiertas. Al terminar, solicitud 1 Revisada, solicitud 2 Registrada sin fecha de revisión, solicitud 3 Cancelada; servicio manual Completado. Las operaciones simuladas no se enviaron al negocio ni a WhatsApp.

Se corrigió la ida al expediente desde una contratación manual: conserva vehículo, fechas, cliente y notas mediante un borrador en memoria de servidor de 30 minutos, ligado al administrador. Los datos personales del borrador no se incorporan a la URL. El guard de cambios permite esa navegación conservada y mantiene su comportamiento previo en las demás pantallas. Los controles nuevos se habilitan cuando existe interactividad, para impedir edición de HTML prerenderizado que luego pueda perderse al conectar.

La carga por selector nativo rechazó un TXT y aceptó un PNG sintético, agregó una versión y mantuvo accesible la anterior. Recargar la contratación conservó el identificador documental original después de la nueva carga. Endpoint real de descarga enlazado al host visual: autenticado 200/image/png como adjunto con no-store; anónimo 401. Esto comprueba interfaz, routing y cabeceras con adaptadores, **no acredita una carga real de expediente ni la escritura documental productiva**. La carpeta real `App_Data/customer-documents` está creada en la raíz del repositorio y `git check-ignore` confirma su exclusión; no contiene archivos personales generados para verificar este incremento.

**Responsive, idiomas y accesibilidad:** 32 comprobaciones geométricas ES en ocho rutas a 320/390/768/1440 px y 14 EN a 390/1440 px; total 46, sin overflow horizontal observado. Listados, detalle de solicitud, cliente nuevo/editor, contratación nueva/detalle incluidos. Recursos ES/EN auditados sin claves faltantes ni argumentos diferentes. Filtro de estado conserva selección después de GET. Foco de teclado de 2 px; Tab alcanza Confirmar contratación y cerrar el diálogo de completar devuelve foco a Marcar completada. Errores de fechas asociados al control y error general enfocable. Emulación prefers-reduced-motion devolvió animación de 0 s y se retiró al finalizar.

Referencias reales de Stitch y capturas finales inspeccionadas con view_image, incluyendo escritorio y móvil. Se conservan logo, sidebar, tokens y composición formulario/resumen; se adaptan campos y requisitos al contrato real, sin copiar datos ni políticas del boceto. [Registro de diseño](customers-rentals-design.md). El selector de idioma utiliza texto oscuro también en administración.

**Ejecución principal:** se abrieron autenticadamente en localhost:5100 los módulos Clientes y Contrataciones, ambos con sus vacíos reales y navegación nueva. Captura final del catálogo real de clientes sin datos personales. No se reinició Rider. Esta observación confirma esos módulos y no prueba que todas las ediciones posteriores de un proceso paralelo estén cargadas por Hot Reload.

Evidencias visuales y de flujo (ignoradas por Git):

- `artifacts/ui-ux/2026-12-15/customer-rentals/layout-checks.json` y `flow-observations.json`.
- `customer-editor-1440.jpg`, `customer-editor-390.jpg`, `rental-editor-1440.jpg`, `rental-editor-390.jpg` en ese mismo directorio.
- [Clientes en ejecución principal](../artifacts/ui-ux/2026-12-15/customer-rentals/live-customers-final.jpg).

Límites: sin contrataciones ni documentos sintéticos en SQL real, sin prueba concurrente de escritura contra SQL, sin operación Docker, dispositivos físicos, zoom al 200 %, certificación WCAG integral ni despliegue. La concurrencia/idempotencia y los snapshots productivos se revisaron en código y esquema. El trabajo paralelo de recargos se conservó, incluso reparando su sintaxis XML de recursos que bloqueó un build; sus políticas, validación y migraciones posteriores pertenecen a su incremento y no se declaran comprobadas aquí. Los archivos privados y SQL deben respaldarse juntos; Git no respalda expedientes.

## Cantidad de unidades y disponibilidad por fechas — 15 de diciembre de 2026

Implementación local: `Vehicle.Quantity` (entero positivo, inicial 1), migración aditiva `20261215195318_AddVehicleQuantity`, disponibilidad por ocupación simultánea máxima de contrataciones confirmadas y bloqueo por vehículo compartido por confirmaciones y edición de cantidad. Las solicitudes públicas consultan el cupo y no lo consumen; las fichas permanecen visibles. La administración impide reducciones que incumplan compromisos vigentes o futuros.

Release/Tailwind e Infrastructure con migración: 0 errores/0 advertencias. Modelo EF sin cambios pendientes respecto de la migración. Ocho escenarios ejecutados directamente sobre el ensamblado Core, además de valor inicial y rechazo de cero ES/EN. Navegador aislado con Razor real: 3 unidades/2 ocupadas, 3 ocupadas, fechas liberadas, única unidad ocupada, avance al resumen y rechazo de reducción por debajo de 3 compromisos. Escritorio 1440 y móviles 390/320 sin overflow observado; interfaz ES/EN. Sin archivos de pruebas nuevos. Evidencias, SQL revisado y límites en [vehicle-availability.md](vehicle-availability.md).

SQL real: `AddVehicleQuantity` aplicada mediante `MigrateAsync` después de comprobar `rentacar`, una única migración pendiente y respaldo `COPY_ONLY`/`CHECKSUM` verificado con `RESTORE VERIFYONLY`. A las 20:07 UTC (14:07 Nicaragua), las nueve fichas tenían cantidad 1, restricción SQL habilitada/confiable y ninguna migración pendiente. Conteos/checksums de columnas anteriores iguales en quince tablas; servicio real de disponibilidad leído para las nueve fichas publicadas. Evidencia `.tools/runtime/vehicle-quantity-schema.json` y ruta del respaldo en [vehicle-availability.md](vehicle-availability.md).

Pendiente reiniciar el perfil de Rider: `localhost:5100` devolvió 200 pero todavía sin el nuevo bloque de disponibilidad. No se reinició el host principal ni se crearon clientes, solicitudes o contrataciones reales; tampoco se enviaron mensajes. No se acredita concurrencia SQL ejecutada, Docker o despliegue.
