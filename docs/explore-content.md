# Contenido inicial de EXPLORAR

Preparado el 14 de diciembre de 2026 para la ampliación solicitada por el usuario. La selección reúne **10 destinos de Nicaragua, con tres de Managua**, y **30 fotografías diferentes**. Es una selección editorial de lugares conocidos; no representa una clasificación estadística de los diez destinos más visitados.

La semilla está en `src/LRentACar.Web/Seed/explore.json`. Cada destino tiene identificador y slug estables, título, ubicación, resumen, artículo original de tres párrafos, cuatro actividades y textos alternativos en español e inglés. El contenido es texto plano. Los nombres propios se conservan y las traducciones fueron preparadas expresamente para esta nueva sección.

## Criterios editoriales

- Se describen paisaje, patrimonio y experiencias, sin inventar tarifas, horarios, disponibilidad, sucursales o servicios de L Rent A Car.
- Las propuestas de recorrido son sugerencias editoriales. El visitante debe confirmar apertura, condiciones, prestadores y accesos; no se promete acceso a interiores de edificios, cubiertas, senderos ni al cráter de un volcán.
- La referencia al volcán Masaya no garantiza lava visible ni apertura actual. Se condicionan las actividades a las disposiciones del parque.
- Fotografías reales de distintas fechas: no son imágenes generadas, ni una comprobación del estado de cada destino en diciembre de 2026. Las galerías conservan su procedencia.
- El operador puede editar, despublicar y ampliar estos artículos desde el panel. La importación inicial debe preservar sus cambios posteriores, sin convertirse en una sincronización automática.

## Fuentes de los artículos

Se consultaron fuentes de INTUR, mediante el Mapa Nacional de Turismo, y UNESCO para la condición patrimonial de la Catedral de León. Los textos son redacción propia y no reproducen párrafos de esas páginas. Las fuentes contienen información histórica y recomendaciones que pueden haber sido publicadas antes de la fecha de esta preparación; no se trasladan sus precios ni horarios.

| Destino | Fuentes consultadas |
| --- | --- |
| Puerto Salvador Allende y malecón | [Naturaleza de Managua](https://www.mapanicaragua.com/naturaleza-de-managua/), [Municipio de Managua](https://www.mapanicaragua.com/municipio-de-managua/), [Qué debe hacer un turista en Managua](https://www.mapanicaragua.com/que-debe-de-hacer-un-turista-en-managua/) |
| Loma y laguna de Tiscapa | [Reserva natural Laguna de Tiscapa](https://www.mapanicaragua.com/reserva-natural-laguna-de-tiscapa/), [Naturaleza de Managua](https://www.mapanicaragua.com/naturaleza-de-managua/), [Atractivos turísticos de Managua](https://www.mapanicaragua.com/atractivos-turisticos-de-managua/) |
| Centro histórico de Managua | [Atractivos turísticos de Managua](https://www.mapanicaragua.com/atractivos-turisticos-de-managua/), [Municipio de Managua](https://www.mapanicaragua.com/municipio-de-managua/) |
| Granada y su centro histórico | [Municipio de Granada](https://www.mapanicaragua.com/municipio-de-granada/), [Arquitectura de Granada](https://www.mapanicaragua.com/arquitectura-de-granada/) |
| Isletas de Granada | [Naturaleza de Granada](https://www.mapanicaragua.com/naturaleza-de-granada/), [Granada](https://www.mapanicaragua.com/granada/), [Arquitectura de Granada](https://www.mapanicaragua.com/arquitectura-de-granada/) |
| Catedral de León | [UNESCO: León Cathedral](https://whc.unesco.org/en/list/1236/), [Municipio de León](https://www.mapanicaragua.com/municipio-de-leon/) |
| Isla de Ometepe | [Municipio de Altagracia](https://www.mapanicaragua.com/municipio-de-altagracia/), [Municipio de Moyogalpa](https://www.mapanicaragua.com/municipio-de-moyogalpa/) |
| Laguna de Apoyo | [Reserva natural Laguna de Apoyo](https://www.mapanicaragua.com/reserva-natural-laguna-de-apoyo/), [Municipio de Catarina](https://www.mapanicaragua.com/municipio-de-catarina/), [Municipio de San Juan de Oriente](https://www.mapanicaragua.com/municipio-de-san-juan-de-oriente/) |
| San Juan del Sur | [Sol y playa](https://www.mapanicaragua.com/sol-y-playa/), [Naturaleza de San Juan del Sur](https://www.mapanicaragua.com/naturaleza-de-san-juan-del-sur/) |
| Parque Nacional Volcán Masaya | [Parque Nacional Volcán Masaya](https://www.mapanicaragua.com/parque-nacional-volcan-masaya/), [Atractivos turísticos de Masaya](https://www.mapanicaragua.com/atractivos-turisticos-de-masaya/), [Ruta de los volcanes](https://www.mapanicaragua.com/rutas-de-los-volcanes/) |

## Fotografías y licencia vigentes

Las treinta fotografías originales de la primera importación se sustituyen por la selección documentada en [renovación fotográfica de Explorar](explore-photo-refresh.md). Allí se conservan autor, fuente, licencia, fecha de captura o publicación declarada y resolución de cada archivo. La nueva selección incluye Unsplash, Pexels, Wikimedia CC0 y Flickr CC BY 2.0; los créditos y las fuentes permanecen administrables.

Los valores de 1920 px y los treinta archivos de Commons utilizados durante la primera importación corresponden al material histórico, ya sustituido por la selección actual de 2400 a 3840 px. Las evidencias antiguas bajo `artifacts/explore/` documentan aquella importación; las nuevas están bajo `artifacts/explore-refresh/`. El staging solo suministra archivos a la carga S3 y nunca se publica como almacenamiento local.
