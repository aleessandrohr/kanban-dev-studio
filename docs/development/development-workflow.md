# Fluxo de desenvolvimento

O jogo é feito em **sprints curtas**, uma por fase do [plano](../plans/reformulacao.md). O quadro da sprint é um Kanban (Backlog → A fazer → Fazendo → Revisão → Pronto), com limite de WIP em Fazendo: o mesmo método que o jogo ensina.

## Cerimônias de cada sprint
| Momento | O que acontece | Registro |
|---|---|---|
| **Planning** | Escolher o escopo da fase, quebrar em cartões pequenos, conferir os ADRs que a fase precisa | Tabela de cartões no topo da seção da fase, no plano |
| **Daily** (por sessão de trabalho) | O que terminou, o que está travado, o que é o próximo cartão; percorrer o quadro da direita para a esquerda | Nada escrito, salvo bloqueio |
| **Review** | Mostrar o build rodando, conferir a [definição de pronto](definition-of-done.md) | "Concluída em …" no plano, entrada no [CHANGELOG](../CHANGELOG.md) |
| **Retro** | Uma coisa a manter, uma a mudar | Linha curta na seção da fase |

## Passo a passo de uma tarefa
1. **Ler só o necessário:** o documento indicado no `CLAUDE.md` para o tipo de tarefa e a seção da fase no plano.
2. **Decisão estrutural?** Escrever ou atualizar o ADR antes ([decisions](../decisions/README.md)).
3. **Regra nova:** escrever o teste EditMode primeiro ou junto, no núcleo `Gameplay`.
4. **Implementar em passos pequenos;** cada commit deixa o jogo rodando e os testes verdes.
5. **Verificar** com os comandos de [build-and-deployment](../operations/build-and-deployment.md): testes EditMode, `dotnet format` e, se a mudança aparece na tela, build WebGL conferido no navegador local.
6. **Atualizar a documentação afetada** e, se for o caso, o [roadmap](../DOCUMENTATION_ROADMAP.md).
7. **Commit** em Conventional Commits ([git-and-commit-conventions](git-and-commit-conventions.md)).

## Uso de IA
A IA implementa e propõe; a equipe decide e revisa. Cada ADR diz a origem da decisão (usuário ou IA). Registro do papel da IA para o paper: [uso-de-ia](uso-de-ia.md).

## Economia de esforço (e de tokens)
- Um documento por assunto; não reler a conversa, ler o plano.
- Golden master e testes no lugar de conferência manual longa.
- Builds e testes longos rodam em segundo plano.
