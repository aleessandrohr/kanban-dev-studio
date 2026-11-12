# ADR-0043: Escritório como hub da campanha, antes da Fase 7

- **Status:** Aceito; implementado na Fase 6.5 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário ("ter aquele hub da operação e ainda tendo o foco nas tarefas e no kanban, mas sendo bem gerencial e uma perspectiva de jogo 2D mesmo com o mundo")
- **Relacionado a:** [ADR-0039](ADR-0039-escritorio.md) (revisado), [ADR-0021](ADR-0021-campanha-de-projetos.md), [ADR-0023](ADR-0023-mural-de-propostas.md), [ADR-0024](ADR-0024-contrato-com-sinal.md), Fases 6.5, 7, 8 e 11

## Contexto
O ADR-0039 deixava o escritório como painéis na Fase 8 e a visão 2D só na Fase 11. Assim stamina, moral, salário e daily (Fase 7) nasceriam em telas que depois seriam refeitas, e o jogo só teria "mundo" no fim do plano.

## Decisão
- O jogo passa a ter duas camadas ligadas pelas mesmas pessoas:
  - **Hub (escritório 2D):** visão gerencial da empresa. Cada objeto do cenário é uma decisão (mural de propostas, quadro do último contrato; depois banco, contratação, ranking e sala da daily).
  - **Operação (quadro Kanban):** o projeto aceito é jogado no quadro com equipe, como no modo com equipe. É onde está o aprendizado de Kanban.
- **Fase 6.5 (escritório mínimo jogável):** cena `03_Office` com as 5 pessoas nas mesas, caixa da empresa, mural com 3 propostas (segura, no tamanho, ambiciosa), previsão por simulação da própria equipe e contrato com sinal e multa (ADR-0024). Ao fim do projeto, o acerto do contrato volta para o escritório.
- Regras do contrato nesta fase: sinal de 30% ao aceitar; no fim, recebe o valor proporcional aos cartões entregues, menos o sinal; se não entregou tudo, paga também multa de 30% do valor. Com esse valor, falhar a ambiciosa (≈70% entregue na simulação: R$ 12.600 − R$ 5.400) rende menos que cumprir a segura (R$ 8.000), e a proposta no tamanho é a melhor escolha esperada.
- A verba de cada projeto continua sendo a do quadro (paga pelo cliente). Salários e custos saindo do caixa da empresa entram na Fase 7; banco, falência, ranking e contratação na Fase 8.
- Por enquanto as 3 propostas usam o conteúdo da fase 1 com Fácil, Normal e Difícil; a Fase 8 troca por projetos de escopo diferente (ADR-0022).
- A arte final do escritório (mais objetos, pessoas andando, estados de stamina e IA) continua na Fase 11. O modo clássico não muda.

## Conceito de Kanban
Compromisso de entrega e capacidade: a previsão mostra quanto o fluxo da equipe comporta antes de aceitar; aceitar acima disso custa multa. No escritório o jogador vê as pessoas; no quadro, o fluxo.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Escritório mínimo antes da Fase 7 (escolhida) | Fase 7 e 8 já nascem no mundo; o jogo ganha cara de gestão cedo | Arte provisória até a Fase 11 |
| Manter o ADR-0039 (painéis na 8, mundo na 11) | Menos trabalho agora | Telas refeitas depois; o "mundo" só no fim |
| Escritório completo agora | Visual final cedo | Atrasa as regras; arte cara antes de validar |

## Consequências
- **Positivas:** loop completo escritório → projeto → acerto → escritório desde já; as próximas fases só acrescentam objetos e números ao hub.
- **Negativas e custos:** as propostas ainda repetem o mesmo projeto; a previsão roda 5 partidas simuladas por proposta ao abrir o mural.
- **Testes:** sinal ao aceitar; pagamento proporcional; multa ao não concluir; não aceita com contrato ativo; save e leitura da empresa; previsão determinística; PlayMode de fumaça do escritório.
