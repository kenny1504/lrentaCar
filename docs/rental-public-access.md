# Contratación digital mediante QR

Alcance autorizado el 23 de diciembre de 2026: el documento y su PDF terminan con un QR y la leyenda «Escanea este código y consulta tu contratación en formato digital». El destinatario puede consultar sin cuenta la misma información impresa y las fotografías de evidencia adjuntas a esa contratación. Por corrección explícita del usuario, no se usan imágenes del catálogo como sustituto. El vehículo muestra nombre/modelo, placa, año y tracción registrados, sin inventar faltantes. Documento y vista terminan con «Sistema desarrollado por **www.ksoftech.com**», enlace `https://www.ksoftech.com/`. Todo dispone de recursos ES/EN.

## Enlace y datos

`IRentalPublicLinkService` usa ASP.NET Core Data Protection existente, con propósito exclusivo `LRentACar.RentalPublicAccess.v1`. El identificador no aparece en claro; un enlace modificado o no válido se rechaza antes de consultar la contratación. La URL se construye exclusivamente desde `Seo:PublicBaseUrl`, que debe ser un origen HTTPS público sin ruta, credenciales, query ni fragmento. No se utiliza Host ni Forwarded-Host para el QR. La generación PNG es local con QRCoder 1.10.0, ECC M, margen blanco y paleta RGB compatible con PDFsharp Core. No se envían enlaces ni datos a generadores externos. Su licencia MIT se entrega con Infrastructure.

La ruta SSR `/contratacion/{token}` es de solo lectura. El servicio proyecta campos de la presentación impresa, estado y metadatos mínimos de evidencias. No entrega entidades administrativas, notas internas, documentos/fotografías de identidad o licencia, rutas de almacenamiento, claves físicas ni versiones de concurrencia. Los datos de cliente, tarifa y contratación respetan los snapshots existentes. Año y tracción proceden de la ficha registrada del vehículo, como en el documento actual; no se crean nuevos snapshots para esos dos campos.

El enlace es una credencial de lectura: quien lo posee puede consultar el documento. No impide que el destinatario lo comparta. No tiene vencimiento ni revocación individual para conservar la utilidad del QR impreso. Generar otro PDF crea otro enlace válido para la misma contratación y no invalida los anteriores. Conservar las claves persistentes de `Data:Directory/keys` y el mismo ApplicationName `LRentACar`; la rotación normal preserva las claves anteriores. Borrar o perder ese directorio invalida los enlaces antiguos. Las réplicas necesitan el mismo almacén de claves.

## Fotografías de evidencia

`/contratacion/{token}/imagenes/{photoId}` exige un token válido y comprueba en el servidor que el identificador de foto pertenece a la contratación resuelta y no ha vencido. Reutiliza `IRentalEvidenceService.OpenReadAsync`, que filtra pertenencia/vencimiento antes de abrir el disco. Foto ajena, borrada, vencida, inexistente o token inválido reciben 404. No se usa un rentalId de la URL ni se modifica la autorización de las rutas administrativas.

Las imágenes se transmiten desde almacenamiento local privado mediante stream, con tipos permitidos JPEG/PNG/WebP, límite de tamaño vigente, `nosniff` y disposición inline sin nombre de archivo privado. Cada foto se puede abrir completa en otra pestaña mediante el mismo acceso protegido. Se conserva el vencimiento original de dos meses de calendario desde el registro de la contratación, su limpieza y carácter opcional. Al vencer, la información digital de la orden sigue disponible; sus evidencias dejan de mostrarse. No se mueve ningún archivo a wwwroot o S3.

Esta lectura mediante bearer es la excepción explícitamente autorizada por el usuario a la restricción anterior de evidencias solo administrativas. La autorización no permite consultar las fotografías de otras órdenes ni los adjuntos del expediente del cliente.

## Protección HTTP y operación

Vista, fotografías y respuestas de error/rechazo reciben `private, no-store, max-age=0`, `Pragma: no-cache`, `Referrer-Policy: no-referrer`, `X-Robots-Tag: noindex, nofollow, noarchive, nosnippet`, DENY y `frame-ancestors 'none'`. Las imágenes añaden sandbox/default-src none. La página no genera canonical, OG, datos estructurados ni metadatos con el token. No se añade al sitemap; robots excluye `/contratacion`. Los cambios de idioma realizan navegación completa y conservan el enlace. El crédito externo no recibe Referer.

El límite compartido de vista y fotografías es 30 solicitudes por IP/minuto por instancia, sin cola; un rechazo conserva 429 y Retry-After. Se usa RemoteIpAddress después del procesamiento de proxies de confianza existente, nunca X-Forwarded-For directo. El límite no sustituye controles de carga del proxy si se amplía el despliegue a varias réplicas.

Los errores propios registran solo el tipo de excepción; el filtro de Hosting.Diagnostics evita logs ordinarios de URL completas desde la aplicación. El operador debe excluir o redactar esta ruta en logs de acceso, analítica, APM y proxy externos, y servir el dominio por HTTPS. Respaldar claves y evidencias junto con la configuración de persistencia existente. No se requieren migraciones, cambios SQL ni nuevos secretos.

## Diseño y verificación

Referencia Stitch: proyecto `10043224681305327462`, sistema `assets/5541116542023207994`, sesión `10993227140621212633`, pantallas escritorio `e392db6ca8de4f148f89c831c570e9d2` y móvil `d908d245490c4673b53a391d9868cf72`. Se reutiliza el documento Razor real, logo y tokens aprobados. Se cambia la galería de catálogo propuesta por evidencias a petición del usuario; se eliminan datos/horas/condiciones inventados y los enlaces ficticios del concepto. Fondo soft, documento y galería blancos, divisores finos, tipografía local y distribución 2:1 desde escritorio; una columna en móvil.

Validación local completada:

- Web/Core/Infrastructure y host visual, Release final: **0 errores y 0 advertencias**. Tailwind: **362 ms** en la última compilación completa. Se usó SDK local y artefactos aislados, sin reiniciar Rider ni listeners ajenos.
- PDF ES/EN de dos páginas y caso extenso de cinco páginas: QR, instrucciones y crédito íntegros al final. Los tres QR rasterizados a 200 dpi se decodificaron con coincidencia exacta de URL e idioma. La nota interna sintética no se exporta. PDFs, imágenes de la última página y registros de comprobación en `artifacts/ui-ux/2026-12-23/rental-qr/` (solo datos sintéticos).
- HTTP sin identidad: orden e imagen propia 200; fotografía ajena o inexistente, enlace alterado, GUID directo y token ausente 404. La pantalla 404 conserva cuerpo propio sin mostrar errores internos. Idioma inglés y orden sin evidencias comprobados; todos los casos conservaron no-store/no-referrer/noindex. La respuesta de la imagen conserva sandbox y tipo PNG. Registro en `http-verification.json`.
- Límite: 30 consultas aceptadas y la siguiente 429 con cuerpo y `Retry-After: 60`, sin que la reejecución de errores cambie el resultado. Registro en `rate-limit-verification.json`.
- Navegador IAB sobre Razor real: 1440 px con dos columnas de aproximadamente 789/395 px; 390 y 320 px con una columna, sin desbordamiento horizontal observado. ES/EN conserva token, referencia y datos al cambiar de idioma. Año 2024 y tracción 4x4 son ejemplos explícitos del adaptador, no datos reales del negocio. Evidencias servidas por su endpoint y estado sin fotografías comprobados. Las tres imágenes del fixture son píxeles sintéticos de 68 bytes, no fotografías reales del vehículo.
- Teclado: enlaces de idioma y fotografías operables, foco visible de 2 px. Movimiento reducido emulado: sin animación. Consola sin errores observados en la vista pública e inválida.
- Impresión HTML: emulación de medio print oculta administración y barra del diálogo, permite overflow de la hoja, conserva QR de 45 mm y `break-inside: avoid`. Chrome generó un PDF A4 de dos páginas desde ese HTML. Esta comprobación no sustituye una impresión física.

La revisión visual comparó las referencias Stitch guardadas con las capturas del navegador y la última página PDF renderizada. Diferencias intencionales y ajustes:

| Aspecto | Aplicación de la referencia |
| --- | --- |
| Marca y paleta | Logo original, tipografía local y tokens aprobados sustituyen el logo ficticio y recursos externos del concepto. |
| Estructura | Se mantiene documento/galería 2:1 en escritorio y apilado en móvil; se reutiliza el encabezado real del documento para conservar la misma información. |
| Texto y datos | Solo etiquetas ES/EN y datos guardados; se retiran horas, precios y condiciones inventados. Se muestran año/tracción registrados. |
| Imágenes | A petición del usuario se sustituyen las fotos de catálogo por evidencias de la orden, sin recortar; captions accesibles y apertura completa. |
| Estado y crédito | Badge existente del sistema y un único crédito en el pie público; la versión impresa conserva su propio crédito final. |
| QR | Se corrigió el PNG monocromo que PDFsharp Core rechazaba por una paleta RGB compatible; bloque legible completo en PDF normal y extenso. |
| Estado inválido | Se muestra solo ante error real, con 404 y cuerpo propio. En .NET 10 el estado se fija en OnStarting con streaming deshabilitado para que SSR no descarte esa vista. |

Las comprobaciones del host `.tools/visual-preview` usan datos y fotografías sintéticos, servicios reales de documento/enlaces/lectura pública y adaptadores de almacenamiento en memoria, sin SQL/AWS ni cuenta real. El host utiliza claves efímeras: sus enlaces de ejemplo dejan de servir al detenerlo; producción mantiene las claves persistentes existentes. El aislamiento de imágenes se comprobó por HTTP; la expiración conserva los filtros del servicio y SQL existentes, sin adelantar el reloj del servidor ni modificar datos. El host no acredita persistencia SQL, permisos de disco del servidor, proxy, despliegue o lectura física desde un teléfono. No se crearon archivos de pruebas automatizadas. Host temporal detenido y ajustes de viewport/impresión retirados al terminar.
