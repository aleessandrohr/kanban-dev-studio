# Ajustes, parte 5: sem assinaturas, atribuir pelo cartão e tour guiado do mentor

Pedido do usuário em 18/11/2026, depois da beta.41. Cada parte vira um commit com ADR, testes EditMode, golden master (regravado com `write` quando a regra muda, com a explicação no commit) e builds WebGL e Windows testados.

## Situação
| Parte | Assunto | Situação |
|---|---|---|
| A | Sem assinaturas: tudo é compra única (repositório, nuvem, plano de IA por estágio) | Feita (beta.42, [ADR-0073](../decisions/ADR-0073-sem-assinaturas.md)) |
| B | Atribuir pelo próprio cartão: avatar vazio (fantasma) e menu com as pessoas, no estilo Trello, Linear e Notion | Feita (beta.43, [ADR-0074](../decisions/ADR-0074-atribuir-pelo-cartao.md)) |
| C | Tour guiado do mentor: fundo desfocado, destaque nítido no que ele cita, espera o clique e depois detalha | Feita (beta.44, [ADR-0075](../decisions/ADR-0075-tour-guiado-do-mentor.md)) |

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
