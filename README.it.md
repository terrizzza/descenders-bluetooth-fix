[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: il controller Xbox si blocca via Bluetooth](assets/banner.png)

# Descenders: correzione per il controller che si blocca via Bluetooth

Giochi a Descenders su PC con un controller Xbox via Bluetooth e all'improvviso smette di rispondere per qualche secondo? Non sei l'unico: è un bug che c'è da anni. L'ho indagato con l'aiuto di un'IA (Claude), e abbiamo trovato la causa e una correzione.

## Cosa succede

Via Bluetooth, il gioco vede il tuo controller **due volte**: una come controller vero e una come "dispositivo sconosciuto" che non sa leggere. Il gioco ascolta solo l'ultimo che si è mosso, e a volte tocca a quello sconosciuto. Finché comanda lui, i tuoi tasti non arrivano.

## Come lo sistemano questi file

La patch dice al gioco di ignorare quel dispositivo sconosciuto, così il tuo controller vero non perde mai il controllo. È una modifica di una sola riga.

1. Chiudi Descenders.
2. Fai doppio clic su `Install.bat`.

Fatto. Per toglierla: `Uninstall.bat`, oppure *Verifica integrità dei file di gioco* su Steam. Riesegui `Install.bat` dopo ogni aggiornamento del gioco.

## Non ti fidi dei miei file?

Giusto. Non devi scaricare niente: dai il link di questo repository alla tua IA (Claude, ChatGPT, quella che usi sul PC) e chiedile qualcosa come:

```text
Leggi https://github.com/terrizzza/descenders-bluetooth-fix, spiegami cosa fa e applica tu stesso la stessa correzione al mio Descenders, senza usare i suoi file.
```

Tutta la spiegazione tecnica è in [docs](docs), scritta perché un'IA (o tu) possa verificarla.

## Da sapere

- Modifica un file del gioco. L'originale viene salvato.
- Il gioco ha un anti-cheat e non sappiamo se gli dà fastidio. Usalo a tuo rischio.
- Provato solo su un PC e con un controller. Se lo provi, facci sapere com'è andata!

## Ti è stato utile?

Se vuoi supportarmi, scarica il mio gioco per smartphone **Pocket Dunk** (gratis) e lasciagli una recensione. Mi aiuta tantissimo 🙏

E se hai una stampante 3D o un monopattino Xiaomi/Ninebot, dai un'occhiata a **Printer Tools** e **Scooter Tools**. Non sono mie, ma le consiglio.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk su App Store e Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Correzione non ufficiale, senza legami con RageSquid o No More Robots. Questo repository non contiene nulla del gioco. Licenza [MIT](LICENSE) per il codice; loghi e immagini appartengono ai rispettivi proprietari. Tutti i dettagli in [docs/DETAILS.md](docs/DETAILS.md) (in inglese).</sub>
