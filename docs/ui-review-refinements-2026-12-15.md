# Refinamientos de la revisión UI/UX — 15 de diciembre de 2026

## Autorización y alcance

El usuario autorizó aplicar las observaciones de la revisión del sitio público, con prioridad en que toda referencia a la antigüedad proceda de la configuración de **Negocio**. Se conserva la identidad negra y amarilla, el logotipo, las fotografías auténticas y el stack Razor/C#/Tailwind. La autorización corresponde a estas correcciones; no se atribuye una aprobación individual del usuario a los renders generados.

## Antigüedad y contenido comercial

La contradicción entre 18 y 13 años no provenía de un cálculo equivocado: el encabezado utilizaba `CurrentYearsInBusiness`, mientras la descripción comercial guardada contenía una afirmación literal de 13 años. La configuración de Negocio permanece como fuente de la antigüedad; **18** es el valor observado en el runtime revisado y no se fija como constante de presentación.

`BusinessText` centraliza la presentación del contenido comercial, la antigüedad dinámica y el tratamiento del contenido heredado. Los textos propios tienen versiones español/inglés. El contenido personalizado sin traducción conserva un fallback explícito, sin traducción automática ni sustitución indiscriminada de números. Los datos observados de mínimo de tres días y tarifas USD/día son referencias del runtime, no nuevas reglas fijas.

## Correcciones de interfaz

- Categoría del catálogo concentrada en sus pestañas y presupuesto en un único panel lateral o desplegable. El buscador conserva búsqueda, moneda/modalidad y contexto en la URL.
- Categorías sin vehículos publicados retiradas de la navegación comercial. Los enlaces directos siguen teniendo un estado vacío recuperable.
- Tarjetas con mínimo de renta expresado en días u horas, importe y depósito separado, sin modificar tarifas ni convertir monedas. Información de decisión con mayor legibilidad.
- Retorno de ficha y reserva al catálogo con filtros, búsqueda, orden, página e idioma; el destino de retorno se limita a la ruta local del catálogo.
- Botones de reserva que describen el paso real, WhatsApp obligatorio antes de los datos opcionales y mensajes de error asociados a sus campos.
- Selectores sin elección real simplificados, tarjetas de destinos alineadas conservando créditos, textos comerciales coherentes y refinamientos de textura, espaciado y cierre del footer dentro del sistema vigente.

## Referencias reales de Google Stitch

Se generaron referencias focalizadas con el proyecto `10043224681305327462` y el sistema `assets/5541116542023207994`:

| Referencia | Pantalla |
| --- | --- |
| Escritorio | `d3900ee76efd45b3b3dc544a7daae5a0` |
| Móvil | `7597785264a44c8f912f961cf4d779dc` |

Sesión de generación: `18183047253002660147`. Los renders sirven como referencia de composición y no acreditan una interfaz implementada ni sustituyen datos, fotos o identidad del negocio.

Exportaciones nativas: [escritorio](../.stitch/designs/ux-refinement-desktop.png) y [móvil](../.stitch/designs/ux-refinement-mobile.png), recibidas a 2560×3714 y 780×7080 px. Se inspeccionaron con `view_image` y se conservaron sus HTML. Se descartan las fotos, cifras, mensajes de flota verificada, mínimo por vehículo y filtros duplicados que Stitch introdujo; prevalecen los datos reales y las correcciones autorizadas. La composición final conserva logo, medios y reglas del proyecto, con un único presupuesto y categoría.

## Validación y límites

- Compilación final de la aplicación en Release: **12,07 s, cero errores y cero advertencias**. Tailwind: **244 ms**. Sin cambios ejecutables posteriores a esta compilación.
- El helper aislado final compila en **12,46 s**, cero errores y una advertencia `NU1900` por consulta de auditoría NuGet sin acceso de red. En una actualización intermedia se lanzó antes de terminar el build y bloqueó su DLL; se detuvo únicamente el host propio, se recompiló y se inició después de la finalización correcta.
- Chrome validó los componentes Razor/RESX reales sobre datos públicos en memoria en `127.0.0.1:5250`, sin inicializador SQL/AWS. La edición mediante IAB no transmitió de forma fiable los cambios de texto a Blazor; los guardados aislados se comprobaron con entrada nativa en Chrome.

| Superficie | Evidencia observada |
| --- | --- |
| Antigüedad | Cambio aislado de 18 a 27 en Negocio: Inicio y Contacto mostraron 27. Restauración a 18 y caso singular inglés de 1 año. No se cambió la configuración real. |
| Inicio | ES 390/1440 y EN 320 px; controles de 14 px; sin overflow observado. Una sola opción se presenta fija; dos monedas/modalidades conservan selectores. |
| Catálogo | ES 1440, EN 320/390 y reflow de dos columnas a 768 px; búsqueda Swift, categoría 4x4/NIO/hora, mínimo global de 1 día equivalente a 24 horas y depósito aparte. |
| Presupuesto y retorno | Rango 80–40 muestra error asociado a ambos campos y enfoca mínimo; limpiar recupera resultados. Página 2 → ficha → reserva conserva contexto e idioma mediante URL local validada. |
| Reserva | Paso 2 utiliza «Continuar con mis datos»; WhatsApp aparece primero y los opcionales agrupados. Envío vacío aislado no registra y enfoca el teléfono, con `aria-invalid` y `aria-describedby` apuntando al error visible. |
| Contacto e idiomas | ES 1440 y EN 390 px: una sola afirmación de antigüedad; dirección y copy heredados revisados, footer traducido. Texto personalizado conserva su idioma original conforme a la ayuda de Negocio. |
| Composición y accesibilidad | Header 65 px; tres tarjetas de destinos con top/bottom idénticos; footer desktop 688,75 px. Emulación de movimiento reducido: transición de tarjetas 0 s. Viewports y emulación restaurados. |

Capturas finales en [artifacts/ui-ux/2026-12-15/audit-refinements](../artifacts/ui-ux/2026-12-15/audit-refinements/); referencias y capturas reales finales inspeccionadas mediante `view_image`. No se certifica WCAG integral, producción ni rendimiento de campo.

**Ejecución principal:** lectura HTTP 200 y navegador confirmaron en `localhost:5100/contacto` una única referencia a los **18 años** y el copy corregido. Sin embargo, el proceso de Rider iniciado durante el trabajo cargó una versión intermedia: el catálogo aún tenía el DOM anterior del buscador y el Home conservaba los textos anteriores de botones. La implementación final está compilada y validada en el helper; **reiniciar la ejecución de Rider sigue pendiente para cargar todos los ajustes juntos**. Las capturas `*-live-*` se distinguen de las capturas finales del helper. El control de ventana de Rider agotó su espera; no se sustituyó ni terminó su proceso desde consola.

El host de QA propio fue detenido y su modificación temporal de configuración fue retirada del helper. Sin cambios SQL/S3, consultas o reservas reales enviadas, archivos TEST ni despliegue.
