# ADR-0052: Objetos do cenário clicáveis e equipe andando pelo escritório

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2F)
- **Data:** 2026-11-14
- **Origem:** usuário ("deixar também a tela inicial com mais coisas de empresa, elementos de cenário visual e interações dinâmicas com os devs [...] tudo isso coloque em objetos do cenário pra clicar e ficar mais interativo como cara de cenário")
- **Relacionado a:** [ADR-0043](ADR-0043-escritorio-como-hub.md), [ADR-0051](ADR-0051-rh-xp-promocao-e-propostas-pela-equipe.md)

## Contexto
No escritório, o banco e o RH eram retângulos de botão no chão, e o café, a planta e a estante eram só desenho. Só uma pessoa por vez ia ao café, sem falar nada. O menu tinha o quadro, uma planta e a equipe.

## Decisão
- **Objeto clicável (`UI/SceneObject`):** área com o desenho em pixel art. Ao passar o mouse, ganha moldura amarela, cresce um pouco e mostra uma etiqueta com o que faz. O clique continua sendo um `Button`, para os testes e o teclado.
- **Escritório:**
  - A **mesa do banco** (cofre, notas e calculadora) e a **mesa do RH** (arquivo, pastas e crachá) viram objetos com placa de título e situação.
  - O **mural** e a **porta da sala do projeto** ganham o mesmo destaque. A porta inteira é clicável quando há projeto.
  - **Servidor** (com luzes piscando) e **estante:** o clique mostra uma dica curta na barra de baixo, sobre Deploy e sobre a regra de cada coluna.
  - **Café:** manda alguém para uma pausa e lembra que descanso é stamina no quadro.
- **Equipe andando:** entre projetos, uma pessoa por vez vai ao café, ao mural, à mesa de um colega ou ao servidor. Lá fala uma frase curta num balão e volta. As frases estão na tabela de textos.
- **Menu:** o chão ganha o servidor piscando e a recepção, ao lado do quadro e da planta.
- Nada disso muda números da empresa.

## Conceito de Kanban
- **Política explícita:** a dica da estante liga documentação à regra de entrada e saída de cada coluna.
- **Ritmo sustentável:** a dica do café liga pausa a stamina.
- **Valor entregue:** a dica do servidor lembra que o cartão só gera valor em produção.
- As falas reforçam práticas, como pedir revisão, terminar antes de puxar outro cartão e o ajuste pedido pelo cliente.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Objetos desenhados com destaque e etiqueta (escolhida) | Cara de cenário e continua claro o que se clica | Mais código de UI |
| Manter botões retangulares | Simples | Não atende ao pedido |
| Menu de ícones flutuante | Rápido de achar | Tira a sensação de lugar |

## Consequências
- **Positivas:** o escritório parece um lugar, e as dicas curtas trazem conceitos sem abrir painel.
- **Negativas e custos:** em telas 4:3 com equipe grande, a recepção do menu pode ficar perto das mesas. O quadro de metas ficou para a parte G, junto com os upgrades do quadro.
