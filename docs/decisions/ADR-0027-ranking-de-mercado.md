# ADR-0027: Ranking de mercado

- **Status:** Aceito; implementado na Fase 8 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (preferiu ranking à carteira de clientes)
- **Relacionado a:** [ADR-0021](ADR-0021-campanha-de-projetos.md)

## Decisão
A empresa do jogador aparece numa lista com concorrentes fictícios, ordenada por reputação. Os concorrentes evoluem um pouco a cada projeto. Chegar ao topo é a meta visível da campanha. Nomes inventados, sem marcas reais.
- **Implementação (Fase 8):** 5 concorrentes fictícios (`Ranking.Start`), que ganham de 1 a 5 de reputação por contrato, sem sorteio. Quadro do ranking na parede do escritório; empate favorece o jogador.

## Conceito de Kanban
Indireto: reputação vem de entregas no prazo e com qualidade.

## Consequências
- **Testes:** ordenação; evolução dos concorrentes com semente fixa.
