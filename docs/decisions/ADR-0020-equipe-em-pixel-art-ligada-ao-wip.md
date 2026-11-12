# ADR-0020: Equipe em pixel art ligada ao WIP

- **Status:** Aceito
- **Data:** 
- **Origem:** 
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-019

## Contexto
Motivo: o pedido foi dar cara de jogo sem trocar o foco. Os bonecos tornam o limite de WIP visível como gente ocupada e mostram os imprevistos (KF-018) em quem sofre com eles, em vez de enfeitar a tela.
- Arte gerada em código (`Scripts/UI/Crew.cs`), sem asset de terceiros (RNF-04). Estado de quem trabalha em qual cartão fica só na tela: o modelo não muda e não há regra nova.

## Decisão
cada vaga de WIP é uma pessoa desenhada em pixel art (3 no Desenvolvimento, 2 nos Testes), sentada à mesa na base da coluna. O rosto de quem está com o cartão aparece nele. O menu mostra a equipe.

## Detalhes
- **Poses com significado:** digitando (cartão em andamento), braços para cima (etapa pronta para puxar), mãos na cabeça (TRAVOU por atraso ou SEM AMBIENTE), café e notebook fechado (LIVRE), cadeira vazia (FALTOU ou FÉRIAS quando o WIP cai). No fim do dia a equipe se mexe junto.
