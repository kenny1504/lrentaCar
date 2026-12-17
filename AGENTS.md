# Instrucciones de trabajo — L Rent A Car

Antes de realizar cualquier tarea, leer y respetar `Agent.md` y `app.md` en la raíz, además de las instrucciones adicionales del directorio correspondiente. Este archivo complementa esas directrices; no las sustituye ni modifica las prohibiciones, el alcance funcional, la arquitectura o las reglas de seguridad existentes. Las instrucciones explícitas del usuario prevalecen sobre los defaults de las skills.

## Estándares obligatorios de diseño UI/UX y Google Stitch

1. Google Stitch MCP es la herramienta principal y obligatoria para diseñar nuevas interfaces y realizar rediseños visuales significativos.
2. Antes de crear o modernizar una interfaz, verificar la disponibilidad de Google Stitch y utilizar las skills relacionadas que estén instaladas.
3. Utilizar Google Stitch para generar propuestas visuales y definir la composición de las interfaces antes de implementarlas.
4. Consultar obligatoriamente `DESIGN.md` antes de implementar cambios visuales.
5. Mantener la identidad visual y los componentes establecidos en el sistema de diseño, incluido el logotipo y la identidad negra y amarilla de L Rent A Car.
6. Adaptar los diseños de Stitch a las tecnologías existentes del proyecto: .NET, C#, componentes Razor de Blazor y Tailwind CSS. El código generado es una referencia que requiere revisión; no autoriza migraciones de framework.
7. Priorizar interfaces modernas, limpias, profesionales, atractivas y funcionales.
8. Utilizar degradados suaves, texturas sutiles y recursos decorativos únicamente cuando aporten valor sin perjudicar la legibilidad, la productividad o el rendimiento.
9. Evitar diseños genéricos, repetitivos o excesivamente decorados.
10. Priorizar usabilidad, accesibilidad, responsive design y rendimiento. Validar teclado, foco, movimiento reducido y las resoluciones pertinentes; el objetivo de accesibilidad es WCAG 2.2 AA.
11. Reutilizar componentes y design tokens existentes y centralizar las decisiones visuales en la entrada de Tailwind; no duplicar estilos ni editar CSS generado.
12. No introducir dependencias innecesarias.
13. Preservar las reglas de negocio y funcionalidades existentes, incluidos rutas, contratos, permisos, validaciones, identificadores, eventos y bindings. No enviar secretos ni datos reales de clientes a Stitch.
14. Validar visualmente las interfaces implementadas en navegador y comprobar sus flujos y estados relevantes. Una compilación correcta no acredita apariencia ni comportamiento real.
15. Actualizar `DESIGN.md` cuando se incorporen nuevas decisiones visuales, distinguiendo las propuestas pendientes de las decisiones aprobadas.
16. Si Google Stitch no está disponible, informar al usuario antes de continuar con tareas de diseño que requieran su utilización; no simular su uso.
17. Las correcciones menores que no impliquen decisiones de diseño podrán implementarse directamente, respetando el sistema visual establecido.

Estas reglas se aplican permanentemente a las futuras tareas de desarrollo frontend. Para la modernización integral solicitada, la dirección artística inicial requiere aprobación del usuario antes de implementar interfaces. Las propuestas y documentos preparatorios no acreditan esa aprobación ni una interfaz implementada. Una vez aprobada la identidad, continuar con los módulos dentro del alcance autorizado sin pedir aprobación individual por pantalla; las decisiones de arquitectura o funcionalidad ajenas al alcance requieren autorización específica.
