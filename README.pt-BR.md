[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: controle Xbox trava via Bluetooth](assets/banner.png)

# Descenders: correção do controle que trava via Bluetooth

Joga Descenders no PC com um controle Xbox via Bluetooth e de repente ele para de responder por alguns segundos? Você não está sozinho: esse bug existe há anos. Investiguei com a ajuda de uma IA (Claude), e encontramos a causa e uma correção.

## O que acontece

Via Bluetooth, o jogo vê seu controle **duas vezes**: uma como controle de verdade e outra como um "dispositivo desconhecido" que ele não sabe ler. O jogo só escuta o último que se mexeu, e às vezes é o desconhecido. Enquanto ele manda, seus botões não chegam.

## Como estes arquivos corrigem

O patch diz ao jogo para ignorar esse dispositivo desconhecido, então seu controle de verdade nunca perde o controle. É uma mudança de uma linha só.

1. Feche o Descenders.
2. Clique duas vezes em `Install.bat`.

Pronto. Para desfazer: `Uninstall.bat`, ou *Verificar integridade dos arquivos* na Steam. Rode `Install.bat` de novo após cada atualização do jogo.

## Não confia nos meus arquivos?

Justo. Você não precisa baixar nada: passe o link deste repositório para a sua IA (Claude, ChatGPT, a que você usa no PC) e peça algo assim:

```text
Leia https://github.com/terrizzza/descenders-bluetooth-fix, me explique o que faz e aplique você mesmo a mesma correção no meu Descenders, sem usar os arquivos dele.
```

Toda a explicação técnica está em [docs](docs), feita para uma IA (ou você) conferir.

## Bom saber

- Altera um arquivo do jogo. O original fica salvo.
- O jogo tem antitrapaça, e não sabemos se ele se importa. Use por sua conta e risco.
- Testado só em um PC e com um controle. Se testar, conta pra gente como foi!

## Ajudou?

Se quiser me apoiar, baixe meu jogo para celular **Pocket Dunk** (grátis) e deixe uma avaliação. Ajuda muito 🙏

E se você tem uma impressora 3D ou um patinete Xiaomi/Ninebot, dá uma olhada no **Printer Tools** e no **Scooter Tools**. Não são meus, mas eu recomendo.

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk na App Store e no Google Play" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>Correção não oficial, sem relação com a RageSquid ou a No More Robots. Este repositório não contém nada do jogo. Licença [MIT](LICENSE) para o código; logos e imagens pertencem aos seus donos. Todos os detalhes em [docs/DETAILS.md](docs/DETAILS.md) (em inglês).</sub>
