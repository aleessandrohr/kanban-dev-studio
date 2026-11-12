# Identidade visual

Decisão de origem: [ADR-0008](../decisions/ADR-0008-identidade-visual-quadro-de-producao.md). Equipe: [ADR-0020](../decisions/ADR-0020-equipe-em-pixel-art-ligada-ao-wip.md).

## Regras
- Paleta em `UI/Theme.cs` (grafite, papel manilha, amarelo de segurança, verde/vermelho de sinal). Nada de cor solta no código.
- Fontes OFL em `Assets/_Project/Resources/Fonts`: Big Shoulders (títulos e botões), Work Sans (texto), IBM Plex Mono (números e rótulos). Licenças em `docs/licenses/`.
- Cantos retos, sombra dura deslocada, faixa zebrada **só** para limite de WIP. Sem emoji, sem gradiente, sem ícones decorativos.
- Todo asset novo entra em [LICENSES.md](../LICENSES.md).

## Personagens
- Equipe em pixel art 16x20 desenhada em `UI/Crew.cs` (escala inteira, filtro Point, contorno grafite): hoje uma pessoa por vaga de WIP.
- O boneco sempre mostra um estado do jogo (trabalhando, livre, pronto, travado, ausente). Nada de personagem só enfeite.
- A *character bible* (senioridade, mentor, silhuetas) entra em `design/personagens.md` na Fase 1 do [plano](../plans/reformulacao.md).
