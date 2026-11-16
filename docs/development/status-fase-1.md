# Status — Kanban Factory (P2/T3)

> Registro histórico da Fase 1 (P2/T3), migrado da pasta da faculdade em 12/11/2026. Nomes antigos: `DECISIONS.md` e KF-NNN = [decisions/](../decisions/README.md) ADR-(NNN+1); `REQUISITOS.md` = [product/requisitos](../product/requisitos.md); `PUBLICAR.md` = [operations/build-and-deployment](../operations/build-and-deployment.md).

Atualizado em 2026-10-30. Entrega: 30/10/2026.

## Pronto
- **Jogo, Fase 1 "Sistema Acadêmico"**, com começo (briefing), meio (20 dias, 9 cartões + 1 urgente, WIP 3/2, 3 eventos) e fim (entregue, prazo ou orçamento). Projeto: `C:\Users\topri\Documents\Unity\Kanban` (Unity 6000.6.5f1).
- **Recompensas por organização** (29/10, KF-013): ritmo de acertos seguidos, bônus de dia organizado e 6 medalhas na tela final; estrelas em 1.900 e 2.900 (a 3ª só entregando tudo).
- **Dificuldades** (30/10, KF-014): Fácil (26 dias, R$ 17.000), Normal (20 dias, R$ 13.000) e Difícil (14 dias, R$ 8.500), escolhidas no menu.
- **Atraso de etapa e bug após a entrega** (30/10, KF-018): chances por dificuldade, visíveis no menu e no briefing.
- **Modo Pesadelo** (30/10, KF-015, KF-018): 22 dias, R$ 16.000, 12 eventos, contratempos diários e cartões críticos; 3 estrelas raras, mas possíveis. **Cartões responsivos e colunas com rolagem** (KF-016).
- **Build WebGL (alvo principal)**: `Kanban\Builds\WebGL\` e `../outputs/KanbanFactory-WebGL.zip` (pronto para o itch.io). Testado no navegador: menu → quadro → resultado, arrasto válido e inválido, `?autoplay` (10/10, 5/6 medalhas, 3 estrelas) e download do JSON (`session-v5`).
- **Build Windows x64 (alternativa offline)**: `../outputs/KanbanFactory-Windows-x64.zip`.
- **Testes**: 66 EditMode (regras, estado, registro, recompensas, dificuldades, Pesadelo).
- **Git local** do projeto Unity: `effdd8a` (template), `b7dc4ad` (núcleo, UI, testes, docs), `1ce0135` (cenas, asset, configurações), `613034c` (WebGL). Identificadores depois de 2026-11-15, quando o autor dos commits foi reescrito para o nome do desenvolvedor.
- **Documentos**: `REQUISITOS.md` (Q1–Q8 → RF), `DECISIONS.md` (KF-001 a KF-012), `PROMPTS.md`, `formulario-validacao.md` (Likert, Q7 adaptada), `PUBLICAR.md`.
- **Scrum**: `../scrum/sprint.html` (diagrama da sprint) e `../scrum/kanbans.html` (3 Kanbans com raias front-end, back-end e documentação; o 3º está marcado PREVISTO).
- **Paper**: esqueleto SBC em `../paper/main.tex` com `referencias.bib`; marcadores `[PREENCHER]` onde entram os dados reais.

## Pendente (depende da equipe)
1. **Publicar o build WebGL novo** em https://aleessandrohr.github.io/kanban-unity/, trocando todo o conteúdo do site pelo novo zip (KF-017, `PUBLICAR.md`), e pôr o link no formulário.
2. **Validação com pessoas reais** (29/10): cada participante joga até o fim, responde o formulário e envia o JSON baixado. Nenhum dado foi coletado; nenhum resultado foi inventado.
3. **Ajustes a partir da validação** e registro em `DECISIONS.md` (ex.: limiares de estrela e valores dos bônus em KF-008/KF-013).
4. **Revalidação** (30/10) com o mesmo formulário, rodada "Revalidação".
5. **Paper**: preencher n, médias, medianas e gráficos das duas rodadas, nomes da equipe e compilar no Overleaf (não há LaTeX instalado nesta máquina).
6. **Kanban 3 e daily 3** em `kanbans.html`: atualizar com o que acontecer de fato em 29–30/10.

## Riscos conhecidos
- O arrasto no navegador foi verificado com eventos sintéticos; falta alguém jogar com mouse real antes da validação.
- Não testado em Firefox, Safari ou celular (a página avisa que o jogo foi feito para tela grande).
- Se o Editor da Unity sobrescrever `ProjectSettings` ao abrir/fechar, rodar **Kanban Factory → Configurar projeto** (KF-012).

## Próxima ação
Alguém da equipe abre `Kanban\Tools\serve-webgl.ps1` (ou o link publicado), joga uma partida inteira com mouse e, se estiver tudo certo, publica o build e divulga o formulário.