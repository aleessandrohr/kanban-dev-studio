# Guia de testes

Toda regra nova nasce com teste ([coding-standards](coding-standards.md)). Este guia diz **o que testar em cada camada**, **como nomear** e **como rodar**.

## Pirâmide do projeto
| Camada | Ferramenta | O que cobre | Onde |
|---|---|---|---|
| **Regras (EditMode)** | NUnit no Test Framework da Unity | Cada regra do núcleo `Gameplay`: validação de movimento, pontos, dia, riscos, eventos, recompensas, dificuldade | `Assets/_Project/Tests/EditMode/<Assunto>Tests.cs` |
| **Golden master** | `GoldenMasterTests` + `Tools/Simulator` | O modo clássico inteiro: 25 partidas com semente fixa reproduzem o JSON gravado | `Tests/EditMode/Golden/`, `Tests/EditMode/Support/` |
| **Fumaça (PlayMode)** | Test Framework, PlayMode | A cena abre, um cartão pode ser arrastado, a partida chega ao fim, telas novas abrem e fecham | `Assets/_Project/Tests/PlayMode/` (`MenuSmokeTests` desde a Fase 5) |
| **Build** | `-autoplay`, `-autoshot`, `-dragtest`, `?autoplay` | O build roda do início ao fim no Windows e no navegador | [build-and-deployment](../operations/build-and-deployment.md) |
| **Pessoas** | Rodadas de validação (Q1–Q8, MEEGA+, pré/pós) | Se ensina e se diverte | Fase 12, [ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md) |

A maior parte do esforço fica na base (regras e golden master), que roda em segundos sem a Unity pelo simulador.

## Regras de escrita
- **Nome:** `Cenario_Condicao_Resultado` (`InvalidMove_KeepsCard_PenalizesAndExplains`). Um teste, um comportamento.
- **Arrange, Act, Assert** separados por linha em branco, sem comentários se o nome já explica.
- **Dados mínimos:** crie a fase com `Phase1Content.Create()` e mude só o que o teste precisa (zerar `events`, fixar `seed`, trocar `risk`), como os helpers de `RiskTests`.
- **Sorteio sempre com semente fixa.** Teste que depende de chance usa chance 0 ou 1, ou uma semente conhecida.
- **Teste o caso de erro** junto com o caso certo (movimento inválido, opção errada, orçamento zerado).
- **Sem Unity no EditMode de regras:** o assembly de testes só referencia `KanbanFactory.Gameplay`.
- **Mensagem de falha em português** quando ajuda a entender o porquê (`"Até no Fácil existe risco."`).

## Golden master
- **Quando muda de propósito** (regra nova ou rebalanceamento do modo clássico): regravar com `dotnet run --project Tools/Simulator -- write`, revisar o diff dos JSON e explicar no commit (`content:` ou `feat:`).
- **Quando muda sem querer:** é bug da refatoração. Desfazer até o `check` voltar a 25/25.
- **Modo com equipe e campanha** (Fases 6 em diante) ganham cenários próprios no mesmo esquema, sem mexer nos do modo clássico.
- O `ScriptedPlayer` mistura boas jogadas com erros, eventos ao acaso e dicas, para cobrir os caminhos de erro e os três finais.

## Testes previstos por fase
Lista detalhada por módulo em [domain-model](../architecture/domain-model.md#testes-previstos-por-módulo) e na seção "Testes" de cada ADR da reformulação ([decisions](../decisions/README.md)).

## Como rodar
| O quê | Comando | Tempo |
|---|---|---|
| Golden master sem a Unity | `dotnet run --project Tools/Simulator -- check` | segundos |
| Fumaça PlayMode | mesmo comando com `-testPlatform PlayMode` | minutos (Editor fechado) |
| Todos os testes EditMode | comando `-runTests -testPlatform EditMode` em [build-and-deployment](../operations/build-and-deployment.md) | minutos (Editor fechado) |
| Verificação do build | `-autoplay -autoshot <pasta>` ou `?autoplay` no navegador | minutos |

Fluxo recomendado: simulador a cada passo da refatoração; Unity antes do commit; build ao fechar a fase ([definition-of-done](../development/definition-of-done.md)).
