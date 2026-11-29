# ADR-0097: Até 4 pessoas por área, um Tech Lead por área e texto que não some

- **Status:** Aceito; implementado em 23/11/2026 (beta.69)
- **Data:** 2026-11-23
- **Origem:** usuário, depois de jogar a beta.68 no cenário de teste. Pediu três coisas:
  - "a equipe só pode ter no máximo 4 devs e 4 QA" (o cenário tinha 5 e 3);
  - um Tech Lead em Desenvolvimento e um em Testes;
  - os textos que sumiram (como o PRECISA DE no cartão) de volta, e os textos fora do padrão ou vazando corrigidos.
- **Relacionado a:** ADR-0055 (Tech Lead na Grande empresa), ADR-0057 (mesas por porte), ADR-0096 (piso de texto)

## Contexto
- **Equipe.** O limite era só o total de mesas (4 a 8, pelo porte). Uma área podia ter 5 ou mais pessoas, e o cenário do modo desenvolvedor contratava dois devs para cada QA. A empresa só podia ter um Tech Lead.
- **Textos que somem.** A beta.68 passou a encolher os textos até caber. Algumas caixas eram mais baixas que uma linha, como a etiqueta do cartão (18 px para uma fonte de 18). Nesse caso o Unity não mostra nada: o tipo do cartão e o PRECISA DE sumiram. O teste de layout não pegava, porque dava 3 px de folga.
- **Textos grandes.** Todos os textos tinham piso de 18, e a legenda em mono ficava do tamanho do texto, sem hierarquia. O botão MANUAL ficava em cima da quinta pessoa da coluna. O RH podia trazer alguém com o mesmo nome de quem já estava na equipe.

## Decisão
- **No máximo 4 por área** (`CampaignRules.MaxPerArea`):
  - o RH não contrata numa área cheia, e o botão diz "DESENV. CHEIO · 4 DE 4";
  - as mesas livres vão só para a área com espaço;
  - o cenário do modo desenvolvedor contrata sempre na área com menos gente.
  - As mesas do porte (até 8) cabem nas duas áreas. Saves antigos com 5 numa área mantêm as pessoas, mas não contratam mais nela.
- **Um Tech Lead por área** (`Company.HasTechLeadIn`). Desenvolvimento e Testes podem ter o seu. A mentoria de júnior continua valendo com qualquer Tech Lead na empresa.
- **Texto que encolhe nunca some.** Etiqueta e estado do cartão ganharam 22 px, e as linhas únicas do painel de melhorias também. `LayoutTests` mede os textos que cortam (Truncate) sem folga.
- **O teste joga o quadro.** Ele também roda algumas semanas do quadro, para conferir os cartões em andamento.
- **Hierarquia.** A legenda em mono tem piso de 16 (`Ui.MinCaption`); o texto continua com 18. Os nomes das pessoas no quadro vão até 16.
- **Faixa da equipe com espaço para o botão.** A faixa passou de 136 para 160 px, e o botão MANUAL fica numa banda própria, em cima.
- **Nomes únicos.** O candidato com o nome de alguém da equipe ganha o primeiro nome livre de uma lista de reserva. O id não muda.

## Conceitos ensinados
- **Kanban:** o WIP de uma etapa tem teto pelo tamanho da equipe da área. Mais gente numa área só faz a outra virar gargalo.
- **Engenharia de Software:** cada área tem a sua liderança técnica: um Tech Lead de desenvolvimento e um de qualidade.

## Consequências
- `CampaignFlowTests` confere:
  - o limite de 4 por área;
  - o Tech Lead por área;
  - que nenhum candidato repete nome da equipe em 12 rodadas.
- O simulador de campanha (`tiers`) levou as 16 campanhas à Gigante entre os contratos 21 e 26, sem dívida. Na beta.67 foram 15 de 16.
