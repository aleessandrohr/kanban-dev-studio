# ADR-0090 — Mercado, prazos e cansaço semanal

**Status** — Adotado na beta.61. Atualiza ADR-0087 e ADR-0089 e retira o mapa do ADR-0076 da campanha.

## Mercado e prazos

A empresa criada começa em zero no ranking de reputação. Os seis rivais começam com 2.400 a 18.500 pontos. Cada contrato entregue acrescenta ao rival pontos conforme seu nível, o escopo contratual e a ordem das entregas. A pontuação assinada do jogador vai para o ranking apenas no acerto final. Os limites iniciais de crédito preservam o piso existente.

O simulador estima o prazo com o escopo, a capacidade da equipe e os imprevistos. A folga mínima cai com o risco da proposta, considerando seu escopo. A primeira Segura inclui duas semanas adicionais sobre a estimativa de risco. A proposta mostra o prazo total.

Um atraso conserva o cartão na coluna e deixa o último ponto de trabalho para a próxima semana elegível. A mesma tentativa de conclusão não volta a sortear o atraso. A pontuação do quadro e o caixa continuam sujeitos ao fim da semana e ao prazo do contrato. As dependências são lidas no próprio cartão e exigem o pré-requisito em Pronto. Os cartões que aguardam a próxima etapa continuam no WIP da coluna.

## Capacidade e interface

Uma semana produtiva custa de 8 a 12 pontos de energia antes dos modificadores pessoais e de ferramentas. Uma semana sem trabalhar recupera quatro. Trabalhar abaixo de 50 de energia desconta quatro de moral, e abaixo de 25 a pessoa fica indisponível. Férias continuam pagas e recuperam a energia para pelo menos 80. A recomendação aparece abaixo de 60.

A partir da terceira semana de campanha, há 12% de chance de uma falta parcial por semana. A pessoa sorteada trabalha a 80% da capacidade. O estado da semana anterior aparece no quadro, no perfil, no escritório e no log e segue no diário. Os estados de férias e exaustão têm prioridade na escala.

A escolha de responsável realça alvos elegíveis e confirma a mudança no cartão e no personagem. As visitas do escritório ganham destinos conforme o porte. As poses e falas são visuais. As regras dos modos avulsos seguem separadas.
