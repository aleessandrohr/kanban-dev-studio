# Uso de IA — prompts e papel de cada ferramenta

> Registro histórico da Fase 1 (P2/T3), migrado da pasta da faculdade em 12/11/2026. Nomes antigos: `DECISIONS.md` e KF-NNN = [decisions/](../decisions/README.md) ADR-(NNN+1); `REQUISITOS.md` = [product/requisitos](../product/requisitos.md); `PUBLICAR.md` = [operations/build-and-deployment](../operations/build-and-deployment.md).

Registro para a seção "Arquitetura e processo" do paper. Resume os pedidos feitos à IA (Claude Code, modelo Claude Opus) e o que foi aceito, sem copiar transcrições.

## 1. Planejamento (27/10/2026)
**Pedido do usuário (resumo):** elaborar um plano para a P2/T3: jogo Unity que ensine Kanban, Scrum visual com 3 Kanbans, paper SBC no estilo do GameES, validação Q1–Q8 com revalidação, entrega na sexta 30/10, equipe de 3 pessoas.
**Respostas do usuário usadas como requisitos:** Q1 quadro e colunas; Q2 pontos e estrelas; Q3 aprender errando; Q4 jogar de novo; Q5 métricas Kanban; Q6 resultado por conceito; Q7 botão de dica; Q8 tarefas de software reais.
**Resultado:** plano aprovado pelo usuário (`C:\Users\topri\.claude\plans\vamos-elaborar-um-plano-stateless-lagoon.md`).

## 2. Implementação (28/10/2026)
**Pedido (resumo, delegado por outra sessão da IA a partir do pedido do usuário):**
> Executar o plano aprovado e entregar o Kanban Factory (Fase 1 jogável) no projeto Unity, com `PhaseConfig`, `Board`/`Column`/`Card` em C# puro, `RuleEngine`, `GameState`, `FeedbackLog` com JSON, UI em UGUI ligada por eventos, 8 a 10 cartões de software, 20 dias, WIP em Desenvolvimento e Testes, 2 ou 3 eventos de decisão, dica contada, HUD com métricas, tela final com estrelas e resultado por conceito, testes EditMode, build Windows paisagem. UI sem "cara de IA". Documentação da atividade, formulário Q1–Q8 e esqueleto do paper. Não inventar resultados de validação.

**O que a IA fez:** ver `CHANGELOG.md` e `STATUS.md` desta pasta. Escolhas técnicas da IA estão marcadas como "IA" em `DECISIONS.md`.

**Skills consultadas:** `puzzle` (modelo do tabuleiro como fonte da verdade, validar antes de aplicar, travar a entrada durante a resolução: aplicado no `GameState` e no bloqueio do quadro durante eventos), `prototype-fast` (escopo cortado em efeitos antes da validação), `tools-unity-object-pooling` e `tools-unity-primetween` (avaliadas e não aplicadas, ver KF-004 e KF-005).

**Bases reaproveitadas sem alteração:** `C:\Users\topri\Documents\Codex\unity\GAME_STANDARD.md` (§4 estrutura e arquitetura, §5.2 checklist de juice, §11–12 templates de One-Pager e CLAUDE.md, §14.5 tabela de licenças) e `C:\Users\topri\Documents\Unity\MANUAL_CRIACAO_JOGOS.md` (núcleo com asmdef e testes, bootstrap por código, serviços atrás de interface). Partes de mobile comercial (Android, retrato, anúncios, IAP, gates de CPI) foram descartadas.

## 3. Como a equipe deve citar o uso de IA no paper
- A IA gerou o código inicial, os testes e os rascunhos de documentação a partir de requisitos definidos pela equipe.
- A equipe revisou, jogou o build e decidiu os ajustes. [PREENCHER: o que a equipe mudou depois da revisão.]
- A validação foi feita com pessoas reais; a IA não produziu nenhum dado de resultado.

## Prompts seguintes
Acrescente aqui cada novo pedido relevante (data, objetivo, o que foi aceito ou descartado).
