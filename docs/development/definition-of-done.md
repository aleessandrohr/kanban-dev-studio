# Definição de pronto

Uma tarefa está pronta quando todos os itens que se aplicam a ela estão cumpridos.

## Sempre
- [ ] Testes EditMode passam (comando em [build-and-deployment](../operations/build-and-deployment.md)).
- [ ] `dotnet format whitespace Assets/_Project --folder --verify-no-changes` passa, e o diff não reformata arquivos não relacionados ([lint-and-format](../standards/lint-and-format.md)).
- [ ] O código segue o [checklist de revisão](../standards/code-structure.md#10-checklist-de-revisão).
- [ ] Sem `Debug.Log` de depuração, código morto ou `using` sem uso.
- [ ] A documentação afetada está atualizada e o plano mostra a situação real.

## Regra de jogo nova ou alterada
- [ ] Tem teste EditMode no núcleo `Gameplay`, incluindo o caso de erro.
- [ ] Aparece no `FeedbackLog` (e no JSON, se for dado de validação).
- [ ] Ocupa uma linha da tabela de práticas da [proposta educativa](../product/proposta-educativa.md) ou o ADR explica por que não.
- [ ] O golden master foi atualizado de propósito, com o motivo no commit (Fase 3 em diante).
- [ ] [Requisitos](../product/requisitos.md) atualizados.

## Mudança visual
- [ ] Usa só a paleta de `Theme.cs` e as regras de [visual-identity](../design/visual-identity.md) e [personagens](../design/personagens.md).
- [ ] Conferida no build WebGL em 1920x1080 e numa janela menor.
- [ ] Texto legível; nada de informação só por cor.

## Build ou publicação
- [ ] Build WebGL gerado e testado no navegador local antes de desligar o servidor.
- [ ] Asset novo registrado em [LICENSES.md](../LICENSES.md).
