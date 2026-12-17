# Explorar: adaptación del ejemplo HTML

Implementación iniciada el 14 y cerrada el 15 de diciembre de 2026, America/Managua. Alcance: listado público `/explorar`, dentro de la identidad aprobada.

## Referencias y procedencia

- HTML del usuario: `C:/Users/kenny/Downloads/l_rent_a_car_explorar_nicaragua.html`, leído como datos de diseño. El navegador bloqueó abrir `file:`; no se sorteó esa restricción.
- Google Stitch generó realmente escritorio `05636b3faeef4753ac16c3e29f79a24d` y móvil `6d3cf677c71145c3b05667fc98d75219`, sesión `6483828064962849538`, proyecto `10043224681305327462`, sistema vigente `assets/5541116542023207994`.
- [PNG desktop](../.stitch/designs/explore-reference-desktop.png), [HTML desktop](../.stitch/designs/explore-reference-desktop.html), [PNG móvil](../.stitch/designs/explore-reference-mobile.png), [HTML móvil](../.stitch/designs/explore-reference-mobile.html) y [respuesta original](../.stitch/explore-reference-generation.json). Los PNG nativos miden 2560×5454 y 780×11752; son conceptos, no capturas de la aplicación. La [copia reducida desktop](../.stitch/designs/explore-reference-desktop-review.jpg) permite inspeccionar el PNG grande sin sustituir su original.

Stitch sugirió ajustar espaciado/tipografía, refinar el buscador móvil y continuar con otra página. Se revisaron los dos primeros dentro de este listado; no se amplió el alcance. Sus textos/fotos ficticios no son datos del negocio ni aprobación adicional del usuario.

## Ledger de fidelidad

Se inspeccionaron referencias y capturas finales con `view_image`, incluyendo la página completa desktop, apertura móvil y contenido a 320 px. La composición adaptada se verificó fielmente frente al ejemplo y Stitch; no quedan diferencias materiales pendientes dentro de estas adaptaciones explícitas.

| Punto comparado | Resultado y adaptación deliberada |
| --- | --- |
| Apertura y copy | Banda oscura compacta, «Explorar Nicaragua» con Nicaragua amarillo y descripción existente. Se adopta el titular del HTML del usuario en lugar del más largo generado por Stitch. Sin etiqueta de guía vial, cifras fijas, tiempos, origen de ruta ni CTA adicionales. |
| Buscador | Panel blanco superpuesto 32 px como el HTML, búsqueda/región/Buscar reales, regiones administradas y recuento dinámico. Los filtros de vehículo del ejemplo se sustituyen por regiones porque no existe recomendación vial por destino. |
| Destacado | Foto y contenido 50/50 desde 1024 px; imagen sobre texto bajo ese ancho. Primer resultado según orden administrable, también al filtrar, sin fijar un slug ni alterar datos. |
| Tarjetas | Nueve tras el destacado cuando hay diez resultados; tres columnas desktop, dos desde 768 px, una móvil. Fotos 16:10, región, título, resumen completo, créditos y acción con divisor. No se fija el recuento ni se recorta contenido para igualar texto ficticio. |
| Tipografía y paleta | Archivo/Public Sans locales; h1 52 px desktop y 34 px móvil. Blanco, carbón, amarillo y tokens existentes; textura compartida conservada. Sin nuevas fuentes remotas, dependencias o CDN. |
| Fotografías y marca | Fotos reales renovadas, sus fuentes/licencias y logo auténtico. Recortes CSS mediante object-cover; sin modificar archivos ni utilizar escenas incorrectas/generadas de Stitch. |
| Navegación y cierre | Header existente de 65 px, rutas y footer vigentes. El CTA del footer cumple la función de cierre, evitando otra banda repetida. Leer artículo conserva el recorrido editorial. |
| Móvil y foco | Regiones en scroll local con scrollbar visible y enlaces de 44 px; controles apilados, destacado y tarjetas legibles a 320/390 px. Foco de 2 px y sin overflow del documento en las seis resoluciones medidas. |

El diff de textos de apertura conserva título, descripción, etiquetas y placeholder existentes. Añade «Todos los destinos», regiones/recuento reales y «Destino destacado», con recursos ES/EN. Se descartan tiempos, carreteras, precios, teléfonos de ejemplo, promesa de respuesta en dos minutos y recomendaciones de auto sin respaldo.

`Explore.razor` compone el listado y `ExplorePlaceCard.razor` reúne las variantes para evitar duplicación. `Styles/explore.css` usa la entrada Tailwind existente. No hay nuevos campos de persistencia ni JavaScript de negocio. Artículos/carrusel conservan su implementación.

La QA reprodujo enlaces de idioma desactualizados después de navegar filtros. `LanguageSelector` ahora escucha `Navigation.LocationChanged`, renderiza de nuevo sus enlaces y se desuscribe al destruirse. Es una corrección funcional sin cambio de diseño.

## Validación y evidencia

- Release final Web/Core/Infrastructure: **9.82 s, 0 errores/0 advertencias**, salida `.tools/explore-reference-build`. Tailwind final **253 ms**. El primer intento sin restaurar intermediarios nuevos requirió restauración; después compiló correctamente.
- Helper aislado con Razor/RESX reales: **7.79 s, 0 errores/0 advertencias**, puerto **5240**. Snapshot de diez destinos/treinta fotos reconstruido desde el journal de renovación confirmado y su manifest; procedencia en `.tools/explore-reference-preview/snapshot-provenance.json`. No es una nueva lectura SQL. Diez portadas públicas cargadas, de 2400 a 3840 px naturales.
- Chrome mediante Browser/CUA a **320/390/768/1024/1440/2560 CSS px**: diez lugares, header65px y sin overflow horizontal observado. [Métricas](../artifacts/ui-ux/2026-12-14/explore-reference/responsive-metrics.json). Se comprobó también el ancho nativo desktop de Stitch, manteniendo el máximo de contenido del sistema.
- Búsqueda Tiscapa + región Managua: un resultado, recuento singular y URL compartible; Leer artículo abre su carrusel de tres fotos. Historial conserva la consulta. Sin coincidencias: estado vacío; Limpiar filtros devuelve diez. Granada por enlace devuelve dos; cambio a inglés conserva región y traduce contenido/controles. Todos los destinos devuelve diez.
- Tab desde Región enfoca Buscar con contorno de **2 px**. Revisión estática independiente sin bloqueos, con [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md).
- Movimiento reducido se conserva en CSS global/local. El navegador denegó CDP para emularlo: **sin prueba emulada de movimiento reducido**. El intento de zoom por teclas no cambió ancho/DPR: **sin prueba de zoom200 %**. No se sortearon restricciones ni se declara conformidad WCAG integral.
- La consola conserva fallos de negociación Blazor durante el reinicio del helper. Sus claves efímeras también registraron un token antiforgery antiguo no descifrable, sin impedir los recorridos públicos. No se declara sesión sin errores ni autenticación productiva.
- HTTP final: **200** y nuevo marcado `.explore-featured` / `.explore-search-panel` tanto en **localhost:5100** como en **127.0.0.1:5240**. La ejecución principal ya sirve el listado nuevo; las capturas/recorridos detallados corresponden al helper.

| Evidencia | Archivo |
| --- | --- |
| Antes desktop | [1425×990](../artifacts/ui-ux/2026-12-14/explore-reference/before-1440.jpg) |
| Después completo | [1425×3515](../artifacts/ui-ux/2026-12-14/explore-reference/after-final-1440.jpg) |
| Viewport nativo 2560 | [2545×3515](../artifacts/ui-ux/2026-12-14/explore-reference/after-native-2560.jpg) |
| Apertura ES móvil | [375×812](../artifacts/ui-ux/2026-12-14/explore-reference/after-final-390.jpg) |
| Apertura EN320 | [305×804](../artifacts/ui-ux/2026-12-14/explore-reference/after-en-320.jpg) |
| Destacado/primera tarjeta EN320 | [305×804](../artifacts/ui-ux/2026-12-14/explore-reference/featured-en-320.jpg) |
| Vacío | [375×812](../artifacts/ui-ux/2026-12-14/explore-reference/empty-390.jpg) |

Los archivos difieren del viewport por scrollbar/captura del navegador. Viewport restaurado; pestaña/host de revisión disponibles en `http://127.0.0.1:5240/explorar?lang=es`, PID propio 16312 al cierre. Rider preservado. Sin pruebas nuevas, mensajes externos, cambios SQL/S3 ni despliegue.

## Registro de trabajo

1. Lectura de reglas/memoria/sistema visual y HTML; revisión independiente del alcance y datos.
2. Generación real con Stitch, descarga e inspección de referencias desktop/móvil.
3. Implementación de listado/tarjetas, filtros GET, créditos y recursos ES/EN.
4. Compilación aislada, snapshot público y revisión visual/funcional en Chrome.
5. Corrección del selector de idioma a partir del fallo reproducido; recompilación y comprobación del flujo afectado.
6. Contraste final de referencias/capturas, comprobación HTTP del runtime principal y documentación de límites.
