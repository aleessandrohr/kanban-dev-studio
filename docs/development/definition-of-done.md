# Definição de pronto

Uma tarefa está pronta quando todos os itens que se aplicam a ela estão cumpridos.

## Sempre
- [ ] A validação correspondente à mudança passou e o plano registra revisão, cenário e resultado. Use os [comandos de validação](../operations/build-and-deployment.md#comandos-de-build-e-teste).
- [ ] O diff segue o [padrão de formatação](../standards/lint-and-format.md) e evita reformatações fora do escopo.
- [ ] O código segue o [checklist de revisão](../standards/code-structure.md#10-checklist-de-revisão).
- [ ] Sem `Debug.Log` de depuração, código morto ou `using` sem uso.
- [ ] A documentação afetada está atualizada e o plano mostra a situação real.

## Regra de jogo nova ou alterada
- [ ] Tem teste EditMode no núcleo `Gameplay`, incluindo o caso de erro.
- [ ] Aparece no `FeedbackLog` (e no JSON, se for dado de validação).
- [ ] Ocupa uma linha da tabela de práticas da [proposta educativa](../product/proposta-educativa.md) ou o ADR explica por que não.
- [ ] O golden master foi comparado. Quando o resultado esperado mudou, a mudança foi justificada no commit.
- [ ] [Requisitos](../product/requisitos.md) atualizados.

## Mudança visual
- [ ] Usa só a paleta de `Theme.cs` e as regras de [visual-identity](../design/visual-identity.md) e [personagens](../design/personagens.md).
- [ ] Segue a [escala de espaçamento](../design/visual-identity.md#espaçamento-da-interface). Confira alinhamentos, a maior quantidade de conteúdo e a posição dos detalhes de hover.
- [ ] Mudanças só na aparência, como sprites, cores e espaçamento, foram conferidas na Game View da tela afetada. Essa conferência basta se interação, fluxo e regras continuam iguais.
- [ ] Mudanças que afetam cenas, ações de botões ou fluxos têm verificação PlayMode direcionada. Confira com mouse quando a interação depende de posição, foco ou arrasto.
- [ ] Quando a mudança pode afetar o encaixe entre resoluções, confira em 1920 × 1080 e 1280 × 720.
- [ ] Texto legível; nada de informação só por cor.

## Build ou publicação
- [ ] Build WebGL gerado e testado no navegador local antes de desligar o servidor.
- [ ] Asset novo registrado em [LICENSES.md](../LICENSES.md).
- [ ] No fechamento da rodada, Windows percorre o primeiro contrato. WebGL percorre um contrato de duas fases, incluindo recarga, prorrogação e acerto.
