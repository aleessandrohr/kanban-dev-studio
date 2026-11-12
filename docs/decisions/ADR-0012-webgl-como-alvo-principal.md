# ADR-0012: WebGL como alvo principal

- **Status:** Aceito
- **Data:** 2026-10-28
- **Origem:** usuário ("foco em WebGL, para jogar pelo navegador, os amigos olharem e o professor avaliar").
- **Relacionado a:** Fase 1 do jogo (P2/T3). Registro original: KF-011

## Decisão
o build principal é WebGL; o Windows x64 continua como alternativa offline. Substitui o alvo "Windows paisagem" de RNF-01 e do CLAUDE.md do projeto.

## Consequências
a publicação (itch.io ou GitHub Pages) é ação da equipe; passos em [build-and-deployment](../operations/build-and-deployment.md). O formulário deve pedir o JSON baixado.

## Detalhes
- **Implementação:** template próprio `Assets/WebGLTemplates/KanbanFactory` (canvas na janela inteira, carregamento com a identidade do jogo, aviso para celular); Gzip com descompressão no navegador, para rodar em qualquer hospedagem estática (itch.io, GitHub Pages, servidor local); botão "Baixar registro (JSON)" na tela final, porque o navegador não expõe a pasta de dados; "Sair" oculto no navegador; `?autoplay` na URL para demonstração; fontes pequenas aumentadas para janelas menores que 1920x1080.
