# Prefijos telefónicos y banderas

El selector usa un catálogo local de **245 países y territorios con plan telefónico**, con Nicaragua (`NI`, `+505`) como selección inicial. Los prefijos compartidos conservan una entrada por territorio y su bandera; por ejemplo, Estados Unidos y Canadá figuran por separado con `+1`. Incluye Ascensión, Tristán de Acuña y Kosovo. Los servicios globales no geográficos, como `+800`, no representan países y no tienen una bandera nacional en este catálogo.

## Fuentes y licencias

Datos descargados el 15 de diciembre de 2026:

- [Google libphonenumber: PhoneNumberMetadata.xml](https://github.com/google/libphonenumber/blob/master/resources/PhoneNumberMetadata.xml): códigos de país, prefijos nacionales, longitudes posibles y patrones utilizados únicamente para distinguir territorios con prefijo compartido. [Licencia Apache 2.0](licenses/libphonenumber-Apache-2.0.txt).
- [Unicode CLDR JSON](https://github.com/unicode-org/cldr-json): nombres españoles e ingleses de territorios (`cldr-localenames-full/main/es/territories.json` y `en/territories.json`), centralizados en `PhoneCountries.resx` y `PhoneCountries.en.resx`. [Licencia Unicode V3](licenses/Unicode-CLDR.txt).
- [flag-icons](https://github.com/lipis/flag-icons): banderas SVG 4:3 almacenadas localmente en `wwwroot/images/flags`, con su [licencia MIT](../src/LRentACar.Web/wwwroot/images/flags/LICENSE.txt). Ascensión usa el recurso original `sh-ac.svg` renombrado `ac.svg`; Tristán de Acuña usa `sh-ta.svg` renombrado `ta.svg`.

No se instala una biblioteca de teléfono o iconos ni se consulta un servicio externo al abrir formularios. Las banderas se sirven desde los recursos estáticos de la aplicación, también en Windows, donde una bandera expresada como emoji puede no verse.

Huellas SHA-256 de los originales descargados, para identificar este snapshot aunque cambien las ramas de origen:

| Original | SHA-256 |
| --- | --- |
| `PhoneNumberMetadata.xml` | `F62A559F536414FAEB33F5D966F8B3EF21A14484C6CFDBBE57BEAE9ECDBDC581` |
| CLDR español `territories.json` | `027B9C91D4E923D506B404415648691EF41EBDE721AA454CEE4D9F7F66B3EA62` |
| CLDR inglés `territories.json` | `1326FB3BCDF8B8CF63DF73EA02EA7F8BF7A8362CBB60BD12BCDB53F3AD22BF04` |
| ZIP `flag-icons/main` | `0B20FAD6F4C3D1F82D37BDA91435BAF3442D82F5BC81CD73DEFB7755F75EE59E` |

## Composición y compatibilidad

`PhoneNumbers.Split` separa los números internacionales al cargar datos existentes, incluidos `+505`, `00505` y registros numéricos sin signo cuyo prefijo y longitud permiten interpretarlos. Los números nacionales compatibles con el país predeterminado conservan ese país. La identificación de país en un código compartido usa los patrones del plan telefónico y, si persiste la ambigüedad, respeta el país elegido o el país principal del prefijo.

`PhoneNumbers.Compose` conserva el número completo como una sola cadena internacional `+prefijo+número`, compatible con los contratos y campos actuales; no requiere una migración SQL. Un campo vacío permanece vacío. Se aceptan espacios, guiones, puntos y paréntesis como formato. Una entrada con caracteres no permitidos se conserva para que la validación la señale; no se convierte silenciosamente en otro teléfono.

Al introducir un número nacional, la composición solo reconoce un prefijo repetido del país elegido si sus longitudes lo distinguen del número nacional. No cambia de país mientras se escriben dígitos locales. El prefijo de marcación nacional se retira cuando el resto tiene una longitud posible y el original no coincide con el patrón nacional del plan. Esto incluye planes de longitud variable, como Alemania (`030…`) y Australia (`04…`), además de Reino Unido y Francia. Los números que ya coinciden con el patrón nacional conservan sus dígitos, y los ceros significativos italianos permanecen intactos porque Italia no define ese cero como prefijo de marcación nacional.

`PhoneNumbers.IsPossible` verifica caracteres, longitudes del plan y el límite internacional de 15 dígitos. Esta comprobación acredita una estructura posible; no consulta operadores ni acredita que el teléfono esté asignado, tenga WhatsApp o pueda recibir llamadas. La obligatoriedad de cada campo sigue siendo responsabilidad de su formulario.

La información de planes telefónicos puede cambiar. Para actualizar el catálogo se deben volver a revisar las fuentes y regenerar conjuntamente los prefijos, nombres y banderas; no se hacen cambios automáticos en los teléfonos ya guardados.
