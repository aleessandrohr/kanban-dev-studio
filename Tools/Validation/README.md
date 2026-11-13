# Tools/Validation — análise das rodadas com pessoas

Resume o que a equipe coletou na validação ([protocolo](../../docs/product/validacao/protocolo.md)). Não gera, completa nem estima dado nenhum.

```
dotnet run --project Tools/Validation -- sessoes <pasta-dos-json> [pasta-de-saida]
dotnet run --project Tools/Validation -- respostas <respostas.csv> [pasta-de-saida]
dotnet run --project Tools/Validation -- exemplo
```

| Comando | Lê | Mostra | Grava |
|---|---|---|---|
| `sessoes` | Os `.json` baixados na tela final | Por versão, modo e dificuldade: pontuação, estrelas, quem entregou tudo, erros por conceito, dicas, partidas com a mesma semente | `sessoes.csv` |
| `respostas` | O CSV do formulário (cabeçalho no protocolo) | Por rodada: GameES Q1–Q8 (n, média, mediana, % 4–5; Q7 à parte); teste de Kanban pré × pós (notas, diferença, ganho normalizado, acertos por questão) | `meega_itens.csv`, entrada para o script oficial do MEEGA+ em R |
| `exemplo` | `exemplo/` (dados **fictícios**) | As duas análises, para conferir a ferramenta | Na pasta temporária do sistema |

- O gabarito do teste fica em `Program.Gabarito` e precisa bater com [teste-de-kanban.md](../../docs/product/validacao/teste-de-kanban.md) (versão em `Program.TestVersion`).
- Quem deixou alguma questão do teste em branco fica fora da comparação pré × pós; "não sei" (`E`) conta como erro.
- O nível de qualidade do MEEGA+ sai do script oficial (Teoria de Resposta ao Item), não desta ferramenta.
