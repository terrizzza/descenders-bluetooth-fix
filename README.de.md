[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: Xbox-Controller hängt über Bluetooth. Inoffizieller Community-Fix.](assets/banner.png)

# Descenders: Fix für hängende Xbox-Controller-Eingaben über Bluetooth

Inoffizieller Open-Source-Fix für Controller-Eingaben, die in **Descenders** (Windows, Steam) mehrere Sekunden lang hängen, wenn ein Xbox-Controller über Bluetooth verbunden ist.

> **Status: funktionierender Fix, wenig getestet.** Bestätigt in einer Sitzung von etwa 3 Minuten, auf einem PC mit einem Controller, unter der Bedingung, die vorher fehlschlug. Weitere Rückmeldungen sind willkommen. Die vollständige Tabelle, was belegt ist, steht im [englischen README](README.md#evidence-and-status).

## Das Problem

Das Spiel empfängt den Controller weiterhin, reagiert aber mehrere Sekunden lang nicht darauf:

- Das kann nach dem Drücken von Start oder mitten in der Abfahrt passieren.
- Windows empfängt den Controller weiterhin normal.
- Ein Xbox-360-Controller über USB soll das Problem nicht haben.

## Die Ursache, kurz

Über Bluetooth erfasst das Spiel einen einzigen physischen Controller als **zwei Geräte**:

| Gerät | Versteht das Spiel es? |
|---|---|
| `XInput Controller` | Ja |
| `Unknown Device` (Unity-Joystick ohne Profil) | Keine nutzbaren A-, B-, Start- oder Stick-Eingaben |

Das Spiel hört nur auf das Gerät mit der jüngsten Eingabe. Übernimmt das unbekannte Gerät, kommen deine Eingaben nicht mehr an, bis es wieder loslässt. Alle Details stehen in der [technischen Analyse](docs/TECHNICAL_ANALYSIS.md), auf Englisch.

## Der Fix

Eine einzige Änderung: Joysticks ohne Profil werden als `Passive` markiert, eine Option, die es in der InControl-Bibliothek bereits gibt. Ein passives Gerät kann nicht zum aktiven Gerät werden. Der ganze Patcher ist eine kurze, lesbare Datei: [FixPassive.cs](FixPassive.cs).

## Installation

1. Descenders schließen.
2. Doppelklick auf `Install.bat`.

Der Installer kompiliert den Patcher aus dem Quellcode, mit dem in Windows enthaltenen C#-Compiler und der `Mono.Cecil.dll` des Spiels. Die originale DLL wird in `Dokumente\Descenders_backup` gesichert. Nach jedem Spiel-Update erneut ausführen, da Steam den Patch überschreiben kann.

**Deinstallieren:** Doppelklick auf `Uninstall.bat` oder in Steam *Dateien auf Fehler überprüfen*.

**Probier zuerst das, ohne Patch:** Starte zuerst das Spiel und schalte erst danach den Controller ein. In der einzigen so getesteten Sitzung wurde das unbekannte Gerät nie angelegt und es trat kein Hänger auf. Diese Sitzung nutzte die gepatchte DLL, aber der Patch-Code lief nie. Mit dem unveränderten Spiel nicht getestet.

## Risiken

- Verändert `Assembly-CSharp.dll`, die Hauptcodedatei des Spiels.
- Das Spiel verbindet sich mit Online-Räumen und enthält das Anti-Cheat ACTk. **Nicht geprüft** ist, ob es auf eine veränderte DLL reagiert. Nutzung auf eigene Gefahr.
- Ein unbekannter Controller, der wirklich kein XInput ist, kann nicht mehr das aktive Gerät werden. Nicht getestet.
- Nur mit der Steam-Version `24473652` getestet.
- Einmal trat ein Absturz auf, beim Beenden mit Alt+F4 während ein Level lud. Mit dem unveränderten Spiel nicht getestet.

## Plattformen

Der Fehler braucht XInput und Unity-Joysticks gleichzeitig, und in diesem Code passiert das nur unter Windows.

| Plattform | Status |
|---|---|
| Windows, Steam | Zielplattform. Getestet unter Windows 11 |
| macOS und natives Linux | Der Mechanismus sollte nicht greifen: InControls XInput-Manager aktiviert sich nur unter Windows. Aus dem Code der Windows-Version abgeleitet. Nicht untersucht oder getestet, und dieser Patch ist nicht dafür gedacht |
| Linux mit Proton | Führt die Windows-Version aus, könnte also betroffen sein. Nicht getestet |
| Xbox, PlayStation, Switch | Nicht betroffen |
| Microsoft Store oder Game Pass | Nicht getestet. Der Installer sucht nur in Steam-Bibliotheken |

## Hat dir der Fix geholfen?

Er ist kostenlos und bleibt es. Ich bin Indie-Entwickler, und wenn er deine Abfahrten gerettet hat, sag am besten Danke, indem du mein Handyspiel **Pocket Dunk** ausprobierst, ein kostenloses Arcade-Basketballspiel für iOS und Android.

[![Pocket Dunk, endloser Basketball. Im App Store und bei Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Offenlegung

- Keine Verbindung zu oder Unterstützung durch RageSquid, No More Robots oder die InControl-Autoren.
- Dieses Repository **enthält keinen Spielcode und keine Spieldaten**. Der Patch wird lokal auf deine eigene Kopie angewendet.
- Das Banner nutzt das Descenders-Logo nur, um das Spiel zu kennzeichnen. Logo und Name gehören ihren Eigentümern. Das Controller-Bild stammt aus einem PNG des DeviantArt-Nutzers beanzbob01, Name und Logo von Xbox gehören Microsoft. Weder das Banner noch das Pocket-Dunk-Bild fallen unter die MIT-Lizenz.
- Analyse und Code entstanden mit Claude, dem KI-Assistenten von Anthropic, zusammen mit einem Spieler, der den Fehler reproduziert und alle Tests im Spiel gemacht hat.

Mit der [Anleitung zur Reproduktion](docs/REPRODUCE_WITH_AI.md) kannst du alles selbst prüfen, mit oder ohne KI. Lizenz [MIT](LICENSE), nur für Code und Dokumentation in diesem Repository.
