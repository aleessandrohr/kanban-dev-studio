# ADR-0035: Salário e custo do dia

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 11: salários, custo do projeto e lucro esperado)
- **Relacionado a:** [ADR-0032](ADR-0032-senioridade.md), [ADR-0024](ADR-0024-contrato-com-sinal.md), Fase 7

## Decisão
- Com equipe, o custo do dia passa a ser **soma dos salários + custo fixo do escritório + licenças de IA + juros**. Sem equipe (modo clássico), continua o `dailyCost` atual.
- **Lucro do projeto** = pagamento recebido − custo acumulado do projeto. A tela de resultado mostra receita, custo e lucro.
- A proposta no mural mostra o **custo estimado** (salários × prazo) ao lado do preço.
- Contratar tem custo de entrada (um salário semanal); demitir paga uma multa.

## Conceito de Kanban
Custo do atraso e do WIP parado: cada dia que um cartão espera custa salário sem entregar valor.

## Consequências
- **Positivas:** orçamento ganha realismo e liga dinheiro a fluxo.
- **Testes:** custo do dia = soma correta; lucro do projeto; custo estimado da proposta; contratação e demissão.
