# ADR-0039: Escritório em duas etapas

- **Status:** Aceito; revisado pelo [ADR-0043](ADR-0043-escritorio-como-hub.md) (escritório mínimo em 2D já na Fase 6.5)
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 6: visão geral dos jogadores numa mesa, como num tycoon, com mais opções de gerenciamento)
- **Relacionado a:** [ADR-0021](ADR-0021-campanha-de-projetos.md), Fases 8 e 11

## Decisão
- **Etapa 1 (Fase 8), tela funcional:** o escritório entre projetos reúne resultado do projeto, mural, equipe (contratar, promover, demitir), banco e ranking, em painéis no estilo atual.
- **Etapa 2 (Fase 11), visão do escritório:** cena em pixel art com cada pessoa na sua mesa, mostrando estado (trabalhando, livre, cansado, usando IA), acessível também durante o projeto como alternativa ao quadro. *Revisado pelo [ADR-0043](ADR-0043-escritorio-como-hub.md) e pelo [ADR-0044](ADR-0044-preparacao-para-distribuicao.md): a visão durante o projeto não entra, porque o quadro já mostra cada pessoa e o estado dela.*
- O gênero tycoon é inspiração de formato; a arte e a interface seguem a identidade própria do jogo, sem copiar outro jogo.
- **O quadro Kanban continua sendo a tela principal do projeto.** O escritório mostra pessoas; o quadro mostra o fluxo.

## Conceito de Kanban
Visualizar o fluxo também pelo lado das pessoas (quem está sobrecarregado, quem está livre).

## Consequências
- **Positivas:** a etapa 1 entrega a campanha sem esperar a arte.
- **Negativas e custos:** a etapa 2 é a parte mais cara de arte do plano.
- **Testes:** PlayMode de fumaça das telas; o estado mostrado na mesa vem do mesmo modelo do quadro.
