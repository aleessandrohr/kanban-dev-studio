# ADR-0021: Campanha de projetos em vez de partida única

- **Status:** Aceito; implementado na Fase 8 (12/11/2026)
- **Data:** 2026-11-12
- **Origem:** usuário (ideias 7 e 13; opção C da análise)
- **Relacionado a:** [plano da reformulação](../plans/reformulacao.md), Fase 8

## Contexto
Hoje uma partida é um projeto só, sem nada que passe para a próxima. As ideias pediam níveis que escalam (7) e uma empresa que cresce com o lucro (13). Níveis fixos ensinam bem, mas são lineares; economia aberta diverte, mas tira o Kanban do centro.

## Decisão
A empresa faz projetos em sequência dentro de uma campanha salva. Uma partida é um projeto ("mapa": cliente, escopo, colunas e riscos próprios). Entre projetos há a tela do escritório (resultado, mural, contratação, banco, ranking). Estrelas continuam por projeto e alimentam a reputação.
- **Implementação (Fase 8):** campanha salva no escritório (`Company`, `CompanyStore`): projetos em sequência, reputação acumulada, equipe própria que passa de um projeto para o outro. Por enquanto os três escopos usam o conteúdo do sistema acadêmico; projetos com conceito novo (P2–P6) entram na Fase 10.

## Conceito de Kanban
Melhoria contínua entre ciclos; cada projeto apresenta um conceito novo (fluxo → WIP e gargalo → definição de pronto → classes de serviço → coluna nova → IA).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Campanha de projetos (escolhida) | Curva didática com escolha do jogador | Exige save entre sessões |
| Níveis fixos (ideia 7) | Simples, controle total da curva | Linear, sem decisão entre fases |
| Empresa aberta (ideia 13) | Liberdade e crescimento | Balanceamento difícil, Kanban em segundo plano |

## Consequências
- **Positivas:** progressão com sentido; o conteúdo atual vira o projeto 1 e o do Pesadelo alimenta os finais.
- **Negativas e custos:** precisa de save (ADR-0029 depende da Fase 5), tela do escritório e conteúdo de vários projetos.
- **Testes:** transição projeto → escritório → projeto; reputação acumulada; projeto 1 igual à fase atual (golden master).
