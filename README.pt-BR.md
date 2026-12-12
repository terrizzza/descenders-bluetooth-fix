[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: travamento do controle Xbox via Bluetooth. Correção não oficial da comunidade.](assets/banner.png)

# Descenders: correção do travamento do controle Xbox via Bluetooth

Correção não oficial e de código aberto para o controle que para de responder por vários segundos em **Descenders** (Windows, Steam) quando um controle Xbox está conectado via Bluetooth.

> **Status: correção funcional, poucos testes.** Validada em uma sessão de cerca de 3 minutos, em um PC e com um controle, na condição que antes falhava. Mais relatos são bem-vindos. A tabela completa do que foi comprovado está no [README em inglês](README.md#evidence-and-status).

## O problema

O jogo continua recebendo o controle, mas deixa de responder a ele por vários segundos:

- Pode acontecer ao apertar Start ou durante a descida.
- O Windows continua recebendo o controle normalmente.
- Foi relatado que um controle de Xbox 360 via USB não tem o problema.

## A causa, em resumo

Via Bluetooth, o jogo registra um único controle físico como **dois dispositivos**:

| Dispositivo | O jogo entende? |
|---|---|
| `XInput Controller` | Sim |
| `Unknown Device` (joystick do Unity sem perfil) | Não recebe A, B, Start nem analógico utilizáveis |

O jogo só escuta o dispositivo que recebeu entrada mais recentemente. Quando o desconhecido assume o controle, seus comandos deixam de chegar até ele soltar. Todos os detalhes estão na [análise técnica](docs/TECHNICAL_ANALYSIS.md), em inglês.

## A correção

Uma única mudança: joysticks sem perfil são marcados como `Passive`, uma opção que já existe na biblioteca InControl. Um dispositivo passivo não pode se tornar o ativo. Todo o patcher é um arquivo curto e legível: [FixPassive.cs](FixPassive.cs).

## Instalação

1. Feche o Descenders.
2. Clique duas vezes em `Install.bat`.

O instalador compila o patcher a partir do código-fonte, com o compilador C# incluído no Windows e o `Mono.Cecil.dll` que vem com o jogo. Ele guarda a DLL original em `Documentos\Descenders_backup`. Execute de novo após cada atualização do jogo, porque a Steam pode sobrescrever o patch.

**Desinstalar:** clique duas vezes em `Uninstall.bat` ou use *Verificar integridade dos arquivos* na Steam.

**Tente isto antes, sem patch:** abra o jogo primeiro e ligue o controle depois. Na única sessão testada assim, o dispositivo desconhecido não chegou a ser criado e nenhum travamento foi visto. Essa sessão usava a DLL modificada, mas o código do patch não chegou a rodar. Não foi testado com o jogo original.

## Riscos

- Modifica o `Assembly-CSharp.dll`, o arquivo principal de código do jogo.
- O jogo entra em salas online e inclui o antitrapaça ACTk. **Não foi verificado** se ele reage a uma DLL modificada. Use por sua conta e risco.
- Um controle desconhecido que realmente não seja XInput não poderá mais ser o dispositivo ativo. Este caso não foi testado.
- Testado apenas na versão Steam `24473652`.
- Um fechamento inesperado foi visto uma vez, ao sair com Alt+F4 durante o carregamento de um nível. Não foi testado se também acontece com o jogo original.

## Plataformas

O bug precisa do XInput e dos joysticks do Unity funcionando ao mesmo tempo, e neste código isso só acontece no Windows.

| Plataforma | Status |
|---|---|
| Windows, Steam | Plataforma alvo. Testado no Windows 11 |
| macOS e Linux nativo | Este mecanismo não deveria se aplicar: o gerenciador XInput do InControl só é ativado no Windows. Deduzido do código da versão Windows. Não inspecionado nem testado, e este patch não é para elas |
| Linux com Proton | Roda a versão Windows, então pode se aplicar. Não testado |
| Xbox, PlayStation, Switch | Não se aplica |
| Microsoft Store ou Game Pass | Não testado. O instalador só procura nas bibliotecas da Steam |

## Gostou da correção?

É grátis e sempre será. Sou desenvolvedor indie, e se isso salvou suas descidas, a melhor forma de agradecer é experimentar meu jogo para celular **Pocket Dunk**, um arcade de basquete grátis para iOS e Android.

[![Pocket Dunk, basquete infinito. Baixe na App Store e no Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Transparência

- Sem relação nem apoio da RageSquid, No More Robots ou dos autores do InControl.
- Este repositório **não contém código nem dados do jogo**. O patch é aplicado localmente na sua própria cópia.
- O banner usa o logo do Descenders apenas para identificar o jogo. O logo e o nome pertencem aos seus donos. A imagem do controle vem de um PNG do usuário beanzbob01 do DeviantArt, e o nome e o logo Xbox pertencem à Microsoft. Nem o banner nem a imagem do Pocket Dunk estão cobertos pela licença MIT.
- A investigação e o código foram feitos com o Claude, o assistente de IA da Anthropic, junto com um jogador que reproduziu o bug e fez todos os testes no jogo.

Você pode verificar tudo por conta própria com o [guia de reprodução](docs/REPRODUCE_WITH_AI.md), com ou sem IA. Licença [MIT](LICENSE), apenas para o código e a documentação deste repositório.
