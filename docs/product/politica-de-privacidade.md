# Política de privacidade — Kanban Dev Studio

Atualizada em 14/11/2026. Vale para o jogo no navegador (WebGL) e no Windows. O mesmo texto, resumido, está no jogo em **Opções → Ler a política de privacidade** (chave `privacy.body` em `Assets/_Project/Resources/Text/pt-BR/menu.txt`). Ao mudar uma, mude a outra.

## O que o jogo coleta
Nada. Não há conta, anúncio, rastreamento nem análise de uso, e o jogo não envia dados pela internet. O código não faz nenhuma requisição de rede além de carregar os próprios arquivos do site.

## O que fica no aparelho
| Dado | Chave | Onde |
|---|---|---|
| Histórico de partidas e conquistas | `history` | Navegador: armazenamento local (`localStorage`) do site. Windows: pasta de dados do jogo (`%USERPROFILE%/AppData/LocalLow/aleessandrohr/Kanban Dev Studio`) |
| Campanhas: uma por empresa (nome dado pelo jogador, equipe, caixa, contrato) | `companies/<id>`, `companies/index`, `companies/last` (versões até a beta.12: `company`) | Idem |
| Progresso do tutorial | `tutorial` | Idem |
| Opções (volume, texto, movimento, daily) | `options` | Idem |
| Os 20 registros de partida mais recentes | `sessions/*` | Idem (no Windows, também como arquivo `.json` em `sessions/`) |

Até a beta.13 a pasta do Windows era `LocalLow/Equipe Kanban Factory/Kanban Factory`; na primeira abertura da beta.14 os saves de lá são copiados para a pasta nova e a antiga fica como cópia de segurança (pode ser apagada à mão). Lista mantida em código em `SavedData.Keys` ([SavedData.cs](../../Assets/_Project/Scripts/Core/SavedData.cs)).

## Registro de partida
Arquivo JSON com as jogadas, as decisões e o resultado, a semente e a versão do jogo. Não tem nome, e-mail nem outro dado pessoal. Só sai do aparelho se o jogador baixar o arquivo (botão na tela final) e entregá-lo, por exemplo na validação em sala, com consentimento ([ADR-0011](../decisions/ADR-0011-formulario-e-paper-sem-resultados-inventados.md), [ADR-0029](../decisions/ADR-0029-idioma-e-validacao.md)).

## Hospedagem
O site que publica o jogo (GitHub Pages, itch.io ou outro) pode registrar acessos conforme a política dele. O jogo não acrescenta nada a isso.

## Como apagar
- No jogo: **Opções → Apagar meus dados** (dois cliques). Apaga todas as chaves acima e volta ao primeiro acesso; não mexe em dados de outros sites ou jogos.
- No navegador: limpar os dados do site.
- No Windows: apagar a pasta de dados do jogo.

## Base e contato
Lei Geral de Proteção de Dados (LGPD, Lei 13.709/2018). Dúvidas: fale com o desenvolvedor pelo site que aparece nos Créditos.

## Validação com pessoas (Fase 12)
Os questionários (GameES Q1–Q8, MEEGA+, pré/pós-teste) são aplicados fora do jogo, com termo de consentimento próprio; esta política não cobre esses formulários.
