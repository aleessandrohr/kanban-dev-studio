# Kanban Factory — fases, features e método de aprendizado

> Registro histórico da Fase 1 (P2/T3), migrado da pasta da faculdade em 12/11/2026. Nomes antigos: `DECISIONS.md` e KF-NNN = [decisions/](../decisions/README.md) ADR-(NNN+1); `REQUISITOS.md` = [product/requisitos](../product/requisitos.md); `PUBLICAR.md` = [operations/build-and-deployment](../operations/build-and-deployment.md).

Base para refazer o pitch. Todos os números saem do código (`Phase1Content.cs`, `NightmareContent.cs`, `Definitions.cs`, `GameState.cs`, `Rewards.cs`, `HintAdvisor.cs`, `RuleEngine.cs`). Nada aqui é resultado de validação com alunos: esses dados continuam `[PREENCHER]`.

## 1. O caminho do jogador (fases do aplicativo)

| # | Tela / momento | O que acontece | O que ensina |
|---|---|---|---|
| 1 | **Menu** | Escolhe a dificuldade (Fácil, Normal, Difícil, Pesadelo). Cada opção mostra prazo, orçamento e risco. A equipe aparece em pixel art: 3 no Desenvolvimento, 2 nos Testes. | Antes de jogar, o aluno vê que capacidade é gente: 5 pessoas = 5 vagas. |
| 2 | **Briefing** | Projeto "Sistema Acadêmico": objetivo, regras curtas, prazo, orçamento, linha de RISCO da dificuldade. | Contexto de software real (Q8). |
| 3 | **Quadro (jogo)** | 5 colunas: Backlog → A Fazer → Desenvolvimento (WIP 3) → Testes (WIP 2) → Pronto. O aluno arrasta cartões; cada movimento é validado na hora. | Fluxo, puxar trabalho, limite de WIP, definição de pronto. |
| 4 | **Encerrar o dia** | A equipe trabalha 1 dia em cada cartão das colunas de trabalho. Paga R$ 500 por dia. Sorteia atrasos, bugs e contratempos. | Tempo e custo são consequência das decisões no quadro. |
| 5 | **Eventos de decisão** | Em dias fixos aparece um dilema com 2–3 opções (acerto, parcial, erro). Cada opção explica o porquê. | Impedimentos, pressão sobre o WIP, priorização. |
| 6 | **Resultado** | Estrelas (1–3), pontuação, motivo do fim, métricas (lead time, ciclo, erros, dicas, atrasos, bugs), acertos por conceito, 6 medalhas (as não ganhas mostram o critério). Botões Jogar de novo e Exportar JSON. | Reflexão: onde errei e o que mudar na próxima tentativa (Q4, Q6). |

O jogo termina de três jeitos: tudo entregue, prazo estourado ou orçamento zerado.

## 2. Dificuldade: o que muda de verdade

| | Fácil | Normal | Difícil | Pesadelo |
|---|---|---|---|---|
| Dias de prazo | 26 | 20 | 14 | 22 |
| Orçamento inicial | R$ 17.000 | R$ 13.000 | R$ 8.500 | R$ 16.000 |
| Dias que o orçamento paga (R$ 500/dia) | 34 | 26 | 17 | 32, mas os contratempos e eventos consomem bem mais |
| Chance de atraso (cartão não termina no último dia da etapa) | 10% | 20% | 25% | 35% |
| Chance de a entrega gerar um bug novo | 10% | 20% | 25% | 40% |
| Máximo de bugs novos | 1 | 2 | 3 | 4 |
| Eventos de decisão | 3 | 3 | 3 | 3 + 9 do Pesadelo (4 obrigatórios) |
| Contratempos diários | — | — | — | 2 sorteios de 35% por dia |
| Metas de estrela (2 / 3) | 1.900 / 2.900 | 1.900 / 2.900 | 1.900 / 2.900 | 2.600 / 3.800 |

**Como cada eixo muda a dinâmica:**
- **Dias:** com menos dias cabe menos folga para errar. No Difícil o aluno precisa manter as duas colunas de trabalho cheias desde cedo.
- **Orçamento:** cada dia custa R$ 500 e cada movimento errado custa R$ 200. Eventos mal resolvidos custam de R$ 300 a R$ 2.500. Orçamento zerado encerra o jogo com no máximo 1 estrela.
- **Atraso:** no último dia de uma etapa o cartão pode não terminar ("ATRASOU · FALTA 1D"). Mostra que estimativa não é promessa.
- **Bug na entrega:** o cartão entregue pode gerar "BG-nn Bug em …" no topo do Backlog, um retrabalho que não dá pontos de entrega. Conserto de defeito não gera outro bug, para o quadro sempre poder fechar.
- **Pesadelo:** requisito muda, desenvolvedor sai de férias (o WIP pode cair para 2), homologação cai, hotfix crítico com prazo (bloqueia a entrada de outros cartões), auditoria, demo surpresa, fornecedor atrasa a API e pedido fora do escopo. Os eventos obrigatórios não têm saída boa: o aluno escolhe o menor dano.

Balanceamento por simulação: o jogador automático jogou 4.000 partidas. Taxa de 3 estrelas, sem erros, com 2 erros e com 5 erros: Fácil 100 / 98,6 / 89,2%, Normal 100 / 94,4 / 75,9%, Difícil 53,2 / 50,2 / 39,8%, Pesadelo 1,5 / 1,0 / 0,6% (DECISIONS KF-018).

## 3. Limite de WIP e a equipe (a "cara de jogo")

- **Cada vaga de WIP é uma pessoa:** ANA, BETO e CAIO no Desenvolvimento; DUDA e ELI nos Testes. A faixa zebrada marca o limite.
- **O boneco sempre mostra um estado real do quadro:**
  - **Trabalhando:** com o ID do cartão.
  - **LIVRE:** a vaga está ociosa e o jogador está desperdiçando capacidade.
  - **PRONTO:** o cartão terminou a etapa e espera ser puxado.
  - **TRAVOU:** o cartão atrasou.
  - **FALTOU / SEM AMBIENTE:** a coluna parou por um contratempo.
  - **FÉRIAS:** o WIP foi reduzido no Pesadelo.
- **Cartão e pessoa se ligam:** o cartão mostra o rosto de quem está nele e mantém a mesma pessoa enquanto está na coluna.
- **Mensagem do WIP:** não dá para colocar um 4º cartão porque não existe uma 4ª pessoa. O movimento é bloqueado com a explicação "pare de começar, comece a terminar". O evento do dia 7 (o gerente quer mais tarefas) testa isso, e aceitar dá +1 dia em cada cartão (troca de contexto).

## 4. Organização vira pontos e estrelas

| Ação | Pontos |
|---|---|
| Movimento válido | +10 |
| Ritmo: a cada 3 acertos seguidos, sobe 1 nível (máximo 2) | +5 por nível, por movimento |
| Cartão entregue | +100 |
| Entregue dentro da meta de ciclo (5 dias) | +50 |
| Dia organizado (sem erro, equipe trabalhando, nenhum cartão pronto esquecido) | +20 |
| Crítico entregue no prazo / perdido | +100 / −200 e −R$ 1.500 |
| Movimento errado | −25 e −R$ 200, e o ritmo zera |
| Evento | Acerto +60 a +80; parcial de −40 a +20; erro de −40 a −80 |
| Fim com tudo entregue | +15 por dia sobrando antes do dia 20 |

**Medalhas,** que só valem para quem entrega tudo:
- **Fluxo limpo** (+150)
- **Ciclo na meta** (+100)
- **Decisões certas** (+100)
- **Ritmo de ouro,** 12 acertos seguidos (+75)
- **Quadro organizado,** 4 de cada 5 dias (+100)
- **Entrega antecipada,** tudo entregue até o dia 12 (+100)

**Estrelas:**
- 1 estrela é garantida.
- A 2ª exige 1.900 pontos.
- A 3ª exige 2.900 pontos e tudo entregue.
- Com o orçamento esgotado, fica no máximo 1 estrela.

Resumo para o pitch: quem organiza melhor o quadro ganha mais, e o placar recompensa a prática certa, não só terminar.

## 5. Feedback a cada ação e dicas

- **Cada movimento** recebe resposta imediata: um aviso verde ou vermelho com título, explicação e conceito ligado, além de um som sintetizado.
  - **Erros possíveis:**
    - Coluna errada (voltou)
    - Etapa pulada
    - Ainda não está pronto
    - Limite de WIP estourado
    - Prioridade ignorada (o crítico na fila vem primeiro)
  - **Acertos** dizem o que foi certo, por exemplo "Dentro do limite: Desenvolvimento agora tem 2/3".
- **Fim do dia:** relatório com o que avançou, o que terminou, atrasos, contratempos e se o dia foi organizado. Os bonecos reagem.
- **Eventos:** cada opção mostra a consequência e o porquê ("Acerto. O impedimento fica visível…").
- **Dica:** um botão disponível a qualquer momento. O `HintAdvisor` lê o quadro e sugere o próximo passo útil, nesta ordem:
  1. Evento pendente → explica o conceito do evento.
  2. Crítico na fila → puxar ele primeiro.
  3. Cartão terminado → puxar para a próxima coluna (da direita para a esquerda).
  4. Vaga no WIP → puxar da fila.
  5. Fila de A Fazer curta → abastecer a partir do Backlog.
  6. Nada a mover → encerrar o dia.

  A dica não tira pontos, mas é contada e aparece no resultado e no JSON (Q7).

## 6. Método de aprendizado

1. **Aprender fazendo:** o aluno opera um quadro Kanban de verdade com tarefas de software reais (login, matrícula, histórico em PDF, bug de arredondamento de nota).
2. **Aprender errando com explicação:** o erro não bloqueia o jogo. Ele custa pouco e ensina a regra quebrada na hora (Q3).
3. **Consequência visível:** WIP alto vira troca de contexto, esconder impedimento vira multa, cartão esquecido tira o dia organizado. Causa e efeito aparecem no quadro e nos bonecos.
4. **Dificuldade progressiva e incerteza real:** atraso, bug pós-entrega e contratempos simulam a vida real. O Pesadelo ensina a escolher o menor dano.
5. **Reflexão no final:** acertos por conceito (Fluxo, Limite de WIP, Definição de pronto, Impedimentos, Priorização), métricas Kanban e medalhas bloqueadas com o critério guiam a próxima tentativa (Q4, Q5, Q6).
6. **Dados para avaliar:** cada partida gera um JSON (`session-v5`) que, junto com o formulário Q1–Q8 (Likert 1–5), alimenta a validação e a revalidação. `[PREENCHER com os dados reais]`.

## 7. Proposta de roteiro do pitch (6 min)

| Tempo | Bloco | Conteúdo |
|---|---|---|
| 0:00–0:30 | Problema | Kanban é ensinado na teoria; o aluno não sente WIP, fluxo e gargalo. |
| 0:30–1:00 | Solução | Kanban Factory: o aluno gerencia um projeto de software real num quadro com equipe. |
| 1:00–1:50 | Fases do jogo | Menu → briefing → quadro → encerrar o dia → eventos → resultado (seção 1). |
| 1:50–2:40 | Dificuldade | Tabela da seção 2: dias, orçamento, atraso, bug, Pesadelo. |
| 2:40–3:30 | WIP e equipe | Vaga = pessoa, estados dos bonecos, evento do gerente (seção 3). |
| 3:30–4:10 | Pontos e estrelas | Organização gera pontos, medalhas e estrelas (seção 4). |
| 4:10–4:50 | Feedback e dicas | Aviso por ação, relatório do dia, dica contextual (seção 5). |
| 4:50–5:30 | Método e técnica | Os 6 pilares; Unity WebGL, regras em C# puro, 80 testes, 4.000 simulações. |
| 5:30–6:00 | Validação e fechamento | Formulário Q1–Q8 + JSON; resultados `[PREENCHER]`; obrigado. |

Telas a capturar para o pitch:
- Menu com a seleção de dificuldade e a equipe.
- Quadro com os bonecos em estados diferentes (LIVRE, PRONTO, TRAVOU).
- Um aviso de erro de WIP.
- Um evento de decisão.
- A dica aberta.
- A tela de resultado com as medalhas.
