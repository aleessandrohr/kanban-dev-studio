# Ajustes, parte 5: sem assinaturas, atribuir pelo cartão e tour guiado do mentor

Pedido do usuário em 18/11/2026, depois da beta.41. Cada parte vira um commit com ADR, testes EditMode, golden master (regravado com `write` quando a regra muda, com a explicação no commit) e builds WebGL e Windows testados.

## Situação
| Parte | Assunto | Situação |
|---|---|---|
| A | Sem assinaturas: tudo é compra única (repositório, nuvem, plano de IA por estágio) | Feita (beta.42, [ADR-0073](../decisions/ADR-0073-sem-assinaturas.md)) |
| B | Atribuir pelo próprio cartão: avatar vazio (fantasma) e menu com as pessoas, no estilo Trello, Linear e Notion | Feita (beta.43, [ADR-0074](../decisions/ADR-0074-atribuir-pelo-cartao.md)) |
| C | Tour guiado do mentor: fundo desfocado, destaque nítido no que ele cita, espera o clique e depois detalha | Feita (beta.44, [ADR-0075](../decisions/ADR-0075-tour-guiado-do-mentor.md)) |
| D | Marcos de entrega e mapa de dependências do projeto (cartões em camadas, como um diagrama de classes) | Proposta ([ADR-0076](../decisions/ADR-0076-marcos-e-mapa-de-dependencias.md)), aguarda validação |

## A. Sem assinaturas
- [x] Repositório e nuvem viram a linha "Código e hospedagem" (níveis I e II), compra única. Aceitar o contrato compra o que falta com o sinal do contrato, e o botão mostra o preço. Assim o primeiro contrato nunca trava por falta de caixa.
- [x] Plano de IA comprado por estágio, na ordem. A troca entre os comprados é livre.
- [x] A despesa do dia é só a folha. Some o cartão de licenças.
- [x] Saves antigos: assinatura vira compra feita, sem cobrar.

## B. Atribuir pelo próprio cartão
- [x] Avatar fantasma com "+" no cartão sem ninguém, nas colunas de escala manual. Com gente, o rosto, mais o segundo rosto do par.
- [x] Clicar abre o menu ao lado do cartão, no estilo do Trello: as pessoas da área, com quem está no cartão primeiro, o estado de cada uma e o que o clique faz.
- [x] O menu continua aberto para formar par. Fecha com clique fora ou Esc.

## C. Tour guiado do mentor
- [x] Fundo desfocado (foto da tela reduzida e ampliada) e escurecido; só escurecido se a plataforma não capturar.
- [x] A parte citada fica nítida e ao vivo, com moldura pulsando.
- [x] Passo de clique: só o destaque recebe o clique; o painel que abre vira o destaque, o Téo detalha e fecha o painel.
- [x] Caixa de diálogo no topo quando o destaque está embaixo. PULAR encerra o tour.

## D. Marcos de entrega e mapa de dependências (proposta)
Avaliação: vale a pena, desde que fique leve e não vire cascata. Detalhes no [ADR-0076](../decisions/ADR-0076-marcos-e-mapa-de-dependencias.md).

Etapas, cada uma com testes EditMode e um commit:
- [ ] D1. Dados: camada e dependência por cartão nos modelos de projeto (portal, app e os grandes). No máximo uma dependência por cartão e três camadas.
- [ ] D2. Regra: o cartão mostra a dependência desde o começo e só conclui o desenvolvimento depois dela. O golden master é regravado.
- [ ] D3. Mapa: painel MAPA no briefing e no quadro, com caixas por camada e setas; o cartão ganha o selo "PRECISA DE KF-01".
- [ ] D4. Marcos: cada camada vira um marco com prazo na régua de dias e paga a parcela dele ao fechar. A multa continua no prazo final. Save com migração.
- [ ] D5. Mentor e balanceamento: fala do Téo no primeiro projeto com mapa; simulação das 4 dificuldades para conferir o lucro e o prazo.
- [ ] D6. Builds WebGL e Windows, teste no navegador, CHANGELOG.
