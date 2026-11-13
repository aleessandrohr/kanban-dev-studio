# ADR-0029: Só português, textos fora do código e validação com MEEGA+

- **Status:** Aceito
- **Data:** 2026-11-12
- **Origem:** usuário
- **Relacionado a:** [ADR-0028](ADR-0028-modos-tutorial-campanha-e-avulso.md), [ADR-0011](ADR-0011-formulario-e-paper-sem-resultados-inventados.md), Fases 11 e 12

## Decisão
- **Idioma:** só pt-BR por enquanto. Os textos saem do código para tabelas, para não travar uma tradução futura. *Implementação (Fase 11, [ADR-0044](ADR-0044-preparacao-para-distribuicao.md)): `Resources/Text/pt-BR.txt`, migrado por tela.*
- **Validação da nova versão:** no modo avulso, Q1–Q8 do GameES (para comparar com a versão anterior) + **MEEGA+** + **pré/pós-teste curto de Kanban**, para medir aprendizagem e não só percepção. Resultados só com dados reais.

## Consequências
- **Negativas e custos:** mais instrumentos para aplicar e analisar; o paper ganha uma seção de método maior.
- **Ações:** atualizar `formulario-validacao.md` e `paper/main.tex` na Fase 12. *Feito em 13/11/2026 (instrumentos em [validacao/](../product/validacao/protocolo.md)); resultados aguardam as rodadas.*
