# ADR-0018: Arquivos do WebGL com nome pelo conteúdo

- **Status:** Aceito
- **Data:** 2026-10-30
- **Origem:** IA, a partir de erro relatado pelo usuário no site publicado.
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-017

## Contexto
`RangeError: Maximum call stack size exceeded` ao abrir o site logo depois de publicar o build do Pesadelo. Os arquivos no servidor estavam corretos, e o site abria em navegador sem cache. As cinco posições do erro caem nas funções do `.wasm` do build anterior (commit `8e83e04`), e não no atual. Causa: todo build usava os mesmos nomes (`WebGL.wasm.unityweb`), o GitHub Pages permite cache de 10 minutos, e o navegador juntou o `.wasm` antigo com dados novos. Combinar esses dois arquivos localmente reproduziu o erro, com o mesmo identificador de wasm (`092f27fe`).

## Decisão
`nameFilesAsHashes = true`, para que versões diferentes nunca compartilhem nomes; em falha de início, a página mostra o botão LIMPAR CACHE E RECARREGAR e uma mensagem curta, no lugar da pilha de erro.

## Consequências
a cada publicação, trocar todo o conteúdo do site (ver [build-and-deployment](../operations/build-and-deployment.md)). Por até 10 minutos após publicar, um `index.html` em cache pode apontar para arquivos já removidos; o botão resolve depois que o site atualizar.
