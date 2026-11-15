# ADR-0031: Realocação entre Desenvolvimento e Testes, com especialidade

- **Status:** Substituído pelo [ADR-0062](ADR-0062-equipe-se-escala-acoes-e-dependencias.md) em 15/11/2026 (a equipe se escala sozinha; a especialidade continua valendo)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 1: "poder realocar devs para teste ou dev")
- **Relacionado a:** [ADR-0030](ADR-0030-dev-como-entidade.md), Fase 6

## Decisão
- Cada pessoa tem uma **especialidade**: Desenvolvimento ou Testes.
- O jogador pode **realocar** qualquer pessoa para um cartão de outra coluna de trabalho. Fora da especialidade, rende **60%**.
- **Trocar de cartão no meio da etapa custa meio dia** de saída da pessoa (troca de contexto). Terminar o cartão e pegar outro não custa nada.
- Realocar não fura o WIP da coluna de destino.

## Conceito de Kanban
Gerenciar o fluxo: quando Testes vira gargalo, quem está livre em Desenvolvimento ajuda a terminar o que já começou, em vez de abrir trabalho novo. A troca de contexto mostra o custo de multitarefa.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Especialidade com rendimento menor fora dela (escolhida) | Realocar é útil, mas não de graça | Um número a mais por pessoa |
| Todos fazem tudo igual | Simples | Realocar vira decisão trivial |
| Só especialistas, sem realocação | Simples | Contraria a ideia 1 |

## Consequências
- **Testes:** rendimento 60% fora da especialidade; troca no meio custa meio dia; troca após terminar não custa; WIP do destino respeitado.
- **Ações:** dica nova no `HintAdvisor` ("Testes está cheio e há gente livre em Desenvolvimento").
