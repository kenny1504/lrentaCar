# Semilla del catálogo de L Rent A Car

El usuario autorizó incorporar los nueve vehículos publicados en el [sitio de referencia](https://lrentacarni2023.web.app/). El manifiesto versionado es [`src/LRentACar.Web/Seed/catalogue.json`](../src/LRentACar.Web/Seed/catalogue.json). Esta importación es una operación explícita del operador; no se ejecuta con cada arranque normal de la aplicación.

## Información de origen

Las nueve piezas originales se revisaron el 2 de diciembre de 2026. Cada vehículo tiene una imagen PNG de 1004 × 591 píxeles. Las cifras de plazas y equipaje, la transmisión y el aire acondicionado se transcriben de los iconos y textos de esas imágenes.

| Vehículo | Categoría / `categorySlug` | Transmisión | Plazas | Equipaje | Aire acondicionado | Imagen original |
| --- | --- | --- | ---: | ---: | --- | --- |
| Suzuki Alto | Sedán / `sedan` | Mecánica | 5 | 5 | Sí | [carro-1.png](https://lrentacarni2023.web.app/carro-1.png) |
| Suzuki Swift | Compacto / `compacto` | Mecánica | 5 | 5 | Sí | [carro-2.png](https://lrentacarni2023.web.app/carro-2.png) |
| Suzuki Baleno | Compacto / `compacto` | Mecánica | 5 | 6 | Sí | [carro-3.png](https://lrentacarni2023.web.app/carro-3.png) |
| Chevrolet Spark | Compacto / `compacto` | Automática | 5 | 5 | Sí | [carro-4.png](https://lrentacarni2023.web.app/carro-4.png) |
| Chevrolet Tracker | SUV / `suv` | Automática | 6 | 6 | Sí | [carro-5.png](https://lrentacarni2023.web.app/carro-5.png) |
| Toyota Hilux | 4x4 / `4x4` | Mecánica | 6 | 8 | Sí | [carro-6.png](https://lrentacarni2023.web.app/carro-6.png) |
| Toyota Corolla | Sedán / `sedan` | Automática | 5 | 6 | Sí | [carro-7.png](https://lrentacarni2023.web.app/carro-7.png) |
| Hyundai Elantra | Sedán / `sedan` | Automática | 5 | 6 | Sí | [carro-8.png](https://lrentacarni2023.web.app/carro-8.png) |
| Chevrolet N400 | Microbús / `microbus` | Mecánica | 8 | 10 | Sí | [carro-9.png](https://lrentacarni2023.web.app/carro-9.png) |

Suzuki Alto se clasifica como Sedán y Toyota Hilux como 4x4 por instrucción expresa del usuario. Las demás categorías son una clasificación aplicada a partir de la carrocería observada, no un texto publicado por el sitio. La clasificación 4x4 no completa automáticamente el campo técnico de tracción.

Se normalizó la marca **Hyundai**: la pieza original escribe “Hiunday Elantra”. Chevrolet Tracker y Toyota Hilux muestran **seis plazas** en sus imágenes. La semilla conserva esos valores publicados; la capacidad real de las unidades y las cifras de equipaje requieren revisión del negocio antes de utilizarlas como condición contractual.

El origen no publica año, kilometraje, combustible, motor, tracción ni tarifas por día/hora en USD/NIO. El manifiesto conserva `null` para las especificaciones disponibles que no están confirmadas y no agrega un motor supuesto. No completar esos datos a partir del nombre del modelo, de la apariencia o de cifras de otros sitios. El año y el aire acondicionado admiten valores desconocidos; en esta fuente concreta `airConditioning` es `true` para los nueve vehículos.

## Tarifas y condiciones autorizadas después de la extracción

El usuario autorizó completar las cuatro tarifas de cada vehículo con valores iniciales basados en referencias del mercado nicaragüense. Estos precios no proceden del sitio original ni son cotizaciones de sus unidades. La [tabla de precios, fuentes y reglas](market-pricing.md) documenta los nueve importes diarios USD, sus importes iniciales en córdobas al tipo oficial de 2026 de 36.6243 NIO/USD y el prorrateo horario propio de diaria USD / 24, redondeado a dos decimales `AwayFromZero`. La tarifa horaria NIO se prepara desde la horaria USD ya redondeada. Después de la carga, cada importe es independiente y no se recalcula automáticamente.

La aclaración posterior del negocio del **14 de diciembre de 2026** establece un **mínimo global configurable en Negocio**, mediante `BusinessSettings.MinimumRentalDays`, inicialmente **dos días** y con rango **1–365**. Sustituye el mínimo anterior por vehículo. Los valores `minimumRentalDays: 2` del manifiesto y `Vehicle.MinimumRentalDays` se conservan como legado, sin determinar la política vigente ni sobrescribir la configuración global al importar. Al seleccionar tarifa por hora, N días equivalen a N × 24 horas; el total mínimo utiliza la tarifa registrada en la moneda y modalidad seleccionadas.

El depósito es obligatorio y **dinámico por cada registro de auto**, administrado mediante `DepositUsd` como importe USD positivo con hasta dos decimales. USD 100 para sedanes/pequeños y USD 200 para camionetas son referencias iniciales, no valores exclusivos ni reglas automáticas por categoría. El operador determina el importe de cada ficha; recategorizar un auto no modifica su depósito. Se informa separado de la renta, siempre en USD y sin conversiones automáticas ni multiplicación por días.

El manifiesto deja explícitamente `depositUsd: null` y `depositPending: true` en **Chevrolet Tracker, Toyota Hilux y Chevrolet N400** para que el operador configure manualmente sus importes en cada ficha. Los otros seis registros tienen `depositUsd: 100.00` como valor inicial editable. No se necesita una confirmación adicional por tipo. El importador admite únicamente la falta del depósito marcado como pendiente, valida los demás atributos y emite una advertencia; esta excepción no se aplica al editor administrativo. Conserva la publicación del catálogo y sus fotografías, pero `QuoteAsync` rechaza las solicitudes de un vehículo sin depósito configurado hasta que el operador asigne el importe desde administración. Publicado no significa habilitado para registrar una solicitud sin ese dato.

El **seguro está incluido en la tarifa, sin cargo adicional**, por confirmación directa del negocio; `BusinessSettings.InsuranceIncluded` permite administrar esa inclusión. No deducir coberturas, deducibles, devolución del depósito, IVA u otros cargos propios del negocio a partir de competidores.

Si posteriormente una tarifa queda vacía, el catálogo presenta consulta de precio. Los años y kilometrajes desconocidos no se completan con la investigación de tarifas.

## Ejecución explícita

Desde la raíz, con la cadena secreta de SQL Server apuntando a `rentacar` y las credenciales S3 autorizadas:

```text
dotnet run --project src/LRentACar.Web --launch-profile http -- --seed-catalogue
```

Con una imagen Docker construida y el `.env` real configurado:

```text
docker compose run --rm web --seed-catalogue
```

El comando aplica primero las migraciones pendientes y la inicialización de la base. Después valida el manifiesto, confirma el destino `rentacar` e importa el catálogo. Termina al finalizar, sin abrir un servidor HTTP. Ejecutarlo con un único operador y sin ediciones simultáneas del catálogo; no lanzar varias importaciones en paralelo.

Las fotografías se descargan directamente desde el host HTTPS autorizado `lrentacarni2023.web.app`, sin seguir redirecciones. Pasan por la validación de imágenes de la aplicación y se suben a la raíz del bucket S3 configurado, con nombres GUID propios. La base guarda sus URL S3 y texto alternativo. No se incorporan los archivos descargados al volumen ni a la imagen Docker, y no existe fallback local. Los nueve vehículos se publican al completar sus galerías.

## Repetición y conservación de cambios

Los identificadores de vehículos y fotografías son estables en el manifiesto. La tabla SQL `CatalogSeedImports` registra el avance y la finalización por vehículo. Una segunda ejecución omite las importaciones completadas y las fotografías ya registradas, sin duplicarlas ni volver a cargarlas.

La importación no sobrescribe ediciones administrativas, no borra vehículos o fotografías existentes y no reconstruye automáticamente un vehículo eliminado después de completar su importación. Si existe un vehículo con el mismo identificador o slug sin un registro de importación propio, se omite. Una operación interrumpida puede reanudarse cuando sus metadatos siguen correspondiendo a la semilla; las modificaciones o eliminaciones del operador tienen prioridad. Conservar los identificadores y el historial para mantener ese comportamiento.

Modificar el JSON no convierte este comando en una sincronización de los registros ya completados. Una importación nueva toma tarifas y depósitos del manifiesto, pero repetir una completada no cambia sus valores. El mínimo vigente se toma siempre de Negocio; importar no cambia ese valor global. Las nuevas condiciones del 14 de diciembre se preparan mediante migraciones específicas, que deben revisarse y aplicarse a `rentacar` solo tras comprobar el destino y preparar respaldo, conservando tarifas, fotografías, historial y demás datos del operador. Las reservas históricas conservan sus snapshots y no reciben condiciones que no se registraron originalmente. La preparación de la migración no acredita su aplicación; la comprobación de existencia en S3 durante la carga tampoco sustituye una revisión de lectura pública en navegador.

La migración generada `20261215002659_ConfigureRentalPolicies` establece el mínimo de dos días y prepara USD 100 únicamente para los seis identificadores correspondientes de la semilla, conservando nulos los depósitos pendientes de configuración manual. No busca categorías ni asigna USD 200 a `pickup` automáticamente. Este documento describe la migración revisable y no declara que se haya ejecutado en SQL Server.

El resultado efectivo de la ejecución, las cifras importadas y las verificaciones posteriores se registran en [`verification.md`](verification.md). La presencia del manifiesto y de estos comandos no afirma que la importación remota se haya ejecutado.
