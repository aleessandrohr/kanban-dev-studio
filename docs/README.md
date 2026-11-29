# Documentação do Kanban Dev Studio

Documentação técnica, de produto e de design do jogo. O que existe, o que está planejado e o que não se aplica estão em [DOCUMENTATION_ROADMAP.md](DOCUMENTATION_ROADMAP.md).

## Por onde começar
- **O que é o jogo:** [product/one-pager.md](product/one-pager.md)
- **Por que ele ensina Kanban:** [product/proposta-educativa.md](product/proposta-educativa.md)
- **Como o código está dividido:** [architecture/system-architecture.md](architecture/system-architecture.md)
- **Rodar e publicar:** [operations/development-setup.md](operations/development-setup.md), [operations/build-and-deployment.md](operations/build-and-deployment.md)
- **Plano em andamento:** [Polimento e validação](plans/polimento-e-validacao.md).
- **Agente novo:** [Instruções do projeto](../AGENTS.md). O [handoff da beta.53](handoff/briefing-para-agentes.md) registra o contexto histórico.
- **Revisão do jogo e campanha semanal** — [ajustes, parte 7](plans/ajustes-parte-7.md) e [ADR-0083](decisions/ADR-0083-campanha-semanal.md).
- **Contratos vivos (beta.78 a beta.84)** — [ajustes, parte 8](plans/ajustes-parte-8.md) e [ADR-0106](decisions/ADR-0106-contratos-vivos-eventos-como-trocas-e-entrega-ao-cliente.md): eventos como trocas, eventos do quadro, entrega ao cliente, efeitos e áudio.

## Seções
| Pasta | Conteúdo |
|---|---|
| [product/](product/) | One-pager, requisitos (RF/RNF), proposta educativa, [política de privacidade](product/politica-de-privacidade.md), [validação com pessoas](product/validacao/protocolo.md) |
| [architecture/](architecture/) | Camadas, dependências, fluxo de uma partida; modelo de domínio (Fase 2) |
| [design/](design/) | Identidade visual, padrões de projeto, GDD e personagens |
| [standards/](standards/) | Estrutura do código, nomes, pastas, formatação; testes (Fase 4) |
| [development/](development/) | Fluxo com sprints, definição de pronto, git e commits, uso de IA, status da Fase 1 |
| [operations/](operations/) | Ambiente, build, publicação, solução de problemas |
| [decisions/](decisions/README.md) | Registros de decisão (ADRs) |
| [plans/](plans/) | [Polimento e validação](plans/polimento-e-validacao.md), [reformulação](plans/reformulacao.md) e planos históricos |

Arquivos na raiz: [CHANGELOG.md](CHANGELOG.md) (mudanças do jogo) e [LICENSES.md](LICENSES.md) (assets e licenças, com os textos em `licenses/`).

Fora do repositório, na pasta da faculdade (`Documents\Codex\faculdade\engenharia-de-software\t2-p2-kanban-game\`): paper SBC (`paper/`), Scrum visual (`scrum/`), formulário de validação e changelog da atividade.

## Convenções desta pasta
- **Idioma:** português; termos técnicos ficam em inglês quando é o uso comum (build, asset, ScriptableObject).
- **Atual × planejado:** cada documento separa o estado atual do que está planejado, e o planejado aponta a fase do plano.
- **Sem duplicação:** cada informação vive em um lugar só; os outros documentos apontam para ele.
- **Sem dados pessoais:** os registros JSON não guardam dados de quem joga; resultados de validação só com dados reais ([ADR-0011](decisions/ADR-0011-formulario-e-paper-sem-resultados-inventados.md)).
- **Se o código contradisser um documento:** corrigir o documento no mesmo commit.
