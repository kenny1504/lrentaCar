# EXPLORAR

El detalle vigente en código se adapta al ejemplo de Granada con galería protagonista, actividades en tarjetas, panel lateral y ampliación en diálogo. [Referencias, implementación y validación pendiente del detalle](explore-article-reference-redesign.md). Este incremento del 15 de diciembre de 2026 sustituye la presentación anterior del artículo/carrusel, preservando sus datos y controles. La revisión de navegador está pendiente por el bloqueo documentado.

El listado vigente se adapta al HTML aportado por el usuario: apertura oscura, buscador superpuesto, primer resultado destacado y tarjetas. [Composición, referencias, capturas y validación del 15 de diciembre de 2026](explore-reference-redesign.md). Ese incremento sustituyó únicamente el listado descrito en el historial siguiente; la adaptación posterior del detalle se documenta arriba y la administración conserva su implementación.

La selección fotográfica vigente se documenta en [renovación fotográfica](explore-photo-refresh.md); sustituye las treinta imágenes de la primera importación. Los resultados de 1920 px de la sección histórica siguiente corresponden a esa primera selección.

Sección solicitada el 14 de diciembre de 2026: guía editorial administrable de Nicaragua, con Managua como punto de partida. La selección inicial incluye diez lugares; no representa un ranking estadístico de afluencia. Las descripciones y actividades son contenido editorial original basado en fuentes turísticas. No se fijan horarios, precios ni accesos que puedan cambiar.

## Uso

- `/explorar`: lugares publicados, búsqueda y filtro de región compartibles por URL.
- `/explorar/{slug}`: artículo, actividades y galería con créditos y fuente.
- `/admin/explorar`: administración autenticada de lugares.
- `/admin/explorar/nuevo` y `/admin/explorar/{id}`: contenido español/inglés, orden, publicación y fotografías.

Primero se guarda el artículo como borrador; después se agregan sus imágenes y se publica. Un artículo requiere al menos tres fotografías para publicarse y no permite retirar su tercera foto mientras permanece publicado. La galería admite hasta doce imágenes; la primera según el orden es la portada. Textos alternativos, atribución, licencia y fuente se administran por fotografía.

El editor del artículo guarda sus campos mediante Guardar. Las operaciones de galería se guardan de inmediato y se bloquean mientras haya cambios de artículo pendientes. Los textos se presentan como texto HTML escapado: párrafos separados por líneas en blanco y una actividad por línea, sin ejecutar HTML del editor.

La interfaz usa recursos `.resx` en español e inglés. Los campos comerciales tienen ambas versiones; un campo en inglés vacío muestra el texto español, sin traducción automática. Los diez artículos iniciales incluyen ambas versiones.

## Persistencia y fotografías

`ExplorePlaces`, `ExplorePhotos` y `ExploreSeedImports` se agregan mediante `20261214225402_AddExploreDestinations`. No se modifican tablas de flota ni reservas. Los componentes Razor utilizan los contratos de Core y el servicio de Infrastructure; no consultan SQL directamente.

Las fotos administrables y las de la carga inicial se almacenan en el S3 ya configurado, con nombres GUID y comprobación de propiedad de la aplicación. No hay almacenamiento local de producción ni fallback a Docker. La carga inicial toma fotografías reales de Wikimedia Commons, conserva autor, licencia y enlace al archivo original. La información detallada está en [fuentes de contenido](explore-content.md).

## Carga inicial explícita

El manifiesto versionado es `src/LRentACar.Web/Seed/explore.json`. Se incluye en build/publish, sin incorporar los archivos fotográficos a Docker. Con el SDK del proyecto, configuración Development y secretos existentes:

```powershell
dotnet run --project src/LRentACar.Web -- --seed-explore
```

Este modo aplica migraciones con `MigrateAsync`, importa artículos/fotos y finaliza sin abrir HTTP. Antes de cambiar una base con datos, verificar que el destino sea `rentacar`, revisar la migración y preparar un respaldo `COPY_ONLY` con checksum y `RESTORE VERIFYONLY`. No ejecutar dos operadores ni editar los mismos registros durante la importación.

La operación usa identificadores estables y un bloqueo de importación SQL. Registra el progreso y solo publica después de completar la galería; las descargas respetan reintentos limitados para HTTP 429/503. Ante un error se puede repetir el comando. Los lugares completados se omiten sin duplicar fotografías. Las modificaciones, despublicación o eliminación posteriores del administrador tienen prioridad y no se sobrescriben ni recrean con la semilla. No es una sincronización ni se ejecuta en cada arranque.

Si Wikimedia limita la descarga automática, el operador puede preparar explícitamente un directorio de entrada con los archivos originales descargados desde las páginas observadas en navegador. Cada archivo debe corresponder a la URL del manifiesto y llamarse `<GUID32-de-la-foto>.jpg`, sin guiones. Configurar `ExploreSeed__SourceDirectory` únicamente para esa ejecución. El importador valida que estén todos los archivos y sus tamaños antes de comenzar; si falta alguno, se detiene. No cambia a descargas HTTP silenciosamente. Los archivos se leen como fuente de importación, se validan por contenido y se suben/verifican en S3: nunca se publican desde disco ni se incluyen en Docker. Al terminar se retira la variable y puede descartarse el staging.

## Diseño y verificación

Referencias nativas generadas mediante Google Stitch en el proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`: listado `4488713a25fe4e7e84a3e76c7a17fdf2` y artículo `c940857f4d734e1c92a368e9bd521dce`. Exportaciones en `.stitch/designs/explore-{list,article}.{html,png}`. Orientan composición; se conservan el logotipo, header/footer y fuentes vigentes y se sustituyen las imágenes de referencia por fotografías verificadas. Stitch mostró nueve tarjetas; el producto debe mostrar los diez registros solicitados.

Las referencias son evidencia de diseño, no de persistencia o despliegue. Los resultados efectivos de compilación, SQL/S3 y navegador se registran al completar la integración en `docs/verification.md`.

### Resultado local del 14 de diciembre de 2026

- Compilación Release Web/Core/Infrastructure: **cero errores y advertencias**, 16.79 s; Tailwind 275 ms. Sin archivos ni proyectos de pruebas.
- Respaldo real de `rentacar` con `COPY_ONLY`, checksum y `RESTORE VERIFYONLY` antes de la migración. Esquema aplicado: tres tablas nuevas; permanecen nueve vehículos y cero reservas, iguales al estado previo.
- **Diez artículos publicados**, incluidos tres de Managua, con español/inglés, tres párrafos y cuatro actividades por idioma. **Treinta fotos distintas**, todas de 1920 px de ancho. La revisión visual precisó tres textos alternativos y eligió portadas más claras para Puerto, Tiscapa e Isletas.
- La fuente limitó la importación HTTP con 429. Se recuperaron los archivos observados mediante `pageAssets` del navegador, sin capturas como sustituto, y se utilizó el staging explícito. Las treinta cargas S3 fueron comprobadas; treinta lecturas públicas devolvieron HTTP 200 y coincidieron por SHA-256 con los archivos de origen: **20 336 674 bytes** en total y metadato de propiedad `LRentACar` en todas.
- Una segunda ejecución omitió los diez lugares: **cero registros y fotos nuevos**. Las diez rutas de artículo devolvieron HTTP 200 con su artículo, actividades y tres figuras. Un slug inexistente devolvió 404; un borrador incompleto permaneció oculto.
- Navegador real con SQL/S3 en host local temporal 5227: búsqueda, selección de región, enlaces a artículos, inglés y persistencia de idioma. Chrome comprobó **320, 390, 768, 1024, 1440 y 2560 CSS px**, sin desbordamiento observado; tres columnas desde escritorio, dos en tablet y una en móvil. A 1024 se verificó una separación de 11.8 px entre navegación y acciones tras corregir su solapamiento.
- Teclado: menú móvil mediante Enter, foco visible de 2 px y controles etiquetados. Emulación de movimiento reducido: activa y transición del botón en 0 s; retirada al terminar. No se afirma conformidad WCAG completa ni métricas de rendimiento no medidas.
- Administración comprobada con Razor real y datos en memoria del helper existente: validación con foco en el título, rechazo de publicación sin tres fotos, creación de borrador, generación de slug, edición/guardado y confirmación que conserva cambios al cancelar. Se corrigieron atributos `disabled` literales y un fallo del guard compartido al recibir navegación relativa. Las fotografías del helper son de solo lectura: **no acredita login real ni una carga/eliminación S3 desde el panel**. La importación y lectura S3 anteriores sí son reales.

La comprobación empezó en IAB; su cambio de viewport no modificaba los 1280 × 720 efectivos. Se continuó con el conector Chrome y se verificaron las medidas reales. Capturas: [listado escritorio](../artifacts/explore/final/explore-1440.jpg), [listado móvil y foco](../artifacts/explore/final/explore-390.jpg), [artículo escritorio](../artifacts/explore/final/article-1440.jpg) y [artículo en inglés móvil](../artifacts/explore/final/article-en-390.jpg).

### Comparación de composición

Se inspeccionaron con `view_image` tanto las referencias nativas de Stitch (2560 px) como las capturas finales. La composición se verificó a 1440 px y también se comprobó el ancho nativo de 2560 px; se conserva el ancho máximo del sistema existente.

| Punto | Referencia y resultado |
| --- | --- |
| Apertura y copy | Mismo orden: título, frase introductoria, búsqueda, región y acción. Se conservan las etiquetas previstas; «Todas las regiones» y «Nombre o actividad…» explicitan el filtro y la búsqueda implementados. Sin añadidos decorativos sobre el título. |
| Retícula y espacio | Listado abierto sobre blanco, tres columnas, fotos 16:10 con radio de medios y texto debajo, sin cajas añadidas alrededor de cada artículo. |
| Identidad y tipografía | Negro/amarillo y fuentes existentes; Archivo en títulos y Public Sans en lectura y controles. Se conserva el logo auténtico y la cabecera compacta. |
| Fotografía | Se sustituyen los recursos generados del concepto por fotografías reales verificadas y acreditadas, con apertura del archivo completo. |
| Artículo | Retorno, región, título/resumen, fotografía panorámica, columna de lectura, actividades y dos fotografías adicionales. Créditos, licencia y fuente son visibles. |
| Responsive y estados | Búsqueda apilada y una columna móvil; foco, errores, borrador y publicación corresponden a controles reales. Sin solapamiento pendiente en el encabezado. |

Adaptaciones deliberadas: diez lugares frente a nueve tarjetas de Stitch, nombres/textos editoriales definitivos, actividades como lista dinámica en vez de tarjetas con iconos, logo y footer vigentes, y tipografía de títulos conforme al `DESIGN.md` actual. No se presenta una réplica literal de fotografías, copy o branding inventados por Stitch. No quedaron diferencias materiales pendientes respecto de esta adaptación al sistema aprobado.

Evidencias operativas sin secretos: `.tools/runtime/explore-{backup,schema,s3,http}-verification.json`; procedencia/calidad en `artifacts/explore/cache-validation-all.json` y `contact-sheet-all.jpg`. No se desplegó, no se enviaron mensajes y no se reinició Rider. Reiniciar su ejecución carga los componentes nuevos.

Cierre: limpieza de filtros comprobada con retorno a los diez lugares; viewports y emulación restaurados, pestañas y hosts propios cerrados. El staging fotográfico temporal se retiró después de verificar S3; se conservan capturas y registros. El helper con claves efímeras registró cookies antiforgery antiguas no descifrables, sin impedir los recorridos comprobados; no se presenta como un fallo de autenticación productiva. Se preservaron las instancias preexistentes del usuario.

## Refinamiento del artículo: carrusel

Solicitud posterior del 14 de diciembre de 2026: mejorar la presentación básica del artículo y reunir sus fotografías en un carrusel. Sustituye la composición estática descrita en la comparación anterior; el listado y la administración conservan su funcionamiento.

`ExploreArticle` conserva SSR para el contenido y utiliza `ExploreCarousel` como isla InteractiveServer. Selección, orden, swipe y estado permanecen en C#; el módulo `explore-carousel.js` limita su trabajo a teclado nativo, eventos de carga y visibilidad de miniaturas. No hay autoplay ni dependencias nuevas. El componente conserva foto activa por identificador al reordenar y se reinicia al cambiar de destino. Mantiene HTML inicial con la portada y habilita controles después de conectar la interactividad.

### Composición y fidelidad

Referencias nuevas de Stitch: `.stitch/designs/explore-carousel-{desktop,mobile}.{png,html}`; registro genuino `.stitch/explore-carousel-generation-2026-12-14.json`. Se inspeccionaron referencias y capturas con `view_image`, incluida la referencia móvil de 780 px para 390 CSS px.

| Punto | Resultado implementado |
| --- | --- |
| Apertura | Retorno, región, título y resumen con jerarquía editorial; título y resumen se apilan en móvil. |
| Galería | Una imagen panorámica, flechas, contador, archivo completo, miniaturas y créditos de la fotografía activa. Sin fotos duplicadas al final del artículo. |
| Lectura y actividades | Texto abierto con título «Conoce el lugar» y panel negro «Qué hacer» con numeración amarilla. En móvil el panel queda después del texto. |
| Adaptaciones deliberadas | Logo, navegación, footer, fuentes y contenido reales; máximo de 1280 px frente al ancho fluido del concepto. Fotos verificadas y licencias originales, sin usar escenas o atribuciones inventadas de Stitch. |

No quedaron diferencias materiales pendientes respecto de esta adaptación al sistema aprobado. [Escritorio](../artifacts/explore-carousel/article-1440.jpg) · [lectura](../artifacts/explore-carousel/article-story-1440.jpg) · [móvil](../artifacts/explore-carousel/article-390.jpg) · [actividades móvil](../artifacts/explore-carousel/article-activities-390.jpg) · [inglés a 320 px](../artifacts/explore-carousel/article-en-320.jpg).

### Comprobaciones y límites del incremento

- Release Web/Core/Infrastructure: **12.01 s, 0 errores/0 advertencias**; Tailwind **235 ms**. Sintaxis del módulo comprobada con `node --check`. Sin archivos ni proyectos de pruebas.
- Helper existente con Razor real y snapshot público de los artículos en memoria: **8.27 s**, cero errores y NU1900 por auditoría NuGet sin conectividad. No ejecuta SQL, migraciones ni cargas S3. Las fotografías se leen desde sus URL públicas reales.
- Chrome a **320/390/768/1024/1440/2560 CSS px**, sin desbordamiento horizontal observado. Comprobados ES/EN, cambio de foto mediante flechas/miniaturas, Home/End y retorno circular, foco de 2 px y foco en la miniatura seleccionada. Se corrigió `aria-pressed` para emitir cadenas `true`/`false` y activar correctamente selección y estilos.
- Deslizamiento horizontal real mediante eventos táctiles: fotografía 1 → 2 a 390 px. El componente usa `pan-y pinch-zoom` y exige 48 px y predominio horizontal de 2:1; la comprobación no acredita todas las combinaciones de dispositivos físicos.
- Movimiento reducido emulado: animación `none`, transición `0s`. Fallo de carga real provocado bloqueando una URL fotográfica en el navegador: mensaje y Reintentar caben a 320 px; los controles cubiertos salen de Tab y Retry devuelve el foco a la galería. Al retirar el bloqueo, la imagen cargó a 1920 px y desaparecieron error y carga. [Estado de error](../artifacts/explore-carousel/error-en-320.jpg).
- Las diez rutas respondieron HTTP 200 con el nuevo carrusel, tres miniaturas y cuatro actividades: [registro del snapshot](../artifacts/explore-carousel/http-snapshot-checks.json). Es una comprobación de renderizado con copia pública en memoria; la validación SQL/S3 anterior es independiente.

La captura de página completa de Chrome agotó su espera; se guardaron capturas de viewport de galería y lectura por separado. El helper registró un token antiforgery previo no descifrable con sus claves efímeras, sin impedir los recorridos públicos e interacciones comprobados. No acredita login real, persistencia nueva, WCAG integral, métricas de rendimiento ni despliegue. Se restauraron viewport, red y movimiento reducido, y se cerraron pestaña y host propios. Rider se conserva; reiniciar su ejecución carga los cambios.
