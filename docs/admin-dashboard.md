# Dashboard administrativo

Inicio administrativo: `/admin`, visible únicamente con el rol `Administrator`. El ingreso, el logotipo y el primer enlace del menú abren el dashboard. `/admin/dashboard` se conserva como alias compatible. El listado de vehículos se encuentra en `/admin/vehiculos`; los enlaces de retorno desde su editor y del dashboard apuntan a ese listado.

**Ajuste de inicio, 22 de diciembre de 2026:** Release 64,74 s, 0 errores y 4 avisos NU1900 por índice de auditoría NuGet inaccesible; Tailwind 289 ms. Vista previa con Razor real y datos en memoria: entrada directa en `/admin`, navegación a flota/editor y retorno, logo hacia dashboard, selección activa del menú, alias EN y filtros hacia la ruta principal verificados en IAB. Menú móvil a 390 px abre vehículos y regresa al dashboard; sin desbordamiento observado. El login productivo ya redirige a `/admin`, conservado por revisión de código; no se inició sesión con cuentas reales ni se modificaron datos. Host temporal detenido, pestaña cerrada y viewport restaurado. Sin archivos de pruebas ni despliegue.

## Indicadores y significado

- **Flota hoy:** fecha civil de `America/Managua`, capturada una sola vez junto al instante de actualización. Se suma `Vehicle.Quantity`, incluyendo fichas no publicadas porque también se admiten en contratación administrativa. No se confunden modelos con unidades.
- **Rentadas:** contrataciones `Confirmed` con `PickupAt <= hoy < ReturnAt`. Se limita la ocupación a la capacidad de cada modelo, conforme a la disponibilidad existente. Una contratación del 1 al 30 continúa vigente el día 22. Confirmadas futuras, completadas, canceladas y solicitudes públicas no ocupan unidades hoy.
- **Disponibles:** capacidad total menos ocupación vigente. Se avisa cuando falta registrar placas; la cifra representa disponibilidad por fechas y no acredita que una unidad haya sido recibida físicamente. Las fechas son las del sistema vigente, sin introducir horas ni un proceso de devolución.
- **Ocupación:** rentadas/capacidad; sin capacidad se muestra un guion en vez de un porcentaje engañoso.
- **Próximos retiros/devoluciones:** confirmadas desde hoy, inclusive, hasta hoy + 7 días, exclusivo. Lista de hasta ocho devoluciones ordenadas por fecha y número, con acceso al detalle.
- **Pendientes de cierre:** confirmadas con devolución prevista anterior a hoy. Es una señal para comprobar su situación; no prueba un retraso físico.
- **Solicitudes sin revisar:** reservas `Registered`; consultarlas en el dashboard no cambia su estado.
- **Valor contratado:** `RentalServiceRecord.Total`, que contiene renta y recargos, sin depósito. Incluye confirmadas/completadas y excluye canceladas. El sistema no registra cobros; esta cifra no se presenta como efectivo recibido, ingreso contable, beneficio ni saldo por cobrar.
- **Mes y año:** se atribuye el importe completo al mes de inicio del servicio (`PickupAt`), sin repetirlo en los meses de una renta larga ni prorratearlo. La comparación anterior de enero consulta diciembre del año previo. No es una comparación de meses parciales equivalentes.
- **Moneda:** USD o NIO como valores independientes, sin conversión. También se pueden consultar monedas deshabilitadas comercialmente para conservar el acceso al histórico. Los indicadores de flota y atención abarcan ambas monedas y no cambian al filtrar las cifras comerciales.
- **Estacionalidad:** doce meses del año, barras por cantidad de contrataciones y tabla accesible con cantidades e importes. El mes destacado corresponde al filtro; el mejor mes se determina por valor contratado, con desempate por cantidad y mes.
- **Más rentados:** hasta cinco modelos agrupados por `VehicleId`, ordenados por cantidad anual en la moneda elegida, con su valor contratado. Usa nombre actual y conserva el snapshot histórico si falta la ficha.

Consultas `AsNoTracking`, agregados SQL, proyecciones y listas acotadas en `AdminDashboardService`; Razor recibe un reporte y no consulta directamente la base. Sin cambios de esquema, migraciones, librerías de gráficos ni JavaScript de negocio. Filtros GET compartibles `year`, `month`, `currency`, `lang`; años 2000 hasta el siguiente año de Nicaragua, validación también en el servicio. Textos en recursos ES/EN y formatos según cultura.

## Composición

Referencia auténtica de Google Stitch: proyecto `10043224681305327462`, sistema vigente `assets/5541116542023207994`, pantalla `daa1341a32b548dfb6803d790b54f265`, sesión `7390039168130511058`. [HTML](../.stitch/designs/admin-dashboard.html) y [PNG nativo 2560 × 2540](../.stitch/designs/admin-dashboard.png).

Se reutiliza la identidad ya aprobada y la nueva petición funcional autoriza este módulo. No se atribuye una aprobación adicional al resultado generado. Adaptaciones deliberadas: conservar logo real, sidebar, encabezado, tipos, tokens y componentes de idioma existentes; descartar logo inventado, navegación incompleta, avisos de ejemplo y datos sintéticos del concepto. Se incorpora mes explícito, comparación anterior y alertas operativas respaldadas por los datos existentes. En pantallas estrechas las barras son horizontales para mostrar los doce meses sin desbordar; la tabla sigue disponible con teclado. La interfaz se implementa con HTML/Razor y Tailwind compilado, nunca como una imagen ni con el CDN del concepto.

## Verificación

- **Compilación del incremento:** Web/Core/Infrastructure Release con SDK local .NET 10, salida aislada `.tools/dashboard-build`: 35,61 s, 0 errores y 2 avisos NU1900 por falta de acceso al índice de vulnerabilidades de NuGet. Tailwind final 297 ms. Corresponde a las fuentes del dashboard final; otros módulos se estaban editando en paralelo y sus cambios posteriores requieren su propia verificación.
- **Vista previa aislada:** `.tools/dashboard-preview-runtime`, Razor/RESX reales y adaptadores sintéticos en memoria, sin registro de Infrastructure, SQL, AWS o credenciales. Build final 12,19 s, 0 errores y 1 aviso NU1900. Se utilizó el clon para conservar el helper que otro trabajo estaba modificando simultáneamente.
- **Navegador IAB/CUA:** ES/EN a 320, 390, 768 y 1440 px, ocho comprobaciones de disposición sin desbordamiento horizontal; cuatro indicadores y doce meses presentes. Campos/botón de filtros de al menos 47 px, acciones de detalle de 44 px. Mes completo y año/moneda pareados en móvil. Barra vertical en escritorio y horizontal bajo 480 px.
- **Flujos:** cambiar mes a enero y moneda a NIO conserva filtros GET y muestra cantidades de C$ en resumen, comparación del diciembre anterior, gráfico, tabla, mejor mes y ranking. Cambiar a inglés conserva mes/año/moneda y formatos de cultura. La tabla abre con Enter, muestra doce filas y foco de 2 px. Un enlace de devolución activado con teclado abre su detalle localizado. Actualizar conserva el reporte y devuelve el foco a su botón al terminar, comprobado tras corregir el desenfoque observado al deshabilitarlo.
- **Estados:** vistas iniciales de flota vacía, año sin contratación, placas pendientes y error de lectura comprobadas con adaptadores; filtros inválidos muestran error localizado sin skeleton permanente. Los modos sintéticos basados en HttpContext solo acreditan su render inicial: la hidratación del helper puede volver al modo normal. No se atribuye una prueba de recuperación manual persistente a ese adaptador. HTTP independiente confirmó anónimo 401 y detalle 200; no acredita el acceso de cuentas reales.
- **Revisión estática:** 59 claves ES/EN, sin faltantes ni duplicados; revisión independiente corrigió el binding literal de moneda y la pérdida de foco al actualizar. `git diff --check` sin errores de espacio en los archivos revisados. No se crearon archivos ni proyectos de pruebas automatizadas.
- **Límites:** conexión real bloqueada antes de ejecutar `DB_NAME()`/consultas: `SqlException 20` con proveedor nativo y `-2146893019` con managed, cifrado activado en ambos. No se modificaron conexión, certificados ni datos. No se acredita traducción/ejecución de las consultas en SQL real. La sesión CUA expiró durante la comprobación adicional de movimiento reducido y viewport de 2560 × 2540: no se acredita ese resultado, ni zoom, lector de pantalla físico, WCAG integral, Docker o despliegue.

### Comparación visual

Referencia nativa de Stitch y capturas finales de escritorio/móvil inspeccionadas con `view_image` en la misma revisión. Se verificó la fidelidad de la composición adaptada al sistema existente, con estas decisiones explícitas:

| Punto | Concepto y resultado comprobado |
| --- | --- |
| Composición | Cuatro indicadores, valor mensual, gráfico y resumen lateral, ranking y devoluciones en la secuencia prevista. Alertas adicionales responden a datos reales del modelo. |
| Identidad y paleta | Negro/amarillo en selección y acciones, superficies blancas y divisores finos del sistema vigente. Se conserva el logo auténtico y el shell existente. |
| Tipografía | H1 Barlow Condensed de 40 px en escritorio; encabezados operativos Public Sans de 16 px, conforme al sistema del repositorio. Se descarta la tipografía distinta del encabezado generado. |
| Contenido | Se sustituyen todas las cifras, nombres y placas de muestra por bindings. El render de verificación usa adaptadores claramente sintéticos; producción consultará el servicio real. La explicación de valor contratado se mantiene próxima al importe. |
| Gráfico y detalle | Doce barras y mes seleccionado amarillo con subrayado; cantidades más tabla de importes, lista de ranking y acciones de ver con nombres accesibles. Se corrigió el texto literal `report.Currency`. |
| Móvil y espaciado | Una columna principal, indicadores en pares, filtros compactos y barras horizontales legibles. Se corrigió el enlace pegado al número disponible y se comprobó ausencia de desbordamiento. |

Revisión de textos del primer viewport: título, descripción, filtros e indicadores proceden de recursos ES/EN; las diferencias del brief se registran arriba como adaptación funcional autorizada. Sin claims comerciales o controles ficticios del concepto. Capturas: [escritorio completo](../artifacts/ui-ux/2026-12-22/dashboard/dashboard-es-1440.jpg), [móvil completo](../artifacts/ui-ux/2026-12-22/dashboard/dashboard-es-390.jpg), [vista inicial](../artifacts/ui-ux/2026-12-22/dashboard/dashboard-preview.jpg). Viewport restaurado, pestaña de revisión cerrada y host temporal detenido; trabajo ajeno preservado.
