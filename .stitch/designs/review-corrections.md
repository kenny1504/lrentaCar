# Correcciones de los prototipos de revisión

Estos HTML son propuestas visuales procedentes de Google Stitch, no la aplicación Blazor ni evidencia de operaciones de backend. Los originales de Stitch se conservan sin cambios. No se han guardado vehículos, enviado consultas ni descargado fotografías a disco.

Cobertura: `home-desktop-review.html`, `home-mobile-review.html`, `admin-desktop-review.html` y `admin-mobile-review.html` (editor completo).

| Antes | Después |
| --- | --- |
| Logo e imágenes sustituidos por recursos generados o placeholders | URL públicas originales de L Rent A Car según el vehículo y el logo; `object-contain` y proporciones conservados. |
| Imagen de logo dentro del enlace Catálogo del menú desktop | Texto Catálogo, con enlace y estilo conservados. |
| Logo administrativo sobre fondo claro | Fondo oscuro con padding y radio moderados para su legibilidad. |
| Zoom bloqueado en el catálogo móvil | Viewport `width=device-width, initial-scale=1`, sin restricciones de zoom. |
| Avatar de cuenta inexistente en el catálogo móvil | Avatar retirado; se conserva Menú. |
| Filtros públicos incompletos que cambiaban el contexto de moneda/modalidad sin actualizar tarifas | Retirada la simulación; formularios identificados como composición visual y sin envíos. El disclosure móvil sí abre y cierra. |
| Confirmación administrativa que podía parecer una escritura efectiva | Mensaje identificado como ejemplo de confirmación. |
| Conteo administrativo de un subconjunto ambiguo | Tres vehículos identificados como muestra; la búsqueda local cuenta únicamente esas filas. |
| Búsqueda móvil por características y placeholders imprecisos | Marca o modelo, puntos suspensivos tipográficos y Sin límite. |
| Editor móvil con avatar, zoom bloqueado y nombre Admin Panel | Avatar retirado, zoom permitido y nombre Administración/Editar vehículo. |
| Equipaje inventado de dos maletas y descripción comercial no confirmada | Cinco piezas según la semilla; descripción vacía. Año y combustible continúan sin especificar. |
| Kilometraje que podía parecer un dato real inválido | Se conserva la composición de error, identificada explícitamente como ejemplo de validación. No establece kilometraje del vehículo. |
| Subida de imágenes habilitada pese al estado Cambios sin guardar; aceptación genérica de imágenes | Input bloqueado en ese estado y formatos JPG/PNG/WebP, conforme al flujo existente. Texto aclara que la subida exige guardar primero. |
| Checkbox de portada que aparentaba permitir retirar la única portada | Portada actual identificada como estado, sin prometer una operación inexistente. |
| Formulario administrativo móvil que podía navegar al enviarse | Envío impedido; no hay guardado, eliminación ni validación de backend simulados. |

## Cinco puntos de control

1. **Autenticidad:** todos los `img` de los cuatro review HTML referencian los objetos originales indicados; no quedan `aida`, `placeholder` ni `generated` en sus URL. La cuarta pantalla aporta otras dos referencias auténticas, para un total de catorce.
2. **Contenido:** nombres, transmisión, capacidad, equipaje, tarifas y mínimos mostrados corresponden a la semilla autorizada; no se añadieron años, combustible, seguros, disponibilidad, reservas, pagos ni testimonios. El kilometraje inválido del editor es exclusivamente un ejemplo visual de validación identificado.
3. **Identidad y composición:** se conservan negro/amarillo, jerarquía, layout, marcos y copy principal de Stitch. El hero móvil no incorpora eyebrow ni claims adicionales.
4. **Accesibilidad:** zoom móvil habilitado; imágenes contenidas sin recorte; el logo conserva contraste. La aprobación del concepto no constituye una certificación WCAG del export.
5. **Límites del prototipo:** enlaces `href="#"` y acciones Agregar/Editar/Cerrar sesión son referencias visuales a capacidades existentes. No ejecutan autenticación ni escritura. Filtros completos, rutas, validaciones, estados y datos deberán enlazarse a los componentes C# existentes durante la implementación aprobada.

Verificación realizada: lectura estática de HTML, comparación con `Seed/catalogue.json`, parser de imágenes y sintaxis del reparador Python. La revisión visual en navegador se registra por separado en el informe principal.
