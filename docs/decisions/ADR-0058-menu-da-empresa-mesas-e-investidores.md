# ADR-0058: Menu da empresa, RH nas mesas, traços com entrevista e investidores

- **Status:** Aceito; implementado em 14/11/2026 (beta.27). Os traços foram revistos no [ADR-0079](ADR-0079-economia-real-e-tracos.md): todos ganharam um custo e entraram quatro novos.
- **Data:** 2026-11-14
- **Origem:** usuário. Pedidos:
  - "matar o botão de RH";
  - "os itens do cenário sejam apenas do cenário e vão aparecendo mais coisas à medida que a empresa cresce";
  - "o banco na central em cima, onde estão as principais informações, e encaixar a stack também";
  - "uma visão geral da empresa, tudo em um menu só";
  - "gerenciar o funcionário clicando nele ou na cadeira vazia, com custo inicial do RH";
  - "perfil bonito e descritivo da pessoa"; aprovou os investidores e os traços com entrevista.
- **Substitui em parte:** [ADR-0025](ADR-0025-banco-emprestimo-e-juros.md), [ADR-0051](ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md) e [ADR-0057](ADR-0057-stack-e-processos-por-porte.md) (a tela onde cada coisa se decide)
- **Relacionado a:** [ADR-0055](ADR-0055-porte-da-empresa.md)

## Contexto
O escritório tinha três objetos que abriam janelas, cada um no seu canto:
- a mesa do banco;
- a mesa do RH;
- o servidor, que abria Stack e processos.

O porte abria por uma placa. As informações da empresa ficavam espalhadas, e o RH era uma lista de botões desligada das mesas do escritório.

O banco mostrava números em texto, mas não ajudava a decidir. Também não havia outro jeito de conseguir caixa além da dívida.

## Decisão

### Revisão de 2026-11-29

A mesa livre abre direto as fichas de contratação, sem taxa de abertura. A rodada começa com três perfis variados e fica gravada na empresa até o próximo contrato encerrar. Antes da entrevista aparecem nome, retrato e área. A entrevista mantém a tarifa da dificuldade e revela nível, salário semanal, traço e capacidade da pessoa entrevistada na própria ficha. A capacidade usa a base do nível ajustada pelo traço, com os dois valores discriminados e sem bônus de ferramentas. O botão de perfil separado saiu da seleção.

A contratação às cegas continua disponível entre projetos, com mesa livre, vaga na área e caixa suficiente, pelo custo de uma semana do salário pedido. Salários e custos individuais aparecem na seleção após a entrevista.

Cada mesa livre abre a lista da sua área, Desenvolvimento ou QA. As mesas da mesma área consultam a mesma lista de três candidatos, com reposição pela reserva da rodada. O catálogo tem 23 personagens e guarda as fichas da rodada no save. Ao ampliar uma rodada antiga, preserva os candidatos e as entrevistas existentes.

A entrevista custa 25% da folha semanal atual, arredondados ao múltiplo de R$ 50 mais próximo, com mínimo de R$ 50. A tarifa é a mesma para todos os candidatos da empresa e cresce com a folha. Entrevistas já pagas continuam válidas.

### Menu da empresa
- O bloco central do topo vira o botão do menu da empresa. É o bloco com o caixa, a reputação, o valor de mercado, a folha e as entregas.
- O menu tem quatro abas:
  - **Visão geral:** blocos com caixa, fôlego, valor de mercado, reputação, entregas e equipe; resumo e atalho para porte, finanças, stack e último projeto.
  - **Finanças:** o antigo banco, com mais informação.
  - **Stack e processos.**
  - **Porte.**
- A etiqueta do porte no topo e a placa na parede abrem a aba Porte.

### Cenário só como cenário
- Banco, RH, servidor e estante deixam de abrir janelas. O café ainda manda alguém para uma pausa.
- O canto esquerdo ganha objetos a cada porte:

| Porte | O que aparece no canto esquerdo |
|---|---|
| Garagem | Caixas |
| Micro | Planta e quadro Kanban |
| Pequena | Recepção |
| Média | Mesa de RH |
| Grande | Mesa do financeiro |
| Big Tech | Mais uma planta |

### RH nas mesas
- O escritório mostra uma mesa por estação do porte ([ADR-0057](ADR-0057-stack-e-processos-por-porte.md)). As mesas livres vão para a área com mais espaço sobrando.
- **Perfil:** clicar numa pessoa abre o perfil, como a ficha de um personagem.
  - Retrato grande em pixel art, área, nível e salário.
  - Projetos e etapas feitas na empresa.
  - De onde vem, aniversário, do que gosta e ferramenta favorita, com uma frase. O texto sai do id da pessoa: é sempre o mesmo e não muda nenhum número.
  - O traço e a carreira (Júnior → Pleno → Sênior → Tech Lead, com salário e XP).
  - Os botões promover e demitir.
- **Vaga:** clicar numa mesa vazia abre a vaga.
  - Abrir a vaga custa R$ 300 no Normal (anúncio e triagem). Só então os 3 candidatos da rodada aparecem, em fichas com retrato.
  - A vaga vale até alguém ser contratado ou até o próximo projeto fechar, quando chega outra rodada.

### Traços e entrevista
- Cada candidato tem um traço, numa ordem fixa, sem sorteio. A equipe inicial também tem.
- Sem entrevista, o traço aparece como "???". A entrevista técnica custa R$ 100 no Normal e revela o traço antes de contratar.

| Traço | Efeito |
|---|---|
| Veloz | Rende +20%; bug ×1,3 |
| Detalhista | Bug ×0,7; rende −10% |
| Incansável | Stamina ×0,7 |
| Ensina bem | O resto da equipe ganha +20% de XP |
| Versátil | Fora da especialidade, 60% → 80% |
| Boa comunicação | Troca de cartão +20 |

Os nomes dos traços servem para qualquer pessoa.

### Finanças
- **Fôlego de caixa (runway):** caixa ÷ folha, em dias, com uma barra que fica vermelha abaixo de 10 dias e laranja abaixo de 25.
- **Despesa por dia:** salários, licenças e IA. A IA aparece com o valor se a equipe inteira usar.
- **Gráfico dos últimos projetos:** receita e custo em barras, com o custo em vermelho quando houve multa. Embaixo, os dias usados sobre o prazo, porque o atraso também é custo. O acerto passa a guardar `days` e `deadline`.

### Investidores por porte
Cada rodada se aceita uma vez, entre projetos:

| Rodada | Porte | Dinheiro | Parte da empresa |
|---|---|---|---|
| Anjo | Garagem | R$ 5.000 | 10% |
| Seed | Pequena | R$ 15.000 | 10% |
| Série A | Média | R$ 40.000 | 15% |
| Série B | Grande | R$ 80.000 | 15% |
| IPO | Big Tech | R$ 200.000 | 20% |

- Investimento não é empréstimo: não tem parcela nem juros.
- Os investidores levam a parte deles do lucro de cada projeto com lucro, para sempre. Isso é a diluição.
- A Visão geral e Finanças mostram quanto da empresa continua com quem fundou.

## Consequências
- Tudo o que é gestão fica em dois lugares: o menu da empresa e as mesas. O cenário fica livre para crescer com o porte.
- Contratar passa a custar a vaga e, se o jogador quiser, as entrevistas. É uma decisão de perfil: rápido que erra mais ou cuidadoso que rende menos.
- O investimento acelera o começo, mas tira parte de todo lucro futuro. Isso também segura o caixa que hoje sobra demais nas campanhas longas.
- Testes novos em `PeopleAndInvestorTests`. A fumaça do escritório agora usa o menu, as abas, a mesa vazia e a entrevista.
