# L Rent A Car — base del proyecto

**Avisos de reserva por correo — 22 de diciembre de 2026:** al confirmar el guardado de una solicitud pública nueva se intenta notificar a `BusinessSettings.Email`, configurado en Negocio, desde la cuenta empresarial SMTP suministrada por el operador. Configuración `Smtp` mediante appsettings para valores no secretos y User Secrets/variables para credenciales; desactivada inicialmente. Plantilla HTML responsive con identidad negra/amarilla, recursos ES/EN, alternativa de texto y enlace al detalle administrativo autenticado. Los retornos idempotentes no repiten el aviso; un fallo SMTP conserva la reserva y se registra sin secretos ni datos personales. Sin cambios de esquema, cola persistente ni reintentos automáticos. La cuenta y recepción real quedan pendientes de configurar y comprobar. Ver [configuración y límites](docs/reservation-email.md).

**Documento de contratación — 22 de diciembre de 2026:** ampliación explícitamente autorizada: desde la columna Acciones del listado se abre un modal con un documento organizado de la contratación y descarga en PDF. Utiliza snapshots, recargos y cálculos existentes, ES/EN, logo/identidad vigente y acceso administrativo privado. Incorpora generación de documento operativo, sin añadir cláusulas legales, firmas, cobros o facturación. No modifica datos ni requiere migraciones. [Contenido, diseño y comprobaciones](docs/rental-document.md).

**Edición de contrataciones — 22 de diciembre de 2026:** Acciones incorpora Editar contratación para servicios no completados. Reutiliza el formulario de alta con los datos guardados y actualiza el mismo registro tras revisar y confirmar. Conserva número, estado, creación y reserva de origen; una cancelada permanece cancelada. Excluye el propio servicio al comprobar disponibilidad y placas, controla cambios simultáneos y bloquea completadas también en el servidor. Las condiciones históricas se conservan para el mismo vehículo/moneda/modalidad; actualizar el expediente del cliente es explícito. No requiere migraciones. [Reglas y verificación](docs/rental-editing.md).

**Dashboard administrativo autorizado el 22 de diciembre de 2026:** panorama privado de inicio en `/admin`, con alias compatible `/admin/dashboard`, disponibilidad y ocupación vigentes por fechas de Managua, valor contratado mensual sin depósitos, estacionalidad anual, modelos más rentados y próximos retiros/devoluciones y pendientes. USD/NIO independientes y recursos ES/EN. El valor contratado no acredita pagos recibidos; no se incorpora contabilidad, cobros ni registro de recepción física. La gestión de flota se encuentra en `/admin/vehiculos`. Ver [definiciones y validación](docs/admin-dashboard.md).

Fecha: 2 de diciembre de 2026.

**Calculadora administrativa de tarifa — 22 de diciembre de 2026:** consulta desde un modal accesible en la navegación de administración, con vehículo, moneda/modalidad habilitadas y fechas sin horas. Reutiliza cálculo y mínimo global vigentes, muestra renta, depósito específico en USD y total (monedas separadas para NIO). No exige cliente/placa, no aparta unidades ni crea solicitudes o contrataciones; no añade recargos automáticos. ES/EN, sin cambios de esquema. [Diseño, reglas y validación local](docs/rate-calculator.md).

**Referencia de entrega y evidencia temporal — 22 de diciembre de 2026:** al contratar se pueden registrar kilometraje y combustible opcionales, sin valores predeterminados, y fotografías de entrega opcionales (hasta seis, JPG/PNG/WebP, 5 MiB cada una; se recomiendan tres vistas). El detalle conserva las dos lecturas en modo de solo consulta como referencia del vehículo entregado. No se incorpora captura de recepción/devolución ni comparaciones automáticas. Por instrucción expresa, estas evidencias se guardan en una carpeta privada local del proyecto/volumen persistente, nunca en S3, y vencen dos meses de calendario después del registro de la contratación. Dejan de servirse al vencer; limpieza física al iniciar y cada hora, con reintentos. Esta excepción no cambia el almacenamiento del catálogo o del logotipo. [Configuración, límites y verificación](docs/rental-evidence.md).

**Placas por unidad — 17 de diciembre de 2026:** la cantidad N de una ficha requiere N placas reales, con identidad estable por unidad y unicidad normalizada. La contratación exige seleccionar una placa disponible durante todo el rango, revalida cruces al confirmar y conserva la placa histórica en detalle, listados, historial y calendario. Las fichas anteriores requieren completar sus placas antes de nuevas contrataciones; los históricos no reciben placas inventadas y siguen consumiendo cupo. Esta ampliación sustituye la exclusión de identificación por placa del incremento de cantidad. Migración aditiva aplicada a rentacar tras respaldo verificado, con los datos originales de 15 tablas conservados; compilación final 0/0 y revisión ES/EN en navegador con memoria. Pendientes publicación/reinicio y captura de placas reales. [Reglas, actualización y validación](docs/vehicle-plates.md).

**Nueva contratación — 17 de diciembre de 2026:** formulario reorganizado en cliente, vehículo/fechas, entrega/devolución y recargos/notas. Un único selector de cliente consulta el servicio al escribir; Registrar cliente queda junto al encabezado y conserva el alta en modal. Todos los selectores de este formulario y el tipo de documento del cliente incorporan búsqueda, sin dependencias nuevas. Resumen compacto y revisión/confirmación diferenciadas, con reglas y snapshots existentes. Sin cambios de esquema; [diseño, comprobaciones locales y límites](docs/rental-form-redesign.md).

**Historial por cliente — 17 de diciembre de 2026:** Clientes incorpora **Ver historial**, con consulta paginada de todas las contrataciones asociadas al ID del cliente, incluidos los tres estados, datos históricos de vehículo, fecha de registro, retiro/devolución, total del servicio y acceso al detalle. Conserva contexto de búsqueda/página al regresar; implementación ES/EN dentro de la identidad vigente, sin cambio de esquema. [Alcance y límites de verificación](docs/customer-rental-history.md).

**Calendario administrativo de disponibilidad — 17 de diciembre de 2026:** la acción Disponibilidad en cada vehículo del listado y Comprobar disponibilidad en su ficha abre un calendario mensual sin abandonar la pantalla. Permite seleccionar mes/año, consultar unidades libres por día y ver las contrataciones confirmadas que ocupan una fecha. Distingue Libre, Parcial y Sin cupo; reutiliza cantidad guardada e intervalos `[retiro, devolución)`, sin que las solicitudes pendientes aparten unidades. Consulta administrativa de solo lectura, ES/EN, sin cambios de esquema ni migración. [Diseño, validación local y límites](docs/vehicle-availability-calendar.md).

**SEO técnico — 17 de diciembre de 2026:** metadatos públicos en SSR, URL canónicas por idioma, alternancias español/inglés, datos estructurados con información publicada y sitemap dinámico de vehículos y destinos publicados. El negocio confirma `https://lrentacar.com` como origen público, preparado en la configuración. La indexación requiere Production, dominio HTTPS configurado e interruptor habilitado; administración, autenticación, reserva y errores quedan fuera del índice. Sin cambios de esquema ni migraciones. La compilación y las 48 URL de la vista previa local se comprobaron; [las evidencias y sus límites](docs/verification.md) no acreditan despliegue ni indexación efectiva. La publicación y el alta en Google/Bing siguen pendientes. [Configuración y procedimiento operativo](docs/seo.md).

**Contratación compacta — 15 de diciembre de 2026:** recargos en tabla con alta/edición modal, subtotal y eliminación confirmada; cambio de moneda protegido, resumen financiero con vista previa y acciones próximas, lugares/indicaciones agrupados y búsqueda de cliente con Enter. Conserva reglas, snapshots, servicios y cálculos; sin migración. [Revisión de uso, referencia Stitch y validación local](docs/contracting-ux-review.md).

**Registro desde contratación — 15 de diciembre de 2026:** Registrar cliente abre el expediente completo en un modal; Guardar y seleccionar crea el registro, carga los adjuntos seleccionados y lo deja elegido sin reiniciar la contratación. Reutiliza servicios, validaciones y documentos privados existentes, con reintentos sobre el mismo cliente si falla una carga. No cambia requisitos para confirmar ni incorpora migraciones. [Implementación y límites de validación](docs/customer-inline-registration.md).

**Eliminación de imágenes — 15 de diciembre de 2026:** por instrucción expresa, retirar la referencia SQL y dejar de mostrar la imagen en el sistema debe funcionar aunque S3 rechace el borrado físico. Las fotografías individuales y la eliminación completa de vehículos/destinos confirman primero SQL y después intentan limpiar S3 sin revertir lo confirmado. Conservar las validaciones de publicación, las comprobaciones de propiedad para borrar objetos y las cargas GUID en la raíz sin carpetas. El archivo físico que AWS rechace puede permanecer accesible por su URL anterior; no hay limpieza automática posterior. La verificación y sus límites figuran en [docs/verification.md](docs/verification.md).

**Cantidad y disponibilidad por fechas — 15 de diciembre de 2026:** cada ficha de vehículo agrupa unidades con las mismas características y condiciones mediante `Vehicle.Quantity`, entero positivo con valor inicial 1, también para los registros existentes. Cada contratación confirmada ocupa una unidad durante `[retiro, devolución)`. La disponibilidad del rango se obtiene restando a la cantidad total la ocupación simultánea máxima; las solicitudes públicas no apartan unidades. El servidor vuelve a comprobar el cupo al cotizar, registrar una solicitud y confirmar una contratación, y serializa la confirmación y los cambios de cantidad con el mismo bloqueo por vehículo. No se permite reducir la cantidad por debajo de los compromisos confirmados vigentes o futuros. Las fichas permanecen públicas y el formulario informa las unidades disponibles o la falta de cupo para las fechas elegidas. No se incorpora identificación por placa ni asignación de unidades físicas. La migración se aplicó a `rentacar` tras respaldo verificado: nueve fichas con cantidad 1 y datos anteriores conservados por comprobación agregada. El host de Rider todavía requiere reinicio para cargar este incremento. Ver [docs/vehicle-availability.md](docs/vehicle-availability.md) para la migración, validaciones y estado efectivo.

**Recargos adicionales — 15 de diciembre de 2026:** la empresa puede registrar cero o varios recargos por cualquier concepto, tanto al contratar como después en servicios confirmados o completados. Concepto libre e importe positivo por fila, en la moneda de la renta; sin tarifas automáticas ni obligatoriedad por ubicación. La reserva solo informa que la entrega o retiro fuera del local puede generar un costo que se valorará al contratar, sin monto. Renta original, depósito y snapshots permanecen separados; los recargos se desglosan y suman al total del servicio. La migración aditiva `20261215193243_AddRentalAdditionalCharges` conserva los servicios históricos con lista vacía y total de recargos cero. Su aplicación SQL y el reinicio del host se acreditan por separado. Ver [la referencia y adaptación](docs/surcharge-design.md).

**Ampliación autorizada el 15 de diciembre de 2026 — clientes y contrataciones:** las solicitudes públicas conservan sus snapshots y se gestionan como `Registered`, `Reviewed`, `Contracted` o `Cancelled`; una visita interactiva deliberada a su detalle marca únicamente las registradas como revisadas, sin mutaciones por listado, SSR o lectura del servicio. La administración incorpora catálogo reutilizable de clientes, expediente y fotografía de licencia obligatorios antes de contratar, y contrataciones manuales o vinculadas a una solicitud. Cada contratación conserva snapshots del cliente, documentos y condiciones, impide coincidencias de fechas entre servicios confirmados del mismo registro de vehículo y admite estados `Confirmed`, `Completed` y `Cancelled`. Por instrucción posterior explícita del usuario, los documentos de clientes se guardan localmente en una carpeta privada configurable y excluida de Git: `App_Data/customer-documents` en la raíz del repositorio para Development y `/app/data/customer-documents` en el volumen persistente `lrentacar-data` del Compose. Su acceso administrativo es autenticado y los archivos son inmutables; esta excepción no cambia S3 para las fotografías del catálogo o el logotipo. Esta ampliación sustituye las exclusiones históricas de gestión de clientes y reservas confirmadas únicamente para este alcance; no incorpora pagos, facturación, firma o PDF de contrato legal ni reglas de edad o garantías no suministradas por el negocio. La migración aditiva fue aplicada a `rentacar` después de respaldo y verificación explícitamente autorizados, conservando los registros existentes. Consultar [docs/customer-rentals.md](docs/customer-rentals.md) para flujo, persistencia, evidencias y límites de validación.

**Teléfonos — 15 de diciembre de 2026:** Contacto, Reserva, Negocio y Ubicaciones separan país/prefijo y número nacional mediante un selector compartido con bandera, 245 países/territorios y Nicaragua `+505` inicial. Persisten los contratos de teléfono completo, sin migración. Implementación local y validación aislada documentadas en [docs/phone-prefix-selector.md](docs/phone-prefix-selector.md); la ejecución principal todavía no acredita el código nuevo.

**Refinamiento de Inicio solicitado el 14 de diciembre de 2026:** tras rechazar la primera adaptación del HTML por genérica, el usuario confirma los **13 años de L Rent A Car** y solicita destacarlos, dar relieve a las tarjetas y retirar las composiciones señaladas. Inicio incorpora una sección editorial de trayectoria, hero abierto y condiciones compactas. No inferir fecha de fundación, reseñas, cifras comerciales ni garantías. Ver [el registro de diseño](docs/home-reference-redesign.md).

**Condiciones confirmadas el 14 de diciembre de 2026, con aclaración posterior de configuración:** depósito obligatorio con importe dinámico e independiente por cada registro de auto; USD 100 para sedanes/pequeños y USD 200 para camionetas son referencias iniciales, sin cálculo ni herencia por categoría. El operador configura cada ficha y cambiar su categoría no modifica el depósito. Seguro incluido en la tarifa sin cargo adicional. El mínimo de renta pasa a **Negocio**, es global, inicia en dos días y admite **1–365 días**; sustituye el mínimo anterior por vehículo. Negocio también administra los años de antigüedad: **13 con referencia 2026**, incrementados al comenzar cada año de `America/Managua` (14 en 2027). Mantener depósito por vehículo e inclusión del seguro en Negocio; no completar condiciones de cobertura, deducibles, devolución del depósito ni impuestos. Su aplicación efectiva a SQL Server se acredita por separado en `docs/verification.md`.

**Ampliación autorizada el 14 de diciembre de 2026 — EXPLORAR:** guía pública de destinos de Nicaragua, incluidos lugares de Managua, con artículos, actividades y al menos tres fotos por lugar. Contenido dinámico administrado desde el panel, versiones español/inglés y diez lugares iniciales mediante importación explícita. Consultar [docs/explore.md](docs/explore.md).

**Ampliación autorizada el 14 de diciembre de 2026:** la ficha incorpora `Reservar` y el recorrido `/vehiculos/{slug}/reservar`: lugares y fechas de retiro/devolución → resumen de tarifa → datos del cliente → registro en SQL Server con número único → apertura de WhatsApp Web con el resumen preparado. Esta instrucción sustituye las exclusiones históricas de reservas de este documento únicamente para ese alcance. El registro es una solicitud pendiente de coordinación de disponibilidad; no incorpora pagos, contratos, extras ni control de unidades disponibles. Consultar [docs/reservations.md](docs/reservations.md).

**Aclaraciones posteriores del mismo incremento:** no se solicitan horas de retiro/devolución y únicamente el WhatsApp del cliente es obligatorio. La administración consulta las solicitudes en `/admin/reservas` y su detalle. **Total a pagar** distingue el subtotal de renta y suma el depósito una sola vez cuando ambos están en USD (USD 150 + USD 40 = USD 190); para renta NIO mantiene los dos importes en sus monedas, sin conversión. Los valores proceden del registro de la reserva; un depósito histórico ausente deja el total por confirmar. Mostrar este total en el detalle administrativo, el resumen público y el mensaje preparado no incorpora un cobro ni cambia el subtotal guardado.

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
| `/` | Inicio comercial inspirado en EC Rent A Car Nicaragua: campaña con mensajes reales del negocio, acceso por categoría al catálogo, servicios, perfiles sociales registrados, destinos publicados de Explorar y contacto. Sin listado de resultados ni precios de flota; Catálogo dirige a `/vehiculos`. Refinamiento solicitado el 14 de diciembre de 2026 tras rechazar la presentación institucional por básica. |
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
| Mínimo de renta | `BusinessSettings.MinimumRentalDays` global, administrado en Negocio, con valor inicial de dos días y rango 1–365. `Vehicle.MinimumRentalDays` se conserva como legado sin uso para la política vigente; las reservas mantienen su snapshot histórico. |
| Depósito | `Vehicle.DepositUsd` positivo, con hasta dos decimales, dinámico e independiente por cada auto. USD 100/200 son referencias iniciales, no una lista de valores permitidos ni una regla por categoría; recategorizar no modifica el importe. Se presenta siempre en USD y separado del total de renta, sin conversión ni multiplicación por duración. |
| Seguro | Incluido en la tarifa sin cargo adicional, según la confirmación del negocio. `BusinessSettings.InsuranceIncluded` administra la inclusión; no implica coberturas ni deducibles definidos. |
| Consulta | Nombre, canal de respuesta, vehículo opcional, mensaje y fechas opcionales cuando se defina su tratamiento. |
| Empresa | Nombre comercial, logotipo, contacto, redes, ubicación, horarios, contenido de presentación, monedas/modalidades de tarifa habilitadas, mínimo global y antigüedad. La antigüedad parte de 13 años con referencia 2026 y suma la diferencia con el año actual de Managua, sin edición anual ni fecha de fundación inferida. |
| Ubicaciones y redes | Varias ubicaciones con dirección y contacto, ubicación principal y enlaces sociales administrables. |

El estado de publicación de un vehículo no representa disponibilidad para un período. El MVP no calculará ni prometerá disponibilidad real. Si posteriormente se incorpora esa función, requerirá modelo de unidades, bloqueos y reservas con control de concurrencia.

Validar las entradas en C#, incluidos filtros, vehículo publicado y fechas. Una fecha final debe ser posterior a la inicial. Modelar fechas sin hora con `DateOnly` cuando corresponda; registrar eventos técnicos en UTC y tratar los horarios comerciales con una zona explícita, inicialmente `America/Managua`. Una hora mostrada como hora local del visitante debe provenir del navegador, no de la hora local del servidor.

Las fuentes de mercado muestran mínimos de dos y tres días; la regla vigente de L Rent A Car procede de la aclaración directa del negocio: mínimo global configurable en Negocio entre 1 y 365 días, inicialmente dos. Se conserva al elegir otra modalidad: N días equivalen a N × 24 horas. El importe mínimo es la tarifa registrada de la moneda y modalidad seleccionadas por esas unidades. Las diferencias derivadas del redondeo entre tarifas diarias, horarias y monedas no generan una conversión automática ni se corrigen modificando otros precios silenciosamente.

No inventar tarifas, coberturas de seguro, condiciones de devolución del depósito, requisitos, capacidad, entrega en aeropuerto, atención permanente, reseñas ni cifras comerciales. Las tarifas iniciales y las condiciones confirmadas de depósito, seguro incluido y mínimo se distinguen de los datos extraídos del sitio original en `docs/market-pricing.md`; no trasladar a este negocio impuestos o cargos de competidores. Las reservas conservan snapshots de depósito y seguro, además de las tarifas, para que una edición posterior no altere el resumen de una solicitud ya registrada. Las demás políticas de renta deben ser suministradas por el negocio antes de mostrarlas. Los datos de demostración permanecerán identificados y fuera de producción.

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
- Validación comercial posterior de las tarifas iniciales autorizadas y definición de impuestos, coberturas/deducibles del seguro, devolución del depósito, requisitos y demás condiciones de renta. Depósito obligatorio dinámico por auto, seguro incluido sin cargo adicional y mínimo global configurable inicialmente de dos días ya están confirmados; el operador completa los depósitos pendientes en cada ficha y su aplicación efectiva a datos existentes se acredita por separado.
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
