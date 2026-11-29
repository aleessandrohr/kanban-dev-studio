# ADR-0095: O preço paga o escopo, o pedido urgente é aditivo e rivais fictícios

- **Status:** Aceito; implementado em 22/11/2026 (beta.67)
- **Data:** 2026-11-22
- **Origem:** usuário, depois da revisão da beta.66. Pediu quatro coisas:
  - "equilibre as propostas para que façam sentido";
  - "cartões urgentes são cartões novos que aumentam o contrato, pois estavam fora do escopo, mas bug é espontâneo";
  - "ajuste o nome das outras empresas";
  - "os personagens bloqueiam o clique".
- **Relacionado a:** ADR-0083 (campanha semanal), ADR-0087 (reserva), ADR-0088 (acerto), ADR-0048 (ranking), ADR-0061 (equipe pela porta)

## Contexto
O valor da proposta era a folha do prazo inteiro vezes a margem do risco (115%, 140% e 175%). O prazo inclui a reserva, e a reserva cresce com o risco. Assim, a proposta mais arriscada ganhava mais duas vezes: pela margem e pela folga.

Na Garagem, no Normal, as três propostas planejam 4, 6 e 6 semanas. O mural mostrava lucro de R$ 3.950, R$ 13.500 e R$ 28.150. No Pesadelo, a Ambiciosa valia R$ 133.900 contra R$ 75.600 da No tamanho, com o mesmo plano de 6 semanas, só porque o prazo era de 17 semanas, contra 12. O lucro do mural também contava a folha até o fim do prazo, embora a Segura costume terminar antes.

O pedido urgente da reitoria entrava no quadro e na contagem "CONCLUÍDOS", mas não no contrato. Ele não pagava nada e não contava nas entregas contratadas.

## Decisão
- **O cliente paga o escopo, não a folga.** Na campanha semanal, o valor da proposta é calculado assim:
  - o plano (as semanas sem imprevistos) é pago com a margem do risco: 150% na Segura, 170% na No tamanho e 190% na Ambiciosa;
  - cada semana de reserva cobre 50% da folha;
  - o piso é 105% da folha do prazo inteiro, para que entregar dentro do prazo nunca dê prejuízo.

  O mural destaca o lucro do plano e mostra, na linha de baixo, o lucro que sobra se a equipe usar a reserva toda. Os modos diários mantêm a regra antiga.
- **O pedido urgente fora do escopo é um aditivo.** Um cartão do tipo Urgente que entra por evento, e que não é ajuste de aceite, aumenta o contrato:
  - o valor sobe no preço médio de um cartão do contrato, arredondado para R$ 50;
  - ele conta como entrega contratada no quadro, no resultado e no acerto, inclusive na multa e no bônus;
  - o log avisa quanto o cliente vai pagar;
  - o acerto mostra a linha "Inclui o aditivo de escopo".

  Correção crítica, defeito, bug e ajuste de aceite são imprevistos: entram no quadro, mas não mudam o contrato. Em contrato de duas fases, o aditivo pertence à fase em que foi pedido. Entregue na fase I, ele continua em Pronto para valer no acerto, mas não entra na contagem da fase II. O diário refaz o aditivo.
- **Rivais fictícios.** Os seis concorrentes passam a se chamar FORJA DIGITAL, NUVEM ALTA, BAOBÁ TECH, CÓDIGO NORTE, SINAPSE LABS e QUARTZO SOFTWARE. Os nomes antigos imitavam marcas reais. Como os rivais ficam no save na ordem da lista inicial, o nome é relido da tabela de textos ao carregar. Os saves antigos ganham os nomes novos sem mexer nos pontos, e o nome segue o idioma.
- **A equipe andando não segura o clique.** Enquanto a equipe volta do projeto, ENTRAR NO PROJETO abre o quadro na hora. Enquanto ela entra, um clique em qualquer lugar pula a animação.

## Conceitos ensinados
- **Engenharia de Software:**
  - estimativa com reserva para riscos: a reserva protege o prazo, e quem a consome perde margem;
  - mudança de escopo negociada: o que entra fora do contrato vira aditivo e é pago.
- **Kanban:** a classe de serviço "urgente" tem custo e valor visíveis; o imprevisto é tratado como risco, não como venda.

## Consequências
- Na Garagem, no Normal, o lucro do plano passa a R$ 13.150, R$ 21.400 e R$ 27.750 (4, 6 e 6 semanas). Usando a reserva toda, fica em R$ 1.900, R$ 10.150 e R$ 12.750. A Ambiciosa rende cerca do dobro da Segura, em vez de sete vezes.
- `ScopeAndOffersTests` confere que:
  - o lucro do plano cresce com o risco sem disparar;
  - nenhuma proposta dá prejuízo dentro do prazo;
  - a reserva não paga a margem inteira;
  - o pedido urgente aumenta o contrato e o acerto, e a correção crítica não;
  - o aditivo conta na fase em que foi pedido;
  - o diário refaz o aditivo;
  - os nomes antigos são trocados.
- A progressão da campanha foi conferida com `dotnet run --project Tools/Simulator -- tiers`. O resultado está no [plano](../plans/ajustes-parte-7.md).
