# Modernización integral UI/UX — inventario y progreso

Fecha de auditoría: **2 de diciembre de 2026**, America/Managua.

Este registro cierra la **implementación local validada** de la modernización integral con Google Stitch, aprobada por **«me parece OK» el 2 de diciembre de 2026, America/Managua**. **15/15 rutas implementadas en Razor/C#/Tailwind; build final con guard incluido, 0 errores/0 advertencias.** UI y confirmación de navegación administrativa comprobadas en host aislado. Se distinguen propuestas, código, build e interacción, con límites por ruta. `Agent.md` y `app.md` siguen vigentes, sin funcionalidades ajenas al alcance.

## Estado actual

| Área | Estado y evidencia |
| --- | --- |
| Auditoría del código | Completada para las 15 rutas UI, layouts, componentes, estilos, recursos, dependencias y contratos relevantes. |
| Auditoría en navegador y capturas previas | Baseline representativo comprobado sobre la instancia local que ya estaba ejecutándose, sin arrancar otra aplicación ni escribir datos. Once JPEG en `artifacts/ui-ux/before/`; alcance y límites detallados abajo. |
| Google Stitch MCP | Protocolo MCP del endpoint oficial utilizado mediante helpers locales `.stitch`, con credencial existente de Windows suministrada al proceso sin publicarla. Crear/listar sistema, generar pantallas y actualizar cuatro revisiones v1 más las dos revisiones v2 funcionó. Las herramientas MCP nativas siguen sin autenticación disponible. |
| Propuestas de Stitch | Cuatro propuestas v1 conservadas como evidencia histórica de la dirección rechazada. V2 pública desktop/móvil generada, revisada y sincronizada con hero actual restaurado, tarjetas/texturas y rango doble. Ocho familias adicionales generadas/exportadas con el nuevo sistema aprobado: cuatro administrativas y ficha/contacto/acceso/estados; referencias y límites debajo. |
| Dirección artística | **V2 aprobada**: hero actual con auto rojo/degradado intacto, tarjetas y texturas modernas y rango de precio de dos controles. «Asfalto y luz» sigue rechazada y superada. |
| Sistema de diseño | Nuevo sistema aprobado `assets/5541116542023207994`, «L Rent A Car · Showroom · Aprobado», creado/listado y documentado en `DESIGN.md`. Tokens implementados en la entrada Tailwind, con imports catalog/admin/secondary y Public Sans local con licencia oficial OFL. Un único update posterior falló por argumento inválido y no se considera aplicado. V1 queda como historia. |
| Instrucciones permanentes | `AGENTS.md` creado con estándares permanentes y `Agent.md` enlazado sin retirar sus reglas. `DESIGN.md` reconoce aprobación v2 y sirve de referencia vigente. No se encontraron instrucciones adicionales contradictorias en los subdirectorios revisados. |
| Implementación | **15/15 rutas existentes implementadas**, incluidas alias, login y pantallas de error, más layouts y componentes transversales. Sin migración de framework, nuevas reglas comerciales ni archivos de pruebas. |
| Build y estilos | **Build final Release 0 errores / 0 advertencias en 10.73 s**, con `BuildTailwind` real, guard DOM de enlaces y sombras normalizadas. Host compilado 0/0 en 8.82 s y reiniciado; incidencias de disco resueltas. |
| Navegador de la implementación | Host aislado `127.0.0.1:5203`, Razor/Presentation reales y semilla de nueve unidades en memoria. Catálogo a 320/390/768/1440; secundarias y siete patrones admin a 320/390/1440. Guard saliente comprobado a 390; `beforeunload` nativo cerrar/recargar no observado por CUA, sin atribuirlo como verificado. |
| Cierre | Quince rutas implementadas y abiertas directamente al menos a un tamaño; alias `/ubicaciones` directo a 1440 y móviles por componente compartido. Sin cambios de fuente tras el build final. Viewports restaurados, pestañas de QA cerradas y CUA concluida. |
| Límites | Sin ejecución del inicializador productivo ni escrituras SQL/AWS. La identidad administrativa es sintética; no se validan login real, permisos de una cuenta real, persistencia, operaciones S3, Docker ni producción. |

`README.md` y `docs/verification.md` ya tenían cambios al iniciar esta auditoría. Se preservan sus antecedentes. No se crearon archivos ni proyectos de pruebas automatizadas; la verificación usa compilación, análisis y recorridos manuales de navegador.

## Implementación real y entorno de revisión

El host temporal `.tools/visual-preview` enlaza las Razor y `Presentation` de la aplicación y sirve una copia de los estáticos compilados. Referencia Core; los dos servicios concretos inyectados usan shims locales, sin registrar Infrastructure, SQL ni AWS. Kestrel escucha únicamente en `127.0.0.1:5203`, rechaza IP no loopback y bloquea `/auth`. La semilla contiene nueve vehículos y el mapping de fotografías públicas auténticas; no es disponibilidad actual de la base. Guardados/eliminaciones de revisión, cuando se ejercitan, afectan solo a la memoria del proceso y se descartan al reiniciar.

Al terminar se detuvo el host 5203 y se descartó su snapshot; la instancia habitual 5100 no se reinició.

Esta revisión permite comprobar composición, responsive, foco, componentes Blazor, eventos y validaciones de modelos. **No acredita autenticación real, seguridad de producción, persistencia ni integración S3**. El `Program` productivo no se usó para levantar el rediseño: llama incondicionalmente al inicializador, que ejecuta migraciones y puede insertar configuración/cuenta. No se ejecutaron esos pasos para la verificación visual.

La identidad negra/amarilla, logotipo y hero actuales se conservan. Public Sans local se añadió con [su licencia](../src/LRentACar.Web/wwwroot/fonts/PublicSans-OFL.txt), manteniendo Barlow en cabecera/hero y Barlow Condensed en titulares. Los tokens se centralizan en `Styles/tailwind.css`; `catalog.css`, `secondary.css` y `admin.css` son imports de esa entrada, no hojas de CSS generado editadas manualmente.

### Catálogo: pruebas realizadas sobre la implementación

| Recorrido | Resultado observado en host aislado |
| --- | --- |
| Inicio y catálogo | Revisado a 1440/390; catálogo comprobado además a 320/768. Anchos client/scroll coincidentes 305/375/753/1425 px, sin overflow observado. A 320, selects de 16 px sin corte y menú abre/cierra. Nueve fotos, hero conservado y cuerpo Public Sans; capturas comparadas con Stitch en hero, composición, rango, tipografía y tarjetas/textura. |
| Precio por arrastre | NIO/hora: mínimo 53.47 → 70.64 y máximo 114.63 → 96.52; Buscar devolvió Tracker y N400. |
| Precio exacto / teclado | USD/día 40–40 devolvió Swift; ambos controles se comprobaron con teclado. |
| Escala exterior | Límites exactos externos 0–100 se conservaron al arrastrar/usar teclado; Home regresó a 0. No se estrecha la escala al mover el control. |
| Tarifas y mínimo | Alto NIO/hora C$53.47, mínimo 72 horas, total C$3,849.84 y US$105.12 según tarifas independientes, sin conversión. |
| Validación | URL 80–20 abre montos exactos y marca `aria-invalid`; envío inválido devuelve foco a `catalog-min`. |
| Limpieza | `Sin límite` recupera las nueve unidades sin límites numéricos artificiales. |
| Nueve recortes | Cada automóvil completo se contrastó con su afiche íntegro en [crop-review.jpg](../artifacts/ui-ux/after/crop-review.jpg). Opt-in por slug + host S3 + filename; fotos futuras/reemplazadas se muestran completas. |

Ficha, contacto, acceso y errores se revisaron a 320/390/1440 px. Galería a 390 px: modal nativo, zoom 100 → 150 %, Escape, retorno al botón Ampliar y scroll restaurado. Confirmación a 320/390/1440: modal nativo, fondo inerte, foco inicial Cancelar; a 320 px Tab/Shift+Tab contienen foco y Escape restaura disparador/scroll. Los estados de login configurado, error con foco en correo y sin configurar pertenecen al shim, sin envío de credenciales reales.

Los siete patrones administrativos se abrieron a **320 × 844, 390 × 844 y 1440 × 1000**, sin overflow observado. Se revisaron listas vacías de ubicaciones/redes, seis categorías, nueve vehículos de semilla, año desconocido, mínimo y cuatro importes independientes. Búsqueda Alto → 1/9, borradores → sin coincidencias y Limpiar → 9/9; alta vacía → tres errores y foco en `vehicle-name`. Un registro temporal de categoría permitió guardar/editar/descartar/eliminar solo en memoria, con feedback y confirmación; se eliminó al terminar sin modificar los nueve vehículos. El modal para cambio local de registro conserva con Escape y descarta al confirmar. Anclas del editor/negocio usan ruta actual más fragmento; acciones y métricas móviles revisadas.

**Guard saliente verificado a 390 px:** nuevo vehículo con texto «Control navegación» → Volver abre `alertdialog`; Seguir editando conserva URL/campo; ancla Tarifas conserva el valor sin modal; Volver → Descartar navega a `/admin` con nueve unidades. Navegación limpia → `/admin` sin modal. La [captura del diálogo](../artifacts/ui-ux/after/admin-navigation-dialog-390.jpg) fue inspeccionada. `unsaved-changes.js` captura enlaces HTTP elegibles de la shell, excluye modificadores/`_blank`/descargas/fragmento local y limpia listeners/referencias al disponer. C# ordena eventos, decide dirty/no-dirty y muestra confirmación o navega limpio; no hay negocio en JS. `NavigationLock` y `data-enhance-nav="false"` conservan el fallback cerrar/recargar, cuyo **beforeunload nativo no fue observable por CUA** y no se acredita.

El alias público `/ubicaciones` se abrió directamente a **1440 × 1000**: título «Contacto y ubicaciones · L Rent A Car», H1 y secciones de contacto/ubicaciones con vacíos honestos, `clientWidth = scrollWidth = 1440`. A 320/390 su cobertura procede del componente Contact compartido, sin afirmar una visita directa adicional.

Compilación **final** desde la raíz: `dotnet build LRentACar.slnx -c Release --no-restore -p:UseSharedCompilation=false -m:1 -nodeReuse:false`. Ejecutó `BuildTailwind` real: **0 errores/0 advertencias en 10.73 s**, incluyendo `unsaved-changes.js` y C# del guard, más sombras `shadow-header`/`shadow-popover`/`shadow-dialog` normalizadas. Host 0/0 en 8.82 s, reiniciado. No se crearon archivos de pruebas ni se ejecutó el inicializador productivo para verificar UI.

Rendimiento revisado por análisis de recursos, carga diferida/prioridad y dependencias. Solo la primera foto de `/vehiculos` usa carga eager/prioridad alta; en inicio la prioridad alta se reserva al hero y las demás fotos son lazy. **No se midieron Core Web Vitals:** la medición CDP quedó bloqueada y la sesión CUA de root se reinició. No se inventan LCP/CLS/INP, transferencia HTTP ni resultados de caché.

| Recurso implementado | Bytes locales actuales | Límite de la medición |
| --- | ---: | --- |
| `wwwroot/css/site.css` | 88 882 | CSS generado; no transferencia HTTP comprimida. |
| `PublicSans-Variable.ttf` | 103 316 | Archivo actual local con licencia oficial OFL; no todas las fuentes combinadas. |
| `js/confirmation-dialog.js` | 2 821 | Interop DOM de confirmación. |
| `js/ui-accessibility.js` | 700 | Interop DOM de foco. |
| `js/unsaved-changes.js` | 1 565 | Archivo verificado después de su implementación; interop DOM, decisión de cambios en C#. |

La textura implementada usa punto de 1 px y el texto mínimo de tarjeta 12 px; los valores conceptuales iniciales eran 0.7/13 px. Se registra la adaptación actual sin alterar el concepto histórico. La [captura final 1440](../artifacts/ui-ux/after/catalog-final-1440.jpg), inspeccionada con `view_image`, incluye cabecera, toolbar, rango y la primera fila de tres unidades completas.

## Revisión 2 — feedback y requisitos vigentes

El usuario rechazó la dirección inicial porque parecía más antigua y mantenía un estándar demasiado similar al actual. Pidió una transformación visual más moderna, bonita y atractiva. La auditoría y las evidencias v1 se conservan; sus composiciones no son guía aprobada para implementar.

- **Conservar el hero actual:** vehículo rojo individual y fondo degradado, según `Home.razor` y `wwwroot/images/hero-car.png`. Esta composición se conserva exactamente en la dirección v2 aprobada; no rehabilita la propuesta v1.
- **Replantear tarjetas y texturas:** imágenes auténticas con mayor presencia, jerarquía de contenido y acciones más atractiva, profundidad y texturas sutiles sin perjudicar legibilidad ni rendimiento. No basta con recolorear la estructura anterior.
- **Rango de precio web:** barra compartida con dos controles, mínimo y máximo, valores legibles, teclado/foco/táctil y alternativa de valores exactos. Preservar los parámetros `min`/`max`, validación y contexto de moneda/modalidad; no convertir monedas ni inventar límites comerciales.
- **Estado del trabajo:** v2 pública desktop/móvil generada realmente en Stitch y aprobada; ocho familias adicionales guiaron el alcance restante. El estado inicial al aprobar era 0/15; **actualmente las 15 rutas están implementadas**, con evidencia de aplicación aislada y límites por ruta en la matriz.

### Propuestas v2 generadas y revisadas localmente

| Pantalla | ID de Stitch | HTML / captura de revisión |
| --- | --- | --- |
| Inicio y catálogo desktop v2 | `6044d9b9c25843bfb2e8ca52ef33bb25` | [HTML](../.stitch/designs/home-v2-desktop-review.html) · [JPEG](../.stitch/designs/home-v2-desktop-review.jpg) |
| Inicio y catálogo móvil v2 | `d5d6132d89fb41108db0143b04fc6a77` | [HTML](../.stitch/designs/home-v2-mobile-review.html) · [JPEG](../.stitch/designs/home-v2-mobile-review.jpg) |

### Familias administrativas v2 con el sistema aprobado

| Familia / rutas | Pantalla Stitch | HTML / captura |
| --- | --- | --- |
| Flota A02 | `96588b05d8c24f35a7fcc936f02a8f2e` | [HTML](../.stitch/designs/admin-v2-fleet.html) · [PNG](../.stitch/designs/admin-v2-fleet.png) |
| Editor A03–A04, móvil | `00ec2a42631146d9bd9fa51be8c5afc6` | [HTML](../.stitch/designs/admin-v2-vehicle.html) · [PNG](../.stitch/designs/admin-v2-vehicle.png) |
| Negocio A05 | `92f1d0e545f24210a7e03aae59660ed0` | [HTML](../.stitch/designs/admin-v2-business.html) · [PNG](../.stitch/designs/admin-v2-business.png) |
| Lista/editor A06–A08 | `07b2c6ab20584b70b6234174bdb15786` | [HTML](../.stitch/designs/admin-v2-records.html) · [PNG](../.stitch/designs/admin-v2-records.png) |

Las cuatro generaciones reales usaron `assets/5541116542023207994`. Se exportaron HTML/PNG y se inspeccionaron como referencias visuales, sin atribuir esa inspección a una ejecución Blazor. La última usa categorías como caso representativo de la familia CRUD; redes/ubicaciones conservan sus campos. Se aprovechan shell clara, placa de logotipo carbón, selección amarilla, filas compactas y formularios agrupados, descartando placeholders/avatares/fechas ficticias y anotaciones técnicas del concepto. `.stitch/admin-v2-*-result.json`, `*-screen.json` y `*-feedback.md` conservan procedencia y sugerencias. Implementación y guardados autenticados requieren evidencia propia.

### Familias secundarias con el sistema aprobado

| Familia / rutas | Pantalla Stitch | HTML / captura |
| --- | --- | --- |
| Ficha P03 | `f317a9d658914d9c8d5dbb296a731f3e` | [HTML](../.stitch/designs/secondary-detail.html) · [PNG](../.stitch/designs/secondary-detail.png) |
| Contacto/ubicaciones P04–P05 | `928ec1c9da424eafaebeeb1c189258d7` | [HTML](../.stitch/designs/secondary-contact.html) · [PNG](../.stitch/designs/secondary-contact.png) |
| Acceso A01 | `aad8c7e80427457789e0943cc89309e5` | [HTML](../.stitch/designs/secondary-login.html) · [PNG](../.stitch/designs/secondary-login.png) |
| Error/404 P06–P07 y estados compartidos | `a9b1340b832e4090b09898ebe85057f3` | [HTML](../.stitch/designs/secondary-states.html) · [PNG](../.stitch/designs/secondary-states.png) |

Cuatro generaciones reales con el asset aprobado, resultados `.stitch/secondary-*-result.json`; PNG completos y feedback inspeccionados. La referencia de estados presenta 404/error, confirmación normal/ocupada y skeletons de ficha/contacto/lista/formulario. Se descartan sustituciones de logos/fotos de los conceptos; la implementación usa los recursos auténticos existentes. Son referencias de composición, sin acreditar runtime, autenticación, escritura ni datos reales.

### Evidencias del prototipo público aprobado

Los originales de Stitch y sus resultados `.stitch/home-v2-desktop-result.json` / `.stitch/home-v2-mobile-result.json` se conservan como procedencia, incluidas sustituciones de fotografías generadas que **no se aceptan como flota real**. Las revisiones locales mantienen la composición generada y restauran el hero actual con `assets/logo.png`, `assets/hero-car.png` y Barlow local; sus fotografías de catálogo son auténticas. Ambas correcciones se sincronizaron correctamente mediante MCP `update_screen`: `.stitch/home-v2-desktop-review-synced.json` y `.stitch/home-v2-mobile-review-synced.json`. El HTML enviado incrusta hero, logotipo, fuentes locales y JavaScript del artefacto, sin credenciales.

La propuesta usa nombres de tarjetas en Public Sans de 20 px y caja normal, precio activo de 22 px, mínimo de 13 px y totales de 12 px; radios de 16 px para tarjeta y 8 px para controles, más textura CSS discreta de opacidad 0.055, punto de 0.7 px y cadencia de 20 px. Se permite recortar por CSS la zona del auto de una imagen original sin modificar el archivo, solo después de verificar cada unidad completa. En Alto, Swift y Baleno se comprobaron regiones aproximadas x = 38–100 %, y = 30–100 %, con tres tarjetas desktop y dos móviles inspeccionadas con `view_image`. La futura galería debe seguir mostrando el afiche íntegro; no extrapolar el recorte a las demás unidades sin inspección.

Validación con navegador integrado: **1440 × 1000** desktop, **390 × 844** móvil y ausencia de desbordamiento horizontal a **320 y 768 px**. A 390 px el menú nativo `details` abre y cierra. Cero errores JavaScript en el último recorrido móvil, sin atribuir ese resultado al sistema completo. Los dos JPEG finales fueron inspeccionados con `view_image`; la revisión CUA concluyó y el viewport se restauró.

| Comprobación del prototipo | Resultado observado |
| --- | --- |
| Arrastre del rango desktop | Mínimo 35 → 41.77 y máximo 75 → 65.46, con controles independientes y zonas táctiles de 44 px. |
| Teclado | Ambos controles responden a ArrowRight/ArrowLeft; foco y manejo de punteros separados. |
| Buscar con rango | Tres ejemplos → un Baleno. |
| Valores exactos | 40–40 → únicamente Swift, tras corregir sincronización de blur/envío del prototipo. |
| `Sin límite` / `Limpiar` | Restauran estado sin límites. En la implementación futura no excluir tarifas null mediante límites numéricos artificiales. |
| NIO/hora | Límites 53.47–114.63 obtenidos de los nueve precios de la semilla, sin conversión. Alto: C$53.47/hora, 72 horas de mínimo y totales C$3,849.84 / US$105.12 según tarifas independientes. |

El prototipo tiene **tres ejemplos desktop y dos móviles**, sin conexión a base de datos, reservas ni escrituras. Su JavaScript solo demuestra el artefacto; la implementación usa C# y las Razor reales. Estas comprobaciones históricas no acreditan por sí mismas implementación Blazor, regresión de servicios ni WCAG completa; la evidencia actual está en la sección de implementación y la matriz.

## Arquitectura y recursos existentes

- Tres proyectos .NET 10: Core define dominio y contratos; Infrastructure implementa persistencia SQL Server/EF Core y S3; Web compone servicios y componentes Razor.
- Blazor Web App con SSR para contenido público y login; `InteractiveServer` acotado a filtros de rango, administración y galería. No se habilitó interactividad global.
- Tailwind CSS 4.3.5 según lockfile, entrada única `src/LRentACar.Web/Styles/tailwind.css`, escaneo de `Components` y `Presentation`. Node/npm solo compilan estilos. No hay React, Bootstrap, jQuery ni dependencias npm de producción.
- Tipografías locales Public Sans, Barlow y Barlow Condensed, con licencias; iconos SVG propios. Sin nueva biblioteca visual.
- Layout público `MainLayout`: header, navegación desktop/móvil, WhatsApp condicional y footer. Layout privado `AdminLayout`: sidebar desde `lg`, navegación móvil mediante `details`, acceso al catálogo y cierre de sesión.
- Primitivas actuales: botones, campos, chips de categoría, paneles, filas, estados vacíos, validación, confirmación, notificación, spinner y skeleton. No existen dashboard comercial independiente, tablas HTML complejas, paginación, tabs ni paneles laterales de edición.
- El baseline tenía cinco colores propios (`brand`, `ink`, `line`, `soft`, `muted`). La implementación añade superficie, colores semánticos, radios, elevación y fuente UI en la entrada Tailwind; decisiones vigentes en `DESIGN.md`.

## Inventario maestro de interfaces

Hay **15 patrones de ruta UI**: siete públicos y ocho de administración, incluido el login. Se implementan en 12 componentes de página; las rutas alias y nuevo/editar reutilizan componentes. Los paths de la tabla parten de `src/LRentACar.Web/Components/Pages/`.

| ID | Ruta | Componente | Propósito y estados que debe cubrir el diseño |
| --- | --- | --- | --- |
| P01 | `/` | `Home.razor` | Hero, categorías, filtros y flota; streaming/skeleton, filtros inválidos, catálogo vacío y sin coincidencias. |
| P02 | `/vehiculos` | `Home.razor` | Catálogo sin hero; búsqueda, categoría, moneda, modalidad, rango y orden; carga, error de rango, vacío y resultados. |
| P03 | `/vehiculos/{Slug}` | `VehicleDetails.razor` | Ficha, especificaciones, galería, cuatro tarifas según configuración, mínimo opcional y contacto; datos desconocidos, sin fotografía, carga/error/reintento del visor y vehículo inexistente/no publicado con 404. |
| P04 | `/contacto` | `Contact.razor` | Canales confirmados, horarios, redes, presentación y ubicaciones; carga y ausencia de cada dato/canal. No existe formulario de consultas operativo. |
| P05 | `/ubicaciones` | `Contact.razor` | Alias con el mismo contenido de contacto/ubicaciones; múltiples ubicaciones y datos faltantes. |
| P06 | `/error` | `Error.razor` | Error general y retorno al inicio. |
| P07 | `/not-found` | `NotFound.razor` | Página no encontrada, respuesta 404 cuando corresponde y retorno al catálogo. |
| A01 | `/admin/iniciar-sesion` | `AdminLogin.razor` | Acceso SSR con correo/contraseña; credenciales incorrectas y cuenta inicial aún sin configurar. Hereda layout público. |
| A02 | `/admin` | `Admin/Vehicles.razor` | Totales reales de flota/publicados/borradores, búsqueda y filtro de publicación, agregar/editar; skeleton, catálogo vacío, sin coincidencias y error de carga. |
| A03 | `/admin/vehiculos/nuevo` | `Admin/VehicleEditor.razor` | Alta como borrador, identidad, especificaciones opcionales, categoría, descripción, orden, slug, publicación, mínimo y tarifas; validación, guardado y cambios pendientes. Fotos después del primer guardado. |
| A04 | `/admin/vehiculos/{Id:guid}` | `Admin/VehicleEditor.razor` | Edición, carga múltiple S3, portada, textos alternativos, eliminación de fotos/vehículo y enlace público; skeleton, inexistente, guardando, subiendo, error, confirmaciones y cambios pendientes. |
| A05 | `/admin/negocio` | `Admin/Business.razor` | Identidad, descripción, canales, horarios, logotipo, monedas y modalidades; carga, guardado, upload inmediato, validación, error y cambios pendientes. |
| A06 | `/admin/ubicaciones` | `Admin/Locations.razor` | Lista/editor de nombre, dirección, mapa, teléfono y principal; nuevo/editar/eliminar, carga, vacío, validación y confirmación. |
| A07 | `/admin/redes` | `Admin/SocialLinks.razor` | Lista/editor de plataforma, URL y orden; nuevo/editar/eliminar, carga, vacío, validación y confirmación. |
| A08 | `/admin/categorias` | `Admin/Categories.razor` | Lista/editor de nombre, slug y orden; nuevo/editar/eliminar, carga, vacío, validación y confirmación; categoría en uso no eliminable. |

Superficies transversales incluidas: navegación pública y privada, footer, estado no autorizado de `Routes.razor`, error de Blazor, loader de navegación, modal de confirmación, notificaciones administrativas, advertencia de cambios sin guardar, skeletons, estados vacíos, filtros y visor fotográfico. `/health`, `/robots.txt`, `/auth/login` y `/auth/logout` son endpoints técnicos/de autenticación, no pantallas adicionales.

## Componentes y contratos que se deben preservar

| Área | Contratos existentes |
| --- | --- |
| Catálogo | GET y parámetros `search`, `category`, `currency`, `period`, `min`, `max`, `sort`; URLs compartibles y limpieza de filtros. `CatalogFilters`, `VehicleCard`, `TariffGroup` y servicios de Core. |
| Tarifas | Cuatro importes explícitos independientes; moneda/modalidad solo si está habilitada; valor ausente significa consultar tarifa, nunca cero. Desactivar opciones conserva importes. Al menos una moneda y una modalidad habilitadas. |
| Vehículos | Publicación representa visibilidad, no disponibilidad. Mantener desconocidos los datos no confirmados. Mínimo opcional por vehículo (`null` desactivado; 1–365 días cuando se informa); modalidad horaria conserva N × 24 horas y cálculo con tarifa almacenada. |
| Galería | Selección inicial `?photo=`, selección/zoom en C#, referencias de elementos, métodos de interop y módulo `vehicle-gallery.js`; diálogo nativo, Escape, retorno de foco, controles alternativos a gestos, carga/error/reintento. |
| Navegación SSR | IDs `contenido` y `navigation-loader-indicator`, `data-navigation-loader`, `data-permanent` y eventos `enhancednavigationstart`, `enhancednavigationend`, `enhancedload`. |
| Formularios privados | `FormName`, `EditContext`, validadores y mensajes, `OnValidSubmit`/`OnInvalidSubmit`, bindings y `@ref`; asociaciones externas `business-form` y `vehicle-form`; protección de cambios pendientes. |
| Acceso | POST `/auth/login`, nombres `email`/`password`, antiforgery, cookie y rate limit; POST `/auth/logout`. Mantener `[Authorize]`, servicios y límites actuales. |
| Archivos y guardado | S3 obligatorio, validación de contenido/formato/tamaño; fotografías después del primer guardado y upload bloqueado con cambios pendientes. Conservar diferencias entre guardado general, carga, portada y texto alternativo de guardado inmediato. |
| Contacto | Usar solo canales configurados. Abrir WhatsApp no envía ni confirma una reserva. No incorporar envíos simulados, políticas, precios, métricas, testimonios ni disponibilidad inventados. |

## Hallazgos estáticos de diseño, usabilidad y rendimiento

Referencias relativas a `src/LRentACar.Web/`. P1 indica mayor impacto operativo/accesible; P2 mejora relevante; P3 consistencia. Son hallazgos de código y oportunidades, no pruebas de comportamiento real ni una certificación WCAG.

| Prioridad | Archivo:línea | Hallazgo y tratamiento previsto |
| --- | --- | --- |
| P1 | `Components/Pages/Admin/Categories.razor:12,27,48`; `Locations.razor:12,29,55`; `SocialLinks.razor:12,27,48` | En móvil se muestra todo el listado antes del editor y Editar/Nuevo no lo enfoca ni desplaza. Diseñar acceso inmediato al formulario. |
| P1 | `Components/Pages/Admin/VehicleEditor.razor:29,193`; `Business.razor:17,51`; `Categories.razor:27`; `Locations.razor:31`; `SocialLinks.razor:27` | La validación no dirige el foco al primer campo inválido; errores pueden quedar fuera del viewport. Diseñar mensajes asociados y recuperación por teclado. |
| P2 | `Components/Shared/ConfirmationDialog.razor:3,11,46,53` | Modal con `aria-modal` y ciclo de teclado propio, sin fondo `inert` ni bloqueo de scroll del documento. Al borrar la fila, el disparador de retorno puede desaparecer. Revisar aislamiento, scroll y foco alternativo. |
| P2 | `Components/Pages/Admin/VehicleEditor.razor:15,32`; `Business.razor:11` | Acciones de guardado solo al principio de formularios móviles largos. Proponer acciones accesibles por contexto sin cubrir contenido ni foco. |
| P2 | `Components/Pages/Admin/VehicleEditor.razor:68,74,255`; `Business.razor:33,60` | Guardados inmediatos conviven con guardado general. Hacer visible qué operación se guardó y qué cambios siguen pendientes, conservando contratos. |
| P2 | `Components/Pages/Home.razor:34`; `Components/Shared/VehicleCard.razor:8` | En catálogo hay salto de `h1` a `h3` de tarjetas. Ajustar jerarquía semántica con una sección o nivel configurable. |
| P2 | `Components/Pages/Home.razor:94`; `Components/Shared/VehicleCard.razor:13` | Filtro usa una moneda mientras tarjetas presentan todas las habilitadas sin destacar la activa. Conservar ambas y aclarar la referencia del rango/orden. |
| P2 | `Components/Pages/VehicleDetails.razor:21` | Orden visual móvil de tarifas/acciones difiere del DOM. Alinear lectura, foco y secuencia para cotizar. |
| P2 | `Components/Shared/VehicleGallery.razor:4` | Sin fotografías no se representa un estado explícito. Diseñar placeholder sin fotografía ficticia. |
| P2 | `Components/Pages/Home.razor:52`; `Components/Shared/CatalogFilters.razor:7` | Error de rango aparece separado y sin asociación mediante `aria-describedby`/`aria-invalid` a precios. |
| P2 | `Components/Pages/Admin/Categories.razor:28`; `SocialLinks.razor:28`; `VehicleEditor.razor:38` | Revisar `name`, autocompletado y tipos apropiados de controles, conservando IDs y bindings. |
| P2 | `Components/Shared/VehicleCard.razor:4` | Todas las imágenes son lazy, incluso primera fila visible de catálogo. Determinar prioridad con medición real y evitar carga ansiosa indiscriminada. |
| P2 | `Styles/tailwind.css:5`; `Components/App.razor:9` | Seis TTF completos. Evaluar WOFF2 y subconjuntos con licencia y caracteres necesarios. |
| P2 | `Components/Layout/MainLayout.razor:7`; `Components/Pages/Home.razor:22` | Logo y hero PNG grandes para su representación; evaluar dimensiones/formatos adecuados sin alterar marca ni usar flota ficticia. |
| P3 | `Styles/tailwind.css:12,32,35,48,50,70`; `Components/Pages/Admin/AdminFeedback.razor:24` | Tokens incompletos y valores de color/semánticos dispersos. Centralizar superficie, semántica, tipografía, radios, elevación y movimiento. |
| P3 | `Components/Shared/LoadingSkeleton.razor:8`; `CatalogSkeleton.razor:7`; `Styles/tailwind.css:69` | Skeletons de tarjetas duplicados y radios diferentes. Reutilizar variante común. Las clases de validación de Blazor se generan en ejecución: no eliminarlas por no aparecer literalmente en Razor. |
| P3 | `Components/Pages/Contact.razor:7`; `VehicleDetails.razor:7` | Skeleton de catálogo no corresponde a la carga de contacto/ficha; usar contenido y anuncio contextualizados. |
| P3 | `Components/Pages/Contact.razor:18`; `Components/Routes.razor:4` | Contacto reutiliza `.admin-panel` y no autorizado es un párrafo aislado. Definir primitivas neutrales y estados coordinados. |

Fortalezas existentes a conservar: skip link, foco global visible, controles de 44–48 px, etiquetas asociadas, imágenes con dimensiones, números comparables con `tabular-nums`, fuentes locales con `font-display: swap`, `aria-live` para carga/notificaciones, movimiento reducido y animaciones breves por transform/opacity. La galería ya ofrece alternativas de teclado a sus gestos.

## Problemas funcionales preexistentes, fuera de cambios implícitos

Estos hallazgos se registran por separado. La auditoría no autoriza cambiar reglas, persistencia, contratos o comportamiento funcional. Presentar una corrección concreta si requiere ampliar el alcance acordado.

| Archivo:línea | Comportamiento actual a revisar |
| --- | --- |
| `Components/Pages/Admin/UnsavedChangesGuard.razor:22`; `Categories.razor:48`; `Locations.razor:55`; `SocialLinks.razor:48` | Editar/Nuevo/Cancelar cambia el modelo dentro de la misma ruta y reinicia `EditContext`; la protección de navegación no evita perder una edición al cambiar de registro. |
| `Components/Pages/Admin/Vehicles.razor:15,65`; `Business.razor:50`; `VehicleEditor.razor:143` | Un error de carga puede dejar `_vehicles` en null y mantener el skeleton junto al aviso; otros editores carecen de estado diseñado de carga fallida. Verificar y definir recuperación antes de cambiarla. |
| `Components/Pages/Admin/Vehicles.razor:24,57` | Filtros administrativos son estado local y se pierden al salir; no se anuncia el total filtrado. Conservarlos en URL supone un ajuste de comportamiento a valorar explícitamente. |
| `Components/Pages/VehicleDetails.razor:17` | Confirmado en el baseline: el título y el nombre accesible de la galería muestran literalmente `_vehicle.Name`. La llamada pasa `VehicleName="_vehicle.Name"` a un parámetro de texto. Se documenta sin cambiar código en esta etapa de aprobación artística. |

## Baseline de recursos y mediciones

Tamaños de archivos locales observados el 2 de diciembre; no son transferencia HTTP comprimida ni mediciones de Core Web Vitals.

| Recurso | Bytes |
| --- | ---: |
| `wwwroot/css/site.css` generado | 51 446 |
| Seis archivos TTF locales, total | 509 956 |
| Dos fuentes precargadas, total | 169 744 |
| `wwwroot/images/logo.png` | 667 613 |
| `wwwroot/images/hero-car.png` | 445 872 |
| `wwwroot/LRentACar.Web.lib.module.js` | 1 700 |
| `wwwroot/js/vehicle-gallery.js` | 7 787 |

El logo configurable puede provenir de S3: el tamaño local no implica que se descargue en todas las rutas. No se midieron todavía LCP, CLS, INP, transferencia, caché ni contraste efectivo. En la captura de consola del último recorrido de acceso se registraron 0 warnings y 0 errores; ese resultado está limitado a ese recorrido y no certifica el sistema completo. Registrar mediciones comparables antes/después sobre la misma versión, ruta, viewport y condiciones; no inferir rendimiento desde una compilación.

Sí se calculó contraste de tokens planos mediante luminancia relativa sRGB de WCAG: carbón/amarillo 13.96:1, texto secundario/blanco 7.14:1 y secundario/superficie suave 6.53:1; éxito/error/advertencia/información sobre blanco, respectivamente, 7.13:1, 6.47:1, 7.09:1 y 7.56:1. Pares exactos en `DESIGN.md`. El cálculo no incluye overlays, controles disabled ni estados renderizados y no certifica conformidad de la aplicación.

## Plan de ejecución por dependencias

| Fase | Resultado y condición de cierre | Estado |
| --- | --- | --- |
| 1. Auditoría e inventario | 15 rutas, componentes/contratos, hallazgos, baseline y capturas previas. | Código completo y baseline público/acceso registrado. Administración autenticada pendiente por falta de cuenta configurada. |
| 2. Propuestas en Stitch | Composiciones coordinadas públicas/privadas y estados, en desktop y móvil; registrar proyecto, pantallas y capturas reales. | V1 generada y rechazada. Dos revisiones públicas v2 aprobadas y ocho familias adicionales generadas/exportadas con el sistema aprobado, representando el inventario existente. Las referencias no acreditan todas las variantes responsive ni ejecución del producto. |
| 3. Identidad global | Presentar dirección artística concreta y obtener aprobación inicial del usuario. No implementar rediseño antes. | **Completada:** v2 aprobada por «me parece OK», 2026-12-02. V1 sigue rechazada. |
| 4. Sistema de diseño e instrucciones | Definir en Stitch; `DESIGN.md`, tokens y reglas permanentes de `AGENTS.md`, preservando `Agent.md`. | Sistema aprobado creado/listado, tokens/fuentes implementados y documentación reconciliada. Update rechazado registrado sin atribuirlo como aplicado. |
| 5. Layout y componentes | Navegación/header/footer; botones, campos, superficies, listas, mensajes, confirmaciones y carga con estados. | Implementados y revisados en host aislado, incluido guard DOM/C# de enlaces. Diálogo nativo cerrar/recargar no acreditado por límite de CUA. |
| 6. Todos los módulos | Implementar P01–P07 y A01–A08 con propuestas de Stitch, contratos preservados y comparación visual. | **15/15 rutas implementadas**; comprobaciones por ruta debajo, con identidad sintética y snapshot desconectado. |
| 7. Responsive | Completar experiencias móvil/tablet/desktop y matriz de 320/390/768/1440; tablas/listas, menús, formularios y overlays usables. | Catálogo 320/390/768/1440 y secundarias/administración 320/390/1440. No se declara matriz completa de todos los módulos a 768. |
| 8. Rendimiento y accesibilidad | Optimizar recursos con evidencia, teclado/foco/semántica/contraste, zoom y movimiento reducido. | Foco, errores, teclado, modal/galería y recursos locales revisados en recorridos indicados. No se midieron Core Web Vitals ni conformidad WCAG completa. |
| 9. Regresión | Estilos y .NET compilados; rutas, filtros, validaciones, modales, galerías y guardados comprobados en entorno adecuado. | Build final Release/host 0 errores/0 advertencias con Tailwind real; recorridos UI y guard saliente comprobados en snapshot. Sin SQL/auth/S3 reales. |
| 10. Revisión integral | Cero módulos omitidos; corregir inconsistencias, reunir evidencias y declarar impedimentos sin exagerar alcance. | Inventario completo implementado; comparación y evidencias de UI aislada documentadas, con límites explícitos de cobertura/servicios. |

Secuencia de ejecución con la identidad aprobada: cimientos compartidos → público (inicio/catálogo, ficha, contacto/ubicaciones, errores) → login → flota/editor → negocio → ubicaciones/redes/categorías → revisión transversal. Cada módulo debe registrar diseño, implementación, captura comparada y validación. No se requiere autorización individual por pantalla dentro de la identidad y alcance aprobados.

## Matriz de validación

**I = implementada; V = revisión UI en host aislado al tamaño indicado; P = sin cierre acreditado; C = mismo componente compartido, sin atribuir una navegación directa no registrada.** Los V no equivalen a prueba integral de todos los estados ni a servicios reales. Los resultados previos de `docs/verification.md`, baseline y conceptos se conservan como antecedentes separados.

| ID / ruta | Código | 320 px | 390 px | 768 px | 1440 px | Recorrido y límite |
| --- | --- | --- | --- | --- | --- | --- |
| P01 `/` | I | P | V | P | V | Hero actual, nueve fotos, UI Public Sans y comparación con Stitch. |
| P02 `/vehiculos` | I | V | V | V | V | GET/rango arrastre y teclado, escala 0–100, exactos 40–40, moneda/modalidad, error 80–20 y limpieza; sin SQL. |
| P03 `/vehiculos/{Slug}` | I | V | V | P | V | Ficha/tarifas/mínimos; galería 390 con zoom/Escape/foco/scroll. No afirma todas las fallas de red posibles. |
| P04 `/contacto` | I | V | V | P | V | Canales/ubicaciones vacíos o parciales del snapshot; sin mensajes reales. |
| P05 `/ubicaciones` | I | C | C | P | V | Visita directa 1440, título/contenido/vacíos y sin overflow; móvil por Contact compartido. |
| P06 `/error` | I | V | V | P | V | Pantalla renderizada y navegación de retorno; no se provocó un fallo productivo. |
| P07 `/not-found` | I | V | V | P | V | Estado 404/retorno; sin afirmar regresión de servidor productivo. |
| A01 `/admin/iniciar-sesion` | I | V | V | P | V | Configurado, error/foco en correo y sin configurar mediante shim; login real excluido. |
| A02 `/admin` | I | V | V | P | V | Nueve unidades, búsqueda/filtro/limpieza y menú; identidad sintética. |
| A03 `/admin/vehiculos/nuevo` | I | V | V | P | V | Formulario vacío, tres errores/foco, secciones y acciones; sin guardar vehículo de semilla. |
| A04 `/admin/vehiculos/{Id:guid}` | I | V | V | P | V | Edición, cuatro tarifas/mínimo y foto íntegra; anclas corregidas. Sin subidas S3 ni persistencia. |
| A05 `/admin/negocio` | I | V | V | P | V | Identidad/canales, moneda/modalidad, acciones y anclas; sin guardar datos reales. |
| A06 `/admin/ubicaciones` | I | V | V | P | V | Lista vacía y editor del snapshot; no se afirma persistencia. |
| A07 `/admin/redes` | I | V | V | P | V | Lista vacía y editor del snapshot; no se afirma persistencia. |
| A08 `/admin/categorias` | I | V | V | P | V | Alta/guardar/editar/descartar/delete de registro temporal solo en memoria; limpieza final. |

Confirmación transversal: V en 320/390/1440 para disposición; Tab/Shift+Tab, Escape, fondo inerte y retorno de foco comprobados a 320. Menú/feedback, modal local de cambio de registro y **guard saliente con conservar/descartar a 390** verificados. Beforeunload nativo cerrar/recargar no observado por CUA. Solo catálogo tiene V a 768; no hay auditoría integral de contraste, zoom al 200 % o lector de pantalla. No son resultados implícitos del build.

### Antes y después

| Área | Antes | Después de implementación |
| --- | --- | --- |
| Inicio | [1440](../artifacts/ui-ux/before/home-desktop-1440.jpg) · [390](../artifacts/ui-ux/before/home-mobile-390.jpg) | [1440](../artifacts/ui-ux/after/home-1440.jpg) · [390](../artifacts/ui-ux/after/home-390.jpg), inspeccionadas contra la propuesta aprobada. |
| Catálogo/filtros | [Móvil](../artifacts/ui-ux/before/catalog-filters-mobile-390.jpg) · [NIO/hora](../artifacts/ui-ux/before/catalog-nio-hour-mobile-390.jpg) | [Catálogo](../artifacts/ui-ux/after/catalog-1440.jpg) · [captura final 1440](../artifacts/ui-ux/after/catalog-final-1440.jpg), barra doble y precios comprobados en host. |
| Flota / Negocio | Baseline autenticado no disponible; no se fabrica comparación previa. | [Flota 1440](../artifacts/ui-ux/after/admin-fleet-1440.jpg) · [320](../artifacts/ui-ux/after/admin-fleet-320.jpg) · [Negocio 1440](../artifacts/ui-ux/after/admin-business-1440.jpg). |
| Administración móvil | Baseline autenticado no disponible. | [Flota](../artifacts/ui-ux/after/admin-fleet-390.jpg) · [Negocio](../artifacts/ui-ux/after/admin-business-390.jpg) · [editor](../artifacts/ui-ux/after/admin-vehicle-edit-390.jpg) · [tarifas](../artifacts/ui-ux/after/admin-vehicle-rates-390.jpg), 390 px. |
| CRUD | Baseline autenticado no disponible. | [Categorías 1440](../artifacts/ui-ux/after/admin-categories-1440.jpg) · [390](../artifacts/ui-ux/after/admin-categories-390.jpg) · [320](../artifacts/ui-ux/after/admin-categories-320.jpg), evidencia visual del host. |
| Ubicaciones / redes | Baseline autenticado no disponible. | [Ubicaciones 390](../artifacts/ui-ux/after/admin-locations-390.jpg) · [Redes 390](../artifacts/ui-ux/after/admin-social-390.jpg). |
| Editor / cambios locales pendientes | Baseline autenticado no disponible. | [Editor 1440](../artifacts/ui-ux/after/admin-vehicle-edit-1440.jpg) · [modal local 320](../artifacts/ui-ux/after/admin-unsaved-dialog-320.jpg); esta captura no acredita el diálogo nativo beforeunload. |
| Navegación administrativa con cambios | Baseline autenticado no disponible. | [Confirmación saliente 390](../artifacts/ui-ux/after/admin-navigation-dialog-390.jpg), cancelar conserva valor/URL y descartar navega a flota. |
| Ficha/contacto/acceso | Once capturas previas incluyen estas familias, listadas abajo. | Recorridos de navegador reportados en la matriz; no se atribuyen capturas finales que no estén guardadas. |

### Baseline observado en la aplicación existente

La revisión utilizó la instancia local **ya existente**, sin reiniciarla, crear otro servidor ni ejecutar escrituras de base de datos. No se afirma que esa instancia corresponda a una compilación nueva de esta modernización. No se enviaron mensajes reales.

| Ruta / recorrido | Resoluciones comprobadas | Resultado limitado al recorrido |
| --- | --- | --- |
| `/` | 1440 × 1000 y 390 × 844 | Inicio y catálogo previo capturados. |
| `/vehiculos` | 390 px y 320 px | Filtros expandidos en móvil; a 320 px, sin desbordamiento horizontal del documento. |
| `/vehiculos`, cambio a NIO/hora | 390 px | Envío GET conserva moneda y período en URL; la duración mínima se expresa como 72 horas para el vehículo con tres días configurados. |
| Ficha de Suzuki Alto | 390 px | Galería abre; Escape cierra y devuelve foco. Se detectó el nombre literal `_vehicle.Name`, registrado arriba. |
| `/contacto` | 390 y 1440 px | Estado sin canales ni ubicaciones configurados confirmado. No se inventaron datos para completar la pantalla. |
| `/admin` → login | 320, 390 y 1440 px | Redirección a inicio de sesión y estado de cuenta pendiente de configurar confirmado actualmente. No hubo recorrido autenticado. |

Once JPEG de antes, en `artifacts/ui-ux/before/`:

- [Inicio desktop](../artifacts/ui-ux/before/home-desktop-1440.jpg) y [móvil](../artifacts/ui-ux/before/home-mobile-390.jpg).
- [Filtros expandidos](../artifacts/ui-ux/before/catalog-filters-mobile-390.jpg), [NIO/hora](../artifacts/ui-ux/before/catalog-nio-hour-mobile-390.jpg) y [catálogo a 320 px](../artifacts/ui-ux/before/catalog-mobile-320.jpg).
- [Ficha](../artifacts/ui-ux/before/vehicle-mobile-390.jpg) y [galería](../artifacts/ui-ux/before/gallery-mobile-390.jpg).
- [Contacto desktop](../artifacts/ui-ux/before/contact-desktop-1440.jpg) y [móvil](../artifacts/ui-ux/before/contact-mobile-390.jpg).
- [Acceso sin configurar desktop](../artifacts/ui-ux/before/login-unconfigured-desktop-1440.jpg) y [móvil](../artifacts/ui-ux/before/login-unconfigured-mobile-390.jpg).

Las demás combinaciones de rutas/estados y 768 px no se declaran recorridas en este baseline. Tampoco se validaron guardados administrativos, cargas/eliminaciones S3 ni regresión de datos.

### Propuestas representativas v1 de Google Stitch — evidencia histórica superada

Proyecto `10043224681305327462`; sistema `assets/11668582640384985656`. Las pantallas siguientes son **conceptos de composición de la dirección v1 rechazada**, no referencias aprobadas para implementar, la aplicación Blazor ni operaciones de backend. Sus IDs y archivos se conservan sin alterar la evidencia histórica:

| Propuesta | Screen ID | HTML de revisión / captura |
| --- | --- | --- |
| Inicio/catálogo desktop refinado | `294223ed13f54cd1afc618de4b7a9372` | [HTML](../.stitch/designs/home-desktop-review.html) · [JPEG](../.stitch/designs/home-desktop-review.jpg) |
| Flota administrativa desktop | `c2d35818bfc74b3a919eaf8676637a50` | [HTML](../.stitch/designs/admin-desktop-review.html) · [JPEG](../.stitch/designs/admin-desktop-review.jpg) |
| Inicio/catálogo móvil | `ce26eaca01264ff98c0cbcfef87d4cd6` | [HTML](../.stitch/designs/home-mobile-review.html) · [JPEG](../.stitch/designs/home-mobile-review.jpg) |
| Editor de vehículo móvil | `ac8422e5deb14b66805ad09db90cefdd` | [HTML](../.stitch/designs/admin-mobile-review.html) · [JPEG](../.stitch/designs/admin-mobile-review.jpg) |

Stitch sustituyó inicialmente logotipo/fotografías por placeholders y después imágenes sintéticas. Se conservaron sus originales en `.stitch/designs/` y se prepararon los cuatro `*-review.html`, preservando composición pero usando referencias públicas auténticas de L Rent A Car: **14 elementos de imagen** entre los cuatro documentos, sin convertir recursos generados en flota real. Se retiraron o delimitaron las simulaciones incompletas de filtros, las restricciones de zoom y avatares inexistentes. Los mensajes de guardado/validación y recuentos de muestra se identificaron como ejemplos, sin backend. El [registro de correcciones](../.stitch/designs/review-corrections.md) detalla las diferencias.

Revisión en navegador integrado: dos propuestas desktop a **1440 × 1000** y dos móviles a **390 × 844**. No hubo desbordamiento horizontal, cargaron las imágenes originales y las familias calculadas fueron Barlow Condensed/Public Sans. En el editor móvil se confirmó viewport `width=device-width`, zoom permitido y las dos imágenes cargadas. Capturas de viewport y página completa inspeccionadas con `view_image`; CUA terminada y viewport restaurado. Los raster originales de Stitch, de aproximadamente 2560 px desktop y 780 px móvil, no equivalen a anchos CSS 1:1 y no deben compararse como tales.

Los cuatro HTML corregidos y sus PNG se sincronizaron correctamente mediante MCP `update_screen` a los IDs anteriores. Esta etapa histórica v1 no obtuvo aprobación artística ni acredita implementación, formularios privados o WCAG completa. Las propuestas vigentes posteriores de ficha, contacto, login, errores y administración figuran en las tablas v2 de este registro.

## Entorno, límites y comandos

- Versiones comprobadas: SDK local `.tools/dotnet` 10.0.404, Node 24.0.1 y npm 11.3.0. No se ejecutó build como parte de esta edición documental.
- `Program.cs:52-54` llama al inicializador en cada arranque. `Infrastructure/Persistence/DatabaseInitializer.cs:17,44` ejecuta migraciones y `SaveChangesAsync`. Arrancar la aplicación completa no es una operación puramente de lectura: verificar entorno/destino antes de realizarlo, sin modificar ese mecanismo dentro del rediseño.
- `docs/verification.md:196,203` contiene antecedentes de ejecución. Esta revisión evitó un nuevo arranque y aprovechó la instancia existente; el navegador confirmó actualmente la cuenta pendiente de configurar. No se realizó consulta nueva a SQL ni se crearon credenciales. No declarar validación autenticada sin acceso real.
- Las herramientas MCP nativas no dispusieron de autenticación; el protocolo oficial funcionó mediante helper local y credencial solo de entorno de proceso. `create`, `list`, generación con el asset y cuatro `update_screen` funcionaron. Dos `update_design_system` devolvieron `InvalidArgument`; se registra la limitación sin repetir intentos innecesarios ni afirmar que esa actualización se aplicó.
- Producción, Docker, cambios de base, reglas de negocio e integraciones no forman parte de la aprobación artística. No enviar formularios ni mensajes reales durante las verificaciones.

```text
# Desde src/LRentACar.Web
npm ci
npm run build:css
npm run dev:css

# Desde raíz: compilar sin iniciar el servidor
.tools/dotnet/dotnet.exe build LRentACar.slnx --configuration Release

# Arranque documentado, sujeto a comprobar el inicializador y el entorno
.tools/dotnet/dotnet.exe run --project src/LRentACar.Web --launch-profile http
```

El proyecto Web compila Tailwind antes del build y lo incorpora al publish (`LRentACar.Web.csproj:15-19`); no editar `site.css` generado. Docker compila estilos en su etapa Node y publica .NET con `SkipTailwindBuild=true`. No se afirma que imagen, contenedor o despliegue hayan sido validados en este trabajo.

## Registro de progreso y evidencias

| Fecha | Trabajo registrado | Resultado / pendiente |
| --- | --- | --- |
| 2026-12-02 | Lectura de solicitud, `Agent.md`, `app.md` e instrucciones adicionales. | Alcance y restricciones identificados; cambios previos preservados. |
| 2026-12-02 | Auditorías estáticas paralelas de público, administración y fundamentos. | Inventario de 15 rutas y hallazgos integrados en este registro. |
| 2026-12-02 | Consulta de Web Interface Guidelines. | Fuente oficial recuperada; aplicar de nuevo cuando se revise implementación modificada. |
| 2026-12-02 | Google Stitch mediante protocolo MCP oficial. | Sistema creado/listado, cuatro pantallas generadas con dirección coordinada; herramientas nativas sin autenticación y dos actualizaciones de sistema rechazadas por argumento inválido. |
| 2026-12-02 | Baseline de navegador sobre instancia local existente. | Inicio, catálogo/filtros NIO/hora, 320 px, ficha/galería, contacto y acceso sin configurar; once JPEG. Nombre literal de galería documentado, sin cambios de código. |
| 2026-12-02 | Corrección de recursos y límites de cuatro conceptos. | Originales preservados; logo/fotos auténticos, sin simulación de backend; cuatro HTML y PNG de revisión sincronizados con MCP `update_screen`. |
| 2026-12-02 | Revisión visual de cuatro propuestas. | Desktop 1440 × 1000 y móvil 390 × 844, imágenes cargadas, fuentes calculadas correctas, sin overflow; capturas inspeccionadas y viewport restaurado. |
| 2026-12-02 | Contraste de tokens planos. | Siete pares calculados con luminancia sRGB; no equivale a contraste medido de estados renderizados ni conformidad WCAG. |
| 2026-12-02 | Documentación del sistema y reglas permanentes. | `DESIGN.md` propuesto; `AGENTS.md` y referencia desde `Agent.md` preparados. No se implementaron tokens ni pantallas. |
| 2026-12-02 | Feedback del usuario sobre la primera dirección. | «Asfalto y luz» rechazada por parecer antigua y poco transformadora. Mantener hero rojo/degradado actual; replantear tarjetas/texturas y filtro de rango doble. V1 se conserva como evidencia, no guía aprobada. |
| 2026-12-02 | Nueva iteración pública generada en Stitch. | Desktop `6044d9b9c25843bfb2e8ca52ef33bb25` y móvil `d5d6132d89fb41108db0143b04fc6a77`; originales preservados, hero actual y recursos auténticos restaurados en las revisiones locales. |
| 2026-12-02 | Revisión visual e interacción de v2 local. | IAB 1440 × 1000 / 390 × 844, más 320/768 px sin overflow; menú móvil abre/cierra, fotografías y recortes individuales inspeccionados. Rango por arrastre/teclado, exactos 40–40, Buscar, limpieza y NIO/hora comprobados solo en el prototipo. JPEG finales inspeccionados; CUA finalizada y viewport restaurado. |
| 2026-12-02 | Sincronización de las correcciones v2 con Stitch. | Dos `update_screen` correctos, con HTML que incrusta recursos locales y JavaScript de demostración sin credenciales, más PNG finales. Respuestas conservadas en los dos archivos `home-v2-*-review-synced.json`. |
| 2026-12-02 | Aprobación artística inicial v2. | El usuario responde **«me parece OK»**: dirección Showroom v2 aprobada; continuar implementación integral de las pantallas existentes sin autorización individual. V1 sigue rechazada. |
| 2026-12-02 | Sistema aprobado nuevo en Stitch. | `assets/5541116542023207994`, «L Rent A Car · Showroom · Aprobado», creado y confirmado en listado. Brief con hero exacto, fotos auténticas, tokens, tarjetas/textura y rango doble. Un único update posterior devolvió argumento inválido; creación y listado se conservan como evidencia, sin atribuir update aplicado. |
| 2026-12-02 | Cuatro familias administrativas v2. | Flota `96588b05d8c24f35a7fcc936f02a8f2e`, editor móvil `00ec2a42631146d9bd9fa51be8c5afc6`, Negocio `92f1d0e545f24210a7e03aae59660ed0`, CRUD `07b2c6ab20584b70b6234174bdb15786`, generadas/exportadas con el sistema aprobado e inspeccionadas como composiciones; no equivalen a recorrido autenticado ni guardados reales. |
| 2026-12-02 | Cuatro familias secundarias v2. | Ficha `f317a9d658914d9c8d5dbb296a731f3e`, contacto `928ec1c9da424eafaebeeb1c189258d7`, login `aad8c7e80427457789e0943cc89309e5`, estados `a9b1340b832e4090b09898ebe85057f3`, generadas/exportadas con el sistema aprobado; PNG y feedback inspeccionados. Recursos sintéticos descartados, sin atribuir recorrido del producto. |
| 2026-12-02 | Implementación P01–P07 / A01–A08. | **15/15 rutas implementadas** con Razor y componentes existentes; tokens centralizados e imports de composición, Public Sans local con licencia oficial. El 0/15 anterior describe únicamente el momento de aprobación. |
| 2026-12-02 | Compilación y recursos. | Build productivo Release con 0 errores/0 advertencias y Tailwind compilado durante implementación; cierre de los últimos ajustes CSS todavía en curso al registrar esta entrada. |
| 2026-12-02 | Navegador de la implementación, host aislado. | Inicio/catálogo 1440/390 y secundarias 320/390/1440; rango/GET/validación, galería/confirmación nativas y foco/Escape/scroll. Capturas reales y límites en matriz; no SQL/AWS/auth real. |
| 2026-12-02 | Fotografías y comparación con dirección aprobada. | Nueve recortes inspeccionados individualmente contra afiches; opt-in por slug/host/filename, reemplazos completos. Inicio desktop/móvil contrastado en hero, layout, rango, tipografía y tarjetas/textura. |
| 2026-12-02 | QA administrativa aislada. | Siete patrones a 320/390/1440 sin overflow; búsqueda, validación/foco y CRUD temporal en memoria, modal local dirty y anclas comprobados. Sin guardar vehículos/configuración de semilla ni operaciones reales S3/BD. |
| 2026-12-02 | Build final de solución y host. | Release con BuildTailwind real, 0 errores/0 advertencias en 10.73 s; guard DOM/C# de enlaces y sombras normalizadas incluidos. Host 0/0 en 8.82 s y reiniciado; disco resuelto. |
| 2026-12-02 | QA final del guard saliente. | Volver abre alertdialog, Seguir editando conserva URL/campo, ancla Tarifas no abre modal ni pierde valor, Descartar llega a `/admin` con nueve unidades. Captura 390 inspeccionada. Beforeunload nativo cerrar/recargar no acreditado por CUA; fallback se conserva. |
| 2026-12-02 | Cierre de UI y alias público. | `/ubicaciones` visitado directamente a 1440 sin overflow y con contenido correcto; móvil por componente compartido. Guard limpio navega sin modal; última fuente incluida en build final 0/0. Viewports restaurados, pestañas cerradas y CUA concluida. |
| No acreditado | Servicios reales y mediciones integrales. | Login/seguridad/persistencia/S3/Docker/producción, todos los módulos a 768 px, Core Web Vitals y WCAG completa. CDP bloqueado/CUA reiniciado impidieron métricas; solo análisis estático de carga/payload/dependencias. |

Fuentes: código del repositorio; `Agent.md`; `app.md`; `README.md`; `docs/verification.md` como antecedentes; [Web Interface Guidelines oficiales](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md), consultadas el **2 de diciembre de 2026**. Los documentos previos no sustituyen evidencia nueva de ejecución.
