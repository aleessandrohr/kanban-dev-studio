# Formatação

A formatação é definida no `.editorconfig` da raiz do projeto e aplicada pelo `dotnet format` (.NET SDK 10). O Visual Studio e o Rider leem o mesmo arquivo, então quem salva no IDE já sai formatado.

## Regras principais
- 4 espaços, sem tabulação; fim de linha LF ou CRLF conforme o arquivo, UTF-8.
- Chaves em linha própria (estilo Allman), como o código atual.
- `var` quando o tipo é óbvio pelo lado direito; tipo explícito em números e quando ajuda a leitura.
- `using` fora do namespace, `System` primeiro.
- Linha em branco no fim do arquivo; sem espaços sobrando no fim da linha.

## Comandos
Rodar da raiz do projeto (`C:\Users\topri\Documents\Unity\Kanban`).

```
dotnet format whitespace Assets/_Project --folder --verify-no-changes
dotnet format whitespace Assets/_Project --folder
```

- O primeiro só verifica (é o que entra na [definição de pronto](../development/definition-of-done.md)); o segundo corrige.
- O modo `--folder` não compila o projeto, por isso funciona sem a Unity aberta. Ele cobre espaços, recuo e quebras. Regras de estilo que precisam de compilação (nomes, `var`) ficam no IDE e na revisão ([code-structure](code-structure.md#10-checklist-de-revisão)).
- O `.editorconfig` foi calibrado com o código atual; os 41 ajustes que ele apontava foram aplicados no commit `style: apply editorconfig whitespace rules` (Fase 3). Desde então a verificação passa limpa.
- Formatação geral vai num commit `style` separado ([git-and-commit-conventions](../development/git-and-commit-conventions.md)).
