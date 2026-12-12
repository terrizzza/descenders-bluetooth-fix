[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: Xbox-Controller hängt über Bluetooth](assets/banner.png)

# Descenders: Fix für den Controller, der über Bluetooth hängt

Du spielst Descenders am PC mit einem Xbox-Controller über Bluetooth, und plötzlich reagiert er ein paar Sekunden lang nicht? Du bist nicht allein: Dieser Bug gibt es schon seit Jahren. Ich habe ihn mit Hilfe einer KI (Claude) untersucht, und wir haben die Ursache und einen Fix gefunden.

## Was passiert

Über Bluetooth sieht das Spiel deinen Controller **zweimal**: einmal als echten Controller und einmal als „unbekanntes Gerät“, das es nicht lesen kann. Das Spiel hört nur auf das, was sich zuletzt bewegt hat, und manchmal ist das das unbekannte. Solange es das Sagen hat, kommen deine Tasten nicht an.

## Wie diese Dateien das beheben

Der Patch sagt dem Spiel, dass es dieses unbekannte Gerät ignorieren soll. So verliert dein echter Controller nie die Kontrolle. Es ist eine Änderung von einer Zeile.

1. Descenders schließen.
2. Doppelklick auf `Install.bat`.

Fertig. Rückgängig machen: `Uninstall.bat`, oder in Steam *Dateien auf Fehler überprüfen*. Nach jedem Spiel-Update `Install.bat` erneut ausführen.

## Du traust meinen Dateien nicht?

Verständlich. Du musst nichts herunterladen: Gib deiner KI (Claude, ChatGPT, was du am PC nutzt) den Link zu diesem Repo und frag etwa:

```text
Lies https://github.com/terrizzza/descenders-bluetooth-fix, erklär mir, was es tut, und wende denselben Fix selbst auf mein Descenders an, ohne seine Dateien zu benutzen.
```

Die ganze technische Erklärung steht in [docs](docs), so geschrieben, dass eine KI (oder du) sie prüfen kann.

## Gut zu wissen

- Es ändert eine Spieldatei. Das Original wird gesichert.
- Das Spiel hat ein Anti-Cheat, und wir wissen nicht, ob es das stört. Nutzung auf eigene Gefahr.
- Nur auf einem PC mit einem Controller getestet. Wenn du es ausprobierst, sag uns, wie es lief!

## Hat es geholfen?

Wenn du mich unterstützen willst, lade mein Handyspiel **Pocket Dunk** (kostenlos) herunter und gib ihm eine Bewertung. Das hilft mir sehr 🙏

Und wenn du einen 3D-Drucker oder einen Xiaomi/Ninebot-Scooter hast, schau dir **Printer Tools** und **Scooter Tools** an. Sie sind nicht von mir, aber ich kann sie empfehlen.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk im App Store und bei Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Inoffizieller Fix, keine Verbindung zu RageSquid oder No More Robots. Dieses Repo enthält nichts aus dem Spiel. [MIT](LICENSE)-Lizenz für den Code; Logos und Bilder gehören ihren Eigentümern. Alle Details in [docs/DETAILS.md](docs/DETAILS.md) (auf Englisch).</sub>
