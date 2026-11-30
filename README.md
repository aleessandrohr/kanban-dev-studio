# Kanban Dev Studio

**Kanban Dev Studio** (`v1.0.1`) é um jogo de gestão de estúdio de software e simulação de fluxo Kanban desenvolvido em **Unity 6 (`6000.6.9f1`)** e **C#** por **aleessandrohr** ([aleessandrohr.dev.br](https://aleessandrohr.dev.br)).

> **Jogue no navegador (WebGL):** [aleessandrohr.github.io/kanban-dev-studio](https://aleessandrohr.github.io/kanban-dev-studio/)

Diferente de projetos tradicionais em Unity baseados em *prefabs* pesados e *assets* externos, **toda a interface (UGUI), todos os sprites em pixel art, texturas, efeitos visuais, efeitos sonoros (DSP) e trilhas musicais são gerados 100% via código**, enquanto o domínio de regras de jogo roda em **C# puro sem dependência de `UnityEngine`**.

---

## Sumário

1. [Visão Geral e Proposta do Jogo](#1-visão-geral-e-proposta-do-jogo)
2. [Mecânicas de Jogo e Conceitos de Kanban](#2-mecânicas-de-jogo-e-conceitos-de-kanban)
3. [Progressão da Campanha, Economia e Melhorias](#3-progressão-da-campanha-economia-e-melhorias)
4. [Arquitetura de Software](#4-arquitetura-de-software)
5. [Mapa Completo do Código-Fonte](#5-mapa-completo-do-código-fonte)
6. [Identidade Visual, Tema e UGUI em Código](#6-identidade-visual-tema-e-ugui-em-código)
7. [Engenharia de Sprites e Pixel Art Procedural](#7-engenharia-de-sprites-e-pixel-art-procedural)
8. [Áudio Procedural e Compositor Musical (DSP)](#8-áudio-procedural-e-compositor-musical-dsp)
9. [Sistema de Textos, Localização e Persistência](#9-sistema-de-textos-localização-e-persistência)
10. [Histórico de Decisões Arquiteturais (ADRs)](#10-histórico-de-decisões-arquiteturais-adrs)
11. [Testes Automatizados, Golden Masters e Simuladores](#11-testes-automatizados-golden-masters-e-simuladores)
12. [Como Abrir, Rodar Testes e Gerar Builds](#12-como-abrir-rodar-testes-e-gerar-builds)
13. [Licenças e Créditos](#13-licenças-e-créditos)

---

## 1. Visão Geral e Proposta do Jogo

O jogador funda um pequeno estúdio de desenvolvimento (**Startup**) e administra sua evolução até se tornar uma **Multinacional** disputando contratos no mercado contra seis empresas rivais.

O ciclo central alterna entre duas escalas de decisão:

1. **No Escritório (`03_Office`) — Gestão estratégica da empresa:**
   - Analisar e aceitar contratos no **Mural de Propostas** (avaliando escopo, prazo, sinal, multa e previsão financeira no plano vs. no prazo com reserva).
   - Recrutar, entrevistar, promover e gerenciar férias/energia de pessoas de **Desenvolvimento** e **Testes (QA)** diretamente nas estações de trabalho.
   - Investir o caixa em **Melhorias** permanentes (Equipe, Qualidade, Automação, Infraestrutura e Planos de IA).
   - Acompanhar **Visão Geral** (Caixa, Custo Semanal, Fôlego, Entregas, Planejamento Financeiro), **Histórico de Projetos**, **Ranking de Mercado** (Reputação e Valor) e **Progresso** (Portes e Marcos).
2. **No Quadro Kanban (`02_Game`) — Execução tática semanal:**
   - Puxar cartões respeitando a ordem das etapas, **limites de WIP**, **prioridade de itens críticos** e **dependências técnicas**.
   - Atribuir uma pessoa por cartão considerando especialidade (`Dev` vs. `QA`), senioridade (`JR`, `PL`, `SR`, `TL`), complexidade (`C1`–`C5`), energia e perda por troca de contexto.
   - Lidar com **eventos semanais de trade-off**, retrabalho de QA, ajustes do cliente, bugs em produção, aditivos de escopo e negociação de prazo.

---

## 2. Mecânicas de Jogo e Conceitos de Kanban

As regras de movimentação e execução não são decorativas: o `RuleEngine` (`Scripts/Gameplay/RuleEngine.cs`) valida cada ação do jogador e associa acertos, parciais e erros diretamente aos cinco conceitos fundamentais do fluxo:

| Conceito (`Concept`) | O que o jogo torna observável | Validações e consequências no `RuleEngine` / `GameState` |
|---|---|---|
| **Fluxo Puxado (`Fluxo`)** | Ordem sequencial das colunas; puxar trabalho apenas quando há capacidade real na etapa seguinte. | Bloqueia pular etapas (`SkippedStage`) ou voltar cartões arbitrariamente (`Backward`), exceto devolução válida de item impedido à fila. |
| **Limite de WIP (`LimiteDeWip`)** | Controlar o trabalho em andamento evita filas escondidas e reduz o tempo de ciclo. | Impede entrada em coluna cheia (`WipExceeded`); faixas zebradas amarelas sinalizam visualmente o teto da etapa. |
| **Definição de Pronto (`DefinicaoDePronto`)** | Um cartão só avança quando todo o esforço da etapa atual zerou (`Remaining[stage] == 0`). | Bloqueia avanço prematuro (`WorkUnfinished`); cartões sem validação adequada geram bugs ou ajustes do cliente. |
| **Gestão de Impedimentos (`Impedimentos`)** | Dependências entre tarefas (`dependsOn`), atrasos de etapa e bloqueios externos. | Bloqueia início ou fechamento com pré-requisito pendente (`DependencyPending`) e permite liberar vaga devolvendo item travado à fila. |
| **Priorização (`Priorizacao`)** | Itens `Crítico` (produção parada) e `Urgente` (aditivo do cliente) têm precedência sobre funcionalidades comuns. | Impede puxar cartão comum da fila enquanto houver item `Crítico` aguardando atendimento (`CriticalFirst`). |

### Métricas Reais Calculadas por Contrato
Ao encerrar cada contrato (`ResultOverlay` e `ProjectsPanel`), o jogo calcula e apresenta:
- **Vazão (*Throughput*):** cartões aceitos por semana.
- **Tempo de Ciclo (*Cycle Time*):** média de semanas entre a entrada em trabalho e a conclusão.
- **Violações de WIP e Gargalo:** coluna com maior fila acumulada e duração do congestionamento.
- **Bloqueios por Dependência:** semanas com tentativas travadas por pré-requisito pendente.
- **Avaliação do Cliente (1 a 5 estrelas):** nota composta em quatro eixos — *Prazo*, *Qualidade*, *Comunicação* e *Valor Entregue* (`ClientRating.cs` e `ContractDelivery.cs`).

---

## 3. Progressão da Campanha, Economia e Melhorias

### 3.1. Escada de Portes (`Tiers.cs`)
A empresa evolui de forma permanente por **6 portes**, expandindo automaticamente o número de estações de trabalho (`4` a `8`, até `4` por área), o teto de senioridade, o visual do escritório e o catálogo de contratos e melhorias:

| Nível | Porte | Estações | Metas para Alcançar | Bônus (Normal) | Principais Desbloqueios |
|---:|---|---:|---|---:|---|
| `0` | **Startup** | 4 | Inicial | — | Projetos acadêmicos/institucionais, candidatos JR/PL, Wiki, Nobreak, Chat |
| `1` | **Microempresa** | 5 | 2 entregas | R$ 2.500 | Portal/loja virtual, Assistente de IA, Copa, Revisão por PR, Definição de Pronto, Automação de escala |
| `2` | **Pequena Empresa** | 6 | 5 entregas, Reputação ≥ 25, 2 seguidos no prazo | R$ 5.000 | Apps/clínica, Testes Automatizados, Análise Estática, CI/CD, Mesas Ergonômicas, Mentoria |
| `3` | **Média Empresa** | 7 | 9 entregas, 1 promoção, R$ 75.000 em caixa | R$ 7.500 | ERP de varejo, candidatos Sênior, Agente de IA, Ambiente em Nuvem, Homologação, Sala de Descanso |
| `4` | **Grande Empresa** | 8 | 14 entregas, Reputação ≥ 65, Top 3 no ranking, equipe ≥ 6 | R$ 12.500 | Marketplace, promoção a Tech Lead, Monitoramento, Deploy Canário, Dojo de Código, IA na base |
| `5` | **Multinacional** | 8 | 20 entregas, 1º no ranking, R$ 250.000, 3 no prazo, 2 Tech Leads | R$ 20.000 | Plataforma de Pagamentos, Sede Multinacional com letreiro neon, Squad de Agentes de IA, Escritório Híbrido, Kanban de Portfólio |

### 3.2. Equipe, Senioridade, Traços e Bem-Estar (`Team/`, `Economy.cs`)
- **Áreas:** `Desenvolvimento` (`Skill.Development`) e `Testes / QA` (`Skill.Testing`), até 4 pessoas por área e até 1 `Tech Lead` por área.
- **Capacidade semanal base:** `35` (`Júnior`), `55` (`Pleno`), `75` (`Sênior`) e `95` (`Tech Lead`) pontos por semana, modulados pela complexidade do cartão (`C1` a `C5`), energia, traços e ferramentas.
- **Salários semanais (base Normal):**
  - **Dev:** JR `R$ 1.275` · PL `R$ 2.125` · SR `R$ 3.650` · TL `R$ 5.150`
  - **QA:** JR `R$ 1.200` · PL `R$ 2.075` · SR `R$ 3.600` · TL `R$ 5.225`
- **Recrutamento às cegas ou com entrevista:** abrir uma mesa livre mostra 3 candidatos sem custo; pagar a entrevista (`1/4` da folha semanal arredondado a `R$ 50`) revela o **traço** (`Rápido`, `Cuidadoso`, `Incansável`, `Mentor`, `Versátil`, `Comunicador`, `Ambicioso`, `Calmo`, `Focado`, `Novato`) e os pontos reais antes da contratação.
- **Energia e Férias:** trabalhar consome energia semanalmente; abaixo de `40` recomenda-se férias e abaixo do limiar de exaustão o rendimento cai drasticamente e ocorrem faltas. Pessoas livres ou em férias recuperam energia.

### 3.3. Dificuldades da Campanha (`CampaignRules.cs`)
| Dificuldade | Caixa Inicial | Escala Salarial | Previsão da Equipe no Mural | Observações |
|---|---:|---:|:---:|---|
| **Fácil** | R$ 35.000 | 80% | Sim | Margem confortável e estimativa visível nas propostas |
| **Normal** | R$ 25.000 | 100% | Não | Economia padrão calibrada pelo mercado |
| **Difícil** | R$ 20.000 | 120% | Não | Folha mais pesada e menor reserva inicial |
| **Pesadelo** | R$ 40.000 | 120% | Não | Inclui os 16 contratempos severos de `NightmareContent` |

### 3.4. Linhas de Melhorias e IA (`Tools.cs`)
Todas as melhorias são compras únicas em linhas evolutivas onde o nível superior substitui e amplia o anterior (exceto planos de IA ativos, cobrados por dev/semana de projeto):
- **Equipe:** *Energia* (`Copa` → `Mesas ergonômicas` → `Sala de descanso` → `Escritório híbrido`, que também evoluem visualmente a **Copa e Descanso** no centro do escritório), *Comunicação* (`Chat` → `Wiki` → `Dev na nuvem`) e *Crescimento* (`Retrospectiva` → `Mentoria` → `Dojo de código`).
- **Qualidade:** *Revisão de código* (`Pull Request` → `Análise estática`), *Testes e produção* (`Testes automatizados` → `Homologação` → `Deploy canário` → `Monitoramento`) e *Validação com o cliente* (`Definição de Pronto` → `Protótipo de telas` → `Kanban de portfólio`).
- **Automação:** *Escala automática* (`Escala de Dev` → `Escala de QA` → `Escala de Code Review`), *Atribuição automática de cartões* e *Férias automáticas*.
- **Infraestrutura:** *Entrega contínua* (`Nobreak e backup` → `Pipeline de CI/CD` → `Plataforma interna de engenharia`).
- **Inteligência Artificial:** Planos `Sem IA`, `Assistente de código`, `Agente de IA` e `Squad de agentes` (aumentam velocidade de Dev/QA, mas elevam o multiplicador de bugs caso a empresa não tenha *Revisão por Pull Request* e a linha *Segurança da IA*: `Revisão por IA` → `IA treinada no código`).

### 3.5. Marcos da Empresa (`CompanyMilestones.cs`)
12 marcos permanentes acompanham a trajetória da empresa: *Primeira entrega*, *Cinco no prazo*, *Ritmo constante* (3 seguidos), *Entrega limpa* (sem bug/ajuste), *Cliente encantado* (5 estrelas), *Fluxo sem filas* (sem gargalo), *Confiança do cliente* (com aditivo), *Dez entregas*, *Carteira fiel* (5 contratos 5 estrelas), *Time completo* (6 pessoas), *Média Empresa* e *Multinacional*.

---

## 4. Arquitetura de Software

O projeto adota **arquitetura em camadas estritas via Assembly Definitions (`.asmdef`)** (ADR-0004), isolando completamente o domínio de negócio da engine gráfica:

```mermaid
flowchart TD
    Editor["KanbanFactory.Editor\n(ProjectSetup, BuildPipeline, SyncWebGL)"]
    PlayTests["KanbanFactory.Tests.PlayMode\n(Smoke, Fluxo de Cenas e Layout em 3 resoluções)"]
    EditTests["KanbanFactory.Tests.EditMode + Tools/Simulator\n(Regras determinísticas, Economia e 33 Golden Masters)"]
    UI["KanbanFactory.UI\n(UGUI por código, Theme, Crew, OfficeProps, Sprites, Tween, Telas)"]
    Core["KanbanFactory.Core\n(CompanyStore, Storage, SynthAudioService, MusicPlayer, Session)"]
    Gameplay["KanbanFactory.Gameplay\n(C# PURO — Zero referência à Unity!\nBoard, RuleEngine, GameState, Company, Economy, Looks, TextTable)"]

    UI --> Core
    UI --> Gameplay
    Core --> Gameplay
    Editor --> UI
    Editor --> Core
    Editor --> Gameplay
    PlayTests --> UI
    PlayTests --> Core
    PlayTests --> Gameplay
    EditTests --> Core
    EditTests --> Gameplay
```

### Princípios Estruturais Inegociáveis
1. **Domínio 100% C# Puro (`KanbanFactory.Gameplay`):** não referencia `UnityEngine.dll`. Pode rodar fora da Unity em microssegundos no simulador de linha de comando (`Tools/Simulator`) para calibrar milhares de campanhas.
2. **Fluxo Unidirecional na UI:** `KanbanFactory.UI` nunca muta listas ou estados internos diretamente; ela invoca intenções públicas de `GameState` e `Company` e reage aos eventos C# (`Changed`, `MoveResolved`, `EventRaised`, `EventResolved`, `DayEnded`, `Ended`, `HintShown`).
3. **Retomada Determinística por Diário (`GameState.Journal.cs`):** contratos em andamento salvam a semente (`boardSeed`) e o diário de ações; `Company.ResumeProject()` reconstrói o estado exato reproduzindo o diário.
4. **Zero Dependências Externas de Runtime:** sem DOTween/PrimeTween (`UI/Tween.cs` próprio), sem TextMeshPro (UGUI `Text` com fontes TTF dinâmicas), sem bancos externos e sem bibliotecas de terceiros.
5. **Compatibilidade Estrita WebGL:** zero `System.Threading`, zero bloqueios síncronos de rede/disco no caminho web e persistência abstraída por `IStorage`.

---

## 5. Mapa Completo do Código-Fonte

```text
Kanban/
├── Assets/
│   ├── WebGLTemplates/KanbanFactory/     # Template HTML/CSS responsivo para WebGL
│   └── _Project/
│       ├── Data/                         # ScriptableObject Phase01_SistemaAcademico.asset
│       ├── Plugins/WebGL/                # KanbanFactoryWeb.jslib (ponte localStorage browser)
│       ├── Resources/
│       │   ├── Fonts/                    # BigShoulders, WorkSans, IBMPlexMono (OFL 1.1)
│       │   └── Text/pt-BR/               # 9 tabelas TSV de textos do jogo (zero texto hardcoded)
│       ├── Scenes/                       # 01_Menu.unity, 02_Game.unity, 03_Office.unity
│       ├── Scripts/
│       │   ├── Gameplay/                 # Regras puras em C# (sem Unity)
│       │   ├── Core/                     # Persistência, sessão, áudio DSP e música procedural
│       │   ├── UI/                       # UGUI construída em código, pixel art e animações
│       │   └── Editor/                   # ProjectSetup (geração de cenas, Windows e WebGL)
│       └── Tests/
│           ├── EditMode/                 # Testes unitários e cenários de referência
│           └── PlayMode/                 # 28 testes de integração e validação de layout
├── Tools/
│   ├── Simulator/                        # Simulador CLI em .NET puro para calibrar economia/IA
│   ├── Validation/                       # Processador de dados para avaliação experimental
│   └── serve-webgl.ps1                   # Servidor local para testar build WebGL Gzip
├── docs/                                 # Documentação completa + 106 ADRs + licenças
├── index.html, Build/, TemplateData/     # Cópia sincronizada do último build WebGL (GitHub Pages)
└── Builds/                               # Saída local de builds Windows e WebGL (ignorada no git)
```

### Principais Módulos por Camada

#### `Scripts/Gameplay` (`KanbanFactory.Gameplay`)
- **Núcleo do Quadro:** `Board.cs` (`Board`, `Column`, `Card`), `Definitions.cs`, `RuleEngine.cs`, `Concepts.cs`, `HintAdvisor.cs`, `AutoPlayer.cs`.
- **Motor da Partida (`GameState*.cs` em classes parciais):**
  - `GameState.cs`: estado mestre, movimentação e eventos C#.
  - `GameState.Day.cs`: fechamento semanal, consumo de capacidade e avanço de etapas.
  - `GameState.Team.cs` & `GameState.Wellbeing.cs`: alocação de pessoas, energia, exaustão, faltas e férias.
  - `GameState.Quality.cs`, `GameState.Risk.cs`, `GameState.Ai.cs`, `GameState.Tools.cs`: chance de atraso, geração de bugs, modificadores de IA e impacto das melhorias.
  - `GameState.ClientReview.cs`, `GameState.Scope.cs`, `GameState.Milestones.cs`: ajustes do cliente, aditivos de escopo, prorrogação de prazo e fases.
  - `GameState.Events.cs` & `GameState.CampaignEvents.cs`: sorteio e aplicação de eventos com trade-offs.
  - `GameState.Journal.cs` & `GameState.Result.cs`: gravação/replay determinístico de jogadas e fechamento de métricas.
- **Campanha e Escritório (`Gameplay/Office/`):** `Company.cs`, `Contract.cs`, `ContractDelivery.cs`, `ClientRating.cs`, `Economy.cs`, `CashPlanning.cs`, `Forecast.cs`, `Hiring.cs`, `Tiers.cs`, `Tools.cs`, `Ranking.cs`, `CompanyMilestones.cs`, `ProjectCatalog.cs`, `ProjectTemplates.cs`, `ProjectStory.cs`, `OfficeContent.cs`.
- **Pessoas e Tutorial (`Gameplay/Team/`, `Gameplay/Tutorial/`, `Gameplay/Text/`):** `Looks.cs`, `Traits.cs`, `Profiles.cs`, `TeamState.cs`, `MentorGuide.cs`, `CampaignTips.cs`, `Tutorial.cs`, `GameText.cs`, `TextTable.cs`.

#### `Scripts/Core` (`KanbanFactory.Core`)
- **Persistência (`Storage/`):** `IStorage.cs`, `FileStorage.cs` (JSON em `Application.persistentDataPath` no Windows), `WebStorage.cs` (`localStorage` via `KanbanFactoryWeb.jslib` no WebGL) e `MemoryStorage.cs` (testes isolados).
- **Stores e Sessão:** `CompanyStore.cs` (múltiplos slots de empresas, migração automática de versão e cenários temporários), `OptionsStore.cs`, `ProgressStore.cs`, `TutorialStore.cs`, `GameSession.cs`, `GameVersion.cs`.
- **Áudio e Música:** `AudioService.cs` (`SynthAudioService`) e `Music.cs` (`MusicComposer` + `MusicPlayer`).

#### `Scripts/UI` (`KanbanFactory.UI`)
- **Fundação Gráfica:** `Ui.cs` (construtores fluentes de Canvas, botões, painéis, `HBand`/`VBand`/`Place`/`Anchor`), `Theme.cs`, `Tween.cs`, `Fx.cs` (confete, moedas, brilho, textos flutuantes), `Overlay.cs`, `PressFeedback.cs`, `DialogEscape.cs`.
- **Arte Procedural:** `Crew.cs`, `WorkerView.cs`, `OfficeProps.cs`, `ToolIcons.cs`, `Sprites.cs`.
- **Cena `01_Menu`:** `MenuScreen.cs`, `MenuPanels.cs`, `CampaignMenuPanels.cs`, `OptionsPanel.cs`, `CreditsPanel.cs`, `HistoryPanel.cs`.
- **Cena `03_Office`:** `OfficeScreen.cs`, `OfficeScreen.Panels.cs`, `OfficeScreen.Project.cs` (Mural e **Copa e Descanso** central), `OfficeScreen.Crew.cs` (mesas dinâmicas e caminhadas espontâneas), `OffersPanel.cs`, `OverviewDetailPanel.cs`, `ProjectsPanel.cs`, `ToolsPanel.cs`, `TierPanel.cs`, `PeoplePanels.cs`, `OfficePanels.cs`, `DevPanel.cs` (`#if UNITY_EDITOR`).
- **Cena `02_Game`:** `GameScreen.cs` (`.Feedback.cs`, `.Demo.cs`), `BoardView.cs` (`.Drag.cs`, `.Team.cs`, `.CardDetails.cs`), `ColumnView.cs` (`.Team.cs`), `CardView.cs`, `AssignMenu.cs`, `Hud.cs`, `BottomBar.cs`, `BriefingOverlay.cs`, `EventOverlay.cs`, `ResultOverlay.cs`, `DialogueBox.cs`, `MentorTour.cs`, `FlowChart.cs`.

---

## 6. Identidade Visual, Tema e UGUI em Código

A direção de arte segue o conceito **"Quadro de Produção Industrial"** (ADR-0008): superfícies em grafite fosco de chão de fábrica, cartões em papel manilha tátil, cantos vivos (`0px` border-radius), sombras duras deslocadas, grade técnica milimetrada e amarelo de segurança reservado exclusivamente para ações primárias, destaques e limites de WIP.

### Paleta Oficial (`UI/Theme.cs`)
Nenhuma cor literal (`new Color(...)` / hex solto) é permitida fora de `Theme.cs`:

| Token | Hex | Uso na Interface |
|---|---|---|
| `Theme.Floor` | `#1D2025` | Fundo das cenas e piso do estúdio |
| `Theme.Panel` | `#272B31` | Paredes, painéis base e tapetes internos |
| `Theme.PanelRaised` | `#30353C` | Barras superiores/inferiores, modais e cartões destacados |
| `Theme.Rule` | `#3B414A` | Divisórias, molduras e linhas de base |
| `Theme.Paper` / `PaperDone` | `#ECE4D2` / `#C9C3B4` | Cartões Kanban em andamento / entregues e balões de fala |
| `Theme.Text` / `TextMuted` | `#E9E6DF` / `#959CA6` | Texto principal sobre grafite / rótulos secundários |
| `Theme.Ink` / `InkMuted` | `#1E2227` / `#6B655A` | Texto sobre papel manilha e contorno universal do pixel art |
| `Theme.Safety` | `#F2B705` | Amarelo de segurança: CTAs, abas ativas, estrelas e faixa de WIP |
| `Theme.Ok` | `#5FA777` | Entregas concluídas, lucro positivo e energia saudável |
| `Theme.Partial` | `#D98E2B` | Avisos parciais, urgências e atenção de estamina |
| `Theme.Error` | `#E0533D` | Defeitos, itens críticos, prejuízo, multas e bloqueios |
| `Theme.Steel` | `#4A7FA8` | Funcionalidades padrão, dados neutros e destaque técnico |

### Tipografia e Escala Espacial
- **Big Shoulders (`Bold` / `Regular`):** títulos industriais condensados, cabeçalhos, botões e valores em destaque.
- **Work Sans (`Regular` / `Bold`):** leitura confortável em descrições, eventos, falas do mentor e retrospectivas.
- **IBM Plex Mono (`Regular` / `Bold`):** números tabulares (`R$`, semanas, contadores de WIP, senioridade e métricas).
- **Referência de Canvas:** `1920 × 1080` (`CanvasScaler` com `matchWidthOrHeight = 0.5`), grade de espaçamento em múltiplos de `8px` (`4px` para ajustes ópticos) e responsividade verificada automaticamente em **16:9 (`1920×1080`, `1280×720`)** e **4:3 (`1024×768`)**.

---

## 7. Engenharia de Sprites e Pixel Art Procedural

Nenhum arquivo `.png` de sprite existe em `Assets/`: **100% da arte 2D é rasterizada em memória via arrays `Color32[]`** com `FilterMode.Point`, `TextureWrapMode.Clamp`, escala inteira e passe automático de contorno externo em `Theme.Ink` (`#1E2227`). Os sprites gerados ficam em cache estático com recriação automática caso o domínio do Editor entre em Play Mode sem *Domain Reload*.

### 7.1. Personagens e Retratos (`Looks.cs` + `Crew.cs` + `WorkerView.cs`)
Cada integrante da equipe é desenhado numa matriz base de **`16 × 20` pixels** (`Crew.W = 16`, `Crew.H = 20`):
- **Composição paramétrica (`Look` em `Looks.cs`):**
  - **6 tons de pele** (`Theme.CrewSkin`) e **8 cores de cabelo** (`Theme.CrewHair`).
  - **11 cortes de cabelo (`HairStyle`):** `Short`, `Long`, `Curly`, `Bun`, `Buzz`, `Ponytail`, `Spiky`, `Afro`, `Bob`, `Bald` e `Parted` (repartido ao meio, criado para o avatar autoral do desenvolvedor em `Looks.Developer = 1000`).
  - **3 formatos de rosto (`FaceShape`):** `Straight`, `Rounded`, `Tapered`.
  - **Barbas (`Beard`):** `None`, `Stubble`, `Mustache`, `Full`.
  - **Óculos e Acessórios (`Accessory`):** `Headphones`, `Beanie`, `Earring`, `Cap`.
  - **Uniforme por especialidade:** moletom com cordão para `Desenvolvimento`; camisa com gola e crachá amarelo (`Theme.Safety`) para `Testes (QA)`; camiseta preta (`#22252A`) para o avatar do criador nos Créditos.
  - **Objeto pessoal de mesa (`DeskProp`):** `Coffee`, `Phone`, `Duck` (pato de borracha), `Book` ou `Tea`.
  - **Elenco determinístico:** 28 visuais fixos para personagens nomeados (`Ana`, `Beto`, `Caio`, `Duda`, `Eli`, `Fia`, `Gui`, etc.), índice `999` para o mentor **Téo**, índice `1000` para **aleessandrohr**, e hash `Murmur3` (`Looks.Mix`) para qualquer índice adicional.
- **9 Poses Animadas (`Pose` em `Crew.cs`):**
  - `Work` (digitando a cada `0,28s`), `AiWork` (tela aço brilhando a cada `0,20s`), `Idle` (pisca e interage com o objeto da mesa a cada `3,2s`), `Happy` (braços erguidos, `0,42s`), `Stuck` (mãos na cabeça, `0,50s`), `Tired` (ombros caídos, olhos semicerrados, `0,90s`), `Absent` (cadeira vazia), `Walk` (caminhada em 2 quadros, `0,18s`) e `Coffee` (pausa tomando café).
- **Recortes derivados:** `Crew.Head()` extrai o rosto `12 × 11` para selos e caixas de diálogo; `Crew.Portrait()` renderiza o busto `16 × 20` sem mesa com a expressão facial correspondente ao estado ou traço da pessoa.

### 7.2. Cenário e Objetos do Escritório (`UI/OfficeProps.cs`)
18 objetos em pixel art com dimensões nativas proporcionais aos bonecos e passe de `Outline()` automático:

| Prop (`OfficeProps.Prop`) | Matriz (px) | Uso no Jogo |
|---|---:|---|
| `Coffee` | `12 × 18` | Máquina de café expresso na **Copa e Descanso** e no menu |
| `WaterCooler` | `10 × 22` | Bebedouro liberado na copa ao comprar `Copa com café e lanche` |
| `Sofa` | `28 × 14` | Sofá de dois lugares com almofada amarela na **Copa e Descanso** |
| `Lamp` | `10 × 26` | Luminária de piso liberada ao comprar `Mesas ergonômicas` |
| `Arcade` | `12 × 22` | Fliperama liberado na copa ao comprar `Sala de descanso` |
| `Window` / `WindowNight` | `48 × 24` | Janela panorâmica dinâmica (sol das 6h às 18h / lua e prédios acesos à noite), liberada com `Escritório híbrido` |
| `Server` | `14 × 26` | Rack de servidores com LEDs que piscam em tempo real no canto direito |
| `Shelf` | `20 × 22` | Estante de documentação clicável com livros coloridos |
| `Plant` | `12 × 18` | Vaso de planta clicável com reação de balanço (`Tween.Shake`) |
| `Board`, `Bank`, `Hr`, `Reception`, `Boxes`, `PingPong`, `Printer`, `Trophies` | `18×14` a `30×18` | Elementos cenográficos e visuais de contexto do estúdio |

### 7.3. Pictogramas 12×12 e Texturas Técnicas (`ToolIcons.cs` + `Sprites.cs`)
- **`ToolIcons.cs`:** dicionário de matrizes ASCII **`12 × 12`** onde cada caractere mapeia diretamente para um token do `Theme` (`.` transparente, `k` grafite, `w` papel, `y` amarelo, `g` verde, `r` vermelho, `b` aço, `c` azul-claro, `o` madeira), gerando todos os ícones das linhas de Melhorias, abas de Perfil e cartões da Visão Geral.
- **`Sprites.cs`:** gera `White` (`4×4`), `HazardTexture` (`32×32` repetível com listras diagonais 45° em `Safety`/`Floor` para limites de WIP), `GridTexture` (`128×128` repetível de planta baixa técnica com subdivisões a cada `32px`) e `Star` / `StarOutline` (`128×128` rasterizadas por geometria analítica com superamostragem `4×4` anti-aliasing).

---

## 8. Áudio Procedural e Compositor Musical (DSP)

Todo o som do jogo é sintetizado matematicamente em PCM `44.100 Hz` (`AudioClip.Create`), zero arquivos `.wav`/`.mp3`/`.ogg`:

### 8.1. Efeitos Sonoros (`Core/AudioService.cs` — `SynthAudioService`)
21 efeitos sintetizados combinando ondas senoidais (`Sine`), quadradas (`Square`), pulso com *duty cycle* variável (`Pulse`), ruído branco (`Noise`) e envelopes exponenciais de ataque/decaimento (`Env`):
- **Quadro Kanban:** `Pick`, `Drop`, `Click`, `Error`, `Day`, `Event`, `Deliver`, `Hint`, `Finish`, `Bug`.
- **Escritório e Recompensas:** `Coin`, `Purchase`, `LevelUp`, `Fire`, `Hover`, `Chat`, `Whoosh`, `Star`, `Milestone`, `Win`, `Lose`.

### 8.2. Trilha Sonora Contextual (`Core/Music.cs` — `MusicComposer` + `MusicPlayer`)
O `MusicComposer` gera loops de 8 compassos (`128` passos de semicolcheia) com semente fixa e determinística usando 6 vozes sintetizadas (`Pad`, `Bass`, `Lead`, `Kick`, `Snare`, `Hat`):
- **`Track.Menu` (`84 BPM`, Dó maior):** ambiente calmo de abertura.
- **`Track.Office` (`96 BPM`, Fá maior):** ritmo leve de planejamento no escritório.
- **`Track.Board` (`108 BPM`, Lá menor):** foco tático durante a execução das semanas no Kanban.
- **`Track.Busy` (`116 BPM`, Lá menor, baixo em colcheias e chimbal 16x):** ativada dinamicamente quando o WIP do quadro encosta no limite.
- **`Track.Tension`:** ativada quando o prazo ou orçamento entra em zona crítica.
- **`Track.Delivery` (`104 BPM`, Ré maior com arpejo):** celebração na tela de entrega ao cliente.

---

## 9. Sistema de Textos, Localização e Persistência

### 9.1. Zero Texto Hardcoded (`GameText.cs` + `TextTable.cs`, ADR-0078)
Toda string visível na interface vive nos 9 arquivos TSV em `Assets/_Project/Resources/Text/pt-BR/`:
`comum.txt`, `menu.txt`, `escritorio.txt`, `pessoas.txt`, `quadro.txt`, `cartoes.txt`, `eventos.txt`, `mentor.txt` e `resultado.txt`.
- Formato `<chave>\t<texto>`, suporte a quebras `\n`, interpolação `{0}`, `{1}` e pluralização automática pelo sufixo `.one` (`GameText.Plural`).
- **Guardião automatizado (`TextTableTests.cs`):** falha imediatamente se existir qualquer string de UI hardcoded em `.cs`, chave usada no código que não exista nos `.txt`, chave órfã/não utilizada nos `.txt` ou chave duplicada entre arquivos.

### 9.2. Persistência Multiplataforma (`Storage/` + `CompanyStore.cs`)
- **Windows / Editor:** arquivos JSON individuais por empresa em `Application.persistentDataPath` (`FileStorage`).
- **WebGL:** `localStorage` do navegador via ponte JavaScript `KanbanFactoryWeb.jslib` (`WebStorage`).
- **Testes:** `MemoryStorage` volátil para isolamento total entre casos de teste.
- Suporta múltiplos slots e histórico de empresas falidas. A retomada usa o diário de ações e as regras da proposta aceita. Se o último slot tiver um esquema incompatível, o menu oferece a empresa compatível mais recente. Consulte o [ADR-0100](docs/decisions/ADR-0100-saves-validacao-e-builds.md).

---

## 10. Histórico de Decisões Arquiteturais (ADRs)

O diretório [`docs/decisions/`](docs/decisions/README.md) documenta **106 Architecture Decision Records (`ADR-0001` a `ADR-0106`)** rastreando toda a evolução do projeto desde o protótipo acadêmico até a versão `1.0.0`:

| Faixa de ADRs | Etapa Histórica | Marcos Decisórios Principais |
|---|---|---|
| **ADR-0002 a ADR-0020** | **Fase 1 (Kanban Factory)** | Arquitetura em camadas com núcleo C# puro (`0004`), tween próprio (`0005`), UGUI dinâmica (`0007`), identidade "quadro de produção" (`0008`), WebGL como alvo principal (`0012`), dificuldades e modo Pesadelo (`0015`–`0016`), equipe em pixel art ligada ao WIP (`0020`). |
| **ADR-0021 a ADR-0046** | **Reformulação para Estúdio** | Transição de partida isolada para campanha contínua de projetos (`0021`), mural de propostas (`0023`), sinal e multa contratual (`0024`), falência definitiva (`0026`), ranking de mercado (`0027`), devs como entidades com senioridade, estamina e salário (`0030`–`0035`), IA no desenvolvimento (`0037`), escritório 2D como hub (`0043`) e rebatismo para **Kanban Dev Studio** (`0046`). |
| **ADR-0047 a ADR-0082** | **Expansão Sistêmica** | Trilha e SFX procedurais (`0054`), escada de portes da Startup à Multinacional (`0055`), linhas de melhorias em níveis de compra única (`0067`, `0073`), atribuição direta pelo cartão (`0074`, `0077`), central de textos em arquivos por área (`0078`), economia calibrada em reais (`0079`) e elenco rico em pixel art (`0080`). |
| **ADR-0083 a ADR-0106 + v1.0.0** | **Campanha Semanal e Lançamento 1.0** | Cadência semanal unificada (`0083`), prorrogação de contrato (`0093`), preço pelo escopo e aditivos (`0095`), um dev por tarefa e complexidade `C1`–`C5` (`0101`), enxugamento "menos é mais" sem banco/moral (`0102`), contratos vivos com eventos de troca, nota do cliente em 4 eixos e marcos da empresa (`0106`), **Copa e Descanso** evolutiva no centro do escritório, planejamento financeiro *No Plano / No Prazo* e modo dev restrito ao Editor (`v1.0.0`). |

---

## 11. Testes Automatizados, Golden Masters e Simuladores

A verificação técnica do projeto cobre quatro frentes complementares:

1. **Testes Unitários EditMode (`Assets/_Project/Tests/EditMode/`):**
   - Cobrem `RuleEngine`, `GameState`, economia, geração de contratos, planejamento de caixa (`CashPlanningTests`), contratações/RH, energia/férias, modificadores de IA, marcos, ranking, áudio/música, aparência dos personagens (`LooksTests`), créditos/licenças (`CreditsTests`) e integridade total das tabelas de texto (`TextTableTests`).
2. **Golden Masters Determinísticos (`GoldenMasterTests.cs` — 33 cenários JSON):**
   - Executam partidas inteiras com sementes fixas (`AutoPlayer` e `ScriptedPlayer`) em todas as dificuldades e comparam o resultado com snapshots canônicos em `Tests/EditMode/Golden/*.json`, impedindo regressões silenciosas nas fórmulas de jogo.
3. **Testes de Integração e Layout PlayMode (`Assets/_Project/Tests/PlayMode/` — 28 testes):**
   - `MenuSmokeTests`, `OfficeSmokeTests`, `BoardFlowTests`, `TeamBoardSmokeTests` e `TutorialSmokeTests` exercitam fluxos completos entre cenas.
   - `LayoutTests` inspeciona todas as telas e modais em **`1920×1080`**, **`1280×720`** e **`1024×768`**, verificando ausência de texto truncado/vazando, tamanho mínimo de fonte e zero colisão geométrica entre componentes interativos.
4. **Simulador CLI em .NET Puro (`Tools/Simulator/`):**
   - Compila apenas os `.cs` de `Gameplay` num executável de console rápido para simular dezenas de campanhas completas e auditar taxas de vitória, gargalos e progressão financeira por porte.

---

## 12. Como Abrir, Rodar Testes e Gerar Builds

### Pré-requisitos
- **Unity `6000.6.9f1`** com os módulos **WebGL Build Support** e **Windows Build Support (IL2CPP / Mono)**.
- **.NET SDK 8+** (opcional, para rodar `Tools/Simulator` fora da Unity).

### No Unity Editor
1. Abra a pasta do repositório no Unity Hub (`6000.6.9f1`).
2. No menu superior do Editor, use o menu dedicado **`Kanban Dev Studio`**:
   - **`Kanban Dev Studio → Configurar projeto`**: recria/valida `Phase01_SistemaAcademico.asset`, as três cenas (`01_Menu`, `02_Game`, `03_Office`) e os *Player Settings*.
   - **`Kanban Dev Studio → Gerar build Windows`**: gera o executável Windows 64-bit em `Builds/Windows/KanbanDevStudio.exe`.
   - **`Kanban Dev Studio → Gerar build WebGL (navegador)`**: compila o WebGL com compressão Gzip em `Builds/WebGL/` e sincroniza `index.html`, `Build/` e `TemplateData/` na raiz. O GitHub Pages publica essa cópia após o push na `main` e a conclusão do deploy.
3. *Atalho exclusivo no Editor:* na cena do escritório (`03_Office`), pressione `F2` ou `Ctrl+Shift+D` para abrir o painel de cenários de desenvolvedor (`DevPanel`, compilado apenas sob `#if UNITY_EDITOR`).

### Testando o Build WebGL Localmente
Por usar arquivos `.unityweb` comprimidos, abra via servidor HTTP local (e não via `file://`):
```powershell
powershell -ExecutionPolicy Bypass -File Tools/serve-webgl.ps1
```

### Rodando o Simulador de Balanceamento via Terminal
```bash
dotnet run --project Tools/Simulator/Simulator.csproj
```

---

## 13. Licenças e Créditos

- **Game Design, Programação, Pixel Art Procedural, Sintetizador de Áudio e Textos:** desenvolvidos integralmente por **aleessandrohr** ([aleessandrohr.dev.br](https://aleessandrohr.dev.br)).
- **Fontes Tipográficas (SIL Open Font License 1.1 — ver [`docs/LICENSES.md`](docs/LICENSES.md) e `docs/licenses/`):**
  - *Big Shoulders* — The Big Shoulders Project Authors
  - *Work Sans* — The Work Sans Project Authors
  - *IBM Plex Mono* — IBM Corp.
