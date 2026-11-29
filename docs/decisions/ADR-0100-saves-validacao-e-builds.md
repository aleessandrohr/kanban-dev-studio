# ADR-0100 — Saves de desenvolvimento e validação por impacto

- **Data** 2026-11-23
- **Status** Aceito para a beta.72
- **Origem** Pedido de simplificar o desenvolvimento e dispensar compatibilidade de saves anteriores ao lançamento.
- **Relacionado** [ADR-0045](ADR-0045-menu-e-saves-da-campanha.md), [ADR-0046](ADR-0046-nome-kanban-dev-studio.md) e [ADR-0082](ADR-0082-projeto-continua-cafe-e-ordem-da-fila.md).

O jogo abre o último slot semanal com o esquema aceito. Se o slot indicado for incompatível, oferece a empresa compatível mais recente do índice. A leitura deixa os saves anteriores no lugar. A migração do slot único e da pasta do nome antigo sai do carregamento. Essa decisão substitui esses trechos do histórico e preserva o diário como fonte da retomada do contrato.

A partida reproduz também a mudança excepcional de escala feita pelo jogador automático. Registrar a jogada evita reabrir uma fase com progresso diferente do que a interface mostrou. A escala comprada continua seguindo as regras do contrato.

O comando de validação seleciona o simulador, EditMode ou PlayMode pelo impacto. Builds normais usam as cenas existentes e a versão de `GameVersion`. A regeneração de cenas continua disponível para tarefas de configuração.
