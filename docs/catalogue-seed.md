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

## Tarifas y mínimo autorizados después de la extracción

El usuario autorizó completar las cuatro tarifas de cada vehículo con valores iniciales basados en referencias del mercado nicaragüense. Estos precios no proceden del sitio original ni son cotizaciones de sus unidades. La [tabla de precios, fuentes y reglas](market-pricing.md) documenta los nueve importes diarios USD, sus importes iniciales en córdobas al tipo oficial de 2026 de 36.6243 NIO/USD y el prorrateo horario propio de diaria USD / 24, redondeado a dos decimales `AwayFromZero`. La tarifa horaria NIO se prepara desde la horaria USD ya redondeada. Después de la carga, cada importe es independiente y no se recalcula automáticamente.

Cada uno de los nueve vehículos incluye `minimumRentalDays: 3` como condición inicial autorizada. El campo es **opcional por vehículo**: el administrador puede cambiarlo o dejarlo vacío (`null`) para desactivarlo sin afectar otros vehículos. No existe un mínimo global obligatorio. Al seleccionar tarifa por hora, tres días siguen equivalendo a 72 horas; el total mínimo utiliza la tarifa registrada en la moneda y modalidad seleccionadas. No deducir seguros, IVA, depósitos u otros cargos propios del negocio de las condiciones de los competidores.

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

Modificar el JSON no convierte este comando en una sincronización de los registros ya completados. Esto incluye las nuevas tarifas y mínimos: una importación nueva los toma del manifiesto, pero repetir una completada no cambia sus valores. Los cambios posteriores del catálogo se realizan desde la administración o mediante una operación de datos definida por separado, limitada a los identificadores autorizados y conservando tarifas existentes no nulas y los demás ajustes del operador. La comprobación de existencia en S3 durante la carga no sustituye una revisión de lectura pública en navegador.

El resultado efectivo de la ejecución, las cifras importadas y las verificaciones posteriores se registran en [`verification.md`](verification.md). La presencia del manifiesto y de estos comandos no afirma que la importación remota se haya ejecutado.
