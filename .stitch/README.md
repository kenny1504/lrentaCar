# Propuestas visuales de L Rent A Car

Estado: **implementación local validada de la revisión 2**, aprobada por «me parece OK» el **2 de diciembre de 2026, America/Managua**. **15/15 rutas implementadas**, build final 0 errores/0 advertencias y UI aislada revisada, incluido guard de enlaces. Sin cambios de fuente posteriores. Los artefactos de esta carpeta son referencias de diseño; la evidencia de aplicación está separada. La primera dirección sigue rechazada.

Proyecto privado: [L Rent A Car · Modernización UI/UX · Propuesta](https://stitch.withgoogle.com/projects/10043224681305327462). Sistema aprobado: `assets/5541116542023207994`, «L Rent A Car · Showroom · Aprobado». El sistema v1 `assets/11668582640384985656` queda como historia no aprobada. El registro de recursos está en `metadata.json`; las decisiones vigentes, en [DESIGN.md](../DESIGN.md).

## Implementación y evidencia actual

El sistema centraliza tokens e imports catalog/admin/secondary en la entrada Tailwind, sirve Public Sans local con licencia OFL y conserva el hero rojo/degradado. **Build final Release 0 errores/0 advertencias en 10.73 s**, con BuildTailwind real, guard DOM/C# de enlaces y sombras normalizadas; host 0/0 en 8.82 s, reiniciado e incidencias de disco resueltas. Evidencia en [la matriz maestra](../docs/ui-ux-modernization.md).

La UI real se revisa en `127.0.0.1:5203`: host temporal que enlaza Razor/Presentation, estáticos compilados y semilla de nueve vehículos con identidad sintética y CRUD solo en memoria. Sin `Program` productivo, inicializador, SQL, AWS ni endpoints de autenticación. Login real, seguridad, persistencia, S3, Docker y producción no están acreditados por esta revisión.

Tras la QA se detuvo el host y descartó el snapshot; la instancia habitual 5100 no se reinició.

Capturas reales [inicio 1440](../artifacts/ui-ux/after/home-1440.jpg), [390](../artifacts/ui-ux/after/home-390.jpg) y [catálogo](../artifacts/ui-ux/after/catalog-1440.jpg), inspeccionadas contra Stitch. Las [nueve fotos recortadas](../artifacts/ui-ux/after/crop-review.jpg) se comprobaron individualmente; opt-in por slug/host/filename y galería íntegra. Capturas administrativas y tamaños/estados exactos figuran en el registro maestro, sin confundir la exportación de Stitch con una pantalla funcional.

Catálogo comprobado a 320/390/768/1440; secundarias y siete patrones admin a 320/390/1440. CRUD temporal, foco/errores, modal local dirty, anclas y guard de enlaces (conservar/descartar/navegar limpio a 390) revisados solo en memoria. [Captura del guard](../artifacts/ui-ux/after/admin-navigation-dialog-390.jpg); beforeunload nativo cerrar/recargar no observado por CUA. `/ubicaciones` visitado directamente a 1440, móvil por componente Contact compartido. Core Web Vitals no medidos; carga/dependencias revisadas estáticamente. Adaptación actual: mínimo 12 px/textura 1 px, frente a 13/0.7 del concepto; [captura final del catálogo](../artifacts/ui-ux/after/catalog-final-1440.jpg).

## Revisión 2 aprobada para implementar

- [Inicio y catálogo desktop](designs/home-v2-desktop-review.html) · [Captura completa](designs/home-v2-desktop-review.jpg) · [Catálogo y rango](designs/home-v2-desktop-catalog.jpg).
- [Inicio y catálogo móvil](designs/home-v2-mobile-review.html) · [Captura completa](designs/home-v2-mobile-review.jpg) · [Catálogo y rango](designs/home-v2-mobile-catalog.jpg).

La revisión conserva la cabecera y el hero actuales con el vehículo rojo, el degradado radial y sus fuentes locales. Replantea tarjetas, textura, filtros y una barra con dos extremos para el precio. El prototipo permite arrastre, teclado, importes exactos y filtrado local de tres ejemplos desktop/dos móviles. Cambiar moneda o modalidad utiliza sus importes explícitos de la semilla; no calcula conversiones. Estos ejemplos no indican disponibilidad real.

El prototipo inicial usa recortes CSS no destructivos de Alto, Swift y Baleno, revisados individualmente. La implementación amplió la revisión individual a los nueve originales, documentada arriba; no aplica el recorte a nuevas fotografías ni reemplazos. Se conserva cada afiche original y la galería completa.

Ambas revisiones se generaron con `edit_screens` y se sincronizaron mediante `update_screen` con sus capturas revisadas. Las imágenes locales, fuentes y script de demostración se incluyen dentro del HTML enviado a Stitch para evitar referencias relativas rotas. No se envían credenciales dentro del contenido. `Build-Revision2.py` prepara los conceptos a partir de las exportaciones originales; `showroom-range-v2.js` solo controla la demostración, no sustituye la lógica C# de la aplicación.

Para abrir el prototipo aprobado con el servidor indicado más abajo, visitar `http://localhost:5201/home-v2-desktop-review.html`.

## Módulos administrativos v2

Generados con el sistema aprobado `assets/5541116542023207994` y exportados como referencia para Blazor:

| Familia | ID de pantalla | Referencia |
| --- | --- | --- |
| Flota | `96588b05d8c24f35a7fcc936f02a8f2e` | [HTML](designs/admin-v2-fleet.html) · [PNG](designs/admin-v2-fleet.png) |
| Editor móvil | `00ec2a42631146d9bd9fa51be8c5afc6` | [HTML](designs/admin-v2-vehicle.html) · [PNG](designs/admin-v2-vehicle.png) |
| Negocio | `92f1d0e545f24210a7e03aae59660ed0` | [HTML](designs/admin-v2-business.html) · [PNG](designs/admin-v2-business.png) |
| CRUD lista/editor | `07b2c6ab20584b70b6234174bdb15786` | [HTML](designs/admin-v2-records.html) · [PNG](designs/admin-v2-records.png) |

HTML/PNG inspeccionados como composición, sin declarar ejecución de formularios Blazor. La familia CRUD usa categorías como caso; redes y ubicaciones conservan sus campos propios. Se descartan datos ficticios, avatares, placeholders y anotaciones técnicas de las exportaciones. Los resultados `admin-v2-*-result.json` y los `designs/*-screen.json`/`*-feedback.md` registran procedencia; las sugerencias de la herramienta requieren revisión.

## Módulos secundarios v2

| Familia | ID de pantalla | Referencia |
| --- | --- | --- |
| Ficha de vehículo | `f317a9d658914d9c8d5dbb296a731f3e` | [HTML](designs/secondary-detail.html) · [PNG](designs/secondary-detail.png) |
| Contacto/ubicaciones | `928ec1c9da424eafaebeeb1c189258d7` | [HTML](designs/secondary-contact.html) · [PNG](designs/secondary-contact.png) |
| Acceso | `aad8c7e80427457789e0943cc89309e5` | [HTML](designs/secondary-login.html) · [PNG](designs/secondary-login.png) |
| Error/404, confirmación/carga | `a9b1340b832e4090b09898ebe85057f3` | [HTML](designs/secondary-states.html) · [PNG](designs/secondary-states.png) |

Las cuatro generaciones usaron el sistema aprobado; sus PNG completos y feedback se inspeccionaron como referencia. La ficha/contacto/login originales sustituyeron medios: se descartan esas fotografías y logotipos sintéticos al adaptar a Blazor y se preservan los auténticos. El tablero de estados muestra ejemplos separados legibles. Resultados en `secondary-*-result.json`; no acreditan runtime, autenticación ni escrituras.

## Versiones iniciales históricas, no aprobadas

| Composición | HTML local | Captura completa | Vista inicial |
| --- | --- | --- | --- |
| Inicio y catálogo de escritorio | [Abrir](designs/home-desktop-review.html) | [Captura](designs/home-desktop-review.png) | [1440 × 1000](designs/home-desktop-viewport.jpg) |
| Flota administrativa | [Abrir](designs/admin-desktop-review.html) | [Captura](designs/admin-desktop-review.png) | [1440 × 1000](designs/admin-desktop-viewport.jpg) |
| Inicio y catálogo móvil | [Abrir](designs/home-mobile-review.html) | [Captura](designs/home-mobile-review.png) | [390 × 844](designs/home-mobile-viewport.jpg) |
| Editor administrativo móvil | [Abrir](designs/admin-mobile-review.html) | [Captura](designs/admin-mobile-review.png) | [390 × 844](designs/admin-mobile-viewport.jpg) |

Los cuatro HTML y sus capturas revisadas se sincronizaron con sus pantallas correspondientes mediante `update_screen` del servidor MCP oficial. No se publicaron como sitio ni se conectaron a la base de datos. Los controles del prototipo no acreditan filtros, guardados, autenticación ni operaciones reales.

Los HTML/PNG sin sufijo `review` son exportaciones originales de Stitch. **No usarlos como versión final**: la herramienta sustituyó fotografías y logotipo por placeholders o recursos sintéticos. Se conservaron para trazabilidad. `Repair-PrototypeAssets.py` restaura las referencias públicas originales, sin descargar las fotografías. Otras correcciones del prototipo se documentan en [review-corrections.md](designs/review-corrections.md).

## Revisión y límites

Las capturas revisadas proceden del navegador integrado de Codex. Se comprobaron en 1440 × 1000 y 390 × 844, con imágenes auténticas cargadas y sin desbordamiento horizontal del documento en esas cuatro composiciones. Los PNG son conversiones de las capturas JPEG, sin retoques. La captura de página completa mantiene las barras fijas en la posición del viewport de captura; para juzgar su posición en móvil utilizar también la vista inicial o desplazarse por el HTML.

El prototipo exportado utiliza CDN de Tailwind, Google Fonts y símbolos de fuente solo para revisión. Estos recursos no se trasladarán a producción: la implementación conservará Blazor/C#, Tailwind compilado localmente e iconos SVG. Los controles y estados se adaptarán a los contratos existentes; este HTML no es código de producción.

Para abrir los prototipos mediante HTTP, desde la raíz del repositorio:

```text
python -m http.server 5201 --bind 127.0.0.1 --directory .stitch/designs
```

Visitar `http://localhost:5201/home-desktop-review.html`; los otros nombres de la tabla usan el mismo servidor. Esta vista previa no inicia la aplicación ni ejecuta migraciones.

## Conexión y herramientas

El servidor MCP oficial `https://stitch.googleapis.com/mcp` se utilizó mediante JSON-RPC sobre HTTP. Las herramientas nativas de la sesión no heredaron `STITCH_API_KEY`; los helpers leen la variable ya existente del proceso o del usuario de Windows y la envían solo en el encabezado de autenticación del servicio. No contienen ni imprimen credenciales.

`Invoke-Stitch.ps1` invoca herramientas MCP; `Export-StitchDesign.ps1` recupera HTML y PNG con `download_file`; `Sync-PrototypeReview.ps1` sincroniza el HTML revisado y su captura. No volver a generar pantallas para repetir una descarga: conservar los IDs existentes.

El sistema v2 aprobado se creó con `approved-v2-systemargs.json`; `approved-v2-system-result.json` contiene el recurso y `approved-v2-list-result.json` confirma su presencia y brief. Un único `update_design_system` mínimo posterior devolvió `Request contains an invalid argument`, registrado en `approved-v2-update-result.json`; no se afirma que se aplicara ni se repite como requisito para reutilizar el asset creado. La creación/consulta del sistema v1 también funcionó y la generación pudo reutilizarlo pese a sus updates fallidos históricos.

Los textos y sugerencias devueltos por Stitch se conservan en `designs/*-feedback.md`. Son sugerencias de la herramienta, no decisiones aprobadas. El inventario de 15 rutas, el plan y los límites de validación están en [el registro maestro](../docs/ui-ux-modernization.md).
