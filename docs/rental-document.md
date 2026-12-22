# Documento de contratación

Incremento solicitado y autorizado el 22 de diciembre de 2026. Desde la acción de documento de cada contratación se abre una vista previa en un modal, con descarga directa de PDF. Disponible en español e inglés para los tres estados del servicio.

## Contenido y datos

La vista previa y el PDF utilizan `RentalDocumentPresentation`, con las mismas etiquetas, formatos y cálculos. El servicio consulta `IAdminRentalService`; los componentes no consultan SQL. Se incluyen número/estado, fechas de registro y actualización en Managua, origen, snapshot del cliente, vehículo/placa, fechas/lugares/indicaciones, lecturas de entrega, recargos desglosados, tarifa, duración, mínimo, seguro e importes. Los campos históricos ausentes se identifican como no registrados.

El usuario exige una sola moneda por documento y prohíbe conversiones. Se utiliza la moneda guardada de la contratación. Renta y recargos forman el total del servicio. En USD, el depósito guardado en USD se presenta en el detalle y se suma en una única cifra final según el cálculo existente; un depósito histórico desconocido no se sustituye por cero. En NIO, el documento excluye el depósito guardado en USD y destaca únicamente el total del servicio en NIO; no muestra ninguna expresión de suma entre monedas. El depósito original permanece en la gestión administrativa. No se recalculan las condiciones con las tarifas vigentes. Nombre y contacto del negocio proceden de su configuración actual y se identifican como contacto actual. No se incorporan cláusulas, firmas, impuestos, pagos recibidos ni nuevas reglas comerciales. Por corrección expresa del usuario, se excluyen las notas internas y cualquier imagen, listado, referencia o fecha de archivos adjuntos. Estos datos se conservan únicamente en su gestión administrativa existente.

## Diseño y acceso

Referencia real de Google Stitch: proyecto `10043224681305327462`, sistema aprobado `assets/5541116542023207994`, pantalla `8e3e37df476a49e4b5c67f76e4031d14`, sesión `10086865510531295085`. Exportaciones en `.stitch/designs/rental-document.html` y `.stitch/designs/rental-document.png`. Hoja blanca con logotipo original, título/número/estado, acento amarillo y secciones con divisores. Se conserva el shell real y se descartan el logo/datos/horas ficticios del concepto. El modal mantiene su barra de descarga/cierre visible y reordena campos en móvil.

Se reutiliza el diálogo nativo y la interoperabilidad existente de foco/Escape. Un único modal atiende las filas y tarjetas. La interoperabilidad adicional solo realiza `fetch` de la descarga y entrega un Blob al navegador, con liberación de su URL. Los estados de carga, error, reintento y descarga están localizados.

`GET /admin/contrataciones/{id}/documento.pdf?lang=es|en` exige rol Administrator, devuelve PDF con disposición de descarga y cabeceras privadas/no-store/nosniff/noindex, o 404 para un registro inexistente. Los fallos presentan un mensaje recuperable sin datos internos. El PDF se genera en memoria; no se guarda en disco ni S3 y no modifica la contratación. No requiere migraciones.

PDFsharp/MigraDoc Core 6.2.4 (MIT comprobado en los paquetes) utiliza fuentes TTF y el logotipo ya incluidos en la aplicación; no necesita navegador, fuentes del sistema, JavaScript de negocio ni dependencias gráficas de Windows. Su dependencia es necesaria para generar un archivo PDF real con paginación en Windows/Linux. Se fija `System.Security.Cryptography.Pkcs` 10.0.15 para corregir los avisos de seguridad de la dependencia indirecta antigua, sin desactivar la auditoría NuGet. La aplicación no incorpora firmas ni cifrado de documentos.

## Verificación

Compilación local Release de la solución final: **11,58 s, 0 errores/0 advertencias**; Tailwind **302 ms**. `node --check` y `git diff --check` correctos. El helper existente compila los componentes y el renderer reales con datos sintéticos en memoria, sin SQL ni AWS.

Navegador: ocho recorridos ES/EN a 320/390/1280/1440 px, sin desbordamiento del documento, modal o tabla. Se comprobaron apertura, foco inicial en el título, Shift+Tab/Tab entre cierre y descarga, Escape y retorno al disparador, barra persistente al desplazar y controles de 44 px. La columna de acciones fue ampliada de forma acotada para que Ver/Documento/Editar quepan completos. La descarga desde IAB produjo un PDF real; dos bloqueos del conector al simular un fallo de red impidieron completar esa simulación en IAB. Se utilizó Chromium aislado mediante Playwright como alternativa para la revisión responsive y de teclado; no se modificó el perfil del usuario.

La revisión final posterior a las correcciones verificó el resumen ES/EN y las descargas reales: **USD 217.50** como cifra calculada y **NIO 4,394.91** como total del servicio, sin importes USD en el documento NIO ni expresiones de suma. Las notas internas y referencias a adjuntos permanecen fuera de la vista previa y del PDF. Los archivos descargados presentan firma `%PDF-1.7`, fuentes incrustadas y páginas A4; la página final NIO fue rasterizada con Poppler e inspeccionada con `view_image`, sin recortes ni secciones retiradas. Se comprobó además un fallo de descarga forzado en Chromium, su alerta y un reintento con descarga completada.

Controles HTTP del endpoint real sobre el helper: 200 PDF con disposición de descarga y caché privada/no-store; GUID inexistente 404 y acceso anónimo sintético 401. Estos controles no prueban credenciales de producción. Reportes `browser-verification.json`, `final-browser-verification.json` y evidencias PDF en el directorio de artefactos.

[Vista previa NIO de escritorio](../artifacts/ui-ux/2026-12-22/rental-document/final-nio-es-1440.png) · [Móvil EN](../artifacts/ui-ux/2026-12-22/rental-document/final-nio-en-390.png) · [Página final PDF NIO](../artifacts/ui-ux/2026-12-22/rental-document/final-nio-es-page2.png).

### Comparación visual

Referencia nativa de Stitch 2560 × 2048 y capturas reales de 1440 y 390 inspeccionadas con `view_image`. El concepto completo incluye un shell ficticio a escala grande; la implementación utiliza el shell real del producto y su modal de 1024 px, verificado además a 1280 y 320 px.

| Punto | Referencia y adaptación comprobada |
| --- | --- |
| Composición | Tabla atenuada, barra fija y hoja blanca desplazable conservadas. |
| Marca y paleta | Logo original completo; blanco, negro y amarillo existentes. Se descarta el logo recreado de Stitch. |
| Tipografía | Jerarquía de título, número, secciones y etiqueta/valor; Barlow/Barlow Condensed locales en PDF. |
| Contenido | Datos guardados ES/EN; se excluyen notas y adjuntos por la corrección expresa del usuario. No se copian valores ni horas ficticias. |
| Responsive | Dos columnas de campos en escritorio, una en móvil, descarga y cierre alcanzables. |
| Acciones | Iconos coherentes y controles de 44 px; se corrigió el recorte de Editar en la tabla. |

El cambio de copia frente al concepto es deliberado: título descriptivo del documento, nombres de las secciones según los datos reales y las exclusiones solicitadas. Sin desvíos visuales pendientes observados en esos puntos. Evidencias en `artifacts/ui-ux/2026-12-22/rental-document/`.

No se crearon archivos de pruebas. Las comprobaciones de memoria no acreditan sesión del operador con datos reales, persistencia SQL, ejecución Docker/Linux, reinicio de Rider ni publicación. La aplicación del operador debe reiniciarse para cargar el código nuevo.
