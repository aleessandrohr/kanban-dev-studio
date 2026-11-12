# ADR-0017: Colunas com rolagem em vez de pilha comprimida

- **Status:** Aceito
- **Data:** 2026-10-30
- **Origem:** usuário.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-016

## Contexto
a pilha comprimida escondia a linha DEV/TST, títulos de duas linhas invadiam essa linha, e o cartão de largura fixa era maior que a coluna em janelas estreitas. A conta de blocos também errava quando eventos somavam dias.

## Decisão
cartão com largura da coluna e sem sobreposição; `ScrollRect` por coluna com barra visível; status no topo do cartão; contagem baseada em `Card.TotalWork`, que soma os dias extras; acima de 5 dias o progresso vira número.

## Consequências
com 9 cartões, o Backlog já começa com rolagem na maioria das telas.
