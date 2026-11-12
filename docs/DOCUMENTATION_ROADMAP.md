# Roadmap da documentação

Estrutura-alvo da pasta `docs/` e situação de cada documento. Um documento só é criado quando há algo real para registrar.

**Legenda**
- ✅ **Criado**: existe e descreve o estado atual.
- ⏳ **Planejado**: será escrito na fase indicada do [plano](plans/reformulacao.md).
- 🔀 **Incorporado**: o conteúdo vive em outro documento.
- ➖ **Não se aplica**: o projeto não tem esse aspecto hoje.

**Situação em 12/11/2026:** Fases 0, 1 e 2 do plano concluídas (ADRs 0030–0042 aceitos); Fase 3 em andamento; próximo ⏳: Fase 4 (testes).

## Estrutura

```
docs/
├── README.md                              ✅
├── DOCUMENTATION_ROADMAP.md               ✅
├── CHANGELOG.md                           ✅
├── LICENSES.md                            ✅ (textos em licenses/)
├── product/
│   ├── one-pager.md                       ✅
│   ├── requisitos.md                      ✅ (Fase 1 do jogo; atualizar a cada fase nova)
│   ├── proposta-educativa.md              ✅
│   └── regras-do-jogo.md                  🔀 requisitos.md e ADR-0009
├── architecture/
│   ├── system-architecture.md             ✅
│   └── domain-model.md                    ✅
├── design/
│   ├── visual-identity.md                 ✅
│   ├── design-patterns.md                 ✅
│   ├── game-design.md                     ✅
│   └── personagens.md                     ✅
├── standards/
│   ├── code-structure.md                  ✅
│   ├── coding-standards.md                ✅
│   ├── naming-conventions.md              ✅
│   ├── file-and-folder-conventions.md     ✅
│   ├── lint-and-format.md                 ✅
│   └── testing-guidelines.md              ⏳ Fase 4
├── development/
│   ├── development-workflow.md            ✅
│   ├── definition-of-done.md              ✅
│   ├── git-and-commit-conventions.md      ✅
│   ├── uso-de-ia.md                       ✅
│   └── status-fase-1.md                   ✅ (histórico)
├── operations/
│   ├── development-setup.md               ✅
│   ├── build-and-deployment.md            ✅
│   ├── troubleshooting.md                 ✅
│   └── environment-configuration.md       ➖
├── backend/                               ➖
├── decisions/
│   ├── README.md                          ✅
│   └── ADR-0001 … ADR-0042                ✅
└── plans/
    ├── reformulacao.md                    ✅
    └── fase-1-p2.md                       ✅ (histórico)
```

## Pendentes e gatilhos
| Documento | Status | Gatilho / destino |
|---|---|---|
| `product/regras-do-jogo.md` | 🔀 | Regras e números em [requisitos](product/requisitos.md) e [ADR-0009](decisions/ADR-0009-regras-e-numeros-da-fase-1.md). |
| `operations/environment-configuration.md` | ➖ | O jogo não usa variáveis de ambiente nem segredos. |
| `backend/` | ➖ | Não há servidor: hospedagem estática (GitHub Pages). Reavaliar se surgir ranking online. |
| Demais ⏳ | ⏳ | Na fase indicada na árvore acima. |

## Manutenção
- **Ao concluir uma fase do plano:** atualizar os documentos afetados, este roadmap e a tabela de situação do plano.
- **Ao criar um documento planejado:** trocar ⏳ por ✅.
- **Nova decisão estrutural:** próximo ADR livre com o [template](decisions/ADR-0001-template.md).
