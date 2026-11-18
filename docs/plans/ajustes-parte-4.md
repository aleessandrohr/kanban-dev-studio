# Ajustes, parte 4: mentor na campanha, escala na hora, bloqueio claro e melhorias mais simples

Pedido do usuário em 18/11/2026, depois de jogar a beta.37. Cada parte vira um commit com ADR, testes EditMode, golden master (regravado com `write` quando a regra muda, com a explicação no commit) e builds WebGL e Windows testados.

## Situação
| Parte | Assunto | Situação |
|---|---|---|
| X | Escala automática na hora: a pessoa entra no cartão assim que ele chega à coluna, sem esperar o fim do dia | Feita (beta.38, [ADR-0069](../decisions/ADR-0069-escala-automatica-na-hora.md)) |
| Y | Bloqueio claro durante o projeto: o que não dá para mexer na empresa com contrato ativo, e por quê | Feita (beta.39, [ADR-0070](../decisions/ADR-0070-bloqueio-claro-durante-o-projeto.md)) |
| Z | Melhorias mais simples: um jeito de pagar por linha, IA num cartão só, texto do risco da IA sem a coluna de review, seletor de níveis | Feita (beta.40, [ADR-0071](../decisions/ADR-0071-melhorias-so-compra-ia-num-cartao-e-seletor.md)) |
| M | Mentor (Téo) na campanha: escritório, primeiro quadro e cada mecânica nova que uma melhoria ou o porte libera | Feita (beta.41, [ADR-0072](../decisions/ADR-0072-mentor-na-campanha.md)) |

## X. Escala automática na hora
- [x] Com o papel em automático, a escala roda assim que um cartão entra ou sai de uma coluna de trabalho, quando o papel liga o automático e no começo do dia. O rosto aparece no cartão na hora.
- [x] No fim do dia continua valendo o arranjo de antes: quem ajudava sai, quem terminou sai, quem sobrou faz par.
- [x] Golden master regravado se as partidas mudarem, com a explicação no commit.

## Y. Bloqueio claro durante o projeto
- [x] Faixa de aviso no alto de cada painel do escritório que trava algo (Melhorias, perfil, vaga, finanças) com contrato ativo: "CONTRATO EM ANDAMENTO", o que fica travado e por quê (a equipe e a stack ficam como estão até o fim do projeto).
- [x] Botões travados dizem "SÓ ENTRE PROJETOS" em vez de só ficarem apagados.
- [x] O que continua liberado fica dito: banco e finanças.

## Z. Melhorias mais simples
Avaliação: misturar assinatura e compra na mesma linha confunde (o nível I é por dia, o II é compra, o III volta a ser por dia). Decisão:
- [x] Toda linha de melhoria é compra única por nível. As licenças que eram melhoria viram compra (preço ≈ 100 dias da licença).
- [x] Assinatura fica só para o que o projeto exige (repositório e nuvem, num cartão "Licenças dos projetos") e para o plano de IA (por pessoa, por dia). Os testes automatizados deixam de ser exigidos pelo app; viram nível de Testes.
- [x] IA num cartão: "Plano de IA" com os estágios Sem IA, Assistente, Agente e Squad (escolha, não sequência). As ferramentas que reduzem o risco da IA (revisão por IA, IA treinada) viram a linha "Segurança da IA". O chat de IA sai: repetia o efeito do chat da equipe.
- [x] O risco da IA fala da melhoria que existe: "sem Revisão por Pull Request" (a linha Revisão de código), não de uma coluna de review que a campanha não tem.
- [x] Outros itens soltos: repositório e nuvem viraram o cartão "Licenças dos projetos".
- [x] Seletor de níveis no cartão: clicar em I, II, III mostra o que aquele nível traz (vantagem, desvantagem, custo, porte), com o atual marcado. O botão só compra o próximo.
- [x] Saves antigos: licença de melhoria assinada vira compra feita, sem cobrar; o chat de IA assinado sai.

## M. Mentor na campanha
- [x] Téo aparece no escritório da empresa nova e explica a empresa: mural e contrato (sinal, multa), caixa e folha, equipe (Dev, QA, stamina, moral), RH, melhorias e porte, banco e a sala do projeto.
- [x] No primeiro quadro da campanha, explica o Kanban do projeto: puxar, WIP, encerrar o dia, a escala manual (clicar na pessoa), a reprovação no QA, o XP e voltar ao escritório.
- [x] Volta quando a empresa ganha uma mecânica nova: escala automática, alerta de cartão parado, CFD, previsão Monte Carlo, Revisão por PR, plano de IA, gestão financeira, porte novo.
- [x] Cada fala aparece uma vez por empresa (guardado no save). Empresa que já tinha contrato antes da beta.38 pula as apresentações do escritório e do quadro.
- [x] A lição do tutorial que ensinava a atribuir (parte 3, W) fica coberta pela fala do primeiro quadro.
