# ADR-0024: Contrato com sinal, pagamento parcial e devolução

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário ("se o projeto não for realizado ainda tem a devolução do dinheiro")
- **Relacionado a:** [ADR-0023](ADR-0023-mural-de-propostas.md), [ADR-0025](ADR-0025-banco-emprestimo-e-juros.md)

## Decisão
- Ao aceitar, o cliente paga **sinal de 30%** do contrato.
- Na entrega, recebe o restante **proporcional aos cartões entregues**.
- Projeto não concluído: a empresa **devolve o sinal**, paga a **multa** contratual e perde reputação; volta ao mural.

## Conceito de Kanban
Compromisso de entrega: aceitar mais do que o fluxo comporta custa caro.

## Consequências
- **Positivas:** o dinheiro do sinal tenta o jogador a pegar projeto grande; a consequência vem no fim.
- **Negativas e custos:** regra de "não concluído" precisa ser clara (prazo ou orçamento esgotado com cartões pendentes).
- **Testes:** sinal entra ao aceitar; pagamento proporcional; devolução + multa ao falhar.
