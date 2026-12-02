# L Rent A Car — base del proyecto

Fecha: 2 de diciembre de 2026.

Estado: base ejecutable implementada con catálogo público y administración. Este documento establece el producto, la conexión SQL Server `rentacar`, la carga S3 compatible con Smart TPV Nova y los criterios de desarrollo. Consultar `docs/verification.md` para conocer los resultados efectivos de las comprobaciones locales, las migraciones, la integración AWS y el despliegue Docker.

## 1. Propósito y alcance

Crear un sitio para promocionar L Rent A Car en Nicaragua, presentar su catálogo de vehículos y facilitar solicitudes de cotización. La experiencia debe ser rápida, clara, accesible y cómoda desde un teléfono.

El recorrido principal será: conocer la oferta → explorar vehículos → consultar una ficha → solicitar cotización del vehículo elegido.

El alcance inicial comprende inicio, catálogo, ficha de vehículo, contacto y administración autenticada. La rentadora podrá administrar información comercial, ubicaciones, redes sociales, categorías, vehículos, fotografías, especificaciones y tarifas por día y hora en dólares estadounidenses (USD) y córdobas (NIO).

La configuración del negocio permitirá habilitar o deshabilitar cada moneda y modalidad de cobro. Inicialmente estarán habilitados USD, NIO, día y hora. Mantener al menos una moneda y una modalidad activas y conservar los importes existentes al desactivar una opción; el catálogo y sus filtros solo presentan opciones habilitadas.

El catálogo y las fichas deben poder compartirse mediante enlaces, funcionar en móvil y escritorio y permitir buscar por categoría y rango de precio. Una solicitud de cotización no confirma una reserva ni garantiza disponibilidad para unas fechas. Reservas, pagos, contratos, facturación y gestión de clientes requieren una definición posterior de alcance.

## 2. Análisis del sitio de referencia

Referencia: [sitio actual de L Rent A Car](https://lrentacarni2023.web.app/), revisado el 2 de diciembre de 2026 mediante lectura del contenido y navegador, incluyendo una vista de 390 px.

Observaciones:

- Identidad negra y amarilla, logotipo propio y fotografías de vehículos.
- Navegación por secciones, presentación de la empresa, flota, destinos de Nicaragua, contacto, mapa y redes sociales.
- Nueve piezas promocionales de vehículos; sus especificaciones están principalmente dentro de imágenes.
- La cotización principal dirige a Facebook. El acceso a WhatsApp pasa por una redirección de Facebook.
- El formulario pide nombre, correo y teléfono, publica hacia Formspree y carece de etiquetas asociadas a sus campos.
- La página carga Bootstrap y una hoja de estilos propia.

Conservar la identidad, el enfoque local y la presentación de la flota. Mejorar legibilidad, fichas, filtros, contacto directo y accesibilidad; reconstruir los estilos con Tailwind.

Esta revisión no verifica vigencia de vehículos, tarifas, teléfonos, ubicación ni entrega del formulario. No se enviaron solicitudes.

El usuario autorizó incorporar como semilla los nueve vehículos de este sitio, con sus imágenes originales y los datos publicados en ellas. Suzuki Alto se clasifica como Sedán y Toyota Hilux como 4x4 por su instrucción expresa; las demás categorías se aplican según la carrocería observada. El inventario y los límites de esa lectura se documentan en `docs/catalogue-seed.md`. La procedencia de esos datos no confirma disponibilidad actual ni capacidad contractual de las unidades.

## 3. Tecnologías y decisiones iniciales

| Área | Decisión |
| --- | --- |
| Plataforma | .NET 10 LTS y ASP.NET Core, con parches de la rama elegida actualizados. |
| Lenguaje | C# para lógica de negocio, servicios, validación y comportamiento de componentes. |
| Interfaz | Blazor Web App con componentes Razor `.razor`. |
| Renderizado | SSR estático para contenido público; `InteractiveServer` solo donde una interacción lo justifique. |
| Estilos | Tailwind CSS 4 mediante CLI y CSS compilado localmente. |
| Herramientas de estilos | Node.js/npm durante el desarrollo y la compilación; no como servidor de la aplicación. |
| Persistencia | EF Core 10.0.15 con SQL Server y migraciones versionadas en Infrastructure. `ConnectionStrings:DefaultConnection` reutiliza la conexión de Smart TPV Nova cambiando únicamente el catálogo a `rentacar`; sus secretos permanecen fuera del repositorio. |
| Fotografías y logotipo | Amazon S3 obligatorio para las cargas de administración, con URL HTTPS pública o CDN configurado. No se guardan dentro de Docker ni existe fallback local. |
| Configuración | Opciones tipadas por entorno; secretos fuera del repositorio. |
| Ejecución local | JetBrains Rider, perfil `Project`, entorno `Development`, sin dependencia obligatoria de Docker. |
| Servidor | Docker Linux, construcción por etapas y runtime ASP.NET Core 10 en `Production`. |

Se elige Blazor para mantener también el comportamiento de interfaz en C#. El catálogo y las fichas entregarán HTML desde el servidor. No se habilitará interactividad global para resolver controles aislados; los filtros pueden funcionar mediante parámetros de URL y solicitudes GET. Los componentes interactivos de servidor dependen de conexión con el navegador y deben contemplar reconexión.

No incorporar React, Vue, Angular, Bootstrap, jQuery ni una segunda biblioteca de estilos. El JavaScript propio queda limitado a interoperabilidad indispensable con APIs del navegador, encapsulada y justificada; no contendrá reglas de negocio. El runtime de Blazor y las herramientas de compilación no cambian esta regla.

.NET 10 es una elección LTS deliberada, aunque ya existe .NET 11. Antes del arranque se fijarán SDK y paquetes compatibles en `global.json`, archivos de proyecto y lockfile de npm. La documentación oficial consultada se enlaza al final.

### Rider y Docker

El perfil local se define en `Properties/launchSettings.json` del proyecto Web. Rider ejecuta la aplicación directamente con el SDK local y los comandos de Tailwind documentados. Los secretos de desarrollo se suministran mediante User Secrets o variables del proceso, sin modificar la configuración de producción.

El repositorio incluirá `Dockerfile`, `.dockerignore`, `compose.yaml`, `.env.example` sin credenciales y una guía de despliegue. La imagen debe compilar Tailwind desde las fuentes y publicar .NET en su propia construcción, sin necesitar archivos generados por Rider. La imagen final ejecutará con usuario sin privilegios y puerto interno 8080, sin Node/npm ni SDK.

La base SQL Server `rentacar` utiliza un servidor externo a la aplicación y al volumen Docker. Las claves de Data Protection se guardan bajo `Data:Directory`, montada como almacenamiento persistente en Docker. Las fotografías y el logotipo administrables se suben a Amazon S3, fuera del contenedor. La cadena de conexión y los secretos se suministran mediante User Secrets o variables. No crear un administrador con una contraseña por defecto. Preparar logs a consola, endpoint de salud y respaldos independientes para SQL Server y las claves.

La integración S3 sigue, por instrucción del usuario, el esquema de Smart TPV Nova: bucket `biossoft-mereb-crm` en `eu-north-1`, nombres GUID únicos en la raíz y ninguna carpeta exclusiva. `AmazonS3:KeyPrefix` queda vacío y `UsePublicReadAcl` habilitado; `PublicBaseUrl` es opcional. El usuario autorizó reutilizar la configuración de Smart TPV Nova para estas conexiones y comprobar una carga real. Las credenciales se suministran únicamente mediante User Secrets, variables o un rol IAM; los alias de compatibilidad son `AwsAccesKey` y `AwsSecretKey`. No versionar secretos ni modificar buckets, políticas o restricciones de acceso público. Verificar la lectura HTTPS y retirar únicamente objetos creados para la comprobación, sin tocar imágenes de otros proyectos.

El servidor debe proporcionar HTTPS y soporte de WebSockets cuando se use interactividad de Blazor. Configurar encabezados reenviados solo para proxies de confianza. El servidor, dominio, certificados y proxy concreto siguen pendientes; Docker ya está establecido como método de despliegue. Los detalles operativos se documentan en `docs/deployment.md`.

## 4. Complementos de trabajo

Los dos complementos identificados en el historial son skills de Codex, no paquetes NuGet ni dependencias de producción. Ambos están disponibles actualmente:

1. **`frontend-app-builder`**: diseño de interfaces completas, sistema visual, implementación y comparación en navegador. Se aplicará al desarrollo visual respetando .NET, C# y Tailwind. Su opción predeterminada de React no aplica a este proyecto.
2. **`web-design-guidelines`**: revisión de experiencia de usuario, accesibilidad y calidad de interfaz. Obtener sus directrices vigentes antes de cada revisión y registrar hallazgos con archivo y línea cuando exista código.

La identificación se basa en su instalación conjunta en Smart-TPV-Nova el 18 de noviembre de 2026. También se utilizará **`ub-mode`** como práctica transversal: primero hacer funcionar, después mejorar la estructura y finalmente verificar y documentar.

Las instrucciones del usuario y del repositorio prevalecen sobre los defaults de una skill. Sus recomendaciones de TDD no autorizan crear archivos de pruebas. El uso de skills tampoco implica autorización para publicar o enviar cambios a un remoto.

## 5. Arquitectura prevista

Una aplicación desplegable, organizada en tres proyectos pequeños. Las carpetas del esquema se crearán cuando haya funcionalidad que las necesite; no crear capas vacías para aparentar estructura.

```text
lrentaCar/
├── Agent.md
├── app.md
├── LRentACar.slnx
├── global.json
├── .editorconfig
├── .gitignore
├── Dockerfile
├── .dockerignore
├── compose.yaml
├── .env.example
├── README.md
├── src/
│   ├── LRentACar.Core/
│   │   ├── Domain/                 # Vehículos, categorías y valores del negocio
│   │   └── Application/            # Casos de uso, contratos y DTO
│   ├── LRentACar.Infrastructure/
│   │   ├── Persistence/            # EF Core, SQL Server y migraciones
│   │   ├── Media/                  # Almacenamiento y tratamiento de imágenes
│   │   └── Contact/                # Entrega de consultas por el canal elegido
│   └── LRentACar.Web/
│       ├── Components/
│       │   ├── Layout/
│       │   ├── Pages/              # Inicio, catálogo, ficha y contacto
│       │   ├── Catalog/
│       │   ├── Contact/
│       │   ├── Admin/              # Administración protegida por autenticación
│       │   └── Shared/             # Solo elementos realmente reutilizados
│       ├── Styles/tailwind.css     # Entrada y tokens de Tailwind
│       ├── wwwroot/css/            # CSS generado; no editar manualmente
│       ├── wwwroot/images/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── package.json
│       └── package-lock.json
└── docs/                           # Decisiones y recursos de diseño necesarios
```

Dependencias: Core no depende de Web ni Infrastructure; Infrastructure implementa contratos de Core; Web utiliza los casos de uso de Core y registra Infrastructure en el punto de composición. No acceder a la base de datos desde componentes Razor.

Mantener componentes pequeños y servicios con una responsabilidad clara. Utilizar inyección de dependencias, tipos explícitos y nulabilidad habilitada. No agregar repositorios genéricos, CQRS, mediadores, microservicios ni paquetes sin una necesidad concreta. Si se usa EF Core desde componentes interactivos, crear y liberar un contexto por operación; no compartir un `DbContext` durante todo el circuito de Blazor.

La persistencia utiliza migraciones EF Core versionadas para SQL Server y `MigrateAsync` para aplicarlas a `rentacar`. Verificar el destino antes de ejecutar, revisar los cambios de esquema y conservar respaldos cuando existan datos. El archivo SQLite de la etapa inicial se conserva; sus registros no se importan automáticamente a SQL Server. No eliminar bases de datos para aplicar cambios de modelo.

### Semilla explícita del catálogo

`src/LRentACar.Web/Seed/catalogue.json` contiene los nueve vehículos autorizados del sitio original, con identificadores estables para vehículos y fotografías. El comando `--seed-catalogue` aplica primero las migraciones, importa con un único operador y finaliza sin abrir HTTP. No se ejecuta durante el arranque normal. Descarga las imágenes del host HTTPS de referencia y las carga mediante el servicio S3; las fotografías no forman parte del volumen ni de la imagen Docker.

`CatalogSeedImports` registra el avance y permite omitir importaciones completadas sin duplicar filas ni imágenes. Las ediciones y eliminaciones del operador tienen prioridad; el comando no sobrescribe cambios ni sincroniza automáticamente futuras versiones del JSON. Mantener desconocidos los años, kilometraje, combustible y tracción que no aparecen en el origen; año y aire acondicionado admiten nulabilidad. Las nueve piezas sí confirman aire acondicionado. Conservar los valores originales de plazas y equipaje, con revisión del negocio pendiente para las seis plazas publicadas de Tracker e Hilux. Consultar `docs/catalogue-seed.md` para fuentes, comandos y reanudación, y `docs/verification.md` para la ejecución efectiva.

El usuario autorizó posteriormente completar las cuatro tarifas de cada vehículo con valores iniciales basados en referencias públicas de Nicaragua. Su procedencia, tabla y regla de preparación se documentan en `docs/market-pricing.md`: tipo oficial de 2026 de 36.6243 NIO/USD; USD/hora = USD/día / 24; NIO/hora = USD/hora × 36.6243; cálculo `decimal` y redondeo a dos decimales `AwayFromZero`. Las tarifas horarias son un prorrateo comercial inicial propio, no una oferta horaria de competidores comprobada. Después de la carga, los cuatro importes son independientes y no se convierten ni actualizan automáticamente. Las importaciones nuevas utilizan el JSON actualizado; las ya completadas siguen omitiéndose. Aplicar importes a registros existentes requiere una operación separada que preserve las tarifas no nulas y los demás ajustes del operador.

## 6. Pantallas y comportamiento inicial

| Ruta prevista | Contenido y comportamiento |
| --- | --- |
| `/` | Oferta principal, acceso a la flota, vehículos destacados, presentación de la empresa y contacto. Destinos locales como contenido secundario. |
| `/vehiculos` | Vehículos publicados, filtros basados en datos reales, ordenamiento y estado sin resultados con opción de limpiar filtros. |
| `/vehiculos/{slug}` | Galería, nombre, especificaciones confirmadas, condiciones publicables y acción para cotizar ese vehículo. |
| `/contacto` | Canales confirmados, ubicación y solicitud de información con vehículo opcional. |
| `/admin` | Administración autenticada de información comercial, ubicaciones, redes, categorías, vehículos y fotografías. |

Los filtros y el orden deben conservarse en la URL para permitir compartir y volver a los resultados. El rango de precio se aplica a la moneda y unidad de tarifa seleccionadas (USD/NIO, día/hora); no comparar importes de monedas o períodos diferentes. Incluir categorías configurables como SUV, 4x4 y microbuses. Un slug inexistente o un vehículo no publicado devuelve una respuesta 404 real. La navegación móvil debe ser accesible por teclado y no cubrir el contenido.

La administración debe permitir crear y editar vehículos, controlar su publicación y gestionar las fotografías de su galería. Los cambios guardados deben reflejarse en el catálogo público. Mantener las operaciones de escritura protegidas por autenticación, autorización y protección antifalsificación. Validar los archivos subidos por contenido, formato y tamaño, con nombres generados por el servidor.

La ficha y las tarjetas mostrarán datos como texto HTML, aunque las imágenes originales incluyan información promocional. No obligar a ampliar una imagen para conocer las características del vehículo.

La acción principal será **Solicitar cotización**, con el vehículo preseleccionado cuando corresponda. WhatsApp debe abrir el canal confirmado con un mensaje preparado; abrirlo no equivale a enviar ni a recibir la consulta. El formulario solo mostrará confirmación cuando el servidor haya aceptado la solicitud según el canal implementado, y distinguirá aceptación de entrega si esta es asíncrona.

No asumir que Formspree seguirá siendo el proveedor. No habilitar formularios con destino ficticio o mostrar éxitos simulados en el sitio público.

## 7. Información y reglas de negocio

| Concepto | Información prevista |
| --- | --- |
| Vehículo publicable | Identificador, slug único, marca, modelo, categoría, descripción, fotografías con texto alternativo y estado de publicación. |
| Especificaciones | Modelo, año, kilometraje, transmisión, tracción, pasajeros, equipaje, combustible (Gasolina o Diésel) y otras características únicamente cuando estén confirmadas. Año y combustible muestran «Sin especificar» cuando se desconocen. Aire acondicionado se retira del editor y la ficha; se conservan sus datos históricos. |
| Tarifas | Importes `decimal` explícitos por día y por hora en USD y NIO, con condiciones. Si falta una tarifa, mostrar consulta de precio; nunca cero como sustituto. No calcular una moneda desde la otra sin una regla de cambio definida. |
| Mínimo de renta | `Vehicle.MinimumRentalDays` opcional por vehículo: `null` significa sin mínimo configurado. La semilla inicia sus nueve vehículos con tres días, editables o desactivables individualmente. No es una política global obligatoria. |
| Consulta | Nombre, canal de respuesta, vehículo opcional, mensaje y fechas opcionales cuando se defina su tratamiento. |
| Empresa | Nombre comercial, logotipo, contacto, redes, ubicación, horarios, contenido de presentación y monedas/modalidades de tarifa habilitadas. |
| Ubicaciones y redes | Varias ubicaciones con dirección y contacto, ubicación principal y enlaces sociales administrables. |

El estado de publicación de un vehículo no representa disponibilidad para un período. El MVP no calculará ni prometerá disponibilidad real. Si posteriormente se incorpora esa función, requerirá modelo de unidades, bloqueos y reservas con control de concurrencia.

Validar las entradas en C#, incluidos filtros, vehículo publicado y fechas. Una fecha final debe ser posterior a la inicial. Modelar fechas sin hora con `DateOnly` cuando corresponda; registrar eventos técnicos en UTC y tratar los horarios comerciales con una zona explícita, inicialmente `America/Managua`. Una hora mostrada como hora local del visitante debe provenir del navegador, no de la hora local del servidor.

Las fuentes de mercado muestran mínimos de dos y tres días; no se trata de una regla universal. El mínimo autorizado se configura por vehículo y se conserva al elegir otra modalidad: N días equivalen a N × 24 horas. El importe mínimo es la tarifa registrada de la moneda y modalidad seleccionadas por esas unidades. Las diferencias derivadas del redondeo entre tarifas diarias, horarias y monedas no generan una conversión automática ni se corrigen modificando otros precios silenciosamente.

No inventar tarifas, seguros, depósitos, requisitos, capacidad, entrega en aeropuerto, atención permanente, reseñas ni cifras comerciales. Las tarifas iniciales y el mínimo opcional autorizados se distinguen de los datos extraídos del sitio original en `docs/market-pricing.md`; no trasladar a este negocio seguros, impuestos o cargos de competidores. Las demás políticas de renta deben ser suministradas por el negocio antes de mostrarlas. Los datos de demostración permanecerán identificados y fuera de producción.

## 8. Dirección visual

Conservar el logotipo y la identidad negra y amarilla, usando el amarillo para destacar acciones y elementos de marca. Equilibrar superficies y contraste para que textos, fotografías y controles sean legibles. Los tonos exactos se definirán a partir de los recursos originales.

Usar una tipografía de lectura cómoda para párrafos y controles, una jerarquía clara, espacios consistentes y fotografías reales de la flota. Evitar texto esencial incrustado en imágenes, adornos repetitivos y animaciones que compitan con el catálogo.

Incorporar loaders y skeletons para las esperas que lo justifiquen, transiciones discretas y mensajes/confirmaciones de estilo SweetAlert implementados con componentes C# y Tailwind. Mostrar estados reales de guardado, carga o error, impedir envíos duplicados durante operaciones y respetar movimiento reducido, teclado y foco. No simular progreso ni añadir JavaScript de negocio para estos efectos.

Antes de implementar las pantallas, preparar conceptos completos y coordinados con `frontend-app-builder`, incluyendo 390 px y 1440 px, catálogo, ficha, contacto y estados relevantes. Seguir el flujo de conceptos de esa skill, incluido Image Gen cuando corresponda. Las imágenes de concepto no se utilizarán como fotografías de vehículos reales; conservar el logotipo del negocio y usar material auténtico para la flota.

Extraer del diseño los tokens de color, tipografía, espaciado, bordes y componentes. Implementar textos, navegación y controles con Razor y Tailwind. Comparar conceptos y capturas del navegador durante la implementación y corregir desviaciones antes de entregar. La aprobación previa de diseño se solicitará cuando el usuario haya pedido revisar una propuesta antes de construir.

## 9. Tailwind como única base de estilos

- Centralizar la entrada en `Styles/tailwind.css`, con `@import "tailwindcss"` y tokens mediante `@theme`.
- Declarar las fuentes de escaneo de componentes Razor y de C# cuando contenga variantes de clases.
- Escribir clases completas, incluidas las variantes condicionales; evitar concatenar fragmentos que el compilador no detecta.
- Reutilizar componentes Razor para patrones repetidos. El CSS propio se limitará a tokens, base o necesidades que no expresen bien las utilidades, dentro de la misma entrada de Tailwind.
- No introducir hojas de estilos paralelas, estilos inline ni Bootstrap desde la plantilla inicial de Blazor.
- Definir scripts de desarrollo y compilación; instalar desde el lockfile mediante `npm ci` y generar CSS minificado para publicación.
- Integrar la generación de estilos en el proceso de entrega para que `dotnet publish` reciba el CSS actualizado. No utilizar el CDN de Tailwind en producción ni editar CSS generado.

## 10. Accesibilidad, seguridad y rendimiento

Usar HTML semántico, encabezados ordenados, enlaces para navegación y botones para acciones. Los formularios tendrán etiquetas visibles, tipos adecuados, autocompletado y errores junto al campo. El foco debe ser visible, los controles operables con teclado y los cambios de estado comprensibles para lectores de pantalla. Respetar el zoom y la preferencia de movimiento reducido.

Aplicar HTTPS, protección antifalsificación en formularios y validación del lado servidor. Limitar abuso de consultas mediante controles proporcionales. No registrar datos personales completos, secretos ni mensajes de clientes en logs. Definir el destino y la retención de consultas antes de almacenar datos de contacto. Las cargas de archivos, si se incorporan, deberán validar tamaño, contenido y nombres generados por el servidor.

Reservar dimensiones para imágenes y servir tamaños adecuados con formatos optimizados; cargar diferidamente el contenido secundario. Priorizar el recurso visual principal y evitar que mapa o redes retrasen el catálogo. Medir rendimiento real antes de afirmar que cumple objetivos.

Preparar títulos y descripciones por página, URL canónica, Open Graph, sitemap y robots según el entorno. Publicar datos estructurados solo con información confirmada. Mantener contenido principal y enlaces disponibles en el HTML inicial.

## 11. Secuencia de trabajo y verificación

1. **Base documental:** este `app.md` y las instrucciones de `Agent.md`.
2. **Diseño:** inventario de contenido y recursos, conceptos de todas las pantallas y sistema visual responsive.
3. **Base ejecutable:** SDK compatible, solución .NET, configuración para Rider, Tailwind, persistencia y Docker desde el inicio.
4. **Administración y catálogo:** acceso seguro, gestión de vehículos, fotografías, categorías, ubicaciones, redes y tarifas USD/NIO; recorrido público con filtros y contacto.
5. **Entrega:** compilación, revisión visual, accesibilidad, recorrido manual y comprobación separada de imagen/contenedor Docker.

En cada incremento ejecutar los comandos de estilos y compilación que ya existan, revisar errores y comprobar el recorrido afectado en navegador. Como mínimo, revisar 390 px y 1440 px; comprobar 320 px para detectar problemas en pantallas estrechas. Revisar teclado, filtros, enlaces, ficha, estados vacíos, errores y contacto sin enviar mensajes reales salvo autorización.

Aplicar `web-design-guidelines` sobre los archivos de interfaz y comparar las capturas con los conceptos siguiendo `frontend-app-builder`. Un build correcto no prueba la apariencia, el envío de una consulta ni el despliegue. Informar por separado qué se implementó, qué se compiló, qué se comprobó en navegador y qué permanece pendiente.

**No crear archivos ni proyectos de pruebas automatizadas salvo solicitud explícita del usuario o una instrucción expresa del proyecto que lo requiera.** Esto incluye los ejemplos de TDD de las skills. La verificación inicial se realizará con compilación, revisión estática y comprobaciones manuales.

## 12. Decisiones pendientes antes de las funciones dependientes

- Recursos originales de marca y fotografías actuales; datos reales de cada vehículo.
- Teléfono, WhatsApp, correo, redes, ubicación y horarios vigentes.
- Validación comercial posterior de las tarifas iniciales autorizadas y definición de impuestos, seguros, depósitos, requisitos y demás condiciones de renta. El mínimo opcional por vehículo ya está definido; su aplicación efectiva se verifica por separado.
- Canal de recepción de consultas y necesidad de almacenarlas.
- Resultado efectivo de la carga, lectura pública y eliminación de un objeto propio en `biossoft-mereb-crm`, siguiendo el esquema de Smart TPV Nova sin prefijo. Consultar `docs/verification.md`; los archivos locales de la etapa anterior no validan esta integración.
- Servidor Docker, dominio, certificados y proxy de producción. El alojamiento actual del sitio de referencia no determina el de la nueva aplicación.
- Capacidad, concurrencia y estrategia de respaldo de SQL Server `rentacar`; validar cualquier futura importación desde el SQLite anterior por separado.

Verificación local en la etapa documental inicial: había SDK .NET 8.0.301 y 9.0.301, y Node.js v24.0.1; no se detectó SDK .NET 10 en ese momento. Rider requiere un SDK compatible con `global.json`; la construcción Docker utiliza el SDK de su etapa de compilación. Consultar el informe de validación del incremento actual para conocer el estado vigente.

## 13. Fuentes técnicas

- [Política oficial de soporte de .NET](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core): rama LTS seleccionada.
- [Modos de renderizado de Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0): SSR estático e interactividad de servidor.
- [Tailwind CLI](https://tailwindcss.com/docs/installation/tailwind-cli): generación local de estilos.
- [Detección de clases de Tailwind](https://tailwindcss.com/docs/detecting-classes-in-source-files): clases completas y registro de fuentes.
- [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md): fuente de revisión de la skill correspondiente.
- [Perfiles de ejecución de Rider](https://www.jetbrains.com/help/rider/Running_LaunchSettings.html): ejecución local desde `launchSettings.json`.
- [ASP.NET Core en contenedores](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0): construcción por etapas e imagen de ejecución.

Consultar nuevamente versiones y documentación al implementar. Este documento define la base; actualizar las decisiones cuando el usuario cambie o amplíe el producto.
