# Verificación del incremento inicial

Fecha: 2 de diciembre de 2026. Proyecto local L Rent A Car.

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
- SDK global: .NET 8 y 9. La configuración personal `LRentACar.slnx.DotSettings.user`, ignorada por Git, selecciona `.tools/dotnet/dotnet.exe` y MSBuild del SDK 10.0.404 para esta solución.
- Perfil compartido `.run/LRentACar Development.run.xml`: proyecto Web, `net10.0`, runtime .NET y perfil `http` de `launchSettings.json`, con `Development` y `http://localhost:5100`. Compila el proyecto y Tailwind antes de ejecutar.
- Compilación con el SDK local: `dotnet build LRentACar.slnx --no-restore --disable-build-servers -m:1 -v minimal`, con cero errores y advertencias, incluida la generación de Tailwind.
- Una consulta SQL de solo lectura confirmó el catálogo `rentacar` y las tres migraciones aplicadas, incluida `20261202224934_ConfigureVehicleMinimumRentalDays`. El arranque posterior informó que no había migraciones pendientes.
- El perfil `http` inició correctamente desde CLI con el SDK local. `/health`, `/`, `/vehiculos`, `/admin/iniciar-sesion` y `/css/site.css` devolvieron HTTP 200. Se cerró la instancia previa de esta aplicación que ocupaba el puerto y después la ejecución temporal; el puerto 5100 quedó libre para Rider.
- La ventana de Rider tenía abierta la carpeta del repositorio. Para cargar la solución y su configuración personal, abrir `LRentACar.slnx` y seleccionar **LRentACar Development**. La captura de la ventana agotó el tiempo de espera, por lo que no se declara verificado un arranque o una depuración iniciados desde la interfaz del IDE.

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

## Pendientes operativos

- Habilitar el permiso de eliminación S3 con una cuenta autorizada y retirar únicamente el objeto de verificación identificado arriba. Carga y lectura pública ya están comprobadas; el borrado sigue rechazado por AWS.
- Construir y arrancar la imagen Docker. El intento falló por falta de espacio y errores de almacenamiento de Docker Desktop; ver `deployment.md`. No se publicó un servidor.
- Completar años, kilometrajes y canales del negocio. Las tarifas iniciales ya están registradas; definir seguros, impuestos y condiciones definitivas. Confirmar las capacidades de seis pasajeros publicadas para Tracker e Hilux antes de utilizarlas como límite operativo de renta.
- Configurar la primera cuenta administrativa con credenciales suministradas por el operador; SQL Server todavía no contiene administradores.
