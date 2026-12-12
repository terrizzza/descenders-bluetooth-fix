[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: blocco del controller Xbox via Bluetooth. Correzione non ufficiale della community.](assets/banner.png)

# Descenders: correzione del blocco del controller Xbox via Bluetooth

Correzione non ufficiale e open source per il controller che smette di rispondere per diversi secondi in **Descenders** (Windows, Steam) quando un controller Xbox è collegato via Bluetooth.

> **Stato: correzione funzionante, pochi test.** Verificata in una sessione di circa 3 minuti, su un PC e con un controller, nella condizione che prima falliva. Altre segnalazioni sono benvenute. La tabella completa di ciò che è dimostrato è nel [README in inglese](README.md#evidence-and-status).

## Il problema

Il gioco continua a ricevere il controller, ma smette di rispondergli per diversi secondi:

- Può succedere premendo Start o durante la discesa.
- Windows continua a ricevere il controller normalmente.
- È stato segnalato che un controller Xbox 360 via USB non ha il problema.

## La causa, in breve

Via Bluetooth, il gioco registra un solo controller fisico come **due dispositivi**:

| Dispositivo | Il gioco lo capisce? |
|---|---|
| `XInput Controller` | Sì |
| `Unknown Device` (joystick Unity senza profilo) | Nessun A, B, Start o stick utilizzabile |

Il gioco ascolta solo il dispositivo che ha ricevuto l'input più recente. Quando prende il controllo quello sconosciuto, i tuoi comandi non arrivano più finché non lo rilascia. Tutti i dettagli sono nell'[analisi tecnica](docs/TECHNICAL_ANALYSIS.md), in inglese.

## La correzione

Una sola modifica: i joystick senza profilo vengono marcati come `Passive`, un'opzione che esiste già nella libreria InControl. Un dispositivo passivo non può diventare quello attivo. Tutto il patcher è un file breve e leggibile: [FixPassive.cs](FixPassive.cs).

## Installazione

1. Chiudi Descenders.
2. Fai doppio clic su `Install.bat`.

L'installer compila il patcher dal codice sorgente, con il compilatore C# incluso in Windows e il `Mono.Cecil.dll` fornito con il gioco. Salva la DLL originale in `Documenti\Descenders_backup`. Rieseguilo dopo ogni aggiornamento del gioco, perché Steam può sovrascrivere la patch.

**Disinstallare:** fai doppio clic su `Uninstall.bat` oppure usa *Verifica integrità dei file di gioco* su Steam.

**Prova prima questo, senza patch:** avvia prima il gioco e solo dopo accendi il controller. Nell'unica sessione provata così, il dispositivo sconosciuto non è mai stato creato e non si è visto nessun blocco. Quella sessione usava la DLL modificata, ma il codice della patch non è mai stato eseguito. Non provato con il gioco originale.

## Rischi

- Modifica `Assembly-CSharp.dll`, il file di codice principale del gioco.
- Il gioco entra in stanze online e include l'anti-cheat ACTk. **Non è stato verificato** se reagisce a una DLL modificata. Usalo a tuo rischio.
- Un controller sconosciuto che davvero non è XInput non potrà più diventare il dispositivo attivo. Caso non testato.
- Testato solo sulla versione Steam `24473652`.
- Un crash è stato visto una volta, chiudendo con Alt+F4 durante il caricamento di un livello. Non provato con il gioco originale.

## Piattaforme

Il bug richiede XInput e i joystick Unity attivi insieme, e in questo codice succede solo su Windows.

| Piattaforma | Stato |
|---|---|
| Windows, Steam | Piattaforma di riferimento. Testato su Windows 11 |
| macOS e Linux nativo | Il meccanismo non dovrebbe applicarsi: il gestore XInput di InControl si attiva solo su Windows. Dedotto dal codice della versione Windows. Non ispezionate né testate, e questa patch non è per loro |
| Linux con Proton | Esegue la versione Windows, quindi potrebbe applicarsi. Non testato |
| Xbox, PlayStation, Switch | Non applicabile |
| Microsoft Store o Game Pass | Non testato. L'installer cerca solo nelle librerie Steam |

## Ti è stato utile?

È gratis e lo resterà. Sono uno sviluppatore indie, e se ti ha salvato le discese, il modo migliore per ringraziarmi è provare il mio gioco per smartphone **Pocket Dunk**, un arcade di basket gratuito per iOS e Android.

[![Pocket Dunk, basket infinito. Scaricalo su App Store e Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Trasparenza

- Nessun legame né sostegno da parte di RageSquid, No More Robots o degli autori di InControl.
- Questo repository **non contiene codice né dati del gioco**. La patch si applica in locale sulla tua copia.
- Il banner usa il logo di Descenders solo per identificare il gioco. Logo e nome appartengono ai rispettivi proprietari. L'immagine del controller proviene da un PNG dell'utente DeviantArt beanzbob01, e il nome e il logo Xbox appartengono a Microsoft. Né il banner né l'immagine di Pocket Dunk sono coperti dalla licenza MIT.
- L'indagine e il codice sono stati realizzati con Claude, l'assistente IA di Anthropic, insieme a un giocatore che ha riprodotto il bug e fatto tutti i test in gioco.

Puoi verificare tutto da solo con la [guida alla riproduzione](docs/REPRODUCE_WITH_AI.md), con o senza IA. Licenza [MIT](LICENSE), solo per il codice e la documentazione di questo repository.
