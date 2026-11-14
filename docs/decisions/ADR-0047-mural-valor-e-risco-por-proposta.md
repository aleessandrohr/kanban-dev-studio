# ADR-0047: Valor e risco por tipo de proposta, previsão só no Fácil

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2A)
- **Data:** 2026-11-14
- **Origem:** usuário ("as propostas seguras precisam ter um retorno bem menor", "o risco está igual pra todos", simulação só nos níveis fáceis)
- **Relacionado a:** [ADR-0022](ADR-0022-dificuldade-define-a-campanha.md), [ADR-0023](ADR-0023-mural-de-propostas.md), [ADR-0035](ADR-0035-salario-e-custo-do-dia.md)

## Contexto
O valor das propostas era fixo (R$ 10.000, 15.000 e 22.000, mais a reputação). A segura dava lucro parecido com a no tamanho, e as três tinham o mesmo risco, o da dificuldade. A previsão por simulação aparecia no Fácil e no Normal, então no Normal o jogador não precisava estimar.

## Decisão
- **Valor pela folha:** folha do dia × dias de trabalho do escopo × margem. Margens: segura 115%, no tamanho 160%, ambiciosa 220%. A ambiciosa tem o escopo da no tamanho em menos dias e paga pelos dias de trabalho do escopo, não pelo prazo. A reputação continua somando até 50%. O valor é arredondado para R$ 50.
- **Risco por proposta:** atraso, bug e contratempo multiplicados por 50% (segura), 100% (no tamanho) e 160% (ambiciosa), com teto de 95%. O cartão mostra RISCO BAIXO, MÉDIO ou ALTO.
- **Previsão por simulação só no Fácil.** Nas outras dificuldades o cartão mostra a conta simples (salários do prazo inteiro e lucro se entregar), que qualquer pessoa faz com os números da proposta.
- **Cartão em blocos:** tipo e risco; cliente; escopo; valor, sinal e multa; a conta dos salários; a simulação ou o aviso de que quem estima é o jogador.

## Conceito de Kanban
Previsão de entrega e capacidade da equipe: no Normal em diante o jogador compara escopo e prazo com a vazão da equipe, sem a simulação pronta.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Valor pela folha (escolhida) | Equilíbrio acompanha a equipe quando ela cresce | O valor muda com contratações |
| Valores fixos com margens novas | Simples | Desequilibra quando a folha muda (partes D e E) |
| Previsão no Fácil e no Normal | Mais ajuda | No Normal o jogador não pratica a estimativa |

## Consequências
- **Positivas:** a segura vira opção de pouco lucro e pouco risco; a ambiciosa paga muito e cobra caro se falhar.
- **Negativas e custos:** números iniciais, a balancear de novo quando a equipe inicial mudar (parte E).
