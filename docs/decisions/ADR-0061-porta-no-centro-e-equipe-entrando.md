# ADR-0061: Porta no centro, menus na parede e a equipe entrando e saindo

- **Status:** Aceito; implementado em 15/11/2026 (beta.30)
- **Data:** 2026-11-15
- **Origem:** usuário: "no lugar da janela fiquem os itens de melhoria e finanças, e entrar no projeto no centro da tela; ao entrar, uma animação dos devs entrando, e ao sair (voltando para essa tela) eles saindo da porta"
- **Muda:** [ADR-0059](ADR-0059-coluna-central-e-fluxo-de-caixa.md) e [ADR-0060](ADR-0060-visao-geral-na-parede-e-menus-separados.md)

## Revisão da linha 1.0

O centro do escritório passou a abrigar **Copa e Descanso**, com móveis que evoluem pelas melhorias de Energia. Aceitar uma proposta no Mural leva direto ao quadro. O retorno após o acerto e a retomada pelo menu seguem o [ADR-0106](ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md). A decisão original sobre a porta e sua animação fica no histórico abaixo.

## Decisão
- **Parede:** a janela sai. No lugar dela ficam os blocos de Finanças, Melhorias e Porte, um embaixo do outro, cada um com um resumo de duas linhas que fica amarelo quando algo pede atenção.
- **Tela estreita (4:3):** os blocos não cabem ao lado do quadro de visão geral. Eles descem para baixo da porta, lado a lado e sem o ícone.
- **Porta:** o centro do chão fica só com a porta da sala do projeto, maior (400 × 270), com o cliente, o botão de entrar, o vidro e a maçaneta.
- **Entrada:** clicar em entrar, ou aceitar uma proposta no mural, faz cada pessoa levantar da mesa e andar até a porta, uma depois da outra. Quando a última entra, o quadro abre.
- **Volta:** ao voltar do quadro para o escritório, a equipe sai pela porta e cada pessoa anda até a sua mesa.
- **Durante a animação:**
  - um véu transparente segura os cliques;
  - as idas ao café ficam pausadas;
  - a porta aparece aberta (folha escura).
- **Detecção da volta:** o escritório sabe que voltou do quadro porque `GameSession.OfficeRun` ainda está ligado. Ele desliga a marca ao abrir.

## Consequências
- Entrar no projeto leva cerca de um segundo e meio a mais, o tempo da equipe chegar à porta.
- A fumaça do mural espera a cena do quadro abrir, em vez de contar dois quadros.
- É só ambiente: nenhum número do jogo muda, e o golden master não é afetado.
