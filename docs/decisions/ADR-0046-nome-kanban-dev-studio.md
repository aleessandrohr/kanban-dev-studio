# ADR-0046: O jogo passa a se chamar Kanban Dev Studio

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 1)
- **Data:** 2026-11-14
- **Origem:** usuário ("embora o jogo tenha um sistema de gestão, a jogabilidade central ainda deve ser através do kanban")
- **Relacionado a:** [ADR-0045](ADR-0045-menu-e-saves-da-campanha.md), [ADR-0040](ADR-0040-storage-e-save.md), [ADR-0042](ADR-0042-creditos.md)

## Contexto
"Kanban Factory" vinha da fase única da P2/T3 (a "fábrica" de cartões). Com a campanha, o jogo é um estúdio de desenvolvimento de software gerido pelo quadro Kanban. O nome precisava dizer as duas coisas, mantendo o Kanban na frente.

## Decisão
- Nome do jogo: **Kanban Dev Studio**. Aparece no título do menu (KANBAN / DEV STUDIO), na barra do quadro, nas opções, nos créditos, na página do navegador e na janela do Windows.
- Player Settings: empresa `aleessandrohr` (dev solo) e produto `Kanban Dev Studio`; o executável vira `KanbanDevStudio.exe`.
- **Saves no Windows:** a pasta de dados muda junto com empresa e produto (`LocalLow/aleessandrohr/Kanban Dev Studio`). Na primeira abertura, se a pasta nova não tem save, o jogo copia os `.json` da pasta antiga (`LocalLow/Equipe Kanban Factory/Kanban Factory`) e deixa a antiga intacta.
- **Ficam como estão:** os identificadores de código (`KanbanFactory.*`), o prefixo do armazenamento do navegador (`kanban-factory/`, para não perder saves) e o `schema` do JSON da partida (`kanban-factory/session-v5`), que é formato de dado, não nome de vitrine.
- Busca feita em 14/11/2026 não encontrou jogo com esse nome; antes de publicar, conferir de novo em itch.io, Steam e INPI.

## Conceito de Kanban
Nenhum novo; o nome deixa claro que o quadro é o centro da jogabilidade.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Kanban Dev Studio (escolhida) | Kanban na frente, "estúdio" de software, combina com o hub do escritório | Nome mais longo no título |
| Pull Request: Kanban | Trocadilho forte com fluxo puxado | Menos claro para quem não programa |
| Manter Kanban Factory | Nenhuma mudança | Não fala de software nem de gestão de estúdio |

## Consequências
- **Positivas:** nome alinhado com a proposta; saves preservados no Windows e no navegador.
- **Negativas e custos:** o nome antigo continua no código e em documentos históricos (CHANGELOG antigo, ADRs anteriores, paper v1).
