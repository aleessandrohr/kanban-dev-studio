# ADR-0026: Falência definitiva

- **Status:** Aceito; implementado na Fase 8 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário
- **Relacionado a:** [ADR-0025](ADR-0025-banco-emprestimo-e-juros.md)

## Decisão
A campanha termina quando a empresa não consegue honrar as contas: caixa negativo com a dívida no limite do banco, inclusive para devolver sinal e pagar multa. A falência é **definitiva**: o save automático serve só para continuar a campanha, não para voltar atrás. A tela de falência mostra o resumo (projetos, juros pagos, posição no ranking) e o jogador recomeça.
- **Implementação (Fase 8):** no fim do contrato, caixa negativo é coberto pelo banco até o limite; se ainda ficar negativo, `bankrupt = true`. A empresa falida não aceita contrato nem pega crédito; o escritório mostra o resumo e só oferece campanha nova (o save é substituído).

## Conceito de Kanban
Consequência acumulada de fluxo ruim; reforça a revisão por conceito no resumo.

## Consequências
- **Positivas:** tensão real nas escolhas do mural e do banco.
- **Negativas e custos:** frustração possível; o Tutorial e a dificuldade Fácil precisam deixar a falência rara.
- **Testes:** condição de falência; save apagado ou marcado como encerrado.
