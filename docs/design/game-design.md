# Documento de design do jogo (GDD)

Versão curta, para guiar a reformulação. Detalhe de regras e números: [requisitos](../product/requisitos.md). Por que ensina: [proposta educativa](../product/proposta-educativa.md). Resumo de uma página: [one-pager](../product/one-pager.md).

## Visão
Você dirige uma empresa de software. Escolhe projetos, monta a equipe e organiza o trabalho num quadro Kanban. Entregar com qualidade e no prazo aumenta a reputação. Atrasos e retrabalho consomem caixa e energia da equipe. O contrato pode gerar multa.

**Público:** estudantes de Engenharia de Software e iniciantes em métodos ágeis. **Plataforma:** navegador (WebGL), Windows como alternativa. **Sessão:** um projeto em 10–20 minutos.

## Pilares
1. **As regras do Kanban são as regras do jogo.** Nada é decorado; tudo é jogado.
2. **Errar ensina.** Cada erro mostra o conceito e o que fazer.
3. **Decisões com custo visível.** Dinheiro, prazo, pessoas e qualidade sempre na tela.
4. **Identidade própria.** Quadro de produção, pixel art com função, nada de enfeite ([visual-identity](visual-identity.md)).

## MDA (mecânica → dinâmica → estética)
| Mecânica (regra) | Dinâmica (o que acontece jogando) | Estética (o que o jogador sente) |
|---|---|---|
| Limite de WIP por coluna e por dev | Gargalos aparecem; terminar antes de começar compensa | Desafio, domínio |
| Puxar cartão liberado, encerrar a semana | Ritmo de turnos, planejamento | Controle, satisfação de fluxo |
| Eventos de decisão e contratempos | Imprevistos obrigam a escolher prioridades | Tensão, descoberta |
| Mural de propostas e previsão | Escolher o tamanho do compromisso | Risco, ambição |
| Caixa e falência (sem banco desde a beta.76) | Caixa negativo no fim do contrato é falência | Pressão, consequência |
| Pontos, estrelas, medalhas, ranking | Querer jogar de novo melhor | Conquista, competição |
| Mentor e tutorial | Aprender cada conceito na hora certa | Acolhimento, clareza |

## Core loop
**Partida da campanha (um projeto):** ler o quadro → puxar cartões respeitando o WIP e atribuir as pessoas → encerrar a semana (a equipe trabalha e o jogo aplica custos e riscos) → decidir eventos → ver o feedback → entregar.

**Campanha (meta loop):** escritório → escolher proposta no mural → conferir o aceite no briefing → jogar o projeto → receber a parcela no aceite de fase, quando houver → fechar o projeto → gerenciar caixa, equipe e posição no ranking ([ADR-0021](../decisions/ADR-0021-campanha-de-projetos.md), [ADR-0088](../decisions/ADR-0088-aceite-acerto-e-reputacao.md)).

A campanha começa na Startup. A escolha da proposta define o risco dentro de cada porte. À medida que o escopo e o trabalho crescem, promover aumenta a produção individual e contratar amplia o trabalho em paralelo. [ADR-0103](../decisions/ADR-0103-progressao-pelo-porte-e-leitura-da-campanha.md)

## Curva de conceitos
| Projeto | Conceito novo | Mecânica que o cobra |
|---|---|---|
| P1 | Fluxo puxado | Colunas em ordem, 2 devs |
| P2 | Limite de WIP e gargalo | WIP pelo tamanho da equipe da área, folga para quem está parado, hora extra como custo do atraso |
| P3 | Definição de pronto | Bugs depois da entrega, coluna de testes |
| P4 | Classes de serviço | Urgente e crítico com prazo |
| P5 | Políticas explícitas | Coluna nova (Code Review ou Deploy), equipe maior |
| P6 | Qualidade com aceleração | IA no desenvolvimento |

## Modos
Tutorial (com mentor), Campanha (sozinho) e Avulso (semente fixa, validação). Ver [ADR-0028](../decisions/ADR-0028-modos-tutorial-campanha-e-avulso.md).

## Fora do escopo por enquanto
Multijogador, ranking online, celular, monetização, outros idiomas.
