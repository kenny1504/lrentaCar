# Detalle de destinos: adaptación del ejemplo de Granada

Fecha: 15 de diciembre de 2026, America/Managua. Alcance: plantilla compartida `/explorar/{slug}`, sin rediseñar el listado aprobado ni modificar datos de los destinos.

## Corrección posterior de la captura marcada

El usuario rechaza el hueco lateral y el resumen de la primera adaptación y solicita abrir la foto pulsando su superficie. Esta corrección sustituye la apertura 7/5 registrada más abajo: resumen de 16 px inmediatamente debajo del h1, máximo de lectura de 768 px; no se cambia su texto ni traducción.

La [captura marcada](../artifacts/ui-ux/2026-12-15/explore-article-reference/user-marked-gallery.png), inspeccionada con `view_image`, muestra aproximadamente 960 px de foto dentro del contenedor de 1216 px. La causa concuerda con 540 px de altura máxima × proporción 16/9 = 960 px. El escenario ahora tiene ancho explícito del 100 %; la proporción reserva altura y el máximo de 540 px se conserva. No se deforma la fotografía: el escenario utiliza object-cover y el diálogo object-contain.

La imagen queda dentro de un botón nativo con etiqueta ES/EN existente y OpenLightbox; flechas, contador, ampliación inferior y estados de carga/error son hermanos, evitando botones anidados. El objetivo ocupa todo el escenario por debajo de sus controles y muestra cursor de ampliación. El escenario conserva foco programático con tabindex -1 para Reintentar; Tab entra por el botón real. Antes de conectar Blazor se conserva el enlace SSR a la foto.

Validación de esta corrección: Web/Core/Infrastructure Release **15.92 s, cero errores/advertencias**, Tailwind **317 ms**; helper actualizado **11.09 s, cero errores/advertencias**. HTTP de Tiscapa ES/EN devuelve 200, enlace de imagen y etiqueta localizada; el CSS compilado contiene width:100% en el escenario y ya no declara display:grid en el encabezado. Revisión estática independiente sin bloqueos. El código del listado permanece intacto.

Chrome nativo permitió leer el listado real, pero se detectó entrada del usuario en su ventana y se evitó sobrescribir su navegación. La captura en otra ventana falló por FrameArrived/window capture timeout y también falló tras una recuperación. No se repitieron intentos ni se utilizó otro controlador para eludir el fallo. No existe captura final ni comprobación de clic real de esta corrección. La vista actualizada está en [Tiscapa](http://127.0.0.1:5241/explorar/loma-de-tiscapa?lang=es), PID propio **10964** al cierre. HTTP confirma que 5100 aún no contiene el nuevo objetivo de imagen; requiere recarga de código/reinicio desde Rider. Sin archivos de pruebas, datos modificados ni despliegue.

## Estado de entrega

**Código implementado y compilado; validación visual e interactiva en navegador pendiente.** El control de Windows se detuvo antes de cualquier entrada porque no pudo identificar con certeza la URL actual de Chrome para aplicar su política. No se intentó sortear esa restricción con otro controlador ni se presentan capturas de propuestas como resultados de la aplicación.

La vista local aislada queda disponible en [Granada, español](http://127.0.0.1:5241/explorar/granada-ciudad-colonial?lang=es) e [inglés](http://127.0.0.1:5241/explorar/granada-ciudad-colonial?lang=en), PID propio **30052** al cierre. La ejecución principal `localhost:5100` responde 200, pero todavía entrega el detalle anterior: no contiene el panel ni el diálogo nuevos. Reiniciar desde Rider carga la fuente actual; se preservó su proceso.

## Referencias genuinas

- HTML suministrado: `C:/Users/kenny/Downloads/granada_y_su_centro_hist_rico_mejorado.html`, tratado únicamente como referencia de composición y comportamiento.
- Stitch proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`, sesión **5901728919827535434**.
- Escritorio: pantalla `297cd8dafd434d49b5310c392eb01aad`, [PNG nativo 2560×4042](../.stitch/designs/explore-article-reference-desktop.png), [HTML](../.stitch/designs/explore-article-reference-desktop.html), [copia reducida para inspección](../.stitch/designs/explore-article-reference-desktop-review.jpg).
- Móvil: pantalla `344ce881ce604df79c86402c89b6ab35`, [PNG nativo 780×5226](../.stitch/designs/explore-article-reference-mobile.png), [HTML](../.stitch/designs/explore-article-reference-mobile.html), [copia reducida](../.stitch/designs/explore-article-reference-mobile-review.jpg).
- [Respuesta original de generación](../.stitch/explore-article-reference-generation.json). Ambas referencias se inspeccionaron con `view_image`. Stitch sugirió mostrar el lightbox, ajustar móvil o aplicar la plantilla a otro destino. Se implementa la plantilla común y el diálogo con el patrón nativo existente; no se atribuye una pantalla adicional generada del lightbox ni aprobación artística nueva del usuario.

## Composición implementada y adaptaciones

| Elemento | Referencia y adaptación en código | Evidencia actual |
| --- | --- | --- |
| Apertura | Retorno al listado, región y h1 a la izquierda, resumen a la derecha; proporción 7/5 y separación 48 px. Título 48 px desde tablet y 32 px móvil. Sin nuevas etiquetas decorativas. | Fuente y build; pendiente captura real. |
| Galería | Imagen protagonista, 16:9 desde 768 px con máximo de 540 px; 16:10 móvil. Miniaturas de 112×80, contador real, caption y créditos de foto activa. | HTML SSR con tres miniaturas por destino; pendiente encuadre/responsive real. |
| Lectura | Conoce el lugar, texto y párrafos administrados; debajo, Qué hacer con actividades numeradas en dos columnas desde 640 px y una móvil. | Los veinte renderizados conservan cuatro actividades reales; no se copian descripciones de paradas inventadas. |
| Utilidad lateral | Panel claro Planea tu visita con región y fuente reales; panel negro Elige el auto para tu viaje con catálogo y WhatsApp configurado. Sticky desde 1024 px, apilado en móvil. | Enlaces y traducciones presentes en SSR; pendiente comprobar interacción y foco real. |
| Identidad | Archivo/Public Sans locales, blanco, carbón, amarillo y textura existentes; logo, header de 65 px y footer global preservados. | Referencia y código revisados; sin captura actual que acredite geometría o contraste completo. |
| Cierre | Se reutiliza el CTA del footer existente; no se duplica otra banda con contenido comercial ficticio. | HTML SSR y fuente. |
| Ampliación | Fotografía completa con object-contain dentro de dialog nativo, navegación, contador, créditos, cierre y feedback de carga/error. Selección, swipe y estado permanecen en C#. | Compilación y revisión estática; apertura, Escape, retorno de foco y bloqueo de scroll pendientes de navegador. |

Se mantienen las fotos y sus licencias, artículos, actividades ES/EN, orden, rutas, metadatos SEO y fallback al español. El número de fotografías continúa siendo administrable; no se fija a las cuatro del ejemplo. Se conservan flechas, miniaturas, Home/End, swipe, error y reintento del carrusel anterior.

Los datos de distancia, tiempo, estado de carretera, estacionamiento y recomendación de categoría del HTML no existen en el modelo. Se sustituyen por información y acciones respaldadas; no se deducen ni se agregan campos de persistencia. El mensaje de WhatsApp incorpora el nombre localizado del destino, sin enviar mensajes ni afirmar disponibilidad. Si el negocio no tiene número válido, la acción secundaria dirige a Contacto.

El diff de textos conserva retorno, región, título, resumen, cuerpo, actividades y créditos existentes. Añade seis recursos ES/EN para el panel y el mensaje preparado. La acción de WhatsApp reutiliza Consultar por WhatsApp, ya traducida; se corrigió durante revisión la variante Cotizar por WhatsApp sin recurso existente.

## Diálogo y conservación de comportamiento

- `ExploreCarousel.razor` abre el diálogo después de conectar InteractiveServer. Antes de conectar, conserva el enlace SSR a la imagen completa, de modo que sigue disponible sin interactividad.
- `explore-carousel.js?v=20261215-detail` se limita a las APIs del navegador: showModal, foco, bloqueo/restauración de scroll, eventos de imagen y teclado. No contiene reglas del destino ni de alquiler.
- El cierre nativo comunica el estado a C#; se restaura el elemento de origen. Al retirar el componente se abortan listeners, observador y temporizadores, y se restaura el estilo de scroll con su prioridad original. Reintentar enfoca el escenario activo, incluido el modal.
- Las reglas existentes de movimiento reducido continúan aplicándose. Estos comportamientos están implementados y revisados estáticamente; no se declaran observados en navegador en este incremento.

## Comprobaciones realizadas

- Web/Core/Infrastructure Release: **20.81 s, cero errores y cero advertencias**, salida aislada `.tools/explore-article-build`. Tailwind compilado por el proceso del proyecto: **288 ms**.
- Helper aislado de Razor/RESX reales: **9.86 s, cero errores y cero advertencias**, `.tools/explore-article-preview-build`, puerto **5241**. Configuración vacía, servicios en memoria y snapshot público de diez lugares/treinta fotos copiado del helper anterior; no inicializa SQL, AWS ni migraciones.
- **20 respuestas HTTP 200**: diez artículos × ES/EN, cada uno con paneles nuevos, cuatro actividades, tres miniaturas, diálogo, enlace SSR a foto, traducción del panel, mensaje preparado localizado y enlace al catálogo. [Registro de renderizado](../artifacts/ui-ux/2026-12-15/explore-article-reference/http-render-checks.json).
- Destino inexistente devuelve **404**. Listado devuelve **200**, conserva el destacado y no contiene el panel exclusivo del artículo.
- Sintaxis del módulo: `node --check` correcta; `git diff --check` acotado sin errores. Recursos ES/EN: XML válido y claves únicas.
- Revisión estática independiente sin bloqueos nuevos, con [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md).

Estas verificaciones no acreditan distribución real a 320/390/1440 px, recortes fotográficos, contraste, zoom, movimiento reducido emulado ni interacción del modal. Falta el contraste de capturas reales con las referencias en composición, textos, tipografía, color, imágenes, espacio y responsive. No se declara fidelidad visual comprobada ni conformidad WCAG integral.

No se crearon archivos de pruebas, no se reiniciaron procesos ajenos, no se tocaron SQL/S3 y no se desplegó. El helper de listado 5240 permanece intacto.

## Registro de trabajo

1. Lectura de instrucciones, sistema visual, referencia HTML y plantilla actual; comparación independiente de datos disponibles.
2. Generación real de escritorio/móvil con Stitch y revisión de las referencias.
3. Adaptación del artículo, actividades, paneles y recursos bilingües; implementación del diálogo nativo sin dependencias.
4. Corrección de la clave de WhatsApp y conservación del enlace SSR antes de conectar interactividad.
5. Build, sintaxis y revisión estática; preparación de helper aislado y veinte comprobaciones HTTP.
6. Documentación del bloqueo de navegador y del estado anterior de la ejecución principal, sin atribuir pruebas visuales no realizadas.
