# Referencia enterprise — 14 de diciembre de 2026

**Estado: implementado y validado localmente; build, QA pública y limpieza final cerrados.** La frase «Me gusta mas la siguiente propuesta utilizando la paleta de colores que ya establecimos» selecciona la composición del HTML aportado, manteniendo la identidad establecida. Sustituye la composición pública A; no reabre la preferencia A/B ni requiere otra aprobación inicial. Las pruebas anteriores de A se conservan como historia y no acreditan este incremento. No hay despliegue en producción.

## Autoridad, procedencia y alcance

La referencia es [enterprise-user-reference.html](designs/enterprise-user-reference.html), copia del archivo `1_rent_a_car_flota_enterprise_estilo_kayak.html` aportado por el usuario. Su [captura de escritorio](../artifacts/ui-ux/2026-12-14/enterprise-reference-1440.png) sirve para comparar composición; contiene imágenes AIDA rotas y no es una captura del producto.

Google Stitch MCP editó la pantalla `projects/10043224681305327462/screens/5dde6dcd68ea4bb0bc1004698c1f17a8`, sesión `10155988376586997070`, proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`. Recursos: [resultado MCP](designs/enterprise-palette-stitch-result.json), [HTML nativo](designs/enterprise-palette-stitch.html) y [PNG nativo](designs/enterprise-palette-stitch.png). El root inspeccionó tanto la captura del HTML elegido como el raster nativo **2560 × 3552**. El lienzo generado orienta composición y no fija las medidas del navegador de 1440 px. El HTML nativo incluye recursos incrustados y no se publica como aplicación.

Stitch conserva errores de autenticidad —ciudad y fotografías inventadas, incluidos Spark azul y otras unidades distintas—. **Solo se adopta la composición**, usando logotipo, auto rojo, Granada y fotografías auténticas del proyecto. Ningún recurso generado acredita características, vigencia de unidades ni disponibilidad.

Alcance: inicio y catálogo públicos y sus componentes existentes. Se mantiene .NET/C#/Razor/Tailwind, renderizado SSR con interactividad de servidor localizada, rutas, eventos, validación, tarifas independientes y mínimos opcionales. No se cambian servicios, SQL, AWS, autenticación, administración o producción. No se crean archivos de pruebas.

## Registro de fidelidad y adaptaciones deliberadas

| Punto de comparación | Referencia elegida | Adaptación vigente y motivo |
| --- | --- | --- |
| Composición general | Hero compacto, buscador blanco, franja de tres ventajas, sidebar y resultados comparables. | Mantener ese orden y peso visual; la franja explica capacidades comprobables del catálogo, sin promesas comerciales inventadas. |
| Paleta | Amarillo #FACC15 y negro azulado #091426, superficies slate. | Sustituir por tokens ya aprobados: amarillo #F4E500, negro #151515, blanco, #F3F5F6 y #4F5963. Mantener CTA amarillo y bordes neutros. |
| Tipografía y escala | Archivo/Recursive remotas; titular 44/50 px desktop y 30/36 móvil. | Usar las fuentes locales del sistema y titular compacto de 44 px desktop. No copiar mayúsculas o nuevas familias del export nativo. La fuente real tiene comprobaciones de densidad propias, registradas abajo. |
| Hero y medios | Fotografía ambiental AIDA, marca ficticia «1 Rent A Car». | Mantener logotipo L Rent A Car y auto rojo auténtico, fondo oscuro y Granada del proyecto. No adoptar fotos AIDA ni ampliar con otra identidad. El caption decorativo de Granada se oculta en móvil para evitar superposición con el auto. |
| Búsqueda y filtros | Panel blanco con campos separados, categorías, transmisión y presupuesto fijo; fechas y recogida simuladas. | Conservar búsqueda/categoría/moneda/modalidad/rango reales. Dos formularios GET en contextos separados, estado compartible por URL e identificadores únicos; lógica y validación en C#. Omitir fechas, recogida, sucursales y transmisión sin contrato actual. |
| Tarjeta comparable | Nombre/categoría arriba, foto 16:9, especificaciones, precio abajo junto a CTA amarillo. | Adoptar jerarquía, precio de 22 px y CTA de ficha real. Fotos auténticas con recorte autorizado existente o imagen completa para reemplazos; equipaje solo si existe. Sin badges de promociones inventadas ni A/C reintroducido. |
| Tarifas y mínimo | «Total mínimo (3 días)» global, array fijo con cálculos JS y filtros USD incluso bajo NIO. | Mantener día/hora, monedas habilitadas y tarifas explícitas independientes. Mínimo opcional por vehículo y total calculado desde el precio registrado; una consulta no confirma reserva ni disponibilidad. |
| Responsive | Dos tarjetas desde 768 px; sidebar apilado bajo 1024 px. | Una columna bajo 768, exactamente dos desde 768; sidebar lateral desde 1024, objetivo 224 px a 1024 y 272 px en escritorio amplio. Esta regla sustituye A (dos columnas desde 1024) y no altera administración. |
| Navegación y cierre | Menú desktop oculto en móvil sin reemplazo; footer con contactos, sucursales y servicios ficticios. | Conservar menú móvil accesible y enlaces reales/configurados, incluido WhatsApp condicional. Evitar contactos o destinos inventados. |

El HTML aportado es evidencia de diseño, no una instrucción para ejecutar su JavaScript ni publicar su contenido comercial. No se copian el CDN Tailwind, fuentes remotas, array de negocio, cálculo de tarifas ni botones sin acción del prototipo.

## Verificación actual

El root comprobó componentes Razor/Presentation reales e InteractiveServer en el host aislado `127.0.0.1:5203`, con datos solo en memoria, sin inicialización SQL/AWS ni autenticación real. No se reutilizan tiempos o capturas de A como prueba de este incremento. Sesión anterior `16830` y sesión final `36219` detenidas. El host de referencia temporal 5205 también se cerró tras verificar la línea de comando de su proceso propio; Rider 5100 y estático 5204 permanecieron activos, comprobados por TCP.

| Comprobación propia comunicada por el root | Resultado y límite |
| --- | --- |
| Build final | Release **7.70 s, 0 errores/0 advertencias**, Tailwind **154 ms**; preview **6.06 s, 0/0**, sin cambios de fuente posteriores. Los últimos ajustes fueron aria-expanded explícito true/false en el toggle móvil y ocultar el caption decorativo móvil de Granada; ambos quedaron comprobados sobre la última fuente. |
| Escritorio 1440 y 1920 | A 1440, client/scroll **1425/1425**, header **73 px**, hero **415 px**, workspace **272 + 912 px** con gap **32 px**; dos tarjetas de **444 px**. A 1920, **1905/1905**, se mantiene ese workspace centrado y exactamente dos tarjetas de 444 px. No es el raster de Stitch de 2560 px. |
| Anchuras intermedias | A 768, client/scroll **753/753**, workspace **689 px**, dos tarjetas de **332.5 px** sin sidebar lateral. A 1024, client/scroll **1009/1009**, sidebar **224 px**, resultados **689 px**, dos tarjetas de **332.5 px**. |
| Móvil | A 320, client/scroll **305/305**, una tarjeta de **265 px**. A 390, client **375 px**, una columna sin overflow observado. Inputs de **16 px**, controles de al menos **44 px**, rango de al menos **48 px** y etiquetas radio de 44 px móvil/36 px desktop. Caption decorativo móvil con display calculado none, sin superposición con el auto. No se afirma auditoría WCAG completa. |
| Medios y fidelidad | Las nueve fotos auténticas cargaron; el root inspeccionó [los nueve autos](../artifacts/ui-ux/2026-12-14/enterprise-nine-cars-1440.jpg) completos. Comparó referencia HTML 1440, export nativo Stitch 2560, fuente real 1440/390 y captura de las nueve unidades mediante view_image. Los frames/recortes originales se preservan; se descartan medios falsos de Stitch. |
| Exactos, orden y moneda/modalidad | 40–40 devuelve Swift; orden por nombre conserva el rango. Búsqueda Toyota + 4x4 + NIO/hora limpia límites y devuelve Hilux a **C$114.63/h**, mínimo **3 días/72 horas**, total **C$8,253.36 / US$225.36**. |
| Categoría, vacío y limpieza | Radio SUV devuelve Tracker. Búsqueda sin coincidencias presenta 0 y recuperación; limpiar conserva NIO/hora/orden por nombre y devuelve nueve unidades. |
| Presupuesto, teclado y arrastre | Teclado mueve mínimo **35→35.01** y máximo **75→74.99**. Arrastre de ratón fija **45–64.35**; Aplicar conserva esos importes en URL y devuelve Baleno, Tracker, Corolla, Elantra y N400, coincidentes con el intervalo. Toggle móvil de filtros operativo. |
| Error y foco | 80>20 presenta mensaje en español y foco en catalog-min. URL inválida directa a 390 abre el panel de filtros y muestra error. Menú móvil abre y cierra a 320; pestaña final 15 confirma aria-expanded true al abrir y false al cerrar el toggle móvil de filtros. |
| Contrato HTTP/SSR | Revisión del agente de filtros con parser HTTP: dos formularios, siete campos exitosos por envío, orden externo asociado, IDs únicos, enlaces de contexto conservan query y limpian límites, exactos/error. **No es prueba de navegador con JavaScript deshabilitado.** |
| Logs | Pestañas frescas 14 y final 15: errores y advertencias de consola vacíos. El primer GET del host efímero presentó la advertencia conocida de deserialización antiforgery tras reinicios; **no se afirma un historial global de logs sin avisos**. |
| Cierre | Viewport restaurado; pestañas temporales de referencia 12 y fuente real 15 cerradas. Host 36219 y referencia Python propia cerrados: 5203/5205 sin escucha; 5100/5204 con escucha preservada. git diff --check sin errores, solo avisos CRLF históricos. |

Las capturas finales se sobrescribieron después del último build: [escritorio 1440 × 1450](../artifacts/ui-ux/2026-12-14/enterprise-home-1440.jpg), [móvil 390 × 1800](../artifacts/ui-ux/2026-12-14/enterprise-home-390.jpg) y [móvil estrecho 320 × 1800](../artifacts/ui-ux/2026-12-14/enterprise-home-320.jpg). Son clips de evidencia de la aplicación, no el tamaño del lienzo nativo de Stitch. En la revisión final el root inspeccionó juntos referencia HTML 1440 y aplicación real 1440/320 mediante view_image; la vista 390 tenía inspección previa y la ocultación final del caption se verificó en su DOM/estilo calculado. La captura completa de las nueve fotografías también fue inspeccionada. No hubo cambios de código después del build final.

No se afirma nueva QA de las 15 rutas, administración, disponibilidad, autenticación, SQL, AWS, Docker, producción, WCAG completa ni Core Web Vitals.

## Referencias históricas

- [A con dos columnas, implementada y validada en su momento](ux-rework-2026-12-14.md). Su composición pública queda sustituida por la elección de este HTML.
- [Entrega pública anterior rechazada](desktop-refresh-2026-12-14.md). Sus builds y recorridos no constituyen aceptación artística.
- [Sistema de diseño vigente](../DESIGN.md). La paleta y reglas funcionales se mantienen; esta referencia cambia la composición pública.
