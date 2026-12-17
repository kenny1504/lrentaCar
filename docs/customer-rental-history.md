# Historial de contrataciones por cliente

Incremento solicitado el 17 de diciembre de 2026. En `/admin/clientes`, **Ver historial** abre `/admin/clientes/{id}/contrataciones`; no requiere buscar de nuevo en el listado global de contrataciones.

## Comportamiento

- Nombre y WhatsApp del cliente seleccionado, con acceso al expediente.
- Número y fecha/hora de registro de cada contratación (zona `America/Managua`), vehículo conservado en el snapshot, fechas de retiro/devolución sin horas, estado y total del servicio.
- Incluye confirmadas, completadas y canceladas, de más reciente a más antigua, con orden secundario estable por ID.
- El total conserva su moneda e incluye renta más recargos. El depósito se consulta separado en el detalle; no se suma ni convierte en el historial.
- Páginas de 25 para recorrer todas las contrataciones. El historial resumido de hasta 100 del editor existente no determina estos resultados.
- Volver conserva la búsqueda y página de Clientes. Ver detalle permite regresar a la página del historial desde la cual se abrió; el retorno contextual exige que el ID coincida con el cliente de la contratación.
- Estados de carga, error con reintento, cliente inexistente e historial vacío. Interfaz y nombres accesibles en español e inglés.

## Implementación

`RentalListFilter.CustomerId` añade un filtro opcional por FK antes del conteo y paginación de `AdminRentalService.GetRentalsAsync`. Sin filtro conserva el listado global existente; un GUID vacío no omite la condición. Los registros se leen sin tracking, sin modificar estados, fechas, expediente, solicitudes o disponibilidad. No requiere migración ni cambios de base de datos.

La nueva ruta conserva autorización `Administrator`, layout y componentes de listados existentes. El encabezado reutiliza `GetCustomerAsync`; la lista efectiva se obtiene de la consulta paginada. Los componentes Razor no consultan EF directamente. Los parámetros de retorno se construyen con `QueryHelpers` y solo apuntan a rutas locales conocidas.

## Referencia visual y adaptación

Stitch MCP comprobó el sistema aprobado `assets/5541116542023207994` y generó `a391c8c7f16b418fbc0500238e6f2f3b`, sesión `13097891015431806787`, en el proyecto `10043224681305327462`. Referencia descargada mediante `download_file`: [PNG](../.stitch/designs/customer-rental-history.png) y [HTML](../.stitch/designs/customer-rental-history.html), 2560 × 2048. Se inspeccionó el PNG con `view_image` antes de implementar.

Se conserva la composición contexto → tabla → nota → paginación. Adaptaciones deliberadas: logo y navegación reales, títulos/tipografía del producto, indicadores de estado vigentes, fechas de retiro/devolución sin horas y datos reales obtenidos por servicios. El boceto usa tres filas de muestra con un contador ficticio; la aplicación presenta hasta 25 filas efectivas y el contador de la consulta. No se adoptan datos del generador, nuevas políticas ni pagos. La composición móvil reutiliza el patrón de listados aprobado.

## Validación

Revisión estática independiente: filtro exacto por cliente, todos los estados, snapshots, orden, paginación y permisos sin bloqueos. Se corrigieron los nombres accesibles para incluir las etiquetas visibles de las acciones y se usó SVG real para la flecha de regreso.

Compilación final Web/Core/Infrastructure Release con SDK local .NET 10: **16,18 s, 0 errores y 0 advertencias**. Tailwind integrado: **394 ms**. El host aislado con Razor real compiló también sin errores/advertencias. `git diff --check` limpio y mismos identificadores de recursos en ES/EN. Se preservan los cambios ajenos del checkout.

Navegador IAB, con el adaptador existente y datos exclusivamente en memoria:

- Buscar cliente → Ver historial → 25 resultados en página 1 → 3 en página 2 → Ver detalle → regreso a página 2 → regreso a Clientes con la búsqueda conservada.
- Los tres estados, tres vehículos, USD/NIO y total con recargos aparecen desde los snapshots. Otro cliente solo muestra su propia contratación; un tercero muestra el estado vacío.
- Cambio de idioma ES → EN conserva historial/página/búsqueda; el regreso a Clientes conserva EN.
- Anchos **320/390/768/1440/2560 px**, sin desbordamiento horizontal del documento observado. Tabla en escritorio y registros apilados en anchos menores; acciones móviles medidas de **44 px**.
- Enter activa la paginación; Tab/Shift+Tab mantienen navegación y foco visible de **2 px**. Con `prefers-reduced-motion: reduce`, animación y transición medidas en **0 s**; la emulación se retiró al terminar.
- HTTP local adicional: página 0 ajusta a primera y 999999 a última; GUID vacío muestra cliente inexistente y cero contrataciones (estado HTTP 200 del patrón existente). La identidad anónima del preview recibe 401. Sin contexto o con cliente ajeno, el detalle conserva su regreso al listado global; un contexto válido preserva todos los parámetros de retorno.

Capturas obtenidas desde el navegador e inspeccionadas con `view_image` junto con el PNG de Stitch: [escritorio ES 1440](../artifacts/ui-ux/2026-12-17/customer-rental-history/history-es-1440.jpg), [tamaño nativo EN 2560](../artifacts/ui-ux/2026-12-17/customer-rental-history/history-en-native-2560.jpg), [móvil ES 390](../artifacts/ui-ux/2026-12-17/customer-rental-history/history-390.jpg), [móvil EN 390](../artifacts/ui-ux/2026-12-17/customer-rental-history/history-en-390.jpg) y [vacío EN 390](../artifacts/ui-ux/2026-12-17/customer-rental-history/history-empty-en-390.jpg).

### Comparación visual final

| Punto | Referencia y resultado | Adaptación/corrección |
| --- | --- | --- |
| Composición | Regreso/título → contexto del cliente → tabla → nota → paginación en ambos. | Se conserva el contenedor y ancho máximo del layout real. |
| Identidad y tipografía | Superficies claras, líneas finas y jerarquía compacta. | Logo auténtico, sidebar y fuentes existentes; Clientes queda activo. No se adopta la marca de texto inventada por Stitch. |
| Datos y fechas | Número/registro, vehículo, retiro y devolución identificados. | Sin horas inventadas de retiro/devolución; registro en Managua y formatos según cultura. |
| Estados y acciones | Tres estados con texto y acceso al detalle por fila. | Indicadores existentes con punto, acciones de al menos 44 px y nombres accesibles que incluyen el texto visible. |
| Importes y pie | Total junto a su moneda, nota y contador/paginación. | Contador real de contrataciones, renta más recargos y depósito separado; se corrigió la etiqueta heredada de clientes. |
| Responsive | Misma información disponible en registros apilados. | Sin overflow observado a 320/390/768; vista nativa 2560 y escritorio 1440 comprobados. |

Revisión de copy sobre el primer viewport: título y acciones de la referencia conservados; subtítulo adaptado a la solicitud del usuario y metadatos provenientes del servicio. Las diferencias deliberadas figuran arriba; no quedan discrepancias materiales pendientes en esta composición adaptada al sistema vigente. No se afirma réplica pixel por pixel del boceto.

Las primeras capturas inmediatas al cambiar viewport podían conservar dimensiones de captura previas o el inicio de la animación de entrada. La captura final ES 1440 se tomó después de observar el layout con opacidad 1 y dimensiones correctas; no se usa una captura recortada como evidencia final.

La revisión independiente final de código no dejó bloqueos. No se crearon archivos de pruebas ni se escribió en SQL; login/persistencia real, Docker, dispositivos físicos y conformidad WCAG completa no quedan acreditados. El host aislado y los cambios de viewport se retiran al terminar; Rider y el despliegue permanecen sin reiniciar/publicar.
