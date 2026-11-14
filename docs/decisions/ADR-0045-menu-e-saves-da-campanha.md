# ADR-0045: O jogo é a campanha — menu novo e um save por empresa

- **Status:** Aceito; implementado em 13/11/2026 (ajustes, parte 1)
- **Data:** 2026-11-13
- **Origem:** usuário ("o jogar por si só vai gerar um modo campanha e tem que ter a opção de carregar um save")
- **Relacionado a:** [ADR-0028](ADR-0028-modos-tutorial-campanha-e-avulso.md) (revisado), [ADR-0040](ADR-0040-storage-e-save.md), [ADR-0041](ADR-0041-historico-e-conquistas.md), [ADR-0042](ADR-0042-creditos.md), [ADR-0043](ADR-0043-escritorio-como-hub.md)

## Contexto
O menu ainda era o da versão 1: dificuldade, Partida rápida (modo clássico ou com equipe), semente, Tutorial e Como jogar, com a Campanha como mais um botão. O objetivo do jogo passou a ser a gestão de uma empresa de software com o quadro Kanban como operação; o menu precisava levar direto para isso. A campanha guardava um save só.

## Decisão
- **Menu:** JOGAR (continua o último save; sem save, abre a fundação da empresa), NOVA CAMPANHA, CARREGAR, CRÉDITOS, OPÇÕES e SAIR (só no Windows). À direita, o cartão do último save (nome, dificuldade, ranking, caixa, dívida, reputação, contratos, situação) com a equipe dele.
- **Fundar empresa:** o jogador dá o nome (até 22 letras, em caixa alta) e escolhe a dificuldade, que fica fixa na campanha. A escolha de dificuldade saiu do menu e do escritório.
- **Saves:** um por empresa em `companies/<id>`, índice em `companies/index` e o último aberto em `companies/last`. CARREGAR lista todos (mais recente primeiro), abre ou apaga (dois cliques). O save único antigo (`company`) é migrado sozinho. A empresa falida continua salva (base para as estatísticas por empresa).
- **Em espera:** o Tutorial (vai nascer depois da fundação, com o mentor explicando o começo, quando as telas da campanha estabilizarem) e o Histórico (vai mostrar estatísticas e conquistas por empresa). O código fica; só saem do menu. Como jogar e semente saem.
- **Validação em sala:** a Partida rápida com equipe e semente 2026 e o Tutorial continuam no build, abertos pela URL (`?validacao`, `?tutorial`) ou pela linha de comando (`-validacao`, `-tutorial`), para o [protocolo](../product/validacao/protocolo.md) continuar valendo. O modo clássico segue coberto pelo golden master e pelo `?autoplay`.
- **Som:** as cenas não tinham `AudioListener` (câmera criada por código), por isso o jogo não tocava som. O serviço de áudio passa a criar o ouvinte junto com ele.

## Conceito de Kanban
Nenhum novo. Concentra o jogo na camada gerencial (contratos, capacidade, equipe) sem tirar o quadro, que continua sendo onde o projeto acontece.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Menu com a campanha e saves por empresa (escolhida) | Um caminho claro; várias empresas para comparar | A Partida rápida some da vista; a validação usa URL |
| Manter a Partida rápida no menu | Validação sem URL | Dois jogos no mesmo menu; o pedido era a campanha como o jogo |
| Um save só | Mais simples | Fundar outra empresa apagaria a anterior e as estatísticas por empresa |

## Consequências
- **Positivas:** o primeiro clique já é o jogo; cada empresa guarda sua história.
- **Negativas e custos:** quem aplica a validação precisa do link com `?validacao`; Tutorial e Histórico ficam sem entrada até serem refeitos.
- **Ações:** tutorial pós-fundação e histórico por empresa nas próximas partes dos ajustes.
