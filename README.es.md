[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: congelación del mando Xbox por Bluetooth. Arreglo no oficial de la comunidad.](assets/banner.png)

# Descenders: arreglo de la congelación del mando Xbox por Bluetooth

Arreglo no oficial y de código abierto para la entrada del mando que se congela durante varios segundos en **Descenders** (Windows, Steam) cuando un mando Xbox va por Bluetooth.

> **Estado: arreglo funcional, con pocas pruebas.** Se ha validado en una sesión de unos 3 minutos, en un PC y con un mando, en la condición que antes fallaba. Se agradecen más resultados. La tabla completa de lo demostrado está en el [README en inglés](README.md#evidence-and-status).

## El problema

El juego sigue recibiendo el mando, pero deja de responderle durante varios segundos:

- Puede pasar al pulsar Start o mientras conduces.
- Windows sigue recibiendo el mando con normalidad.
- Se ha informado de que un mando de Xbox 360 por USB no tiene el problema.

## La causa, en resumen

Por Bluetooth, el juego registra un solo mando físico como **dos dispositivos**:

| Dispositivo | ¿Lo entiende el juego? |
|---|---|
| `XInput Controller` | Sí |
| `Unknown Device` (joystick de Unity sin perfil) | No recibe A, B, Start ni stick utilizables |

El juego solo escucha al dispositivo que ha tenido entrada más reciente. Cuando toma el control el desconocido, tus pulsaciones dejan de llegarle hasta que lo suelta. Todos los detalles están en el [análisis técnico](docs/TECHNICAL_ANALYSIS.md), en inglés.

## El arreglo

Un solo cambio: los joysticks sin perfil se marcan como `Passive`, una opción que ya existe en la librería InControl. Un dispositivo pasivo no puede convertirse en el activo. Todo el parcheador es un archivo corto y legible: [FixPassive.cs](FixPassive.cs).

## Instalación

1. Cierra Descenders.
2. Haz doble clic en `Install.bat`.

El instalador compila el parcheador desde el código fuente, con el compilador de C# incluido en Windows y el `Mono.Cecil.dll` que trae el juego. Guarda la DLL original en `Documentos\Descenders_backup`. Ejecútalo otra vez tras cada actualización del juego, porque Steam puede sobrescribir el parche.

**Desinstalar:** haz doble clic en `Uninstall.bat` o usa *Verificar integridad de los archivos* en Steam.

**Prueba esto antes, sin parche:** abre primero el juego y enciende el mando después. En la única sesión probada así, el dispositivo desconocido no llegó a crearse y no se vio ninguna congelación. Esa sesión usaba la DLL parcheada, pero el código del parche no llegó a ejecutarse. No se ha probado con el juego sin modificar.

## Riesgos

- Modifica `Assembly-CSharp.dll`, el archivo principal de código del juego.
- El juego entra en salas online e incluye el antitrampas ACTk. **No se ha comprobado** si sus detectores reaccionan a una DLL modificada. Úsalo bajo tu responsabilidad.
- Un mando desconocido que realmente no sea XInput ya no podrá ser el dispositivo activo. Este caso no se ha probado.
- Solo se ha probado en la versión de Steam `24473652`.
- Se vio un cierre inesperado una vez, al salir con Alt+F4 durante la carga de un nivel. No se ha probado si también ocurre con el juego sin modificar.

## Plataformas

El fallo necesita XInput y los joysticks de Unity funcionando a la vez, y en este código eso solo ocurre en Windows.

| Plataforma | Estado |
|---|---|
| Windows, Steam | Plataforma objetivo. Probado en Windows 11 |
| macOS y Linux nativo (Steam indica ambos) | Este mecanismo no debería aplicarse: el gestor XInput de InControl solo se activa en Windows. Deducido del código de la versión de Windows. Esas versiones no se han inspeccionado ni probado, y este parche no es para ellas |
| Linux con Proton | Ejecuta la versión de Windows, así que podría aplicarse. Sin probar |
| Xbox, PlayStation, Switch | No aplica |
| Microsoft Store o Game Pass | Sin probar. El instalador solo busca en bibliotecas de Steam |

## ¿Te ha servido?

Es gratis y lo seguirá siendo. Soy desarrollador indie, y si te ha salvado las bajadas, la mejor forma de agradecerlo es probar mi juego para móvil **Pocket Dunk**, un arcade de baloncesto gratis para iOS y Android.

[![Pocket Dunk, baloncesto infinito. Descárgalo en App Store y Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Transparencia

- Sin relación ni respaldo de RageSquid, No More Robots ni los autores de InControl.
- Este repositorio **no contiene código ni datos del juego**. El parche se aplica en local sobre tu propia copia.
- El encabezado usa el logo de Descenders solo para identificar el juego. El logo y el nombre pertenecen a sus propietarios. La imagen del mando procede de un PNG del usuario de DeviantArt beanzbob01, y el nombre y el logo de Xbox pertenecen a Microsoft. Ni el encabezado ni la imagen de Pocket Dunk están cubiertos por la licencia MIT.
- La investigación y el código se hicieron con Claude, el asistente de IA de Anthropic, junto con un jugador que reprodujo el fallo e hizo todas las pruebas en el juego.

Puedes comprobarlo todo por tu cuenta con la [guía de reproducción](docs/REPRODUCE_WITH_AI.md), con o sin IA. Licencia [MIT](LICENSE), solo para el código y la documentación de este repositorio.
