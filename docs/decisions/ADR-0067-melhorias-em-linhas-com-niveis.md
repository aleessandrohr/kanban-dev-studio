# ADR-0067: Melhorias em linhas com níveis, sem nada de graça

- **Status:** Aceito; implementado em 18/11/2026 (beta.36). Pagamento e IA revistos em [ADR-0071](ADR-0071-melhorias-so-compra-ia-num-cartao-e-seletor.md): toda linha é compra, e a IA virou um cartão de plano mais a linha Segurança da IA
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 3](../plans/ajustes-parte-3.md), parte U). Pediu:
  - nada já assinado ou comprado ao fundar a empresa;
  - abas só por tipo de melhoria;
  - cada melhoria como um cartão, com vantagens, desvantagens, custo e um ícone;
  - comprar e depois fazer o upgrade para o próximo estágio, conforme o porte da empresa;
  - algumas melhorias só aparecem a partir de certo porte.
- **Relacionado a:** ADR-0053, ADR-0056 e ADR-0057 (ferramentas, stack e processos), ADR-0055 (porte)

## Contexto
Até a beta.35 a tela listava 33 itens soltos em quatro abas que misturavam forma de pagamento (Licenças) com assunto (Infraestrutura, IA, Práticas). O repositório e o chat vinham assinados, e o quadro Kanban e os avisos do dia apareciam como "práticas compradas" que ninguém podia comprar.

## Decisão
- **Sem nada de graça.** A empresa nova não tem licença nem compra. O projeto que pede o repositório, a nuvem ou os testes automatizados assina a licença ao ser aceito ("ACEITAR E ASSINAR GIT"); se o porte ainda não libera a licença, o botão diz qual falta e em que porte. O quadro Kanban e os avisos do dia saem do catálogo: são o jogo, não melhoria.
- **Cinco abas por tipo:** Equipe, Qualidade, Fluxo e métricas, Infraestrutura e IA.
- **12 linhas com níveis (13 com a Automação da escala, na beta.37).** Os 31 itens viram níveis de linhas. Cada nível soma ao anterior, com o mesmo efeito e o mesmo preço de antes:

| Aba | Linha | Níveis (porte que libera) |
|---|---|---|
| Infraestrutura | Código e versão | I Repositório Git e CI (garagem) |
| Infraestrutura | Hospedagem | I Nuvem (garagem) |
| Infraestrutura | Entrega contínua | I Nobreak (garagem) · II CI/CD (pequena) · III Plataforma interna (gigante) |
| Infraestrutura | Gestão financeira | I ERP (micro) |
| Equipe | Bem-estar | I Copa (micro) · II Mesas ergonômicas (pequena) · III Sala de descanso (média) · IV Escritório híbrido (gigante) |
| Equipe | Comunicação | I Chat (garagem) · II Wiki (garagem) · III Dev na nuvem (média) |
| Equipe | Crescimento da equipe | I Retrospectiva (pequena) · II Mentoria (pequena) · III Programação em par (grande) |
| Qualidade | Revisão de código | I Pull Request (micro) · II Análise estática (pequena) |
| Qualidade | Testes e produção | I Testes automatizados (pequena) · II Homologação (média) · III Deploy canário (grande) · IV Monitoramento (grande) |
| Qualidade | Validação com o cliente | I Definição de Pronto (micro) · II Protótipo (micro) · III Kanban de portfólio (gigante) |
| Fluxo e métricas | Visão do fluxo | I Alerta de parado (micro) · II CFD (média) · III Monte Carlo (média) |
| Fluxo e métricas | Automação da escala (beta.37, ADR-0068) | I Dev (micro) · II QA (pequena) · III Code Review (média) |
| IA | Ferramentas de IA | I Chat de IA (garagem) · II Revisão por IA (pequena) · III IA treinada (grande) |

- **Duas travas pelo porte:** a linha aparece no porte do nível I (antes disso, o cartão fica apagado, com "LIBERA: <porte>"), e cada nível seguinte tem o próprio porte. O nível só entra com o anterior na empresa.
- **Cartão por linha:** ícone em pixel art desenhado no código, nome, o problema que a linha resolve, blocos I, II, III com os níveis que a empresa tem, o nível atual e o próximo com vantagem (+), desvantagem (−), custo e o botão (comprar, assinar, upgrade ou o porte que libera). A licença do nível mais alto pode ser cancelada; a de baixo, não, enquanto houver nível acima.
- **Saves antigos:** a linha fica no nível mais alto que a empresa já tinha, mesmo sem os de baixo; o próximo é o seguinte a esse. Repositório e chat assinados continuam assinados.

## Consequências
- Cai a regra do ADR-0057 de ter item novo em todas as abas em todo porte. Fica: todo porte, da micro ao gigante, libera algum nível.
- A empresa nova não tem o chat (+10 na troca de cartão) de graça: o começo fica um pouco mais lento, e a licença sai 2 por pessoa por dia mais barata.
- Testes em `ToolsTests.cs`.
