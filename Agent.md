# Instrucciones de desarrollo — L Rent A Car

## Lectura inicial

Antes de trabajar, leer este archivo y `app.md` en la raíz. Respetar las instrucciones adicionales de la carpeta que se vaya a modificar. Las instrucciones explícitas del usuario prevalecen sobre los defaults de las skills.

Leer y aplicar también `AGENTS.md` en la raíz, que complementa estas instrucciones con los estándares obligatorios de diseño UI/UX y Google Stitch; ambos archivos se aplican sin sustituir las reglas existentes.

`app.md` contiene el alcance, la arquitectura prevista y las decisiones pendientes. No tratar una propuesta, un esquema de carpetas o una fase posterior como funcionalidad ya implementada o autorización para ampliar el trabajo solicitado.

## Stack obligatorio

- .NET, ASP.NET Core y C#. La base seleccionada es .NET 10 LTS con Blazor Web App.
- Componentes Razor para la interfaz. SSR estático para contenido público; interactividad de servidor localizada cuando sea necesaria.
- Tailwind CSS para todo el desarrollo visual: layout, responsive, componentes y estados.
- No incorporar React, Vue, Angular, Bootstrap, jQuery ni otro framework visual. Quitar los recursos de Bootstrap que pueda incluir la plantilla al crearla.
- JavaScript propio únicamente para interoperabilidad indispensable del navegador, justificada y encapsulada. La lógica del producto y la validación permanecen en C#.
- Node/npm se emplean para compilar Tailwind; la aplicación se ejecuta en .NET.

## Ejecución local y despliegue

- **El desarrollo y la ejecución local se realizan con JetBrains Rider.** Mantener un perfil `Project` en `Properties/launchSettings.json`, entorno `Development`, URL local explícita y SDK compatible con `global.json`. La aplicación debe poder iniciarse y depurarse directamente en Rider sin requerir Docker.
- Preparar comandos de Tailwind para compilación y observación durante el desarrollo; no depender de CSS generado manualmente fuera del proceso documentado.
- **El servidor ejecuta la aplicación con Docker Linux.** Entregar `Dockerfile`, `.dockerignore`, `compose.yaml` y documentación de configuración junto con la base ejecutable; Docker no debe quedar como una adaptación al final del proyecto.
- Construir la imagen por etapas: Node/npm compilan Tailwind desde `package-lock.json`, el SDK .NET publica en Release y la imagen final de ASP.NET Core contiene solo los artefactos necesarios. No depender de `bin`, `obj`, `node_modules` o archivos generados en el equipo del desarrollador.
- Utilizar imágenes oficiales compatibles con .NET 10, usuario sin privilegios, puerto interno explícito y configuración de `Production`. No copiar secretos ni certificados de desarrollo a la imagen.
- Resolver secretos mediante User Secrets o variables en local, y variables o secretos de despliegue en Docker. No guardar contraseñas en `launchSettings.json`, `appsettings.json`, `.env.example`, Dockerfile ni repositorio. La cuenta inicial de administración se crea solo con credenciales suministradas por el operador; no existen claves predeterminadas.
- Utilizar SQL Server mediante EF Core 10 y `ConnectionStrings:DefaultConnection`. Por instrucción del usuario, reutilizar la cadena de Smart TPV Nova cambiando únicamente el catálogo a `rentacar`; suministrarla mediante User Secrets o variables, nunca versionarla. Verificar siempre la base de destino antes de aplicar migraciones. Conservar cualquier SQLite anterior; este cambio no importa ni elimina sus datos automáticamente.
- Almacenar las claves de Data Protection en una carpeta configurable mediante `Data:Directory`, persistida fuera de la capa escribible del contenedor. La base SQL Server y sus respaldos son externos al volumen de la aplicación. Las fotografías de vehículos y el logotipo cargado por la administración se almacenan obligatoriamente en Amazon S3, sin almacenamiento local ni fallback a Docker. Preparar permisos y procedimiento de respaldo/restauración para cada almacenamiento.
- Mantener portabilidad entre Windows y Linux: rutas relativas o configurables, nombres con mayúsculas consistentes y soporte de las culturas y zonas horarias utilizadas por el negocio.
- Contemplar proxy HTTPS y WebSockets para la interactividad de Blazor. Procesar encabezados reenviados únicamente de proxies de confianza. Si se incorporan varias réplicas, diseñar antes la afinidad de conexiones, el almacenamiento compartido y las claves de protección.
- Verificar por separado Rider, compilación de imagen, arranque del contenedor, recursos estáticos, persistencia e interactividad. No afirmar que Docker funciona únicamente porque la aplicación compiló localmente.

## Fotografías y logotipo en Amazon S3

**Excepción autorizada el 22 de diciembre de 2026:** las fotografías de evidencia de entrega de una contratación se guardan obligatoriamente en almacenamiento local privado (`App_Data/rental-evidence` en Development; `Data:Directory/rental-evidence` en el volumen persistente de producción), fuera de `wwwroot` y excluido de Git. Son opcionales y vencen dos meses de calendario después de registrar la contratación, con acceso administrativo autenticado y limpieza automática. No utilizar el servicio de S3 para estas evidencias. Esta instrucción no cambia el almacenamiento del catálogo o del logotipo. Ver `docs/rental-evidence.md`.

- El usuario indicó utilizar el mismo esquema de carga de Smart TPV Nova: bucket `biossoft-mereb-crm`, región `eu-north-1`, sin carpeta exclusiva. Generar nombres GUID únicos en la raíz del bucket. Eliminar únicamente objetos vinculados a esta aplicación y nunca objetos de otros proyectos; no listar ni limpiar indiscriminadamente el bucket compartido.
- Configurar `AmazonS3:UrlBucket` como nombre del bucket existente, `Region`, `KeyPrefix` vacío, `PublicBaseUrl` opcional y `UsePublicReadAcl` habilitado para reproducir la carga de Smart TPV Nova. La región y la compatibilidad con ACL deben corresponder al bucket real; no modificar sus políticas ni restricciones para forzar la carga.
- Preferir el proveedor estándar de credenciales de AWS mediante variables `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY`, `AWS_SESSION_TOKEN` cuando aplique, o un rol IAM del entorno. Los nombres de compatibilidad `AmazonS3:AwsAccesKey` y `AmazonS3:AwsSecretKey` conservan la nomenclatura previa, pero sus valores solo pueden suministrarse como secretos, nunca en `appsettings.json` versionado.
- El usuario autorizó reutilizar la configuración de conexión de Smart TPV Nova para este proyecto y comprobar una carga real en S3. Guardar los secretos únicamente en User Secrets o variables del entorno; no incluirlos en archivos versionados, imágenes, argumentos visibles ni logs. Cualquier reutilización adicional requiere una instrucción específica.
- Las operaciones de imágenes requieren `s3:PutObject`, `s3:GetObject`, `s3:DeleteObject` y, al usar ACL pública, `s3:PutObjectAcl`. La raíz compartida no delimita la propiedad por prefijo: verificar el vínculo del objeto con los datos de esta aplicación antes de borrarlo. Las comprobaciones reales deben crear un objeto propio, verificar su lectura y retirar únicamente ese objeto. No crear buckets ni modificar políticas o acceso público automáticamente.
- Las URL HTTPS de S3 o del CDN deben permitir la lectura pública del catálogo mediante la configuración existente del bucket/CDN. Habilitar una ACL no sustituye la política ni las restricciones de la cuenta. Si faltan configuración o credenciales, mostrar un error de carga claro; no guardar silenciosamente en disco local.

## Skills de trabajo

Usar estas dos skills en el trabajo de interfaz correspondiente:

1. **frontend-app-builder** para diseñar e implementar interfaces nuevas o rediseños. Leer su `SKILL.md` antes de aplicarla y seguir sus conceptos completos, sistema visual y verificación en navegador. El stack .NET/C#/Tailwind del usuario prevalece sobre su default de React.
2. **web-design-guidelines** para revisar UX, accesibilidad y código de interfaz. Obtener las reglas vigentes desde la fuente indicada en su `SKILL.md` antes de cada revisión. Reportar problemas concretos con archivo y línea.

Ubicación actual: `C:/Users/kenny/.codex/skills/frontend-app-builder/SKILL.md` y `C:/Users/kenny/.codex/skills/web-design-guidelines/SKILL.md`. En otro equipo, resolverlas desde el catálogo de skills disponible; no asumir que esas rutas existen ni afirmar que se ejecutó una skill ausente.

Aplicar además **ub-mode** al escribir o cambiar código: **First Make it Work → Then Make it Right → Follow Practice**. Su ubicación actual es `C:/Users/kenny/.codex/skills/ub-mode/SKILL.md`. Priorizar cambios pequeños, modelos correctos, solución de causas y verificación por incrementos. Resumir al entregar las acciones relevantes y su validación.

Estas skills son herramientas de trabajo del agente; no son paquetes de la aplicación. Sus recomendaciones de pruebas, commits, push o herramientas auxiliares no amplían el alcance autorizado por el usuario.

## Internacionalización obligatoria

- Todo desarrollo nuevo, tanto del sitio público como de administración, debe estar disponible en **español e inglés** desde su implementación. Español es el idioma predeterminado.
- Centralizar los textos de interfaz en recursos de localización `.resx` con traducciones en ambos idiomas; reutilizar la infraestructura de localización existente. Incluir títulos, navegación, formularios, validaciones, errores, estados de carga, confirmaciones, mensajes preparados y etiquetas de accesibilidad. No dejar textos nuevos incrustados en un solo idioma.
- Respetar el idioma elegido y persistirlo al navegar o recargar, incluyendo los componentes interactivos de Blazor. El selector del encabezado representa el idioma de la página; la moneda y la modalidad se eligen por separado en los filtros de tarifas.
- Formatear números, importes y fechas según la cultura activa, conservando los valores y formatos invariantes de rutas, parámetros técnicos y contratos. No convertir monedas ni traducir identificadores, marcas o datos del negocio de forma automática.
- Si una función nueva incorpora contenido comercial administrable que deba publicarse traducido, contemplar sus versiones en español e inglés y definir un fallback explícito; no inventar traducciones de datos existentes. Verificar ambos idiomas, el teclado y la disposición en móvil y escritorio.

## Reglas de calidad

- **No crear archivos TEST, archivos de pruebas ni proyectos de pruebas automatizadas, salvo que el usuario lo solicite explícitamente o el proyecto lo requiera expresamente.** No aplicar TDD de una skill contra esta prohibición.
- Mantener responsabilidades separadas y dependencias hacia Core. No consultar la base de datos desde componentes Razor.
- Habilitar nulabilidad, validar en los límites, usar inyección de dependencias y operaciones asíncronas para E/S. No ocultar errores ni silenciar avisos para aparentar una compilación correcta.
- Reutilizar componentes cuando exista repetición real. Evitar clases monolíticas, capas vacías y dependencias sin necesidad concreta.
- Centralizar tokens y entrada CSS de Tailwind. Usar clases completas y escanear los archivos que las contienen. No editar CSS generado ni usar CDN de Tailwind en producción.
- Preservar el trabajo ajeno. Revisar el estado del checkout antes de editar y limitar los cambios al pedido.
- No incorporar secretos, datos de clientes ni credenciales al repositorio o a los logs.
- Mantener migraciones EF Core versionadas para SQL Server y aplicarlas a `rentacar` mediante `MigrateAsync`; no utilizar `EnsureCreated` como sustituto. Antes de cambiar un esquema con datos, revisar la migración, preparar respaldo y validar el resultado. No borrar bases, tablas, historial de migraciones ni el SQLite anterior para forzar el arranque.

## Producto e identidad

El alcance inicial incluye el sitio público y la administración autenticada del negocio: ubicaciones, redes sociales, categorías, vehículos, galerías y características como modelo, año, kilometraje, capacidad y transmisión. El catálogo debe ser compartible mediante enlaces, totalmente responsive y filtrable por categoría y rango de precio. Gestionar tarifas por día y por hora en USD y NIO como importes explícitos; no aplicar conversiones automáticas sin una regla de cambio definida.

La administración configura las monedas habilitadas (USD/NIO) y modalidades de cobro (día/hora), inicialmente ambas opciones de cada grupo. Debe quedar al menos una moneda y una modalidad habilitadas. Desactivar una opción conserva los importes guardados y retira esa opción de las tarifas y filtros públicos.

Conservar el logotipo y la identidad negra y amarilla de L Rent A Car. Las fotos de la flota y las características publicadas deben corresponder al negocio; no presentar recursos generados o datos de demostración como vehículos reales. Reservas confirmadas, cobros, contratos y facturación requieren definición adicional.

El usuario autorizó una semilla explícita de los nueve vehículos del sitio `https://lrentacarni2023.web.app/`, documentada en `docs/catalogue-seed.md` y definida en `src/LRentACar.Web/Seed/catalogue.json`. Utilizar `--seed-catalogue` con un único operador: aplicar primero las migraciones y después importar sin abrir HTTP. No importar en cada arranque ni convertir la semilla en una sincronización. Conservar identificadores estables e historial `CatalogSeedImports`; no sobrescribir ediciones ni borrar registros para volver a ejecutarla. Subir sus fotografías originales a S3 con el servicio de la aplicación, sin archivos de flota dentro de Docker.

Para esa semilla, Suzuki Alto pertenece a Sedán y Toyota Hilux a 4x4 por instrucción del usuario; documentar las demás clasificaciones como interpretación de la carrocería observada. No inventar años, kilometraje, motor, combustible o tracción ausentes. Mantener valores desconocidos mediante nulabilidad cuando corresponda, incluido año y aire acondicionado. Los nueve originales sí indican aire acondicionado. Conservar las seis plazas publicadas para Tracker e Hilux y dejar pendiente su revisión por el negocio; no sustituirlas automáticamente por cifras externas.

El usuario autorizó establecer tarifas iniciales según referencias del mercado nicaragüense. `docs/market-pricing.md` documenta las fuentes consultadas el 2 de diciembre de 2026, los nueve valores elegidos y sus límites; no son cotizaciones de las unidades de L Rent A Car. La preparación de la semilla utiliza 36.6243 NIO/USD oficial de 2026, tarifa horaria USD = diaria USD / 24 y tarifa horaria NIO = horaria USD × 36.6243, con `decimal` y redondeo a dos decimales `AwayFromZero`. Los importes permanecen independientes después de la carga, sin conversión ni actualización automática en ejecución. No confundir horas de retraso o servicio de chofer de otras empresas con renta independiente por hora; no anunciar IVA incluido sin definición del negocio.

**Reglas confirmadas por el negocio el 14 de diciembre de 2026:** todos los vehículos requieren depósito y su importe debe ser **dinámico e independiente por cada registro de auto**, mediante `Vehicle.DepositUsd`, positivo y con hasta dos decimales. USD 100 para sedanes/pequeños y USD 200 para camionetas son referencias iniciales, no valores exclusivos ni una regla automática por categoría. El operador configura el importe en cada ficha; cambiar la categoría no recalcula ni sustituye el depósito. El depósito se informa por separado del total de renta, siempre en USD, sin convertirlo a NIO, multiplicarlo por días ni sumarlo como precio de alquiler. Su devolución y condiciones no están definidas.

El **seguro está incluido en la tarifa**, sin cargo adicional, según el negocio; `BusinessSettings.InsuranceIncluded` permite administrar esa inclusión. No deducir coberturas, deducibles, exclusiones ni impuestos a partir de esa afirmación. La ficha, el resumen de reserva y el mensaje preparado deben respetar las condiciones configuradas; la reserva conserva sus snapshots sin atribuir las nuevas condiciones a registros históricos.

El **mínimo de renta es global y se administra en Negocio**, mediante `BusinessSettings.MinimumRentalDays`, con valor inicial de dos días y rango de **1 a 365**. Esta aclaración posterior del 14 de diciembre de 2026 sustituye el mínimo obligatorio de dos días por vehículo: el operador puede establecer uno, dos, tres u otro número de días dentro del rango. `Vehicle.MinimumRentalDays` se conserva únicamente como dato legado, sin determinar la política vigente. En modalidad horaria, N días equivalen a N × 24 horas. Calcular el mínimo en la moneda/modalidad elegidas con su tarifa registrada y documentar las pequeñas diferencias de redondeo. Las reservas ya registradas conservan su snapshot del mínimo. Repetir una semilla completada no actualiza la configuración del negocio: aplicar los nuevos campos a datos existentes exige revisar la migración específica, comprobar `rentacar` y preparar respaldo, conservando tarifas y demás datos del operador. Una compilación no acredita que esa migración ya esté aplicada.

La **antigüedad del negocio se administra también en Negocio**: registrar inicialmente **13 años con referencia 2026** y calcular los años vigentes sumando la diferencia con el año actual de `America/Managua`. El valor aumenta al comenzar cada año: 14 en 2027, 15 en 2028, sin tareas programadas ni edición anual. Al corregir los años vigentes, guardar el año de referencia correspondiente; un guardado ajeno a ese campo no debe duplicar el incremento. No inferir una fecha exacta de fundación. Inicio utiliza este valor dinámico sin rediseñar la composición existente.

La interfaz debe incorporar estados de carga claros, skeletons cuando aporten orientación, animaciones discretas y alertas/confirmaciones de estilo SweetAlert mediante componentes C# y Tailwind. Respetar `prefers-reduced-motion`, foco, teclado y lectores de pantalla; no introducir una dependencia JavaScript únicamente para estos mensajes.

No inventar tarifas, políticas, testimonios ni disponibilidad. Una consulta o un enlace a WhatsApp no confirma una reserva. Mantener pendientes explícitos hasta contar con los datos necesarios para la función dependiente.

## Verificación y entrega

Para cambios ejecutables, compilar .NET y los estilos con los comandos del proyecto. Para cambios de interfaz, revisar el flujo en navegador, móvil y escritorio, teclado y estados relevantes. Seguir la comparación entre concepto y capturas exigida por la skill visual cuando se implemente un diseño.

No enviar mensajes o formularios reales durante la verificación sin autorización. Distinguir cambios locales, compilación, revisión visual y despliegue. Si falta un SDK o servicio, señalar el impedimento concreto y continuar el trabajo independiente que sea posible.

En tareas solo documentales, verificar coherencia, referencias y cambios realizados; no presentar una compilación o una interfaz como comprobadas si todavía no existen.
