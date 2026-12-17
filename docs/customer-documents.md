# Documentos privados de clientes

Por instrucción explícita del usuario, los expedientes de identidad y licencia se guardan en una carpeta privada dentro del repositorio local, excluida del seguimiento Git. Las fotografías públicas de vehículos y el logotipo mantienen su integración S3 existente.

Cada carga crea un archivo GUID inmutable con `FileMode.CreateNew`: nunca sobrescribe una versión anterior. No hay operación de eliminación. La base guarda clave del archivo, tipo, tamaño, fecha UTC y vínculo al cliente. No se guardan nombres originales ni URL públicas. Las contrataciones conservan referencias a las versiones utilizadas.

## Directorio y persistencia

| Entorno | Directorio |
| --- | --- |
| Desarrollo Rider | `App_Data/customer-documents` en la raíz del repositorio, mediante `CustomerDocuments:Directory = ../../App_Data/customer-documents` relativo al ContentRoot Web. |
| Docker del proyecto | `/app/data/customer-documents`, dentro del volumen persistente `lrentacar-data`; deriva de `Data:Directory = /app/data`. |
| Otra instalación | `CustomerDocuments:Directory` puede indicar una ruta absoluta o relativa al ContentRoot. Si se omite, usa `Data:Directory/customer-documents` y, si Data no está configurado, `App_Data/customer-documents` bajo el ContentRoot. |

`.gitignore` excluye expresamente `/App_Data/` y también todas las carpetas `**/App_Data/`. La carpeta no se versiona, no se copia como recurso web y no forma parte de los archivos reemplazados por una actualización de código. `.dockerignore` excluye App_Data del contexto de construcción. No agregar archivos de expedientes con `git add -f` ni configurar herramientas de publicación para limpiar esta carpeta o el volumen.

La aplicación rechaza una carpeta dentro de `wwwroot`. El operador debe conservar los permisos de lectura y escritura del proceso y restringir acceso al resto de usuarios del sistema. En Linux, las nuevas carpetas se crean con permisos 0700 y los archivos 0600; en Windows se heredan las ACL del directorio. Las ACL de un directorio existente deben verificarse por el operador.

## Acceso y validación

- Fotografías JPEG o PNG, máximo 8 MiB por archivo. Se valida tipo declarado, tamaño recibido y firma de contenido; las imágenes no se decodifican ni transforman.
- Los nombres son GUID generados por el servidor. Las lecturas comprueban que la clave coincide exactamente con el GUID y la extensión del registro; no se aceptan rutas del navegador ni rutas relativas dentro de los metadatos.
- La descarga pasa por `/admin/clientes/documentos/{id}` y exige el rol `Administrator`. Se transmite únicamente el archivo vinculado a la base y se contrasta su tamaño.
- Las descargas son adjuntos con `private, no-store`, `nosniff`, `noindex` y CSP restrictiva. No se expone el directorio físico a la interfaz.
- Si falla SQL después de guardar un archivo, se conserva el archivo privado sin vínculo; se informa el fallo. No se borra ni sobrescribe un archivo para intentar recuperar la operación. El operador puede revisar este caso conservando los respaldos.

## Respaldo y verificación

Respaldar conjuntamente SQL Server y la carpeta `App_Data/customer-documents`, o el volumen `lrentacar-data` en Docker. Los archivos ignorados por Git **no quedan respaldados por un commit**. Conservar nombres GUID, permisos y relación con la base al restaurar. No copiar expedientes al repositorio versionado, logs o capturas.

Una actualización de código conserva la carpeta por estar fuera de los recursos publicados y excluida de Git. Esto no protege frente a borrar manualmente el checkout, limpiar archivos ignorados o eliminar el volumen Docker; el respaldo independiente sigue siendo necesario. La política de retención y eliminación debe definirla el negocio antes de incorporar borrado de expedientes.

La compilación local no acredita el montaje o los permisos del servidor Docker. La documentación distingue esa comprobación del almacenamiento local. No se utilizaron documentos personales reales para desarrollar esta función.
