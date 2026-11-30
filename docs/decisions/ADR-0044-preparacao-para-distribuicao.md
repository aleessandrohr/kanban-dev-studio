# ADR-0044: Preparação para distribuição e arte final do escritório

- **Status:** Aceito; implementado na Fase 11 (13/11/2026)
- **Data:** 2026-11-13
- **Origem:** plano da reformulação (Fase 11)
- **Relacionado a:** [ADR-0029](ADR-0029-idioma-e-validacao.md), [ADR-0033](ADR-0033-stamina-e-hora-extra.md), [ADR-0037](ADR-0037-ia-no-desenvolvimento.md), [ADR-0039](ADR-0039-escritorio.md), [ADR-0040](ADR-0040-storage-e-save.md), [ADR-0043](ADR-0043-escritorio-como-hub.md)

## Revisão da linha 1.0

A versão pública de 29/11/2026 foi marcada com `v1.0.0`. O WebGL da raiz é publicado pelo GitHub Pages. As opções públicas retiraram os atalhos de Política de Privacidade e Apagar Meus Dados. O WebGL também retirou o botão de exportação JSON da tela de resultado. O [processo de build e publicação](../operations/build-and-deployment.md) registra o fluxo vigente.

## Contexto
Antes da validação com pessoas (Fase 12) o jogo precisa de: número de versão (para saber qual build cada turma jogou), opções básicas e de acessibilidade, política de privacidade, textos fora do código (para não travar tradução) e a arte do escritório que estava provisória.

## Decisão
- **Versão:** versionamento semântico em `GameVersion.Current`. A P2/T3 foi 1.0.0; a reformulação é a 2.0.0, em beta até a Fase 12 (`2.0.0-beta.11`). O build copia para o Player Settings; o menu, os créditos e as opções mostram a versão, e o JSON da partida ganha `game_version`.
- **Opções** (menu → OPÇÕES), gravadas na chave `options`: volume em 10 passos, velocidade do texto do diálogo (lento, normal, instantâneo), reduzir movimento (sem pulinhos, tremidas e contagens), pular a daily e tela cheia só no Windows.
- **Privacidade:** o jogo não coleta nem envia dados; tudo fica no aparelho. Política em [politica-de-privacidade.md](../product/politica-de-privacidade.md) e no jogo; botão **Apagar meus dados** com dois cliques (`SavedData.EraseAll`), que apaga só as chaves do jogo.
- **Textos em tabela:** `Resources/Text/pt-BR.txt` (`chave<TAB>texto`), lido por `TextTable` (C# puro) e `Texts` (Core). Um teste confere que toda chave usada no código existe e que nenhuma chave da tabela está sobrando. Nesta fase migram as telas de entrada e de gestão (menu, opções, privacidade, créditos, escritório); as telas do quadro e o conteúdo das fases migram aos poucos, sempre que forem mexidas, porque o golden master só cobre regras e mexer em todas de uma vez arrisca quebrar texto sem teste que perceba.
- **Arte:** três poses novas desenhadas no código — **cansado** (cabeça baixa, olhos meio fechados e "z", quando a stamina fica abaixo de 25), **usando IA** (tela cor de aço piscando) e **andando** (de pé, sem mesa). No escritório: canto do café com máquina, planta e estante; entre projetos, uma pessoa por vez sai da mesa ("NO CAFÉ"), vai até a máquina e volta. Na daily, quem veio fica de pé no canto da sala.
- **Visão do escritório durante o projeto** (etapa 2 do ADR-0039): não entra. O quadro já mostra cada pessoa e o estado dela (pose, stamina, IA, cansaço); uma segunda tela com as mesmas pessoas duplicaria informação e tiraria o foco do fluxo.

## Conceito de Kanban
Nenhum novo. As poses tornam visíveis estados que mudam decisão (ritmo sustentável e risco da IA); a velocidade do texto e o reduzir movimento melhoram a clareza para mais pessoas (GameES Q3).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Migrar todos os textos agora | Tabela completa | Mais de mil literais, muitos em conteúdo de fase; alto risco de erro sem teste que veja texto |
| Migração por tela, com teste de cobertura (escolhida) | Cada tela migrada fica correta e verificada | Convivem textos em tabela e em código por um tempo |
| Pessoas andando o tempo todo, inclusive no projeto | Mais vida | Distrai do quadro, que é a tela principal |

## Consequências
- **Positivas:** cada build é identificável; o jogo pode ser publicado com política de privacidade; acessibilidade básica; o escritório tem vida sem mexer em nenhum número.
- **Negativas e custos:** textos em dois lugares até o fim da migração; o volume vale para os sons (não há música).
- **Ações:** migrar as telas do quadro e o conteúdo das fases para a tabela quando forem alteradas; trocar a versão para 2.0.0 ao fechar a Fase 12.
