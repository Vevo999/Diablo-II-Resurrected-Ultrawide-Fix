![Ultrawide Fix para Diablo II: Resurrected: uma catedral em ruínas diante de um céu em chamas](assets/cover.jpg)

# Diablo II: Resurrected Ultrawide Fix

[English](README.md) | **Português**

Um mod não oficial que faz o Diablo II: Resurrected ocupar toda a tela em **21:9** e **32:9**, sem barras pretas nas laterais, e faz os inimigos reagirem a você na imagem mais larga. **Só para jogar offline.**

## ⬇️ [Baixar D2R-Ultrawide.zip](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/raw/main/download/D2R-Ultrawide.zip)

Você precisa da **versão Steam** do jogo no Windows. [Como instalar](#instalação)

> [!CAUTION]
> **Use somente offline. Nunca jogue online com este mod.**
> As regras da Blizzard não permitem arquivos modificados do jogo no Battle.net. Jogar online com qualquer mod, inclusive este, pode fazer sua conta ser **suspensa ou banida para sempre**, e você pode perder o acesso ao jogo. Veja os [riscos de jogar online](#riscos-de-jogar-online).

## O que ele faz

| | Jogo original | Com o mod |
| --- | --- | --- |
| **Imagem** | Para em 19:9, com barras pretas em telas mais largas | Ocupa a tela inteira |
| **Inventário, personagem e habilidades** | Posicionados para 19:9 | Reposicionados para 21:9 ou 32:9 |
| **Inimigos** | Feitos para notar você em uma tela 16:9 | Notam você de mais longe, em [três níveis](#níveis-dos-inimigos) |
| **Menus** | Mostram online e offline | As opções online ficam escondidas, para você não entrar por engano |

- **Detecta o seu monitor** e escolhe 21:9 ou 32:9 sozinho. Você também pode escolher manualmente.
- **Detecta o seu idioma.** A janela abre em português se o Windows estiver em português, e em inglês nos outros idiomas. O mod não tem textos próprios dentro do jogo, então o jogo continua no idioma que você escolheu.
- **Seus personagens ficam separados.** O mod usa uma pasta própria para salvar.

## Instalação

1. **Feche o jogo.**
2. **[Baixe o zip](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/raw/main/download/D2R-Ultrawide.zip)** e extraia em qualquer pasta.
3. **Abra o `D2R-Ultrawide.exe`.** Ele encontra o jogo sozinho. Se não encontrar, clique em **Escolher pasta...** e indique a pasta que tem o `D2R.exe`.
4. **Escolha os inimigos.** Ele abre em **Brutais**, o nível mais difícil. Para o comportamento original, escolha **Normais**.
5. **Clique em Jogar.** Na primeira vez, ele prepara o mod com os arquivos do seu próprio jogo e depois abre o jogo pela Steam.
6. **No jogo, use um personagem offline.** Se aparecer a lista online, clique em **Offline**.

Abra o jogo sempre pelo `D2R-Ultrawide.exe` quando quiser usar o mod. Se abrir direto pela Steam, o jogo roda original, sem o mod.

**O Windows pode mostrar uma tela azul dizendo que protegeu o computador**, porque o programa não tem assinatura digital paga. Se você baixou desta página e quer continuar, clique em **Mais informações > Executar assim mesmo**. O [código-fonte](src) está aqui, e você pode [gerar o programa você mesmo](#gerar-o-programa-você-mesmo).

### Seus personagens

O mod começa com a lista de personagens vazia, então nada acontece com os personagens offline que você já tem. Eles continuam lá quando você abre o jogo sem o mod.

### Remover

Clique em **Remover mod** no programa. Ele apaga só as pastas `uwfix...` que criou dentro de `mods`. Seus personagens continuam guardados.

## Níveis dos inimigos

Estes níveis são separados das dificuldades do próprio jogo (Normal, Pesadelo e Inferno) e funcionam junto com elas.

- **Normais:** os inimigos se comportam como no jogo original. A única mudança é que notam você de mais longe, por causa da tela larga. Por isso, fica um pouco mais difícil que o jogo sem mod.
- **Mais agressivos:** decidem mais rápido, hesitam menos, e se aproximam e atacam com mais frequência. Também revidam mais cedo quando você acerta um golpe.
- **Brutais** (já vem selecionado): decidem quase na hora, hesitam muito pouco e, em 21:9, vêm até você de fora da tela. Arqueiros e magos atiram antes e com mais frequência, e muitos dos projéteis deles vão mais longe, na mesma velocidade.

| | Jogo original | Normais | Mais agressivos | Brutais |
| --- | --- | --- | --- | --- |
| Distância em que notam você, 21:9 | 35 * | 44 | 44 | **54** |
| Distância em que notam você, 32:9 | 35 * | 60 ** | 60 ** | 60 ** |
| Pausa entre decisões | 0,6 s | 0,6 s | 0,24 s | **0,12 s** |
| Pausa entre decisões, chefes | 0,6 s | 0,6 s | 0,24 s | **0,2 s** |
| Zumbi: chance de avançar | 30% | 30% | 55% | **76%** |
| Esqueleto: chance de atacar | 75% | 75% | 84% | **91%** |
| Esqueleto arqueiro: chance de atirar | 75% | 75% | 84% | **94%** |
| Esqueleto arqueiro: espera entre tiros | 0,6 s | 0,6 s | 0,36 s | **0,16 s** |
| Flechas e magias inimigas com maior alcance | Não | Não | Não | **36 tipos** |

<sub>Valores típicos das tabelas do jogo, na dificuldade Normal. \* Estimado: o jogo deixa esse valor em branco e usa um padrão próprio. \*\* O jogo parece ignorar jogadores a 55 ou mais de distância, então os inimigos nos cantos de uma tela 32:9 podem não reagir.</sub>

**Igual em todos os níveis:** vida, dano por golpe, defesa, velocidade de movimento, experiência, itens e quantidade de inimigos. Os chefes só decidem mais rápido, com exceção do Radament, que usa o mesmo comportamento das múmias maiores.

Para mudar de nível, feche o jogo, abra o programa de novo e escolha outro. Todos os níveis usam os mesmos personagens.

## Riscos de jogar online

- **Sua conta pode ser punida.** A Blizzard pode suspender ou banir para sempre contas que usam arquivos modificados no Battle.net. As regras estão no [contrato de licença da Blizzard](https://www.blizzard.com/en-us/legal/fba4d00f-c7e4-4883-b8b9-1b4500a402ea/blizzard-end-user-license-agreement) (em inglês).
- **Ver mais da tela e mudar os inimigos não é justo com os outros jogadores.**
- **O mod não se esconde.** Ele não mexe no anti-cheat, no login da conta nem na verificação da licença. O jogo ainda pode se conectar ao Battle.net ao abrir e pedir que você entre na conta.
- **Esconder os botões online é um lembrete, não um bloqueio.** Cabe a você escolher um personagem offline.
- **Jogar offline também não é uma garantia.** A Blizzard não dá suporte oficial a mods. O uso é por sua conta e risco.

## O que já foi testado

| | Situação |
| --- | --- |
| Imagem em 21:9 (3440x1440, Steam, versão 3.4.95041 do jogo) | **Confirmada no jogo**, em um PC |
| Nível Mais agressivos | Jogado no mesmo PC |
| Nível Brutais, 21:9 | **Confirmado no jogo**, no mesmo PC |
| 32:9 | **Não testado no jogo** |
| Este download | Novo. Os arquivos que ele gera foram comparados com os usados no PC de teste |

Jogar com outras pessoas em rede local, com controle e no Linux/Steam Deck ainda não foi testado.

## Limites conhecidos

- **Só a versão Steam.** A versão do Battle.net guarda os arquivos de outra forma, e o programa não consegue ler.
- **As cenas de corte** foram gravadas em 16:9, então aparecem inteiras, sem preencher as laterais.
- **A tela de personagens em 21:9** tem uma faixa escura de cada lado, porque o cenário do menu acaba ali.
- **As telas de carregamento** podem mostrar por um instante o cenário ainda incompleto, porque algumas coberturas pretas do jogo são puladas junto com as barras. Uma correção está em teste.
- **O mouse** pode não chegar até a borda da tela. Esse limite fica dentro do programa do jogo, que o mod não altera.
- **Com controle**, a imagem e os inimigos mudam, mas os painéis ficam na posição original.
- **Um mod por vez.** O jogo carrega um único mod, então este não funciona junto com outros.
- **Depois de uma atualização do jogo**, o programa prepara o mod de novo com os arquivos novos. Se não reconhecer os arquivos, ele não instala nada e avisa.

## Problemas?

- **As barras pretas continuam:** abra o jogo pelo `D2R-Ultrawide.exe`, não pela Steam, e escolha a resolução do seu monitor nas opções do jogo.
- **Meus personagens sumiram:** o mod tem uma lista própria. Abra o jogo pela Steam para ver os outros.
- **Os inimigos estão difíceis demais:** feche o jogo e escolha **Normais**.
- **"Esta versão do jogo não é compatível":** o jogo provavelmente foi atualizado. [Abra uma issue](https://github.com/Vevo999/Diablo-II-Resurrected-Ultrawide-Fix/issues) com o texto da mensagem.

## Como funciona

O download **não tem arquivos da Blizzard**. O programa lê os originais da sua cópia instalada, altera na memória e grava o resultado como um mod comum em `mods\uwfix...`, que o jogo carrega com a própria opção `-mod`. O `D2R.exe`, as DLLs e os dados do jogo nunca são alterados, e nada é injetado no jogo aberto.

- **Barras pretas:** duas pequenas edições de shader. Uma tira o escurecimento das laterais, a outra pula os retângulos pretos.
- **Painéis:** novas posições nos arquivos de layout da interface.
- **Inimigos:** novos valores no `monstats.txt` e, no nível Brutais, no `missiles.txt`.

### Gerar o programa você mesmo

Baixe o código e execute [`src/build.bat`](src/build.bat). Ele usa o compilador que já vem com o Windows.

## Créditos

- [Juan-Pablo-Barrientos/d2r-ultrawide](https://github.com/Juan-Pablo-Barrientos/d2r-ultrawide) (MIT): descobriu o shader que escurece as laterais. Essa edição e a leitura dos arquivos seguem esse projeto.
- [rokayas/d2rl-ultrawide](https://github.com/rokayas/d2rl-ultrawide) (MIT): as anotações dele explicam os retângulos pretos e o limite de distância dos inimigos. Nenhum código dele foi usado.

As licenças estão em [THIRD-PARTY.md](THIRD-PARTY.md). O código deste projeto usa a [licença MIT](LICENSE).

**Este é um projeto de fã, não oficial. Não é feito, apoiado nem afiliado à Blizzard Entertainment.** Diablo e Diablo II: Resurrected são marcas da Blizzard Entertainment, Inc. Você precisa ter a sua própria cópia do jogo. A capa é uma arte original feita para este projeto, não é arte do jogo.
