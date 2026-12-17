# Ficha de vehículo compacta — 14 de diciembre de 2026

El usuario señaló exceso de espacios vacíos y poca presencia del detalle. Se refina la ficha dentro de la identidad aprobada, sin atribuir una nueva aprobación artística. No cambia reglas de negocio, datos SQL, fotografías S3 ni el recorrido de reservas.

## Diseño y procedencia

Google Stitch MCP disponible y utilizado realmente, proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`. Generación inicial sesión `8838077659014561564`; corrección sesión `13424447266102843761` para retirar aire acondicionado conforme a app.md.

- Escritorio: pantalla `c312eb989eef449a9c452ec09ddf2889`, [PNG nativo](designs/detail-density-desktop.png), [HTML](designs/detail-density-desktop.html).
- Móvil: pantalla `b5d0c4c027f4402db49e74bd669e70bc`, [PNG nativo](designs/detail-density-mobile.png), [HTML](designs/detail-density-mobile.html).

Se conserva la composición dividida, la tira de tres atributos y la información secundaria de ancho completo. Logo, foto ficticia, contactos y footer inventados de Stitch se descartan: se mantienen los recursos/componentes auténticos de la aplicación. No se traslada el CDN, Material Symbols ni scripts de la exportación.

## Implementación

- Cabecera de ficha próxima al enlace Volver; título Archivo y categoría contigua con acento amarillo. Header público conservado.
- Galería 16:10 con object-contain: afiche completo, sin editar su archivo. Menos relleno; Ampliar va debajo de la imagen en móvil para no tapar el auto.
- Pasajeros, transmisión y equipaje agrupados con etiquetas, valores y los SVG ya usados en el catálogo; ausencia de atributos no crea datos ni celdas ficticias. SVG dentro de dt.
- Tarifas con precio de 30 px, mínimo agrupado y CTA claro. Se retira sticky/row-span para que un panel alto pueda leerse completo.
- Marca, modelo, año, combustible y otros datos existentes en cuatro columnas desktop/dos móvil. Año y combustible desconocidos siguen visibles. Descripción conserva su contenido cuando existe. Aire acondicionado continúa excluido.
- Se actualiza el skeleton de detalle. Textos reutilizan los recursos ES/EN, sin cadenas comerciales nuevas.
- Estilos en secondary.css, importado por la entrada única Tailwind; no se edita CSS generado.

## Verificación efectiva

Build final Release Web/Core/Infrastructure en `.tools/detail-density-build`: **19.31 s, cero errores, dos advertencias NU1900** por no poder consultar la auditoría de NuGet. Tailwind **290 ms**. Helper existente `.tools/home-campaign-preview`, Razor/recursos reales, datos públicos históricos y semilla en memoria; build **9.26 s, cero errores/advertencias**. Se usaron puertos propios 5218/5219, sin inicialización productiva ni SQL/AWS.

Chrome: 1440 × 1000 y 390 × 844, galería por Enter, zoom a 150 %, Escape y retorno de foco; Reservar abre el primer paso correcto, sin guardar ni enviar mensajes. IAB: ES/390 y EN/320, cuatro tarifas habilitadas, query NIO/hour conservada en enlace Reserve; 1024 y 2560 sin overflow medido. A 1280 CSS px se capturó la composición correspondiente al raster Stitch de 2560 px (exportado aproximadamente a 2×). No se afirma comparación literal con recursos ficticios.

Métricas comparables a 1440: header **65 px**, galería empieza en y=**202** frente a **295.39**; contenido principal **881.33 px** frente a **1196.69**, reducción **315.36 px / 26.35 %**. No representa el porcentaje de toda la página incluido footer. CTA móvil **50 px**. En EN/320 y con cuatro tarifas, el panel puede crecer hasta **989 px**, con acceso por scroll y sin overflow horizontal.

Movimiento reducido real emulado en IAB: media query true, scroll auto y transición del CTA 0 s. Foco visible de 2 px comprobado en navegación por Tab. La revisión independiente detectó SVG fuera de dt; se corrigió, sin otros hallazgos estáticos pendientes. No acredita WCAG integral.

## Contraste visual y adaptaciones intencionales

Se inspeccionaron con view_image los dos PNG nativos y las capturas finales de escritorio/móvil en la misma pasada de QA.

| Punto | Concepto y render / resolución |
| --- | --- |
| Composición | Foto y tarifas contiguas; tres hechos debajo; datos secundarios de ancho completo. Se eliminó la segunda fila limitada a la izquierda. |
| Texto | Nombres, importes, depósito, seguro, mínimos y CTA preservados. No hay mensajes comerciales nuevos sobre disponibilidad o cobertura. Comparación del contenido inicial: ninguna información eliminada; cambia su agrupación. |
| Tipografía | Archivo en títulos de ficha/secciones; Public Sans en texto, controles e importes, con cifras tabulares. Header existente se conserva. |
| Paleta | Negro/amarillo, blanco, soft y line del sistema; sin trasladar fondo cálido de la referencia móvil. |
| Recursos | Afiche/logo/footer reales; se descartan auto, logo y oficinas inventados de Stitch. El modal conserva foto completa. |
| Espaciado | Apertura 93 px antes, tira desktop de 78 px y datos secundarios sin tarjeta gigante. En móvil Ampliar fuera de imagen es una adaptación de integridad del recurso. |
| Responsive | 320/390 sin overflow observado; 1024/2560 medidos; 1280 capturado. Tres hechos en una fila, cuatro/dos columnas secundarias. |

La implementación sigue fielmente la composición normalizada al sistema y a los recursos auténticos, con las adaptaciones anteriores explícitas. No quedan defectos visuales identificados pendientes dentro del alcance.

## Capturas y límites

[Antes desktop](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/before-1440.jpg) · [Después desktop](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/after-1440.jpg) · [Render 1280](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/after-1280.jpg) · [Móvil final](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/after-390-final.jpg) · [Datos secundarios móvil](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/after-390-information.jpg) · [EN320 cuatro tarifas](../artifacts/ui-ux/2026-12-14/vehicle-detail-density/all-rates-en-320.jpg).

Se empezó con IAB; su primera captura desktop no reflejaba el viewport completo, por lo que se usó Chrome para la comparación antes/después. Chrome dejó de responder al cambiar a inglés y se completó en IAB; las capturas finales IAB usan clip explícito coincidente con el viewport. No se usó Playwright externo.

Los hosts propios se detuvieron y PreviewCatalog se restauró desde su copia previa. El cierre/restauración de IAB se intentó antes de perderse la continuación de la herramienta; no puede acreditarse la restauración final del viewport de Chrome. Las pestañas propias son temporales. Rider y sus procesos se conservan. En una observación posterior de localhost:5100 ya apareció la estructura nueva, pero esta entrega no acredita un reinicio manual de Rider ni despliegue.

El helper registró advertencias por cookie antiforgery anterior incompatible con sus claves efímeras; no se presenta como validación de autenticación. Sin archivos de pruebas nuevos, migraciones, cambios SQL/S3, mensajes o publicación.
