[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX : blocage de la manette Xbox en Bluetooth. Correctif non officiel de la communauté.](assets/banner.png)

# Descenders : correctif du blocage de la manette Xbox en Bluetooth

Correctif non officiel et open source pour la manette qui cesse de répondre pendant plusieurs secondes dans **Descenders** (Windows, Steam) quand une manette Xbox est connectée en Bluetooth.

> **Statut : correctif fonctionnel, peu testé.** Validé lors d'une session d'environ 3 minutes, sur un PC et avec une manette, dans la situation qui posait problème. D'autres retours sont les bienvenus. Le tableau complet de ce qui est prouvé se trouve dans le [README en anglais](README.md#evidence-and-status).

## Le problème

Le jeu reçoit toujours la manette, mais cesse d'y répondre pendant plusieurs secondes :

- Cela peut arriver en appuyant sur Start ou en pleine descente.
- Windows continue de recevoir la manette normalement.
- Une manette Xbox 360 en USB n'aurait pas le problème.

## La cause, en bref

En Bluetooth, le jeu enregistre une seule manette physique comme **deux périphériques** :

| Périphérique | Compris par le jeu ? |
|---|---|
| `XInput Controller` | Oui |
| `Unknown Device` (joystick Unity sans profil) | Aucun A, B, Start ni stick exploitable |

Le jeu n'écoute que le périphérique qui a reçu une entrée en dernier. Quand le périphérique inconnu prend la main, vos actions ne lui parviennent plus jusqu'à ce qu'il la rende. Tous les détails sont dans l'[analyse technique](docs/TECHNICAL_ANALYSIS.md), en anglais.

## Le correctif

Un seul changement : les joysticks sans profil sont marqués `Passive`, une option qui existe déjà dans la bibliothèque InControl. Un périphérique passif ne peut pas devenir le périphérique actif. Tout le patcheur tient dans un fichier court et lisible : [FixPassive.cs](FixPassive.cs).

## Installation

1. Fermez Descenders.
2. Double-cliquez sur `Install.bat`.

L'installateur compile le patcheur depuis le code source, avec le compilateur C# fourni avec Windows et le `Mono.Cecil.dll` livré avec le jeu. Il sauvegarde la DLL d'origine dans `Documents\Descenders_backup`. Relancez-le après chaque mise à jour du jeu, car Steam peut écraser le correctif.

**Désinstaller :** double-cliquez sur `Uninstall.bat` ou utilisez *Vérifier l'intégrité des fichiers du jeu* dans Steam.

**Essayez d'abord ceci, sans correctif :** lancez le jeu d'abord, puis allumez la manette. Lors de la seule session testée ainsi, le périphérique inconnu n'a jamais été créé et aucun blocage n'a été observé. Cette session utilisait la DLL modifiée, mais le code du correctif ne s'est jamais exécuté. Non testé avec le jeu d'origine.

## Risques

- Modifie `Assembly-CSharp.dll`, le fichier de code principal du jeu.
- Le jeu rejoint des salons en ligne et inclut l'anti-triche ACTk. **Il n'a pas été vérifié** s'il réagit à une DLL modifiée. À utiliser à vos risques et périls.
- Une manette inconnue qui n'est vraiment pas XInput ne pourra plus devenir le périphérique actif. Ce cas n'a pas été testé.
- Testé uniquement sur la version Steam `24473652`.
- Un plantage a été vu une fois, en quittant avec Alt+F4 pendant le chargement d'un niveau. Non testé avec le jeu d'origine.

## Plateformes

Le bug nécessite XInput et les joysticks Unity actifs en même temps, et dans ce code cela n'arrive que sous Windows.

| Plateforme | Statut |
|---|---|
| Windows, Steam | Plateforme cible. Testé sous Windows 11 |
| macOS et Linux natif | Ce mécanisme ne devrait pas s'appliquer : le gestionnaire XInput d'InControl ne s'active que sous Windows. Déduit du code de la version Windows. Non inspecté ni testé, et ce correctif n'est pas pour elles |
| Linux avec Proton | Exécute la version Windows, donc cela pourrait s'appliquer. Non testé |
| Xbox, PlayStation, Switch | Non concerné |
| Microsoft Store ou Game Pass | Non testé. L'installateur ne cherche que dans les bibliothèques Steam |

## Le correctif vous a aidé ?

Il est gratuit et le restera. Je suis développeur indé, et s'il a sauvé vos descentes, la meilleure façon de me remercier est d'essayer mon jeu mobile **Pocket Dunk**, un jeu de basket arcade gratuit pour iOS et Android.

[![Pocket Dunk, basket infini. Disponible sur l'App Store et Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Transparence

- Aucun lien ni soutien de RageSquid, No More Robots ou des auteurs d'InControl.
- Ce dépôt **ne contient ni code ni données du jeu**. Le correctif s'applique localement sur votre propre copie.
- La bannière utilise le logo de Descenders uniquement pour identifier le jeu. Le logo et le nom appartiennent à leurs propriétaires. L'image de la manette provient d'un PNG de l'utilisateur DeviantArt beanzbob01, et le nom et le logo Xbox appartiennent à Microsoft. Ni la bannière ni l'image de Pocket Dunk ne sont couvertes par la licence MIT.
- L'enquête et le code ont été réalisés avec Claude, l'assistant IA d'Anthropic, avec un joueur qui a reproduit le bug et fait tous les tests en jeu.

Vous pouvez tout vérifier vous-même avec le [guide de reproduction](docs/REPRODUCE_WITH_AI.md), avec ou sans IA. Licence [MIT](LICENSE), uniquement pour le code et la documentation de ce dépôt.
