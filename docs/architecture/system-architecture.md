# Arquitetura do sistema

Arquitetura da campanha semanal. A [proposta educativa](../product/proposta-educativa.md) e os [requisitos](../product/requisitos.md) descrevem o que o jogo ensina e as regras verificáveis.

## Plataforma
- Alvo principal **WebGL** (navegador, paisagem), referência 1920x1080 (CanvasScaler, match 0,5); Windows 64 bits como alternativa offline ([ADR-0012](../decisions/ADR-0012-webgl-como-alvo-principal.md)). Sem Android, anúncios, IAP ou analytics.
- WebGL: template `Assets/WebGLTemplates/KanbanFactory`, Gzip com descompressão no navegador, JSON baixado por `Assets/_Project/Plugins/WebGL/KanbanFactoryWeb.jslib`. No caminho do navegador: nada de `System.Threading`, arquivos locais ou `Application.Quit`.

## Camadas ([ADR-0004](../decisions/ADR-0004-arquitetura-em-camadas-com-nucleo-puro.md))
| Assembly / pasta | Responsabilidade | Depende de |
|---|---|---|
| `Scripts/Gameplay` (`KanbanFactory.Gameplay`) | Regras em C# puro, **sem referência à Unity**: `Board`, `Column`, `Card`, `RuleEngine`, `GameState`, `FeedbackLog`, `Rewards`, `HintAdvisor`, `AutoPlayer`, `Phase1Content`, `NightmareContent`, `Definitions` | nada |
| `Scripts/Core` (`KanbanFactory.Core`) | Configuração Unity, sessão entre cenas, recursos, áudio, armazenamento e exportação | Gameplay, Unity |
| `Scripts/UI` (`KanbanFactory.UI`) | UGUI montada em código: `GameScreen`, `MenuScreen`, `BoardView`, `ColumnView`, `CardView`, `Hud`, `BottomBar`, `Overlays`, `Theme`, `Crew`, `WorkerView`, `Tween` | Core, Gameplay |
| `Scripts/Editor` | `ProjectSetup`: recria asset da fase, cenas, Build e Player Settings | todos |
| `Tests/EditMode` e `Tools/Simulator` | Regras, casos determinísticos e verificações de serialização no Editor | Gameplay, Core nos testes Unity |
| `Tests/PlayMode` | Integração entre cenas, controles, campanha e visualização do quadro | Gameplay, Core, UI |

## Regras de dependência
- A UI **só** chama métodos públicos do `GameState` e reage aos eventos C# dele (`Changed`, `MoveResolved`, `EventRaised`, `EventResolved`, `DayEnded`, `Ended`, `HintShown`); nunca altera o modelo direto.
- Toda regra nova nasce com teste EditMode.
- As propostas e fases da campanha vêm de `Gameplay/Office`. `PhaseConfig` carrega conteúdo de partida direta no quadro.
- Zero `Find`/`GetComponent` em `Update`. Tweens em `UI/Tween.cs` ([ADR-0005](../decisions/ADR-0005-sem-primetween-tween-proprio.md)).

## Fluxo de uma partida
O menu cria ou abre uma empresa. No escritório, `Company` aceita a proposta e fornece o estado inicial do projeto. No quadro, `GameState` valida movimentos e atribuições, fecha a semana e produz eventos e resultados. Um resultado parcial permite confirmar a entrega e entrar na fase seguinte pelo escritório. No resultado final, `Company.Settle` consolida caixa, reputação e histórico de Projetos.

`CompanyStore` grava a empresa no armazenamento da plataforma. Em um contrato em andamento, `Company.ResumeProject` recria o quadro com a semente do contrato e reproduz o diário de jogadas. O `FeedbackLog` gera o registro exportável da partida.

## Manutenção da tela do quadro

- `BoardView.cs` monta e sincroniza colunas e cartões. `BoardView.Drag.cs` cuida do ponteiro e das áreas de soltura. `BoardView.Team.cs` cuida da seleção e atribuição. `BoardView.CardDetails.cs` prepara o conteúdo dos cartões e do tooltip.
- `GameScreen.cs` liga a cena à campanha. `GameScreen.Feedback.cs` exibe as consequências das jogadas, o pagamento e o resultado. `GameScreen.Demo.cs` concentra a reprodução automática do build.
- Os arquivos parciais compartilham o mesmo componente Unity. Comece pelo arquivo da ação que está investigando e siga para `Gameplay` quando precisar conferir a regra.

## Manutenção do escritório

- `OfficeScreen.cs` monta a cena e atualiza o estado da empresa. `OfficeScreen.Panels.cs` configura os atalhos, os painéis e a visão geral. Cada atalho chama a abertura do seu painel diretamente.
- `OfficeScreen.Project.cs` reúne mural, aceite, identificação da fase na porta e transições entre escritório, quadro e menu. O aceite continua passando por `Company.Accept`, com gravação antes da entrada no quadro.
- `OfficeScreen.Crew.cs` organiza as mesas por área, apresenta a disponibilidade semanal e executa as animações de ambiente. Alterações de caixa ou de andamento de uma vaga atualizam os textos no lugar. Mudanças na largura das áreas, na capacidade das mesas ou na composição da equipe refazem a distribuição.
