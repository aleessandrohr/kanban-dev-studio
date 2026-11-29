# ADR-0099: Projetos no lugar de Finanças, e o cartão que sumia ao encerrar a semana

- **Status:** Aceito; implementado em 23/11/2026 (beta.71). Caixa e banco substituído pelo Financeiro do ranking na [ADR-0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) (beta.76)
- **Apresentação revisada na beta.73:** a ficha mantém um prazo contratual, reputação e resultado financeiro. A parcela entra como informação sobre o valor já recebido. A comparação com a estimativa interna e o ciclo médio saíram da ficha. [Changelog](../CHANGELOG.md#versão-200-beta73--prazo-e-acerto-mais-claros)
- **Data:** 2026-11-23
- **Origem:** usuário, depois da beta.70. Fez dois pedidos:
  - trocar Finanças por um histórico de projetos, com o dinheiro, a pontuação e o que aconteceu em cada um, deixando o caixa resumido na visão geral, sem precisar manter compatibilidade com saves antigos;
  - achar e corrigir bugs, como encerrar a semana sem acontecer nada, ou uma tarefa que some e reaparece quando um evento cria um cartão novo.
- **Relacionado a:** ADR-0025 e ADR-0059 (finanças), ADR-0058 e ADR-0060 (menus da empresa), ADR-0082 (fila ordenável)

## Contexto

### Finanças
O bloco Finanças misturava três coisas:
- o fluxo de caixa;
- uma tabela de projetos com receita, custo e lucro;
- o banco e os investidores.

O fôlego de caixa aparecia em três lugares. O que o jogo ensina, que é como o fluxo andou no quadro, não ficava guardado depois do projeto.

### O cartão que sumia
Um teste PlayMode novo joga um contrato inteiro na cena do quadro, pelo botão Encerrar semana, e confere a posição de cada cartão depois de cada jogada. Sem a correção, ele falhou na semana 7: o cartão PA-03 estava na vaga 0 de A Fazer, mas desenhado na vaga 1, atrás de outro cartão.

A sequência que causava isso:
1. No fim da semana, o quadro treme o cartão que atrasou (`Tween.Shake`).
2. Logo depois, o mesmo cartão desliza para a vaga nova (`Tween.Move`).
3. A tremida guardava a posição de partida e, no último quadro, devolvia o cartão para lá.
4. O `SyncCards` só move um cartão quando a vaga-alvo muda, então ninguém corrigia.
5. Quando um evento criava um cartão no topo, todas as vagas mudavam, e o cartão "reaparecia".

Para o jogador, encerrar a semana parecia não ter feito nada.

O simulador ganhou o comando `probe`, que jogou 432 contratos de todos os portes e dificuldades. Ele não achou nenhuma semana bloqueada por dependência nem nenhum Encerrar semana sem efeito nas regras. O bug era só da tela.

## Decisão

### Projetos
O bloco Finanças vira **Projetos**:
- **Lista à esquerda:** os últimos 20 projetos, do mais novo ao mais antigo, com o estado (NO PRAZO, COM ATRASO ou MULTA), o tipo e o lucro.
- **Ficha à direita:**
  - **Resumo:** semanas usadas contra o plano e o prazo; lucro, pontos, reputação e estrelas.
  - **Dinheiro:** o demonstrativo, que antes ficava nas Finanças.
  - **O que aconteceu no quadro:**
    - cartões entregues;
    - bugs que escaparam;
    - ajustes do cliente;
    - atrasos e imprevistos;
    - semanas organizadas e tempo de ciclo;
    - o que as melhorias evitaram;
    - o gargalo.
  - **Decisões dos eventos:** coloridas por acerto.
  - **Equipe:** o XP de cada pessoa.
  - **Lição:** uma ou duas frases.

O acerto do contrato (`ContractSettlement`) passa a guardar esses dados. `ProjectStory` os preenche a partir do `GameResult`, que ganhou as revisões do cliente, as decisões e quais colunas são filas.

**O gargalo** é a coluna do meio (sem Backlog e sem Pronto) com mais cartões, em média, no fim das semanas, segundo o fluxo acumulado. Quando essa coluna é uma fila (A Fazer), o gargalo é a etapa seguinte. Média abaixo de 1 cartão não conta.

**Caixa e banco:**
- **Onde fica:** o fluxo de caixa, com a projeção da gestão financeira, e o banco e os investidores formam o painel **Caixa e banco**.
- **Como se chega:** pelo bloco dele na visão geral.
- **Atalhos:** cada bloco da visão geral ganhou um botão ABRIR.
- **Escritório:** o quadro de visão geral resume caixa, fôlego, folha, dívida e capacidade.

O tour do Téo passa pela visão geral e por Projetos.

### A tremida
- A tremida passa a somar e desfazer só o próprio deslocamento.
- Um `Move` novo cancela a tremida em curso.
- A tremida não começa durante um `Move`.
- O `SyncCards` também leva de volta um cartão parado fora da vaga, mesmo sem a vaga mudar.

## Consequências
- Saves antigos abrem, mas os projetos fechados antes da beta.71 aparecem sem a parte "o que aconteceu".
- `BoardFlowTests` (PlayMode) joga quatro contratos inteiros: Garagem no Normal, Pequena no Pesadelo, Média no Difícil e Gigante no Normal. Ele falha se um cartão sair da vaga ou se Encerrar semana não mudar nada.
- O `LayoutTests` passou a abrir Caixa e banco, a aba do banco e Projetos com uma ficha. Ele achou a descrição dos investidores cortada, que estava mais baixa que duas linhas, e ela foi corrigida.
