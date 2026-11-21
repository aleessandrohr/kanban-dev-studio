# ADR-0088 — Aceite, acerto e reputação

**Status** — Adotado na beta.59. Atualiza a apresentação da reserva do ADR-0087, as fases do ADR-0085 e a reputação da campanha do ADR-0027.

## Informação por etapa

| Tela | Decisão da pessoa que joga | Informação necessária |
|---|---|---|
| Mural | Qual projeto aceitar? | Cliente, produto, entregas, prazo em semanas, risco, valor, sinal, multa sobre valor pendente, custo estimado e parcela, se houver. |
| Briefing | Como entregar esta fase ou projeto? | Escopo desta entrega, critérios de aceite, desenvolvimento e testes, dependências e custo semanal. |
| Quadro | Qual tarefa começa ou avança esta semana? | Estado dos cartões, responsável, previsão com a equipe atual e aviso do motivo quando houver bloqueio. |
| Aceite de fase | Como seguir para a próxima fase? | Entregas aceitas, estrelas parciais, semanas usadas, parcela recebida, caixa e volta ao escritório. |
| Resultado do projeto | O que entreguei e qual foi o efeito na empresa? | Resultado, estrelas, entregas originais aceitas, caixa final, acerto, multa, bônus e mudança na reputação. |
| Detalhes | O que aprendi e onde errei? | Pontuação de execução, medalhas elegíveis, acertos por conceito e efeito de ferramentas quando aplicável. |
| Escritório | O que a empresa consegue fazer agora? | Caixa e demonstrativo nas Finanças. Pontos na aba Reputação do ranking. |

A referência de proposta comercial foi usada pela hierarquia de escopo, prazo, pagamentos e aceite. O mural expõe o prazo acertado, incluindo a reserva no cálculo interno. O custo exibido usa os gastos recorrentes da equipe atual até o prazo. A previsão continua disponível nos modos e melhorias que a oferecem. O briefing conta os cartões originais da fase. Chegar em Pronto e terminar os ajustes de aceite vinculados é o que vale como entrega.

## Estrelas, bônus e reputação

- Projeto incompleto rende zero estrelas e perde 8 pontos de reputação. Projeto concluído rende uma estrela. Até um erro evitável a cada quatro cartões originais, arredondado para cima, vale duas. Sem erro evitável, vale três. Movimentos inválidos, tentativas penalizadas por dependência e decisões erradas em eventos educativos entram nessa conta. Bug sorteado e reprovação do QA não são erros de jogada.
- No acerto final, duas estrelas acrescentam 2% do valor do contrato ao caixa e três acrescentam 5%. O bônus entra na receita antes das deduções aplicáveis. Sinal e parcela pagos são descontados do valor do acerto. A multa incide sobre o valor não aceito.
- A pontuação de execução de um projeto concluído converte-se em reputação: 2 pontos pela entrega mais de 0 a 10 pelo desempenho. Divide-se a pontuação por 25 vezes o total de cartões originais, arredondando e limitando o adicional. A reputação fica entre 0 e 100 e é o medidor do ranking de reputação.
- O primeiro aceite usa a mesma tela e o mesmo feedback educativo. Mostra somente o escopo parcial, sem conceder bônus ou alterar reputação. Avançar para a fase seguinte passa pelo escritório. Um contrato aceito grava qual versão das regras usa.

## Referências de apresentação

- Proposta CMCR Sentinel Envision, fornecida para revisão. Páginas 3, 5, 8 e 9. Referência interna de organização do escopo e condições comerciais.
- [SCS Software, Job Details Widget](https://blog.scssoft.com/2026/05/160-update-job-details-widget.html)
- [Stardew Valley, versão 1.5](https://www.stardewvalley.net/stardew-valley-1-5-update-full-changelog/)
