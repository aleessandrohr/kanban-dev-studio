# ADR-0035: Salário e custo do dia

- **Status:** Aceito; custo do dia, lucro e custo previsto implementados na Fase 7 (12/11/2026); contratação e demissão ficam para a Fase 8
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 11: salários, custo do projeto e lucro esperado)
- **Relacionado a:** [ADR-0032](ADR-0032-senioridade.md), [ADR-0024](ADR-0024-contrato-com-sinal.md), Fase 7

## Decisão
- Com equipe, o custo do dia passa a ser **soma dos salários + custo fixo do escritório + licenças de IA + juros**. Sem equipe (modo clássico), continua o `dailyCost` atual.
- **Lucro do projeto** = pagamento recebido − custo acumulado do projeto. A tela de resultado mostra receita, custo e lucro.
- A proposta no mural mostra o **custo estimado** (salários × prazo) ao lado do preço.
- Contratar tem custo de entrada (um salário semanal); demitir paga uma multa.
- **Implementação (Fase 7):** salários por dia de R$ 80 (júnior), R$ 100 (pleno) e R$ 140 (sênior), revisando o ADR-0032: a equipe inicial soma R$ 500, o mesmo custo do dia do modo clássico, e o orçamento das dificuldades continua valendo. No escritório, a verba do quadro é o caixa da empresa (caixa inicial R$ 10.000, mais o sinal): os salários saem da empresa e o caixa final é o que sobrou mais o acerto. Propostas a R$ 10.000, 15.000 e 22.000; lucro médio previsto de R$ 2.875 (segura) e R$ 5.194 (no tamanho); falhar a ambiciosa dá R$ 1.211.

## Conceito de Kanban
Custo do atraso e do WIP parado: cada dia que um cartão espera custa salário sem entregar valor.

## Consequências
- **Positivas:** orçamento ganha realismo e liga dinheiro a fluxo.
- **Testes:** custo do dia = soma correta; lucro do projeto; custo estimado da proposta; contratação e demissão.
