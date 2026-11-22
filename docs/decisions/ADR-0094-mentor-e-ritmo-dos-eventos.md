# ADR-0094 — Dependências no primeiro contato e ritmo dos eventos

- **Status:** Aceito na beta.65
- **Data:** 2026-11-22
- **Origem:** Pedido do usuário. Intervalo mínimo e alternância escolhidos na implementação.
- **Relacionado a:** [ADR-0049](ADR-0049-fluxo-dev-qa-cliente-e-tech-lead.md), [ADR-0072](ADR-0072-mentor-na-campanha.md) e [ADR-0090](ADR-0090-mercado-prazos-e-cansaco.md).

## Contexto

O tour consultava o tipo de contrato e por isso ignorava dependências já visíveis no sistema acadêmico. Téo orienta a esperar o pré-requisito chegar a Pronto e puxar outro cartão assim que o jogador entra em um quadro com dependência pendente visível. O tópico mantém seu registro por empresa, incluindo quando a pessoa pula a fala.

## Decisão

O jogador pediu espaço para absorver cada situação. A implementação reserva uma semana completa sem outra decisão depois de um evento da campanha semanal. Um evento na semana 2 permite outro a partir da 4. Eventos programados continuam aguardando uma semana e um alvo válidos. A revisão do cliente compartilha o intervalo. Durante esse tempo, uma entrega elegível segue o aceite normal. O diário reaplica o intervalo ao reconstruir a partida.

Quando há mais de um evento programado elegível, a ordem de prioridade alterna com o avanço dos contratos. Cada situação programada aparece uma vez por contrato. A negociação de prazo continua vinculada ao encerramento contratual e contratempos operacionais continuam no relatório da semana.

## Conceito de Kanban

Gerenciar impedimentos e aplicar o retorno dos ciclos de feedback ao próximo turno. Os testes cobrem a primeira dependência acadêmica, a retomada pelo diário e o intervalo compartilhado com o aceite do cliente.
