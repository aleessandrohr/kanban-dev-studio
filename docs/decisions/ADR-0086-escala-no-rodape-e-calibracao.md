# ADR-0086 — Escala semanal no rodapé e recalibração de propostas

- **Status** — Adotado para a beta.57.
- **Relacionado** — ADR-0074, ADR-0083 e ADR-0085.

## Escala no quadro

O sinal de responsável seleciona o cartão e destaca as pessoas elegíveis na faixa da própria área. Começar a arrastar um cartão elegível de Desenvolvimento ou Testes mostra o mesmo destino. Soltar sobre uma pessoa atribui ou troca o responsável e devolve o cartão à sua posição. O perfil continua acessível pelo clique normal na pessoa.

A troca valida área, disponibilidade, escala manual e capacidade antes de liberar o responsável anterior. Mantém o progresso, as outras atribuições e o calendário. Escolher o responsável atual mantém a escala. Remover é uma ação explícita. Os dois gestos usam a mesma operação e a mudança é salva no diário. O menu flutuante permanece disponível nos quadros antigos regidos pelo ADR-0074.

## Propostas

A Ambiciosa da Gigante no Pesadelo usa 26 semanas. Entre os prazos de 24 a 28, foi o primeiro a alcançar 40% na amostra de referência, com a mesma configuração de risco. A referência foi de 14 a 27 acertos em 64 simulações. Na segunda amostra foram 44 acertos em 64 com 26 semanas. Outros desvios receberam ajustes de uma semana quando cabiam na ordem de prazos. O cache da estimativa diferencia traços e efeitos que alteram o fluxo.
