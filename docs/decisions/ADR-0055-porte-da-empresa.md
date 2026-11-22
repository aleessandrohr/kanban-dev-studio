# ADR-0055: Porte da empresa, escritório que cresce e modo desenvolvedor

- **Status:** Aceito; implementado em 14/11/2026 (beta.24). O último porte foi renomeado para "Gigante do software" em [ADR-0066](ADR-0066-gigante-do-software.md)
- **Data:** 2026-11-14
- **Origem:** usuário ("sistema de progresso/conquistas, tipo os marcos do Cities: Skylines"; "a empresa vai evoluindo, micro ou big tech"; "a cada nível tem que corresponder o layout"; "função de desenvolvedor para testar")
- **Relacionado a:** [ADR-0051](ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md), [ADR-0053](ADR-0053-ferramentas-estacoes-licencas-e-ia.md), [pesquisa de mecânicas](../pesquisa/reports/Mecânicas%20de%20jogos%20de%20estúdio.md)

## Contexto
Até a beta.23, o conteúdo novo chegava pelo número de contratos fechados: o portal no 2º, o app no 4º e o sênior na 3ª rodada. A IA e as ferramentas podiam ser compradas desde o começo. Isso tinha três problemas:
- O jogador não via uma meta para crescer.
- Fechar mal um contrato liberava o mesmo que fechar bem.
- O escritório tinha a mesma cara do início ao fim.

Os jogos de construção resolvem isso com marcos, como os do Cities: Skylines, em que cada marco alcançado libera serviços novos. Aqui o marco é o **porte da empresa**.

## Decisão

### Seis portes
Subir de porte é para sempre e paga um bônus em caixa. Os valores em R$ são do Normal; nas outras dificuldades escalam como os salários.

| Porte | Metas | Libera | Bônus |
|---|---|---|---|
| 1 · Startup de garagem | Início | Sistema acadêmico, júnior e pleno, repositório, até 4 estações | — |
| 2 · Microempresa | 2 entregues | Portal do aluno, assistente de código, alerta de cartão parado | R$ 1.000 |
| 3 · Pequena empresa | 5 entregues, reputação 30, sem dívidas | App de matrícula, testes automatizados, até 6 estações | R$ 2.000 |
| 4 · Média empresa | 9 entregues, 1 promoção, R$ 30 mil em caixa | Sênior, agente de IA, simulação de prazo | R$ 3.000 |
| 5 · Grande empresa | 14 entregues, reputação 70, top 3 do ranking | Tech Lead, até 8 estações | R$ 5.000 |
| 6 · Big Tech | 20 entregues, 1º no ranking, R$ 100 mil em caixa, 3 seguidos no prazo | Escritório de Big Tech e fim da campanha | R$ 8.000 |

Regras gerais:
- A licença de nuvem não depende de porte: o Deploy do quadro chega pelo número de contratos, como antes.
- O fluxo do quadro também segue a curva por contratos: cliente que revisa no Pronto e Deploy.
- **Saves antigos** recebem o porte do que já tinham liberado: 2 contratos dão a Microempresa, 4 dão a Pequena empresa. Nesse caso não há aviso.

### Na tela
- **Placa PORTE na parede:** mostra o porte e as metas do próximo, com o progresso.
- **Painel do porte:** mostra a escada inteira e o que o próximo porte libera.
- **Item bloqueado:** aparece nas Ferramentas e no RH com "LIBERA: porte".
- **Aviso ao subir:** mostra o porte novo, o bônus e o que foi liberado, uma vez, ao voltar ao escritório. Também aparece se a meta se completar ali, ao promover ou ao quitar.

### O escritório cresce com o porte
Os objetos novos são de pixel art desenhada no código e ficam na faixa do meio do chão:

| Porte | O que muda |
|---|---|
| Garagem | Portão de enrolar na parede, chão de cimento sem piso, caixas de papelão, sem planta |
| Microempresa | Piso, planta e tapete |
| Pequena empresa | Sofá |
| Média empresa | Mesa de pingue-pongue e faixa azul na parede |
| Grande empresa | Fliperama e outra planta |
| Big Tech | Letreiro luminoso "BIG TECH" e mais uma planta |

Junto com essa mudança, banco e RH foram para o canto esquerdo. Servidor, estante, planta e café ficaram no canto direito.

### Modo desenvolvedor
A beta.62 atualiza o seletor de porte em [ADR-0091](ADR-0091-cenarios-de-campanha.md).

O modo abre com **F2** ou **Ctrl+Shift+D** no escritório. A lógica fica em `Gameplay/Office/DevTools.cs` e tem testes. Ações:
- ir para qualquer porte, com os números que as metas pedem;
- somar R$ 10 mil, 10 de reputação ou 100 de XP;
- quitar dívidas;
- conferir as metas;
- deixar o robô cuidadoso jogar 1 contrato (segura, no tamanho ou ambiciosa) ou 5 contratos seguidos.

Tudo é salvo na empresa.

## Ritmo conferido na simulação
O comando `dotnet run --project Tools/Simulator -- tiers` joga 30 contratos com o robô cuidadoso, que pega a proposta no tamanho, assina licenças, promove, contrata com folga e quita dívidas. Roda 4 sementes por dificuldade. O porte chega nestes contratos:

| Porte | Contrato |
|---|---|
| Microempresa | 2 |
| Pequena empresa | 5 a 7 |
| Média empresa | 9 a 11 |
| Grande empresa | 14 a 16 |
| Big Tech | 20 a 24 |

O ritmo é parecido nas quatro dificuldades. Uma primeira versão das metas fazia a Grande empresa e a Big Tech chegarem no mesmo contrato, por isso as entregas pedidas foram espaçadas. Uma meta de "1º em valor de mercado" não era alcançada no Fácil e no Normal e foi trocada por caixa.

O robô faliu nos dois primeiros contratos em 2 de 16 campanhas, uma no Normal e outra no Pesadelo. Isso acontece por pegar a proposta no tamanho com a equipe inicial e não depende dos portes.

## Conceito de Kanban
- As metas premiam entregar, não só aceitar: só conta projeto concluído. Também premiam uma empresa saudável, sem dívidas e com 3 contratos seguidos no prazo, o que remete a um ritmo sustentável.
- Cada porte traz um conceito novo:
  - Microempresa: o cliente revisa no Pronto (critério de aceite).
  - Pequena empresa: o Deploy e os testes automatizados.
  - Média e Grande empresa: escalar o time sem perder o fluxo (sênior e Tech Lead).

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Porte com metas (escolhida) | Meta visível, conquista ligada à qualidade | Mais regras para explicar |
| Liberar por contratos (como antes) | Simples | Contrato ruim libera o mesmo que um bom; sem meta visível |
| Árvore de pesquisa paga | Escolha do jogador | Vira compra, não conquista; afasta do Kanban |

## Consequências
- **Positivas:**
  - A campanha tem metas claras e um fim: a Big Tech.
  - O escritório mostra o progresso.
  - Os testes de fluxo ficam rápidos com o modo desenvolvedor.
- **Negativas e custos:**
  - O caixa cresce sem freio nas campanhas longas: o robô passa de R$ 700 mil no 30º contrato. A economia de longo prazo precisa de um ajuste próprio, com despesas que crescem com o porte.
  - O modo desenvolvedor está em todas as builds. Ele não aparece sem o atalho.
