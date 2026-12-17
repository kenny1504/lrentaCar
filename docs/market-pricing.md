# Tarifas iniciales y mínimo de renta

Fecha de consulta de precios: **2 de diciembre de 2026**, Nicaragua. El usuario autorizó establecer tarifas iniciales según referencias del mercado nicaragüense. Los importes son una decisión comercial inicial para L Rent A Car: no son cotizaciones de sus unidades ni precios publicados por su sitio anterior. Las reglas de depósito, seguro incluido y mínimo indicadas abajo proceden de la **confirmación directa del negocio del 14 de diciembre de 2026**, que sustituye el mínimo opcional inicial de tres días.

El manifiesto [`catalogue.json`](../src/LRentACar.Web/Seed/catalogue.json) contiene los valores para importaciones nuevas. La aplicación mantiene tarifas independientes por moneda y modalidad; la investigación no crea una actualización automática de precios.

## Referencias observadas

| Fuente directa | Tarifas observadas en USD por día | Condiciones que limitan la comparación |
| --- | --- | --- |
| [Hernández Renta Car](https://hernandezrentacar.com/index) | Suzuki Alto 35; Suzuki Baleno 45; Toyota Raize 55; Corolla Cross 65. | Publica destinos concretos para esas tarifas y condiciones especiales para recorridos superiores a 150 km. No precisa seguro e IVA en cada precio. |
| [RentaCar Express Nicaragua](https://rentacarexpressnicaragua.net/) | Suzuki S-presso 30; Toyota Raize 50; Rush y Corolla Cross 60; Hilux 70. | Anuncia seguro incluido; la página no desglosa IVA en esos importes. |
| [Sale Rent a Car](https://salerentacars.com/) | Toyota Agya 35; Grand i10 y Aveo 40; Rush 70; Hilux 85. | Mínimo tres días. Anuncia seguro básico incluido y vehículos modelo 2027; no son las unidades de L Rent A Car. |
| [Nuñez Rent a Car](https://nunezrentacar.com/) | S-presso desde 35; Grand i10 desde 45; Accent desde 50; Raize desde 50. | Mínimo dos días y disponibilidad sujeta a confirmación. |
| [Oferta de H&J para Hyundai Elantra](https://rentalcarnic.com/vehiculo/hyundai-elantra-2019/) | Elantra 45; desde siete días, 40 por día. | Oferta de agencia en RentalCarNic: mínimo tres días, seguro e impuestos incluidos. El depósito y los servicios adicionales se distinguen del alquiler. |
| [Ofertas de propietarios en VU3LO, Managua](https://www.vu3lo.com/alquiler-de-autos/managua) | Chevrolet N400 de pasajeros 50–60; Toyota Corolla 55. | Ofertas de propietarios en una plataforma, no una tarifa uniforme de rentadora. El propietario fija sus condiciones y la cobertura se selecciona aparte. |

Estos precios estaban visibles al consultar las páginas; no se solicitó una reserva ni se obtuvo una cotización para fechas de viaje. Las páginas no establecen una misma vigencia, año de unidad, seguro, impuesto, destino o duración. No promediar como equivalentes ofertas con inclusiones distintas ni tratar un depósito como renta diaria.

Los valores iniciales elegidos sitúan económicos y compactos entre 35 y 45 USD/día, sedanes en 45, SUV en 55, Hilux en 75 y N400 en 60. Swift, Spark, Tracker y Corolla se valoraron por comparación de segmento, no por una cotización exacta de esas unidades. Las referencias no permiten deducir el año, kilometraje, motor o estado de los vehículos de L Rent A Car.

## Regla de preparación de los importes

El [comunicado oficial del Banco Central de Nicaragua para 2026](https://www.bcn.gob.ni/sites/default/files/noticias/notas_prensa/2025/np_tcdeslizamineto201025.pdf), fechado el 20 de octubre de 2025, fija **36.6243 córdobas por dólar** para ese año.

Para preparar esta carga inicial se utilizan operaciones `decimal` y redondeo a dos decimales con `MidpointRounding.AwayFromZero`:

1. Elegir la tarifa diaria USD por criterio comercial con las referencias anteriores.
2. `DailyNio = Round(DailyUsd × 36.6243, 2)`.
3. `HourlyUsd = Round(DailyUsd ÷ 24, 2)`.
4. `HourlyNio = Round(HourlyUsd × 36.6243, 2)`.

La tarifa por hora es **un prorrateo inicial propio**, no una oferta independiente por hora comprobada en el mercado. En la [ficha de H&J](https://rentalcarnic.com/vehiculo/hyundai-elantra-2019/), 5 USD/h corresponde a devolución tardía y 15 USD/h al servicio de chofer; ninguno es el alquiler autónomo del vehículo. No trasladar esos cargos al campo de tarifa horaria.

La conversión y el prorrateo se realizan para preparar la semilla. Después, los cuatro importes quedan almacenados y se editan independientemente: cambiar una tarifa no recalcula las demás, no hay consulta cambiaria en tiempo de ejecución y el mínimo utiliza la tarifa registrada en la moneda y modalidad seleccionadas.

## Valores de la semilla

| Vehículo | USD/día | NIO/día | USD/hora | NIO/hora | Mínimo inicial |
| --- | ---: | ---: | ---: | ---: | ---: |
| Suzuki Alto | 35.00 | 1,281.85 | 1.46 | 53.47 | 2 días |
| Suzuki Swift | 40.00 | 1,464.97 | 1.67 | 61.16 | 2 días |
| Suzuki Baleno | 45.00 | 1,648.09 | 1.88 | 68.85 | 2 días |
| Chevrolet Spark | 35.00 | 1,281.85 | 1.46 | 53.47 | 2 días |
| Chevrolet Tracker | 55.00 | 2,014.34 | 2.29 | 83.87 | 2 días |
| Toyota Hilux | 75.00 | 2,746.82 | 3.13 | 114.63 | 2 días |
| Toyota Corolla | 45.00 | 1,648.09 | 1.88 | 68.85 | 2 días |
| Hyundai Elantra | 45.00 | 1,648.09 | 1.88 | 68.85 | 2 días |
| Chevrolet N400 | 60.00 | 2,197.46 | 2.50 | 91.56 | 2 días |

La tabla documenta el manifiesto autorizado. El resultado efectivo de su aplicación en SQL Server, de las migraciones y de la verificación en navegador se registra por separado en [`verification.md`](verification.md).

## Mínimo de dos días y condiciones confirmadas

Los mínimos de dos y tres días observados son condiciones comerciales de proveedores concretos, no una regla universal del mercado. La aclaración posterior del negocio del 14 de diciembre de 2026 establece un **mínimo global configurable**, inicialmente **dos días**. Sustituye las decisiones anteriores de tres días opcionales y de al menos dos días por vehículo; las verificaciones anteriores conservan únicamente su valor histórico.

`BusinessSettings.MinimumRentalDays` se administra en **Negocio** y admite valores de **1 a 365**. Un cambio aplica a todo el catálogo y a las nuevas cotizaciones, sin editar cada vehículo. `Vehicle.MinimumRentalDays` se conserva como dato legado sin determinar la política vigente. Las reservas ya registradas conservan su snapshot del mínimo.

El mínimo representa duración, por lo que también se conserva al elegir la modalidad por hora: **N días equivalen a N × 24 horas**. La tarifa mínima informada resulta de multiplicar la tarifa registrada por N en modalidad diaria o por N × 24 en modalidad horaria. Con el valor inicial de dos días son 48 horas. Cambiar de moneda o modalidad no elude ese mínimo.

El redondeo puede producir pequeñas diferencias entre modalidades y monedas. Por ejemplo, Alto cuesta 70.00 USD al multiplicar 35.00 por dos días y 70.08 USD al multiplicar 1.46 por 48 horas. Cada total utiliza su importe almacenado; no ajustar otro campo silenciosamente para igualarlos.

Todos los vehículos requieren **depósito dinámico e independiente por cada registro de auto**, administrado en `Vehicle.DepositUsd` como importe USD positivo con hasta dos decimales. USD 100 para sedanes/pequeños y USD 200 para camionetas son referencias iniciales del negocio, no valores exclusivos ni un cálculo por categoría. Los seis registros correspondientes de la semilla contienen USD 100 como importe inicial editable; Tracker, Hilux y N400 quedan pendientes de configuración manual en sus fichas, sin requerir otra aclaración de tipos. Cambiar la categoría no altera el depósito. Se muestra separado del total de renta, siempre en USD aunque el alquiler se elija en NIO, sin conversión, prorrateo ni multiplicación por duración. No se han definido sus condiciones de devolución.

El **seguro está incluido en el precio, sin cargo adicional**, según el negocio; la inclusión se administra con `BusinessSettings.InsuranceIncluded`. No se han definido coberturas, deducibles ni exclusiones. IVA, entrega, kilometraje incluido, descuentos y otros recargos siguen pendientes de definición. Las condiciones de competidores no autorizan completar esos datos. El catálogo y el registro de una solicitud no confirman disponibilidad.

## Aplicación y conservación de cambios

En una base nueva, la importación explícita `--seed-catalogue` utiliza los importes del JSON; el mínimo vigente procede de Negocio. Una importación ya completada permanece omitida por `CatalogSeedImports`, aunque cambie el manifiesto: repetir la semilla no actualiza precios, no cambia el mínimo global ni deshace las ediciones del operador.

La aplicación de las condiciones del 14 de diciembre y de la configuración global posterior a una base existente requiere revisar las migraciones correspondientes, comprobar antes y después el destino `rentacar` y preparar respaldo. Los nuevos campos globales inician el mínimo en dos días; deben conservar tarifas, fotografías, historial, datos legados de vehículos y demás información del negocio. No reemplazar los snapshots de mínimos de las reservas históricas ni atribuirles depósitos o condiciones de seguro que no se registraron en ellas. Esta actualización documental no acredita aplicación de migraciones ni guardado administrativo verificado: consultar `verification.md`. No borrar registros para volver a sembrar ni activar una sincronización de precios con las páginas investigadas.
