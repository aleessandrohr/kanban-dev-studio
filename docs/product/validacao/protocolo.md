# Protocolo de validação da versão 2 (Fase 12)

Como aplicar e analisar as rodadas com pessoas ([ADR-0029](../../decisions/ADR-0029-idioma-e-validacao.md), [ADR-0011](../../decisions/ADR-0011-formulario-e-paper-sem-resultados-inventados.md)). **Nenhum número entra no paper sem vir destas rodadas.**

## Perguntas que a validação responde
| # | Pergunta | Instrumento | Medida |
|---|---|---|---|
| P1 | A versão 2 mantém (ou melhora) a percepção da versão 1? | GameES Q1–Q8 (mesmo formulário da P2/T3) | Média, mediana e % de 4–5 por questão; comparação com a rodada da versão 1 |
| P2 | Qual a qualidade do jogo pela ótica de quem joga? | MEEGA+ (questionário oficial do aluno) | Nível de qualidade pela escala do MEEGA+ (baixa abaixo de 42,5; boa de 42,5 a 65; excelente a partir de 65) e médias por dimensão |
| P3 | Quem joga aprende Kanban? | [Teste de Kanban](teste-de-kanban.md), pré e pós | Nota pré e pós (0–10), diferença pareada e ganho normalizado |
| P4 | O que as pessoas fazem no jogo? | JSON das partidas | Erros por conceito, dicas, estrelas, motivo do fim, por versão e modo |

## Materiais
- Link do build publicado e o número da versão que vai ser usada (canto do menu, por exemplo `v2.0.0-beta.11`). Use **a mesma versão** em toda a rodada.
- [Termo de consentimento](termo-de-consentimento.md), impresso ou como primeira página do formulário.
- Formulário online com quatro partes, na ordem: consentimento → pré-teste → (jogo) → pós-teste, GameES, MEEGA+, perfil e sugestões. Modelo em `t2-p2-kanban-game/docs/formulario-validacao.md`.
- Questionário MEEGA+ do aluno em português, baixado do site oficial do GQS/UFSC (<https://gqs.ufsc.br/meega/>). Não reescrever os itens: usar o texto oficial e citar os autores (licença CC BY-NC-SA 4.0).
- Um código por participante (`P01`, `P02`…), sem nome, para ligar pré, pós e JSON.

## Roteiro (cerca de 50 minutos)
| Tempo | Etapa | O que fazer |
|---|---|---|
| 5 min | Abertura | Explicar o objetivo (avaliar o jogo, não a pessoa), ler o termo, entregar o código do participante |
| 5 min | Pré-teste | Teste de Kanban, sem consulta e sem jogar antes |
| 10 min | Tutorial | Abrir o link do jogo com `?tutorial` (no Windows: `KanbanDevStudio.exe -tutorial`); as 3 lições com o mentor. Desde a beta.13 o Tutorial não fica no menu ([ADR-0045](../../decisions/ADR-0045-menu-e-saves-da-campanha.md)) |
| 15 min | Partida rápida | Abrir o link com `?validacao` (no Windows: `-validacao`): já entra com equipe, **semente 2026** (todos jogam a mesma partida) e dificuldade Normal. Jogar até o fim |
| (opcional) 10 min | Campanha | Link normal → JOGAR → nome da empresa e Normal, pelo menos 2 contratos. Só se houver tempo; anotar quem jogou |
| 3 min | Registro | Na tela final, **BAIXAR REGISTRO (JSON)** e enviar no formulário com o código no nome do arquivo |
| 10 min | Questionários | Pós-teste, GameES Q1–Q8, MEEGA+, perfil e sugestões |
| 2 min | Fechamento | Agradecer; quem quiser pode apagar os dados em OPÇÕES → APAGAR MEUS DADOS |

Regras para quem aplica:
- Não explicar Kanban entre o pré e o pós além do que o jogo mostra. Dúvidas sobre o jogo (onde clicar) podem ser respondidas; sobre o conteúdo, não.
- Anotar problemas técnicos (navegador, travamento) e quanto tempo cada pessoa levou.
- Mesma semente, mesma versão e mesma dificuldade para todos na rodada. Se algo mudar, é outra rodada.

## Rodadas
1. **Rodada 1 (validação):** primeira aplicação completa.
2. **Ajustes:** só o que os dados e as sugestões apontarem; cada ajuste vira item no CHANGELOG e sobe a versão (`beta.12`, …).
3. **Rodada 2 (revalidação):** mesmo protocolo com a versão nova. Registrar se são as mesmas pessoas (o pré-teste delas não é mais "sem contato").

## Planilha de respostas
Um arquivo CSV (UTF-8, separado por vírgula) por rodada, uma linha por participante. Cabeçalho:

```
participante,rodada,conhecia_kanban,jogou_campanha,q1,q2,q3,q4,q5,q6,q7,q8,pre_1,...,pre_10,pos_1,...,pos_10,meega_1,...,meega_35,sugestao
```

- `q1`–`q8` e `meega_*`: números de 1 a 5 (vazio se a pessoa não respondeu).
- `pre_*` e `pos_*`: a letra marcada (`A` a `E`; `E` = não sei).
- `sugestao` entre aspas se tiver vírgula.

## Análise
Ferramenta [Tools/Validation](../../../Tools/Validation/README.md):

```
dotnet run --project Tools/Validation -- sessoes <pasta-dos-json>
dotnet run --project Tools/Validation -- respostas <respostas.csv>
```

- `sessoes` resume os JSON (por versão, modo e dificuldade) e grava `sessoes.csv`.
- `respostas` calcula GameES por rodada (a Q7 à parte), notas e ganhos do teste de Kanban e grava `meega_itens.csv` com as colunas do MEEGA+ para o script oficial em R, que calcula o nível de qualidade pela Teoria de Resposta ao Item. Conferir o formato do arquivo de entrada com as instruções do kit oficial antes de rodar.
- Com poucas pessoas, relate n, médias, medianas e a distribuição; teste estatístico (Wilcoxon pareado para pré × pós) só se n permitir, e sempre declarado como indicativo.

## Ética e privacidade
- Participação voluntária; pode desistir a qualquer momento sem prejuízo.
- Sem nome, e-mail ou matrícula nas respostas e nos JSON; o código do participante não é ligado à identidade em nenhum arquivo guardado.
- O jogo não envia dados ([política de privacidade](../politica-de-privacidade.md)); só o que a pessoa enviar no formulário é usado.
- Se a disciplina ou a instituição exigir aprovação de comitê de ética para publicar, consultar antes da rodada.
