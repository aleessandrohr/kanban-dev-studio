# Identidade visual

Decisão de origem: [ADR-0008](../decisions/ADR-0008-identidade-visual-quadro-de-producao.md). Equipe: [ADR-0020](../decisions/ADR-0020-equipe-em-pixel-art-ligada-ao-wip.md).

## Regras
- Paleta em `UI/Theme.cs` (grafite, papel manilha, amarelo de segurança, verde/vermelho de sinal). Nada de cor solta no código.
- Fontes OFL em `Assets/_Project/Resources/Fonts`: Big Shoulders (títulos e botões), Work Sans (texto), IBM Plex Mono (números e rótulos). Licenças em `docs/licenses/`.
- Cantos retos, sombra dura deslocada, faixa zebrada **só** para limite de WIP. Sem emoji, sem gradiente, sem ícones decorativos.
- Todo asset novo entra em [LICENSES.md](../LICENSES.md).

## Espaçamento da interface

Use uma grade de 8 unidades no Canvas de referência para alinhar grupos, colunas e ações. Ajustes de 4 unidades servem para detalhes como ícone e rótulo, ou alinhamento óptico. Linhas e bordas podem ser mais finas.

| Distância | Aplicação |
|---|---|
| 4 a 8 | Entre textos ou elementos que formam uma unidade, como nome e valor. |
| 16 | Entre blocos de uma mesma seção, como os quadrados de produção. |
| 24 a 32 | Entre seções independentes ou colunas do mesmo painel. |
| 32 a 48 | Margens internas do modal e separação do rodapé quando couber. |

- Alinhe título, conteúdo e ações da mesma coluna à mesma borda. Componentes repetidos usam a mesma largura e altura.
- Dimensione pelo maior estado. Confira o texto mais longo, a fileira cheia de efeitos, o estado vazio e o detalhe aberto. Dê altura ao texto antes de reduzir a fonte.
- Detalhes de hover usam uma faixa livre. No perfil, deixe pelo menos 8 unidades entre a fileira e o detalhe e 16 unidades entre o fim do detalhe e a seção seguinte.
- No Kanban, o hover da equipe mostra situação, produção, energia e cartão atribuído. Use a área de avisos do rodapé para o resumo. Restaure o aviso ao sair do hover e mantenha a ação de encerrar a semana acessível.
- Confira as resoluções previstas na [definição de pronto](../development/definition-of-done.md) quando largura ou altura do conteúdo mudar.

## Fechamento de janelas

Esc fecha a janela dispensável mais à frente. Briefing, resultado e decisões obrigatórias seguem pelos próprios botões. Em uma confirmação de demissão, o primeiro Esc cancela a confirmação e mantém o perfil aberto.

## Personagens
- Equipe em pixel art de 16 × 20 desenhada em `UI/Crew.cs`, com filtro Point e contorno grafite. O perfil amplia o sprite da equipe.
- Móveis e objetos de `OfficeProps` usam as dimensões originais de cada desenho.
- O boneco sempre mostra um estado do jogo (trabalhando, livre, pronto, travado, ausente). Nada de personagem só enfeite.
- A *character bible* (senioridade, mentor, silhuetas) entra em `design/personagens.md` na Fase 1 do [plano](../plans/reformulacao.md).
