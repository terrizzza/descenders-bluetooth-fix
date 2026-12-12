[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: Bluetooth Xbox controller input freeze](assets/banner.png)

# Descenders: fix for the controller freezing over Bluetooth

Playing Descenders on PC with an Xbox controller over Bluetooth, and it suddenly stops responding for a few seconds? You're not alone: this bug has been around for years. I dug into it with the help of an AI (Claude), and we found the cause and a fix.

## What's going on

Over Bluetooth, the game sees your controller **twice**: once as a real controller, and once as an "unknown device" it can't read. The game only listens to whichever one moved last, and sometimes that's the unknown one. While it's in charge, your buttons don't get through.

## How these files fix it

The patch tells the game to ignore that unknown device, so your real controller never loses control. It's a one-line change.

1. Close Descenders.
2. Double-click `Install.bat`.

That's it. To undo it: `Uninstall.bat`, or *Verify integrity of game files* in Steam. Run `Install.bat` again after each game update.

## Don't trust my files?

Fair enough. You don't need to download anything: give your AI (Claude, ChatGPT, whichever you use on your PC) the link to this repo and ask something like:

```text
Read https://github.com/terrizzza/descenders-bluetooth-fix, explain what it does, and apply the same fix to my Descenders yourself, without using its files.
```

All the technical detail is in [docs](docs), written so an AI (or you) can check it.

## Good to know

- It changes one game file. The original is backed up.
- The game has an anti-cheat, and we don't know if it cares. Use at your own risk.
- Only tested on one PC with one controller. If you try it, let us know how it went!

## Did it help?

If you'd like to support me, download my mobile game **Pocket Dunk** (free) and leave it a rating. It helps me a lot 🙏

And if you have a 3D printer or a Xiaomi/Ninebot scooter, take a look at **Printer Tools** and **Scooter Tools**. They're not mine, but I recommend them.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk on the App Store and Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Unofficial fix, not affiliated with RageSquid or No More Robots. This repo contains nothing from the game. [MIT](LICENSE) license for the code; logos and images belong to their owners. Full details in [docs/DETAILS.md](docs/DETAILS.md).</sub>
