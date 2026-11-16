# Kanban Dev Studio

*Até a beta.13 o jogo se chamava Kanban Factory ([ADR-0046](../decisions/ADR-0046-nome-kanban-dev-studio.md)).*

**Gancho em 1 frase:** você comanda o quadro de produção de um sistema acadêmico real e aprende Kanban errando, com a regra violada explicada na hora.
**Cena de 5 segundos:** o jogador arrasta "Matrícula em disciplinas" direto do Backlog para Desenvolvimento; o cartão volta tremendo, a coluna pisca em vermelho e aparece "ERRO · FLUXO PUXADO · ETAPA PULADA".
**Gênero:** jogo sério (serious game) de gestão/puzzle por turnos (dias), para estudantes de Engenharia de Software.
**Diferencial:** cartões com tarefas reais de software (Login, Matrícula, Relatórios, Cadastro, Estoque), métricas Kanban de verdade no HUD (WIP, tempo de ciclo, vazão) e resultado por conceito no fim.
**Referência acadêmica:** GameES (SBIE 2013), questionário de validação Q1–Q8.
**Estilo de arte:** flat, "quadro de produção / chão de fábrica". Paleta: grafite `#1D2025`, painel `#272B31`, papel `#ECE4D2`, amarelo de segurança `#F2B705`, verde `#5FA777`, vermelho `#E0533D`, aço `#4A7FA8`.
**Tipografia:** Big Shoulders (títulos e botões), Work Sans (texto), IBM Plex Mono (números e rótulos). Todas SIL OFL 1.1.
**Core loop:** ler o quadro → puxar cartões uma coluna por vez, respeitando o WIP → encerrar o dia (a equipe trabalha) → decidir eventos → ver o retorno (acerto/erro + conceito) → entregar.
**Estrutura da Fase 1:** início (briefing), meio (20 dias, 9 cartões + 1 urgente, WIP 3 em Desenvolvimento e 2 em Testes, 3 eventos), fim (tudo entregue, prazo encerrado ou orçamento esgotado).
**Dificuldade:** Fácil (26 dias, R$ 17.000), Normal (20 dias, R$ 13.000) Difícil (14 dias, R$ 8.500) ou Pesadelo (22 dias, R$ 16.000, com eventos obrigatórios, contratempos diários e cartões críticos), escolhida no menu. A chance de uma etapa atrasar e de uma entrega gerar bug sobe com a dificuldade.
**Meta-camada:** pontuação, ritmo (acertos seguidos), bônus de dia organizado, 6 medalhas de organização, 1 a 3 estrelas e "Jogar de novo" para conquistar as medalhas que faltaram. Fases futuras entram como novos `PhaseConfig`.
**Monetização:** nenhuma (trabalho acadêmico).
**Plataforma:** navegador (WebGL), paisagem, referência 1920x1080; Windows 64 bits como alternativa offline.
**Versão Unity:** 6000.6.9f1.
**Métrica de sucesso:** médias Likert das perguntas Q1–Q8 na validação e na revalidação (ver formulário da atividade). Não há metas de mercado.
**Riscos:** prazo de 4 dias; poucos respondentes; o questionário mede percepção, não aprendizagem.
**Prazo:** build jogável em 29/10/2026; entrega em 30/10/2026.

## Mapeamento Q1–Q8 → o que o jogador vê
| Q | Requisito | Onde aparece |
|---|---|---|
| Q1 | Quadro com colunas e erros de coluna errada, etapa pulada e WIP estourado | Arrasto no quadro, `RuleEngine` |
| Q2 | Pontos, ritmo, medalhas e 1–3 estrelas | HUD (pontuação e ritmo), barra inferior (dia organizado) e tela final (medalhas) |
| Q3 | Aprender errando, com explicação | Barra inferior: carimbo ERRO + conceito + explicação |
| Q4 | "Jogar de novo" | Tela final |
| Q5 | Métricas Kanban | Faixa de métricas: concluídos, WIP, tempo de ciclo, vazão |
| Q6 | Resultado por conceito | Tela final, 5 conceitos com barra e veredito |
| Q7 | Dica com contagem | Botão DICA no topo; contagem no botão e na tela final |
| Q8 | Tarefas de software reais | Cartões KF-01 a KF-10 |
