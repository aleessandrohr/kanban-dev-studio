# Padrões de código

Regras de qualidade que valem para todo C#. A ordem e os blocos estão em [code-structure](code-structure.md); os nomes, em [naming-conventions](naming-conventions.md).

## Regras do jogo
- **Toda regra nova nasce com teste EditMode** (guia `testing-guidelines.md` na Fase 4 do plano).
- **Regra no núcleo, nunca na UI.** Se a UI precisa saber se algo pode acontecer, o `GameState` expõe um método (`Preview`, `CanAct`).
- **Sem número mágico.** Valores de balanceamento vivem nos dados da fase (`ScoringDef`, `RiskDef`, `DifficultyDef`, `PhaseConfig`), não espalhados no código. Constante técnica ganha nome (`const int CardsPerColumnVisible = 6;`).
- **Sorteio reprodutível.** Só o `Random` da partida, criado com a semente registrada no JSON.
- **Todo evento relevante vai para o `FeedbackLog`**, porque o JSON da partida é dado de validação.

## Erros
- **Entrada inválida do jogador não é exceção:** é resultado (`MoveCheck` com explicação). Exceção só para erro de programação (`ArgumentNullException` no construtor).
- **Falha de E/S** (salvar arquivo, localStorage) é capturada, registrada com `Debug.LogWarning` e não derruba a partida (padrão atual do `SessionExporter`).
- **`null` como "não aconteceu"** só em retornos documentados (`RollNewBug` devolve `null` quando não sorteia). Prefira `bool Try...(out x)` em código novo.

## Desempenho
- Sem alocação por quadro em `Update` (nada de `new`, LINQ ou concatenação de string ali).
- UI só redesenha quando o modelo avisa (`Changed`), não por quadro.
- Pooling só quando houver criação em massa por quadro ([ADR-0006](../decisions/ADR-0006-sem-object-pooling.md)).

## Dados do jogador
- O JSON e o save não guardam dados pessoais.
- Nada de rede, analytics ou anúncios ([system-architecture](../architecture/system-architecture.md)).

## Dependências
- Pacote novo, serviço externo ou mudança de padrão pedem um ADR antes ([decisions](../decisions/README.md)).
