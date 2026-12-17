He diseñado la pantalla de administración de **Categorías** para **L Rent A Car** (`Categorías — Administración | L Rent A Car`) utilizando el sistema de diseño aprobado y el shell de administración con barra lateral compacta.

### Puntos clave del diseño
- **Encabezado y navegación**: Mantiene la barra lateral ligera con **Categorías** como sección activa, el título **Categorías**, subtítulo explicativo y el botón principal **+ Agregar categoría** (objetivo táctil mínimo de `44px`).
- **Lista maestra (izquierda)**: Filas compactas con nombres neutrales de marcador de posición (`Categoría A` a `Categoría D`), metadatos de identificador y orden (`ID: categoria-a · Orden: 1`), acciones **Editar** y **Eliminar**, y el registro activo claramente marcado con la insignia **Editando**.
- **Editor contextual (derecha)**: Encabezado **Editar categoría** (con indicación de cambio a *Nueva categoría* al crear), campos **Nombre**, **Identificador de filtro** con texto de ayuda y validación en línea, **Orden**, y botones **Guardar categoría** y **Cancelar edición**.
- **Guía marginal anotada**: Notas breves y ordenadas sobre el comportamiento responsivo (el editor pasa arriba de la lista y recibe el foco en pantallas estrechas) y los estados de carga, vacío, error y confirmación de cambios sin guardar o eliminación.

Este patrón maestro-detalle queda listo como base compartida para los módulos CRUD de **Ubicaciones** y **Redes sociales**. ¿Deseas ajustar algún detalle o continuar con la siguiente pantalla?

Sugerencia de Stitch: Diseñar Ubicaciones (CRUD) con este mismo patrón

Sugerencia de Stitch: Diseñar Redes sociales (CRUD) con este mismo patrón

Sugerencia de Stitch: Ajustar algún detalle de Categorías
