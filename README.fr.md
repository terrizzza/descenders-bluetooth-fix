[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX : la manette Xbox se bloque en Bluetooth](assets/banner.png)

# Descenders : correctif pour la manette qui se bloque en Bluetooth

Vous jouez à Descenders sur PC avec une manette Xbox en Bluetooth, et d'un coup elle ne répond plus pendant quelques secondes ? Vous n'êtes pas seul : ce bug traîne depuis des années. J'ai enquêté avec l'aide d'une IA (Claude), et on a trouvé la cause et un correctif.

## Ce qui se passe

En Bluetooth, le jeu voit votre manette **deux fois** : une fois comme vraie manette, et une fois comme « périphérique inconnu » qu'il ne sait pas lire. Le jeu n'écoute que celui qui a bougé en dernier, et parfois c'est l'inconnu. Tant qu'il a la main, vos boutons ne passent pas.

## Comment ces fichiers le corrigent

Le correctif dit au jeu d'ignorer ce périphérique inconnu, donc votre vraie manette ne perd jamais la main. C'est un changement d'une seule ligne.

1. Fermez Descenders.
2. Double-cliquez sur `Install.bat`.

C'est tout. Pour l'enlever : `Uninstall.bat`, ou *Vérifier l'intégrité des fichiers du jeu* dans Steam. Relancez `Install.bat` après chaque mise à jour du jeu.

## Vous ne faites pas confiance à mes fichiers ?

C'est normal. Pas besoin de télécharger quoi que ce soit : donnez le lien de ce dépôt à votre IA (Claude, ChatGPT, celle que vous utilisez sur votre PC) et demandez-lui quelque chose comme :

```text
Lis https://github.com/terrizzza/descenders-bluetooth-fix, explique-moi ce qu'il fait et applique toi-même le même correctif à mon Descenders, sans utiliser ses fichiers.
```

Toute l'explication technique est dans [docs](docs), écrite pour qu'une IA (ou vous) puisse la vérifier.

## Bon à savoir

- Ça modifie un fichier du jeu. L'original est sauvegardé.
- Le jeu a un anti-triche, et on ne sait pas s'il réagit. À vos risques et périls.
- Testé seulement sur un PC avec une manette. Si vous essayez, dites-nous ce que ça donne !

## Ça vous a aidé ?

Si vous voulez me soutenir, téléchargez mon jeu mobile **Pocket Dunk** (gratuit) et laissez-lui une note. Ça m'aide énormément 🙏

Et si vous avez une imprimante 3D ou une trottinette Xiaomi/Ninebot, jetez un œil à **Printer Tools** et **Scooter Tools**. Elles ne sont pas de moi, mais je les recommande.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk sur l'App Store et Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Correctif non officiel, sans lien avec RageSquid ni No More Robots. Ce dépôt ne contient rien du jeu. Licence [MIT](LICENSE) pour le code ; logos et images appartiennent à leurs propriétaires. Tous les détails dans [docs/DETAILS.md](docs/DETAILS.md) (en anglais).</sub>
