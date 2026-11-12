# ADR-0037: IA no desenvolvimento

- **Status:** Aceito; implementado na Fase 10 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 8: habilitar IA para os devs e mostrar como isso escala ou gera problemas conforme é aplicada)
- **Relacionado a:** [ADR-0032](ADR-0032-senioridade.md), [ADR-0035](ADR-0035-salario-e-custo-do-dia.md), Fase 10

## Decisão
- A empresa compra **licença de IA** (custo por pessoa por dia). Na daily, o jogador liga ou desliga a IA para cada pessoa.
- **Efeito na saída:** ×1,4 em Desenvolvimento; ×1,2 em Testes.
- **Efeito na qualidade** depende de como a IA é aplicada:
  | Situação | Chance de bug na entrega |
  |---|---|
  | Sem revisão (quadro sem Code Review) | ×1,8 |
  | Com coluna Code Review no quadro | ×1,1 |
  | Júnior com IA, sem par sênior | ×1,5 extra |
  | Sênior com IA | sem aumento extra |
- Projetos finais oferecem a **política** "IA só com revisão" (coluna Code Review obrigatória) como escolha do jogador.
- A tela de resultado separa os bugs vindos de cartões feitos com IA.
- **Implementação (Fase 10):** `TeamDef` com licença de R$ 40 por pessoa por dia; a IA é ligada na daily e fica ligada até desligar. Saída ×1,4 nas colunas de Desenvolvimento (inclui Code Review) e ×1,2 nas de Testes (inclui Deploy). Risco: ×1,8 sem Code Review, ×1,1 com, ×1,5 a mais para júnior sem sênior no cartão; `Card.AiTouched` e `GameState.AiBugs` separam os bugs vindos de IA na tela final. A política "IA só com revisão" aparece como escolha no mural: depois de 2 contratos a empresa ganha licenças, a proposta segura continua sem Code Review e as outras trazem o Portal do aluno (P5, com Code Review) e, depois de 4, o App de matrícula (P6, Code Review e Deploy). Na Partida rápida com equipe a IA também fica disponível, sem revisão.

## Conceito de Kanban
Qualidade embutida e definição de pronto: acelerar uma etapa sem reforçar a verificação só empurra o problema para depois (retrabalho no topo do Backlog).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Ganho com risco que depende da política (escolhida) | Ensina uso responsável, não "IA boa" ou "IA ruim" | Mais regras para explicar (o mentor apresenta no P6) |
| IA só acelera | Simples | Lição errada |
| IA como evento aleatório | Simples | Sem decisão do jogador |

## Consequências
- **Testes:** multiplicadores por coluna; tabela de risco por situação; custo da licença no dia; contagem de bugs vindos de IA.
- **Ações:** texto do mentor no projeto P6; linha no paper sobre o tema.
