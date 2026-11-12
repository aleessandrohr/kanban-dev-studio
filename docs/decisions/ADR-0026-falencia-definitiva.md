# ADR-0026: Falência definitiva

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário
- **Relacionado a:** [ADR-0025](ADR-0025-banco-emprestimo-e-juros.md)

## Decisão
A campanha termina quando a empresa não consegue honrar as contas: caixa negativo com a dívida no limite do banco, inclusive para devolver sinal e pagar multa. A falência é **definitiva**: o save automático serve só para continuar a campanha, não para voltar atrás. A tela de falência mostra o resumo (projetos, juros pagos, posição no ranking) e o jogador recomeça.

## Conceito de Kanban
Consequência acumulada de fluxo ruim; reforça a revisão por conceito no resumo.

## Consequências
- **Positivas:** tensão real nas escolhas do mural e do banco.
- **Negativas e custos:** frustração possível; o Tutorial e a dificuldade Fácil precisam deixar a falência rara.
- **Testes:** condição de falência; save apagado ou marcado como encerrado.
