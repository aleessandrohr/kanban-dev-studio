# ADR-0057: Stack e processos por porte e estações que crescem sozinhas

- **Status:** Aceito; implementado em 14/11/2026 (beta.26)
- **Data:** 2026-11-14
- **Origem:** usuário ("a estação aumente automaticamente à medida que a empresa evolui"; "ferramentas da empresa precisa de um nome melhor e um ícone clicável"; "todos os tabs tenham itens para comprar em todos os níveis"; "itens que já vêm comprados ou assinados, essenciais para uma empresa de software")
- **Substitui em parte:** [ADR-0053](ADR-0053-ferramentas-estacoes-licencas-e-ia.md) (compra de estações) e [ADR-0056](ADR-0056-ferramentas-que-otimizam-o-quadro.md) (catálogo)
- **Relacionado a:** [ADR-0055](ADR-0055-porte-da-empresa.md)

## Contexto
- **Estações:** comprar estações uma a uma era só uma etapa a mais antes de contratar. Não ensinava nada de Kanban.
- **Abas sem item novo:** a partir da média empresa, quase nenhuma aba trazia item novo. Na Big Tech, nenhuma trazia.
- **Nome e acesso:** o painel se chamava "Ferramentas da empresa" e abria só pelo servidor, sem nada que mostrasse que era clicável.
- **Itens da base:** o que toda empresa de software já tem (quadro, daily, repositório, chat) não aparecia no catálogo.

## Decisão

### Estações
- O escritório ganha uma estação a cada porte: 4 na garagem, depois 5, 6, 7 e 8. A Big Tech fica no teto da equipe, que é 8.
- As estações não se compram mais. Um save antigo com mais gente que o porte permite fica com uma mesa por pessoa.
- No RH, o candidato sem mesa livre mostra o porte que traz a próxima mesa ("MESA NOVA: PEQUENA").

### Nome e acesso
- O painel passa a se chamar **Stack e processos**. "Stack" cobre o que se assina e se compra; "processos" cobre as práticas do quadro.
- Acima do servidor fica uma placa clicável com o ícone `</>`, o nome e a contagem "N em uso · N para comprar". A contagem fica amarela quando há item liberado para comprar.

### Catálogo por porte
- Cada aba mostra os itens agrupados pelo porte que libera, com rolagem.
- Todo porte traz pelo menos um item novo em cada aba.
- Um item essencial já vem com a empresa: a compra aparece como "Já vem com a empresa" e a licença como "Já vem assinada".

| Porte | Infraestrutura | Licenças | IA | Práticas do quadro |
|---|---|---|---|---|
| Garagem | Estações (automáticas, essencial); nobreak e backup: atraso ×0,85 | Repositório e chat da equipe (essenciais; troca de cartão +10); nuvem | Sem IA; chat de IA para dúvidas: fora da especialidade 60% → 70% | Quadro Kanban e daily (essenciais); wiki |
| Micro | Copa com café: moral +20 no início | Protótipo de telas: ajustes do cliente ×0,8 | Assistente de código (plano) | Revisão por PR, Definição de Pronto, alerta de cartão parado |
| Pequena | Mesas ergonômicas, CI/CD | Testes automatizados, análise estática | Revisão de código por IA: risco extra da IA ×0,7 | Retrospectiva: moral +5 e atraso ×0,9; mentoria: XP ×1,25 |
| Média | Homologação; sala de descanso: +10 de stamina por dia sem trabalho | Ambiente de dev na nuvem: troca de cartão +15 | Agente de IA (plano) | Previsão de entrega (Monte Carlo), CFD |
| Grande | Deploy canário e feature flags: bugs ×0,85 e ajustes ×0,8 | Monitoramento | IA treinada no código da empresa: risco extra ×0,6 e troca +10 | Programação em par: segunda pessoa no cartão 50% → 70% |
| Big Tech | Escritório híbrido: moral +10 e stamina ×0,9 | Plataforma interna de engenharia: atraso ×0,6 | Squad de agentes (plano): Dev +100%, risco ×2,6 sem revisão e ×1,2 com | Kanban de portfólio: ajustes ×0,7 e atraso ×0,9 |

### Efeitos novos
Os efeitos novos em `ToolEffects` são neutros por padrão, então o modo clássico e o golden master não mudam:
- `offSkillBonus`: soma ao rendimento fora da especialidade;
- `pairBonus`: soma ao rendimento da segunda pessoa no cartão;
- `moraleStartBonus`: moral a mais no início do projeto;
- `restGainBonus`: stamina a mais por dia sem trabalho;
- `aiRiskPercent`: reduz só a parte extra do risco da IA, `1 + (m − 1) × %`;
- `xpPercent`: muda o XP ganho no fim do projeto.

## Consequências
- Toda subida de porte traz algo novo em cada aba, então vale evoluir até a Big Tech. Os itens caros do topo também ajudam a gastar o caixa que se acumula nas campanhas longas.
- Os itens essenciais mostram que quadro, daily, repositório e comunicação são a base, e que o resto se constrói sobre ela.
- O chat da equipe custa R$ 2 por pessoa por dia desde o início. Pode ser cancelado.
- O simulador `tools` mede cada item. O robô não usa IA, não troca de cartão, quase não trabalha em par e não descansa, então os itens ligados a isso aparecem sem ganho ali. O ganho deles só aparece quando uma pessoa joga.
