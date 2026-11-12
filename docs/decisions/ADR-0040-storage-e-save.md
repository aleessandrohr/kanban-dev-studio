# ADR-0040: Storage no navegador e arquivo no Windows

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário (ideia 5: no navegador usar storage e no Windows criar o arquivo de log)
- **Relacionado a:** [ADR-0012](ADR-0012-webgl-como-alvo-principal.md), [ADR-0026](ADR-0026-falencia-definitiva.md), Fase 5

## Contexto
O Windows já grava o JSON de cada partida em `persistentDataPath/sessions` (`SessionExporter`). No navegador o registro só pode ser baixado; não há save de progresso.

## Decisão
- Interface `IStorage` em `Core/Storage/` (`Read`, `Write`, `Delete`, `List`):
  - **WebGL:** `WebStorage` usa `localStorage` pelo `.jslib`, com tratamento de cota cheia e de navegador sem storage.
  - **Windows e Editor:** `FileStorage` em arquivos dentro de `persistentDataPath`.
- Chaves: `save/campaign` (campanha atual), `history` (resumos), `sessions/<id>` (registro da partida).
- No navegador, guardar só os **20 registros mais recentes**; o botão "Baixar registro" continua para a validação.
- Save versionado (`kanban-factory/save-v1`); versão desconhecida não é carregada e o jogo avisa.
- Save automático ao fim de cada dia e ao entrar no escritório (só para continuar; sem voltar atrás, conforme a falência definitiva).

## Conceito de Kanban
Nenhum; é infraestrutura para a campanha e para o histórico.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| `localStorage` pelo `.jslib` (escolhida) | Simples, já há `.jslib` no projeto | Limite de ~5 MB |
| `PlayerPrefs` no WebGL | Sem `.jslib` | Mesmo limite, menos controle sobre chaves |
| IndexedDB | Mais espaço | Assíncrono e mais complexo, sem necessidade hoje |

## Consequências
- **Testes:** EditMode com `IStorage` em memória (save → load → estado igual; versão errada recusada; limite de 20 registros); teste manual no build WebGL.
