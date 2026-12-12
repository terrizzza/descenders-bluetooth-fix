[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: el mando Xbox se congela por Bluetooth](assets/banner.png)

# Descenders: arreglo del mando que se congela por Bluetooth

¿Juegas a Descenders en PC con un mando Xbox por Bluetooth y de repente deja de responder unos segundos? No eres el único: es un fallo que lleva años ahí. Lo he investigado con ayuda de una IA (Claude), y hemos dado con la causa y con un arreglo.

## Qué pasa

Por Bluetooth, el juego ve tu mando **dos veces**: una como mando de verdad y otra como un «dispositivo desconocido» que no sabe leer. El juego solo hace caso al último que se ha movido, y a veces le toca al desconocido. Mientras manda él, tus botones no llegan.

## Cómo lo arreglan estos archivos

El parche le dice al juego que ignore ese dispositivo desconocido, así que tu mando de verdad nunca pierde el control. Es un cambio de una sola línea.

1. Cierra Descenders.
2. Haz doble clic en `Install.bat`.

Listo. Para quitarlo: `Uninstall.bat`, o *Verificar integridad de los archivos* en Steam. Vuelve a ejecutar `Install.bat` después de cada actualización del juego.

## ¿No te fías de mis archivos?

Normal. No hace falta que descargues nada: pásale el enlace de este repositorio a tu IA (Claude, ChatGPT, la que uses en tu PC) y pídele algo así:

```text
Lee https://github.com/terrizzza/descenders-bluetooth-fix, explícame qué hace y aplica tú mismo el mismo arreglo a mi Descenders, sin usar sus archivos.
```

Toda la explicación técnica está en [docs](docs), pensada para que una IA (o tú) la compruebe.

## Ten en cuenta

- Modifica un archivo del juego. Se guarda una copia del original.
- El juego tiene antitrampas y no sabemos si le afecta. Úsalo bajo tu responsabilidad.
- Solo se ha probado en un PC y con un mando. Si lo pruebas, ¡cuéntanos qué tal!

## ¿Te ha ayudado?

Si quieres apoyarme, descarga mi juego para móvil **Pocket Dunk** (gratis) y déjale una valoración. Me ayuda muchísimo 🙏

Y si tienes una impresora 3D o un patinete Xiaomi/Ninebot, échale un ojo a **Printer Tools** y **Scooter Tools**. No son mías, pero las recomiendo.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk en App Store y Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Arreglo no oficial, sin relación con RageSquid ni No More Robots. Este repositorio no contiene nada del juego. Licencia [MIT](LICENSE) para el código; los logos e imágenes son de sus dueños. Todos los detalles en [docs/DETAILS.md](docs/DETAILS.md) (en inglés).</sub>
