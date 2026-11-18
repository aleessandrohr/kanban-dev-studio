# Plano: reformulação do Kanban Factory

## Situação do plano
Atualizado em **12/11/2026**. Fases 0, 1 e 2 concluídas e ADRs 0030–0042 aceitos. Fases 3 a 11 concluídas. Fase 12: protocolo, instrumentos, ferramenta de análise e paper prontos ([validacao/](../product/validacao/protocolo.md)); falta aplicar as rodadas e preencher o paper só com os dados delas. O jogo agora tem duas camadas: o **escritório 2D** (hub gerencial da campanha) e o **quadro Kanban** (operação do projeto), ligados pelas mesmas pessoas ([ADR-0043](../decisions/ADR-0043-escritorio-como-hub.md)). As Fases 7 e 8 acrescentam objetos e números ao escritório. O modo clássico continua jogável como Partida rápida ([ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md)). Checkpoint da versão anterior: `C:\Users\topri\Documents\Unity\Kanban-checkpoint-2026-11-12` (tag `checkpoint-v1-2026-11-12`).

| Fase | Situação |
|---|---|
| 0 — Documentação no molde do portfólio | Concluída em 12/11/2026 |
| 1 — Padrões de código, de jogo e de arte | Concluída em 12/11/2026 |
| 2 — Modelagem e avaliação das ideias restantes | Concluída em 12/11/2026 |
| 3 — Refatoração do modo clássico no padrão novo | Concluída em 12/11/2026 |
| 4 — Guia de testes | Concluída em 12/11/2026 |
| 5 — Persistência, histórico e créditos | Concluída em 12/11/2026 |
| 6 — Devs como entidades | Concluída em 12/11/2026 |
| 6.5 — Escritório mínimo (hub 2D) | Concluída em 12/11/2026 |
| 7 — Ritmo sustentável e daily | Concluída em 12/11/2026 |
| 8 — Campanha | Concluída em 12/11/2026 |
| 9 — Tutorial com mentor e modo avulso | Concluída em 12/11/2026 |
| 10 — IA no desenvolvimento e projetos finais | Concluída em 12/11/2026 |
| 11 — Escritório e preparação para distribuição | Concluída em 13/11/2026 |
| 12 — Validação e paper | Instrumentos prontos em 13/11/2026; aguardando as rodadas com pessoas |
| 13 — Ajustes do jogo, por partes | Em andamento. Parte 1 (13/11/2026): menu da campanha, saves por empresa, créditos com o dev, som no Windows ([ADR-0045](../decisions/ADR-0045-menu-e-saves-da-campanha.md)). Nome novo: Kanban Dev Studio ([ADR-0046](../decisions/ADR-0046-nome-kanban-dev-studio.md)); tela inicial redesenhada como canto do estúdio em 2D. Textos revisados com o [guia de textos](../design/guia-de-textos.md) (beta.15); falta reescrever as mensagens das regras e das dicas, que pedem regravar o golden master. Parte 2 em [ajustes-parte-2.md](ajustes-parte-2.md). Parte 3 (checklist de 17/11/2026) em [ajustes-parte-3.md](ajustes-parte-3.md). Parte 4 (18/11/2026) em [ajustes-parte-4.md](ajustes-parte-4.md). Em espera: tutorial após fundar a empresa, histórico por empresa |

## Objetivo
Transformar a fase única da P2/T3 numa campanha de projetos com equipe de verdade, sem perder o foco em Kanban ([proposta educativa](../product/proposta-educativa.md)) e preparando o jogo para distribuição. Regra: base (docs, padrões, modelagem, refatoração, testes) antes de qualquer funcionalidade.

## Ideias recebidas (12/11/2026)
| # | Ideia | Situação |
|---|---|---|
| 1 | Realocar devs entre Dev e Teste | [ADR-0030](../decisions/ADR-0030-dev-como-entidade.md), [ADR-0031](../decisions/ADR-0031-realocacao-e-especialidade.md) → Fase 6 |
| 2 | Aumentar a equipe e melhorar a daily | Equipe: contratação no escritório ([ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md)). Daily: [ADR-0036](../decisions/ADR-0036-daily.md) → Fase 7 |
| 3 | Histórico de partidas, conquistas | [ADR-0041](../decisions/ADR-0041-historico-e-conquistas.md) → Fase 5 |
| 4 | Caixa de diálogo estilo RPG | Mentor e eventos ([ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md)); [ADR-0038](../decisions/ADR-0038-caixa-de-dialogo.md) → Fase 9 |
| 5 | Storage no navegador, arquivo no Windows | [ADR-0040](../decisions/ADR-0040-storage-e-save.md) → Fase 5 |
| 6 | Escritório estilo tycoon | [ADR-0039](../decisions/ADR-0039-escritorio.md), [ADR-0043](../decisions/ADR-0043-escritorio-como-hub.md) → Fases 6.5, 8 e 11 |
| 7 | Níveis em vez de dificuldade | [ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md) |
| 8 | IA para os devs | [ADR-0037](../decisions/ADR-0037-ia-no-desenvolvimento.md) → Fase 10 |
| 9 | Senioridade | [ADR-0032](../decisions/ADR-0032-senioridade.md) → Fase 6 |
| 10 | Moral da equipe | [ADR-0034](../decisions/ADR-0034-moral-da-equipe.md) → Fase 7 |
| 11 | Salário e lucro | [ADR-0035](../decisions/ADR-0035-salario-e-custo-do-dia.md) → Fase 7 |
| 12 | Stamina e descanso | [ADR-0033](../decisions/ADR-0033-stamina-e-hora-extra.md) → Fase 7 |
| 13 | Empresa que cresce | [ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md) |
| 14 | Créditos | [ADR-0042](../decisions/ADR-0042-creditos.md) → Fase 5 |
| 15 | Clientes oferecem projetos | [ADR-0023](../decisions/ADR-0023-mural-de-propostas.md) |
| 16 | Banco | [ADR-0024](../decisions/ADR-0024-contrato-com-sinal.md), [ADR-0025](../decisions/ADR-0025-banco-emprestimo-e-juros.md), [ADR-0026](../decisions/ADR-0026-falencia-definitiva.md) |
| — | Ranking de mercado | [ADR-0027](../decisions/ADR-0027-ranking-de-mercado.md) |
| — | Dificuldade na campanha | [ADR-0022](../decisions/ADR-0022-dificuldade-define-a-campanha.md) |
| — | Idioma e validação | [ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md) |

Base técnica: hoje todo cartão numa coluna de trabalho avança 1 dia sozinho (`GameState.EndDay`) e os bonecos só representam vagas de WIP. As ideias 1, 2, 8, 9, 10, 11 e 12 precisam do **dev como entidade** atribuída a cartões (Fase 6).

## Fase 0: documentação no molde do portfólio
- Estrutura `docs/` com README, roadmap e pastas por assunto (ver [roadmap](../DOCUMENTATION_ROADMAP.md)).
- Decisões KF-001…KF-019 viraram ADR-0002…ADR-0020; as decisões da reformulação, ADR-0021…ADR-0029.
- Docs do jogo migrados da pasta da faculdade; paper, scrum e formulário ficam lá.
- `CLAUDE.md` vira índice curto.
- **Pronto quando:** nenhum assunto duplicado, todo link resolve, roadmap reflete o estado real.

## Fase 1: padrões de código, de jogo e de arte
- `standards/`: `code-structure.md` para C# (ordem no arquivo: usings → tipos → constantes → campos → propriedades → eventos → construtor → públicos → privados; blocos por contexto; função até ~40 linhas e 2 níveis; guardas no topo; prefixos `Get/Build/Is/Has/Can/Create`), `naming-conventions.md`, `file-and-folder-conventions.md`, `lint-and-format.md` (`.editorconfig` + `dotnet format`), `coding-standards.md`.
- `design/design-patterns.md`: máquina de estados, eventos C#, *command* para jogadas, dados em ScriptableObject, serviços atrás de interface (`IAudioService`, novo `IStorage`), UI como MVP.
- `design/game-design.md` (GDD curto: MDA, core loop, curva de conceitos) e `design/personagens.md` (character bible e mentor).
- `development/`: workflow com sprint, definição de pronto, git e commits.
- `operations/troubleshooting.md`.

## Fase 2: modelagem e avaliação das ideias restantes
- `architecture/domain-model.md`: diagrama (Mermaid) de `Company`, `Campaign`, `Client`, `Contract`, `Project`, `Developer`, `Assignment`, `Bank/Loan`, `Ranking`, `SaveData`; o que fica no núcleo puro e o que fica em `Core`/`UI`.
- Um ADR por ideia ainda não avaliada (1, 2-daily, 3, 4, 5, 6, 8, 9, 10, 11, 12, 14). Critério: ocupar uma linha da tabela de práticas da [proposta educativa](../product/proposta-educativa.md).
- **Pronto quando:** cada ideia tem ADR aceito ou rejeitado e lista de testes prevista.

## Fase 3: refatoração sem mudar comportamento
- Primeiro, golden master: partidas do `AutoPlayer` com sementes fixas nas 4 dificuldades, resultado gravado e comparado.
- Quebrar `Gameplay/GameState.cs` (610 linhas) em resolução do dia, risco e contratempos, eventos e pontuação/fim; `GameState` segue como fachada da UI.
- Aplicar o padrão da Fase 1 e `dotnet format`, com commits `refactor`/`style` separados.
- **Pronto quando:** testes EditMode e golden master verdes, build WebGL igual ao publicado.
- **Entregue em 12/11/2026:**
  - Golden master: 25 partidas com semente fixa (4 dificuldades × 3 sementes × jogador automático e jogador com erros, mais a fase sem dificuldade) em `Tests/EditMode/Golden`, conferidas pela Unity e pelo `Tools/Simulator` (.NET, sem a Unity).
  - `GameState` em `partial class` por assunto; tipos de resultado em `GameResults.cs`; `Concepts.cs` e `Difficulties.cs` separados de `Definitions.cs`; overlays e `PressFeedback` um tipo por arquivo.
  - `dotnet format` aplicado; EditMode 106/106.
- **Dívida registrada (refatorar quando a tela for mexida):** métodos `Build` longos da UI montada em código (`MenuScreen`, `ColumnView`, `CardView`, `ResultOverlay`, `BottomBar`, `Hud`) e `Crew.Render` (desenho de pixel art). Entram nas Fases 5, 9 e 11, que refazem essas telas.
- **Achado para balancear:** no Pesadelo, o jogador automático com boas práticas termina sem orçamento nas 3 sementes do golden master. Avaliar na Fase 8 (dificuldade da campanha).
- **Retro:** manter o golden master como rede de segurança; mudar: rodar o simulador .NET a cada passo (segundos) e a Unity só no fim (minutos).

## Fase 4: guia de testes
- `standards/testing-guidelines.md`: EditMode para regras (`Metodo_Condicao_Resultado`), PlayMode de fumaça (cena, arrasto, fim de partida), golden master; lista de testes por módulo novo.
- **Entregue em 12/11/2026:** guia escrito. O assembly PlayMode nasce com a primeira tela nova (Fase 5), para ter o que testar.

## Fases 5 a 12: funcionalidades (uma sprint cada, com ADR, testes e build)
| Fase | Escopo |
|---|---|
| 5 | `IStorage` (localStorage pelo `.jslib` no navegador, arquivo no Windows), histórico e conquistas, tela de créditos. **Concluída em 12/11/2026:** RF-20 a RF-23; EditMode 125/125, PlayMode 1/1; menu refeito em métodos curtos. Pendente da equipe: nomes nos créditos |
| 6 | `Developer` atribuído a cartão; progresso depende de quem trabalha; realocação; senioridade; `Crew`/`WorkerView` com devs reais. **Concluída em 12/11/2026:** RF-24 a RF-26, modo com equipe na Partida rápida (`MODO: COM EQUIPE`), dica de equipe, 8 partidas de referência novas; EditMode 147/147, PlayMode 2/2. Achado: com a equipe inicial, Testes vira o gargalo (júnior + pleno) e o Normal só fecha no dia 20; é a situação que a realocação ensina, mas rever na Fase 7 com salários |
| 6.5 | Escritório mínimo ([ADR-0043](../decisions/ADR-0043-escritorio-como-hub.md)): cena `03_Office` com a equipe nas mesas, caixa, mural de 3 propostas com previsão por simulação, contrato com sinal e multa, volta do quadro com o acerto. **Concluída em 12/11/2026:** RF-27 a RF-29 |
| 7 | Stamina e descanso, moral, salário como custo do dia, daily percorrendo o quadro da direita para a esquerda. **No escritório:** stamina e moral aparecem na pose e no estado de cada mesa; salários saem do caixa da empresa; a daily ganha a sala de reunião. **Concluída em 12/11/2026:** RF-30 a RF-33; daily no quadro (a sala de reunião no escritório fica para a arte da Fase 11); salários de R$ 80/100/140 e caixa como verba do projeto. Achado: sem descanso, o jogador automático termina a proposta no tamanho no prazo em 17 de 20 simulações |
| 8 | Campanha: banco, falência, ranking, contratação, dificuldade da campanha e propostas com escopo diferente, todos como objetos do escritório (mesa do banco, porta de contratação, quadro de ranking). **Concluída em 12/11/2026:** RF-34 a RF-38; escritório com mesa do banco, RH e quadro do ranking; nova campanha e falência. Achado: no Pesadelo o jogador automático não fecha nenhuma proposta; rebalancear com os projetos finais (Fase 10) |
| 9 | Tutorial com mentor em diálogo estilo RPG, modo Avulso com semente fixa. **Concluída em 12/11/2026:** RF-39 a RF-42; mentor Téo, 3 lições, `DialogueBox`, eventos com quem fala, Partida rápida com semente de validação |
| 10 | IA no desenvolvimento, colunas Code Review e Deploy, projetos finais. **Concluída em 12/11/2026:** RF-43 a RF-45; Portal do aluno (P5) e App de matrícula (P6) na campanha; complexidade só pelo desenvolvimento e teste; Pesadelo da campanha com o caixa da Partida rápida e metade dos contratempos. Achado: mesmo assim o jogador automático não fecha projeto no Pesadelo (não descansa, não contrata, não usa IA); medir com jogadores na Fase 12 |
| 11 | Arte final do escritório (pessoas andando, mais objetos, estados de IA), menu de opções, versão, política de privacidade, textos em tabelas. **Concluída em 13/11/2026:** RF-46 a RF-50, [ADR-0044](../decisions/ADR-0044-preparacao-para-distribuicao.md); versão `2.0.0-beta.11`; tabela pt-BR com as telas de entrada e de gestão (o quadro e o conteúdo das fases migram quando forem mexidos); visão do escritório durante o projeto descartada (o quadro já mostra as pessoas) |
| 12 | Validação (Q1–Q8 + MEEGA+ + pré/pós-teste) e paper SBC com dados reais. **Em 13/11/2026:** [protocolo](../product/validacao/protocolo.md), [teste de Kanban](../product/validacao/teste-de-kanban.md), [termo de consentimento](../product/validacao/termo-de-consentimento.md), `Tools/Validation`, modo no JSON (RF-51), formulário v2 e paper v2 na pasta da faculdade (`_arquivo/` guarda a v1). **Falta:** aplicar a Rodada 1, ajustar, aplicar a Rodada 2 e preencher o paper; subir para 2.0.0 ao fechar |

## Pendências fora do jogo
- Pitch no Canva: slide "Equipe" aguarda os nomes; sugestão registrada é tirar o slide e pôr os nomes na capa.

## Economia de tokens
- `CLAUDE.md` curto como índice; cada tarefa lê só o documento indicado.
- Um assunto por documento; este plano tem a tabela de situação para retomar sem reler conversas.
- Golden master e testes automáticos no lugar de conferências manuais; builds e testes em segundo plano.
