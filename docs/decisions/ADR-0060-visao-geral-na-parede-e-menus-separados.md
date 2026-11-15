# ADR-0060: Visão geral na parede e menus separados

- **Status:** Aceito; implementado em 14/11/2026 (beta.29)
- **Data:** 2026-11-14
- **Origem:** usuário: "falta um item ao lado da janela, está vazia; talvez a visão geral seria uma boa, e tirar aquelas informações lá de cima; finanças, melhorias e porte com apenas o menu deles mesmos, sem deixar ir para outro tópico pelo mesmo botão"
- **Muda:** [ADR-0058](ADR-0058-menu-da-empresa-mesas-e-investidores.md) (menu com abas) e [ADR-0059](ADR-0059-coluna-central-e-fluxo-de-caixa.md) (blocos da coluna central)

## Decisão
- **Quadro de visão geral:** a parede ganha um quadro à direita do ranking, no espaço que estava vazio ao lado da janela. Ele mostra:
  - o caixa;
  - o fôlego;
  - reputação e posição no ranking;
  - valor de mercado e posição em valor;
  - dívida e folha;
  - entregas e multas.

  Clicar no quadro abre a visão geral completa.
- **Topo limpo:** os números saem do topo, que fica só com o nome da empresa, a dificuldade, a etiqueta do porte e o botão MENU.
- **Coluna central:** perde o bloco Visão geral. Ficam Finanças e Melhorias lado a lado, e Porte embaixo, na largura toda.
- **Menus separados:** Finanças, Melhorias e Porte abrem cada um o seu menu, com o próprio título e sem abas para os outros. Também saem os atalhos que levavam de um menu a outro (o "ABRIR" da visão geral e o "VER EM MELHORIAS" de Finanças). Cada assunto se abre pelo seu objeto no escritório.
- **Tela estreita (4:3):** a janela some, porque não cabe ao lado do quadro. O quadro fica.

## Consequências
- Cada coisa tem um lugar fixo no escritório: o mural, o último contrato, o ranking e a visão geral na parede; a sala do projeto e os três menus no centro; as pessoas nas mesas.
- As sub-abas dentro de um mesmo assunto continuam: as abas de Melhorias e as três partes de Finanças.
