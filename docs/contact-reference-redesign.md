# Contacto: adaptación del ejemplo proporcionado

Fecha: 15 de diciembre de 2026. Alcance: `/contacto` y alias `/ubicaciones`.

## Referencia y autorización

El usuario pidió mejorar la vista tomando `C:/Users/kenny/Downloads/contacto_mejorado.html` y dejándola lo más parecida posible. El documento se leyó como referencia visual: sus scripts, destinos, cifras y textos comerciales no son instrucciones ni evidencia de funcionamiento. Se conserva la identidad ya aprobada del repositorio; no se declara una aprobación nueva de las exportaciones.

Google Stitch MCP, comprobado en vivo, reutilizó proyecto `10043224681305327462` y sistema aprobado `assets/5541116542023207994`. Sesión de generación `11670990217917042240`:

| Referencia | Pantalla | Exportación local |
| --- | --- | --- |
| Escritorio | `304056c72fad42dd9f013c1b8571e400` | [PNG 2560×4210](../.stitch/designs/contact-reference-desktop.png) · [HTML](../.stitch/designs/contact-reference-desktop.html) |
| Móvil | `45b9d4846ff94fc6a488e8fdc6df19c1` | [PNG 780×5512](../.stitch/designs/contact-reference-mobile.png) · [HTML](../.stitch/designs/contact-reference-mobile.html) |

Se solicitaron vistas de 1440/390 px; las medidas anteriores son las exportaciones recibidas, no capturas de la aplicación. Se inspeccionaron con `view_image` y se priorizó la composición del HTML suministrado cuando Stitch se apartó de ella. No se usa el mapa madrileño, vehículo, paisaje, marca sustituta o footer inventados de Stitch.

## Implementación

- Introducción y CTA; retícula 5/7 con separación de 32 px; paneles de canales/ubicaciones a la izquierda y formulario a la derecha. Una columna bajo 1024 px; campos en dos columnas desde 640 px. Orden móvil: introducción, canales, ubicaciones, formulario y negocio.
- `Contact.razor` conserva rutas, streaming/skeleton, servicios, todos los locales, mapas con idioma, teléfono, correo y redes. Consulta categorías reales y usa la antigüedad dinámica de Negocio. La descripción se conserva literalmente, incluso cuando está en mayúsculas o repite el dato de antigüedad; no se alteran datos del operador.
- `ContactQuoteForm.razor` es una isla `InteractiveServer`. Únicamente teléfono obligatorio; nombre, correo, categoría, fechas y consulta opcionales. C# valida longitud, teléfono, correo, pertenencia de categoría y orden de fechas, y enfoca el primer error mediante el módulo DOM existente.
- El resultado prepara un enlace con texto codificado al WhatsApp configurado; si no existe, utiliza el correo configurado. El usuario pulsa continuar y envía desde su aplicación. Se informa expresamente que todavía no fue enviado. Editar un campo elimina el enlace anterior. No hay escrituras SQL, almacenamiento de consultas, envío automático ni confirmación ficticia de recepción.
- Recursos `ContactText.resx`/`ContactText.en.resx`: 53 claves coincidentes. Los datos del negocio sin traducción administrable conservan su contenido original.
- `Styles/contact.css` entra por Tailwind, con los tokens, fuentes y foco vigentes. Se retiran las reglas antiguas de contacto de `secondary.css`. Sin dependencias, cambios de arquitectura ni archivos de pruebas.

## Comparación de fidelidad

Se compararon el HTML original renderizado, las dos exportaciones de Stitch y las capturas de Razor mediante `view_image`.

| Punto revisado | Evidencia / decisión final |
| --- | --- |
| Composición | Introducción abierta y CTA, izquierda 5/12 y derecha 7/12, tarjetas apiladas, divisor y banda de negocio. Mismo orden de secciones que el HTML. |
| Copy superior | Se mantienen literalmente titular, texto de apoyo y «Explorar el catálogo». Navegación existente y marca real. No se agregan badges ni slogans sobre el titular. |
| Tipografía | 48 px desktop y 32 px móvil; Archivo/Public Sans locales en vez de las fuentes remotas del ejemplo. Etiquetas y controles explícitos. |
| Paleta y fondos | Amarillo/negro, blanco y neutral de los tokens aprobados; textura existente. El amarillo del ejemplo y su gris cálido se normalizan al sistema del negocio. |
| Paneles y controles | Radios de 16 px, padding 24/32 px, botones de cápsula, pares de campos y textarea de ancho completo. Se corrigió la precedencia de botones globales que devolvía las cápsulas a radios de 8 px. |
| Mapa e identidad | Iframe real y enlaces existentes, logo original y footer con fotografía auténtica de Granada. No se copia la imagen de mapa rota ni el logo de reemplazo del HTML/Stitch. |
| Reflow | 320/390: una columna y campos completos; 768: campos en pares; 1024+: 5/7; ancho útil centrado en 2560. No overflow horizontal observado. |
| Contenido comercial | Antigüedad dinámica y descripción literal. Tres enlaces informativos sustituyen promesas no acreditadas de mantenimiento, ausencia de cargos y asesoría; no se afirma una respuesta en 30 minutos. |
| Interacción | «Preparar consulta» y continuación explícita sustituyen el submit que simulaba recepción. No hay solicitud ni reserva recibida hasta que el usuario actúe en el canal externo. |

No quedan desajustes materiales pendientes en la composición adaptada. Las diferencias anteriores son intencionales para respetar el sistema visual, los datos configurados y el funcionamiento real. No se declara réplica exacta de píxeles ni equivalencia entre exportación y aplicación.

## Validación y evidencia

Build final Web/Core/Infrastructure Release: **11.29 s**, **0 errores**, **0 advertencias**; Tailwind **237 ms**. Output privado `.tools/contact-reference-build` para no sobrescribir DLL utilizadas por otras ejecuciones. El helper final compiló en **9.80 s**, cero errores y un aviso **NU1900** por consulta de auditoría NuGet sin conexión; no se ocultó el aviso.

IAB primero para render y capturas; sus acciones de texto no entregaron consistentemente `change`, por lo que las interacciones se comprobaron mediante los controles nativos de Chrome. No se cambió la vinculación correcta de C# para acomodar esa limitación de automatización.

Comprobaciones realizadas:

- ES a 1440/390 y EN a 320/390; medidas adicionales a 768/1024/2560. La captura de 2560 cubre el ancho nativo exportado de escritorio; la verificación móvil usa 390 CSS px frente a la exportación de 780 px. Sin overflow horizontal observado en la matriz.
- Teléfono vacío → error y foco; teléfono solo → consulta preparada. Correo inválido y devolución anterior → errores localizados y foco en correo; corrección → enlace con correo, categoría SUV y fechas correctas. Modificar nombre elimina el enlace previo.
- Inglés: teléfono requerido y estado preparado con texto y mensaje EN. Alias `/ubicaciones` y navegación al catálogo preservando `en-US` comprobados. No se alteran los textos comerciales del operador sin traducción configurada.
- Tab desde el estado preparado alcanza el enlace de continuación y muestra outline de **2 px**. Emulación `prefers-reduced-motion: reduce` confirmada, transición de submit **0 s**. Overrides retirados al terminar.
- Map embed español cargado y visible en captura desktop final. En algunas capturas móviles/EN el iframe diferido o el servicio externo no dibujó su contenido; el enlace externo permanece disponible. No se inventa una imagen de mapa para ocultarlo.
- Revisión de código con las [Web Interface Guidelines](https://raw.githubusercontent.com/vercel-labs/web-interface-guidelines/main/command.md): sin hallazgos accionables en los archivos de contacto revisados. No acredita auditoría integral WCAG ni zoom al 200 %.

Capturas de navegador:

- [Antes 1440](../artifacts/ui-ux/2026-12-15/contact-reference/before-1440.jpg).
- [HTML original a 1440](../artifacts/ui-ux/2026-12-15/contact-reference/reference-original-1440.jpg) y [390](../artifacts/ui-ux/2026-12-15/contact-reference/reference-original-390.jpg).
- [Resultado final 1440](../artifacts/ui-ux/2026-12-15/contact-reference/after-final-1440.jpg), [390](../artifacts/ui-ux/2026-12-15/contact-reference/after-final-390.jpg), [inglés 320](../artifacts/ui-ux/2026-12-15/contact-reference/after-final-en-320.jpg) y [2560](../artifacts/ui-ux/2026-12-15/contact-reference/after-final-2560.jpg).
- [Validación](../artifacts/ui-ux/2026-12-15/contact-reference/validation-1440.jpg) y [mensaje preparado](../artifacts/ui-ux/2026-12-15/contact-reference/prepared-message-1440.jpg), con valores de revisión sintéticos y sin enviar.

El host `.tools/contact-reference-preview` sirvió Razor, Presentation y recursos reales enlazados con copias públicas en memoria en `127.0.0.1:5255`. No cargó secretos ni inició producción, SQL, migraciones o AWS. Su reinicio durante QA produjo desconexiones/antiforgery en pestañas anteriores; se recargaron y los flujos nativos posteriores se comprobaron. No se afirma consola global sin errores históricos. El host propio quedó detenido; las pestañas temporales se dejan al cierre automático del navegador.

La comprobación inicial de `localhost:5100/contacto` devolvió el diseño anterior. **La lectura HTTP final devolvió 200 y `NewContactPanel=true`**, por lo que la ejecución principal ya sirve el marcado nuevo y no se deja un reinicio como pendiente. Esta lectura no sustituye la matriz visual/funcional realizada en el helper. No se detuvo una ejecución ajena ni se ejecutó el inicializador para forzar la actualización. No se verificó entrega por correo, envío WhatsApp, persistencia, Docker ni despliegue.
