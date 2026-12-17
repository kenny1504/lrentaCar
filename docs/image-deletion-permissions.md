# Eliminación de imágenes: bloqueo por cuarentena IAM

## Eliminación del sistema independiente de S3 — 15 de diciembre de 2026

El usuario autorizó expresamente retirar las referencias de la base de datos aunque no se pueda borrar el archivo físico. `RentalCatalogService` y `ExploreService` ahora confirman primero la eliminación SQL y, con la transacción y el contexto ya liberados, ejecutan `ImageStorageService.TryDeleteAsync` como limpieza independiente. Se aplica tanto a fotografías individuales como a la eliminación completa de vehículos y destinos. Un rechazo de S3 ya no revierte el borrado del sistema. Las validaciones de publicación permanecen: una fotografía mínima para un vehículo publicado y tres para un destino publicado.

Los diálogos en español e inglés explican que la imagen deja de mostrarse en el sistema y que el archivo puede permanecer en el almacenamiento. Los fallos físicos se registran en logs. No se creó una cola de limpieza ni se promete una eliminación automática posterior: el objeto que S3 rechace puede seguir accesible mediante su URL anterior, aunque ya no figure en las galerías del catálogo. El reemplazo del logotipo ya guardaba la referencia nueva antes de intentar limpiar la anterior y conserva ese comportamiento.

La comprobación con el servicio real y registros temporales **no publicados** de `rentacar` confirmó eliminación individual de una foto, eliminación completa del destino y repetición idempotente de ambas operaciones. AWS respondió 403 en las dos limpiezas físicas; las referencias SQL desaparecieron igualmente. Se confirmó cero filas temporales restantes y no se crearon objetos S3. La comprobación equivalente de vehículos encontró el error SQL 207 por la columna `Vehicles.Quantity` pendiente de otro incremento del checkout; no se aplicaron migraciones ni cambios ajenos para forzarla. El cambio de vehículos compiló correctamente y se revisó su orden de confirmación y limpieza; esa limitación impide declarar una comprobación SQL completa de ese módulo en este corte.

Release de la solución y Tailwind correctos: cero errores y advertencias. En navegador con Razor actuales y datos en memoria se comprobaron las confirmaciones de fotografías de vehículos en ES/EN, fotografía de destino en ES y destino completo en EN, a 390/1440 px según el recorrido; sin overflow observado, Escape cancela y devuelve el foco al botón original. No se confirmó desde ese helper el borrado de una fotografía real ni se acredita despliegue. La aplicación habitual requiere cargar la compilación nueva; no se reinició Rider. No se crearon archivos de pruebas.

## Causa confirmada en IAM — 15 de diciembre de 2026

La configuración efectiva conserva `AmazonS3:KeyPrefix` vacío. No se creó ni se utiliza una carpeta para las cargas de este trabajo; la propuesta anterior de `lrentacar/` fue descartada por la corrección expresa del usuario.

`sts:GetCallerIdentity` confirmó que las credenciales configuradas pertenecen al usuario IAM **kenny**. Las consultas de políticas asociadas y sus versiones predeterminadas confirmaron:

- `SystemAdministrator` **v12** ya permite `s3:*`.
- `AWSCompromisedKeyQuarantineV2` **v5** deniega explícitamente `s3:DeleteObject`, `s3:DeleteObjectVersion` y `s3:GetObject`, además de operaciones como `iam:AttachUserPolicy`, `iam:PutUserPolicy` e `iam:CreateAccessKey`.
- `iam:SimulatePrincipalPolicy`, sobre el ARN exacto del objeto temporal documentado, devolvió `s3:PutObject = allowed` y `s3:DeleteObject = explicitDeny`; identificó `AWSCompromisedKeyQuarantineV2` como política causante de la denegación. Esto explica por qué la carga funciona y el borrado no.
- La comprobación real posterior volvió a confirmar propiedad, SHA-256 y lectura pública HTTP 200 del objeto temporal, pero su eliminación respondió **403 `AccessDenied`**, solicitud `FSZQ4B5F59RDGZ0M`.

El informe local sin secretos está en `.tools/runtime/image-delete-identity-inspection.json`; el operador puede repetir la inspección de solo lectura con `.tools/operations/inspect-image-delete-identity.cs`. No se aplicaron políticas, no se intentó retirar la cuarentena y no se modificó la configuración, SQL ni imágenes del negocio. No se hicieron nuevas cargas que quedaran pendientes de limpieza.

**Añadir la propuesta de permiso `Allow` no corrige este bloqueo:** la autorización S3 ya existe, pero prevalece la denegación explícita de la cuarentena. La propuesta JSON de ARN exactos se conserva como inventario y posible referencia para una futura identidad con permisos mínimos, no como solución efectiva de la cuarentena actual.

AWS describe esta política como una medida ante credenciales comprometidas o expuestas, e indica **no retirarla** y seguir el caso de soporte correspondiente. Su presencia no permite determinar por sí sola cuándo ni cómo se expusieron las credenciales. [Política oficial de cuarentena](https://docs.aws.amazon.com/aws-managed-policy/latest/reference/AWSCompromisedKeyQuarantineV2.html), [evaluación de políticas](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html).

### Acción necesaria para completar la corrección

1. Acceder con un administrador confiable a AWS y revisar el caso de seguridad asociado a esta cuarentena en [Support Center](https://console.aws.amazon.com/support/home). Seguir el procedimiento del caso; no retirar la protección para forzar el borrado.
2. Resolver las credenciales afectadas según ese procedimiento, coordinando su sustitución con los proyectos que las compartan. No revocar o sustituir automáticamente credenciales de los demás proyectos como parte de esta tarea.
3. Si se suministran credenciales o un rol de reemplazo para L Rent A Car, configurarlos mediante User Secrets o variables del entorno. No pegarlos en el chat, el repositorio, argumentos visibles ni logs. Mantener `AmazonS3:KeyPrefix` vacío y todas las URL actuales. [Gestión de claves IAM](https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_access-keys.html).
4. Con la identidad legítima ya habilitada, repetir primero la eliminación del objeto temporal documentado, confirmar la retirada de su acceso público y después comprobar una nueva carga GUID en la raíz, lectura y eliminación con el servicio real. Finalmente verificar los recorridos administrativos conservando los mínimos de publicación.

La autorización del usuario para corregir el permiso sigue vigente; el impedimento actual del borrado **físico** es la cuarentena efectiva de AWS y las limitaciones de las credenciales disponibles. La eliminación del sistema ya se desacopló de ese bloqueo según el alcance descrito al comienzo.

## Revalidación del 15 de diciembre de 2026

La comprobación actual volvió a ejecutar `ImageStorageService.DeleteAsync` únicamente sobre el objeto temporal histórico, después de confirmar su propiedad, lectura pública HTTP 200 y SHA-256 documentado. AWS respondió de nuevo **403 `AccessDenied`** (solicitud `7TCEV8PYHT5QN67G`). No se eliminaron imágenes del negocio ni se modificaron permisos o datos SQL.

Se confirmó nuevamente `DB_NAME() = rentacar`. El inventario actual contiene **69 referencias distintas**, verificadas como objetos propios, sin referencias omitidas. Se regeneró [delete-own-images-policy.json](../artifacts/image-deletion/delete-own-images-policy.json) con sus 69 ARN exactos y el objeto temporal: 70 recursos únicos, sin comodines y únicamente `s3:DeleteObject`. La política JSON ocupa 5203 caracteres sin espacios; no se ha aplicado.

Antes del cambio autorizado de eliminación del sistema, vehículos y Explorar confirmaban SQL después de que S3 aceptara el borrado, por lo que el rechazo conservaba la referencia. La revisión no identificó un fallo común de botones que explicara el rechazo de todas las eliminaciones. El logotipo permite reemplazo, pero su limpieza física anterior también depende del permiso de S3.

### Alcance vigente: raíz del bucket, sin carpetas ni prefijo

El 15 de diciembre de 2026, el usuario autorizó corregir el permiso de eliminación y aclaró después expresamente que **no se debe crear ni utilizar ninguna carpeta en S3**. Las imágenes nuevas y actuales deben continuar directamente en la raíz del bucket, igual que en los demás proyectos. Se conserva `AmazonS3:KeyPrefix` vacío; no se mueven imágenes existentes.

La propuesta anterior de usar `lrentacar/` queda **descartada por esa corrección explícita**, y se retiró su archivo JSON local. Antes de la corrección no se habían aplicado cambios de configuración ni políticas IAM, ni se había creado esa carpeta o cargado objetos bajo ella como parte de este trabajo.

La política de ARN exactos preparada cubre el inventario comprobado; no incorpora automáticamente las futuras cargas GUID. Esa limitación corresponde al JSON propuesto, no al permiso `s3:*` ya existente de la identidad actual. Mantener las comprobaciones de propiedad de la aplicación y no modificar políticas para ampliar indiscriminadamente el borrado del bucket compartido. La autorización del usuario permite proceder con la corrección, pero no elimina la cuarentena documentada arriba.

## Evidencia anterior

Comprobación: **14 de diciembre de 2026**, zona `America/Managua`.

El servicio real de almacenamiento confirmó lectura pública HTTP 200 y SHA-256 del objeto propio de verificación `1d7dff14f18c411e89040955e347a4fd.png`. AWS rechazó su eliminación con **HTTP 403 `AccessDenied`**. El bloqueo de almacenamiento afecta a los recorridos administrativos que eliminan fotografías; la transacción SQL conserva la referencia cuando S3 rechaza el borrado. Esta comprobación no elimina fotografías del negocio ni acredita un despliegue.

## Permiso y alcance

La identidad actual ya está confirmada y su autorización S3 queda anulada por la cuarentena descrita al comienzo. Para cualquier identidad legítima de reemplazo se debe verificar `s3:DeleteObject` efectivo, sin denegaciones aplicables. El servicio no envía `VersionId`, por lo que este recorrido no requiere `s3:DeleteObjectVersion`. Si el bucket tiene versionado, la operación normal puede crear un marcador de eliminación en lugar de borrar versiones anteriores. [Referencia de DeleteObject](https://docs.aws.amazon.com/AmazonS3/latest/API/API_DeleteObject.html).

La propuesta revisable está en [delete-own-images-policy.json](../artifacts/image-deletion/delete-own-images-policy.json). Contiene únicamente ARN exactos de objetos identificados por referencias SQL de `rentacar` y comprobación de propiedad de esta aplicación, además del objeto propio de verificación. **Es una instantánea: no cubre automáticamente imágenes cargadas después de su generación.** Revisar y mantener la lista al incorporar nuevos objetos.

La generación del 14 de diciembre confirmó `DB_NAME() = rentacar`, leyó 44 referencias distintas de `VehiclePhotos.Path`, `ExplorePhotos.Path` y `BusinessSettings.LogoPath`, y comprobó las 44 como objetos propios mediante el servicio de almacenamiento. No se omitieron referencias. El JSON de esa fecha proponía esos 44 ARN más el objeto temporal histórico; la revalidación del 15 de diciembre lo sustituyó por el inventario actualizado descrito arriba. No se aplicaron permisos, no se listó el bucket y no hubo escrituras SQL.

El bucket `biossoft-mereb-crm` comparte su raíz con otros proyectos. No ampliar la propuesta a `arn:aws:s3:::biossoft-mereb-crm/*`, ni a comodines por extensión: incluirían imágenes ajenas. Conservar las cargas en la raíz, sin introducir carpetas, prefijos o movimientos de objetos. [Recursos de objeto en IAM](https://docs.aws.amazon.com/AmazonS3/latest/userguide/security_iam_service-with-iam.html).

El metadato `x-amz-meta-application=LRentACar` es una comprobación del código, no un tag IAM. Además, AWS no admite `s3:ExistingObjectTag` para autorizar `DELETE Object`; añadir esa condición no limita correctamente este permiso. [Tags y políticas](https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging-and-policies.html), [metadatos de objetos](https://docs.aws.amazon.com/AmazonS3/latest/userguide/UsingMetadata.html).

## Propuesta de permisos mínimos para una identidad habilitada

Este procedimiento es condicional y no sustituye la resolución del caso de seguridad. No aplicar otro `Allow` al usuario en cuarentena como intento de eludir su `Deny`.

1. Confirmar que la identidad de destino está habilitada conforme al procedimiento de AWS y revisar el archivo JSON y sus ARN exactos.
2. En la consola AWS, abrir **IAM → Users** o **Roles**, según la identidad confirmada, y entrar a sus permisos.
3. Crear una política administrada por el cliente desde **Policies → Create policy → JSON**, pegar el contenido de `delete-own-images-policy.json`, revisarlo y guardarlo con un nombre descriptivo. Asociarla únicamente a la identidad confirmada. La política es de identidad y no contiene un `Principal` inventado. [Creación de políticas IAM](https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies_create-console.html).
4. Si persiste el 403, revisar cualquier denegación explícita aplicable: política del bucket, políticas de identidad, límites de permisos, políticas de sesión o controles de la organización. Un `Allow` adicional no supera un `Deny` explícito. No retirar restricciones ni ampliar permisos indiscriminadamente. [Evaluación de políticas IAM](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html).
5. Volver a comprobar primero la eliminación del objeto propio de verificación, verificando antes su clave y propiedad. Después validar el recorrido autorizado desde el panel. Conservar las restricciones funcionales: un vehículo publicado necesita una foto y un artículo publicado necesita tres.

`Agent.md` restringe los cambios automáticos de políticas del almacenamiento compartido; la autorización expresa del usuario del 15 de diciembre permite corregir el permiso de eliminación de objetos propios, conservando el esquema en la raíz. Este documento y el JSON **no significan que el permiso ya esté aplicado ni que el borrado esté resuelto en AWS**. Registrar por separado el resultado efectivo de su aplicación y de la comprobación de eliminación.
