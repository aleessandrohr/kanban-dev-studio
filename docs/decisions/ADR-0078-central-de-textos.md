# ADR-0078: Central de textos por área, pronta para tradução

- **Status:** Aceito; implementado em 19/11/2026 (beta.47)
- **Data:** 2026-11-19
- **Origem:** usuário ([ajustes, parte 6](../plans/ajustes-parte-6.md), grupo 3). Pediu "uma central de arquivos de textos, para no futuro ter tradução do jogo para outro idioma e também para depois melhorar os textos e deixar mais humano".
- **Amplia:** ADR-0029 (textos em tabela)

## Contexto
O ADR-0029 criou a tabela `Resources/Text/pt-BR.txt`, mas só o menu e parte do escritório a usavam: 203 linhas e 136 chamadas. O resto, cerca de 1.550 textos de tela, estava escrito direto no código, espalhado pela UI e pelo conteúdo das regras (falas do Téo, eventos, cartões, melhorias, traços). Assim não dava para traduzir o jogo nem revisar os textos de uma área sem abrir dezenas de arquivos C#.

## Decisão
- **Um arquivo por área**, em `Resources/Text/<língua>/`: `comum`, `menu`, `escritorio`, `pessoas`, `mentor`, `quadro`, `eventos`, `cartoes` e `resultado`. O formato continua o do ADR-0029: `chave<TAB>texto`, `\n` para quebra de linha, `{0}` para valores e `chave.one` para o singular.
- **Chave `area.arquivo.item`.** As chaves novas começam pela área do arquivo e pelo arquivo de código que as usa, por exemplo `quadro.project_map.mapa_do_projeto`. Assim, quem traduz sabe onde o texto aparece. As chaves antigas do ADR-0029 (`menu.*`, `office.*`, `tools.*`...) mantêm o nome e estão no arquivo da área delas.
- **`GameText` no Gameplay.** A tabela mora numa classe estática do assembly de regras, que continua sem Unity. Assim, as regras e o conteúdo também pegam texto da central. O `Core` (`Texts`) lê os arquivos da língua com `Resources.LoadAll` e instala a tabela antes da primeira cena. Fora da Unity (testes e simulador), a tabela é lida do disco na primeira chamada.
- **Idioma nas Opções.** Uma linha IDIOMA com um botão por língua que tem tabela. Por enquanto só há o português (Brasil). A escolha é salva nas opções, e trocar recarrega a tela. Uma língua nova é uma pasta nova com as mesmas chaves.
- **Migração em bloco.** Os literais de tela passaram para a tabela com um script, preservando o texto exatamente. O que fica no código:
  - ids de cartão (KF-01, PA-03...);
  - nomes de objeto da cena;
  - mensagens de log;
  - as ferramentas de desenvolvimento (painel F2).
- **Teste que barra texto novo no código** (`TextTableTests.ScreenText_IsNotWrittenInTheCode`). Ele falha quando um arquivo da UI ou das regras ganha um literal com cara de texto de tela: com espaço, acento ou começando em maiúsculas. Ficam de fora os nomes de objeto, as comparações e uma lista curta de exceções.

## Consequências
- A central tem 1.639 textos: quadro 377, escritório 507, pessoas 172, menu 160, mentor 111, cartões 106, eventos 92, resultado 91 e comum 23.
- O golden master não mudou (33/33). Os títulos e mensagens que entram no registro da partida saem iguais da tabela, o que confirma que a migração não alterou texto.
- Os testes conferem que:
  - cada área tem seu arquivo, sem linha quebrada e sem chave repetida entre arquivos;
  - toda chave usada existe e nenhuma sobra;
  - cada chave nova está no arquivo da sua área;
  - uma língua desconhecida cai no português.
- **Limite conhecido:** frases montadas por concatenação ficaram em pedaços, por exemplo "MARCO " + número + " PAGO". O pedaço traduz, mas a ordem das palavras fica presa ao código. A reescrita do grupo 6 troca essas frases por `GameText.Format` com `{0}`, área por área.
- As listas de conteúdo montadas uma vez, como melhorias e traços, guardam o texto da língua em uso ao abrir o jogo. Quando houver uma segunda língua, a troca terá de reiniciar o jogo ou remontar essas listas.
- O texto do asset da fase clássica (`Phase01_SistemaAcademico.asset`) continua no asset, editável no Inspector, e o modo clássico com o asset atribuído usa esse texto. A campanha monta os projetos por código (`TeamContent`, `Phase1Content` e `ProjectTemplates`), que já estão na central. Traduzir o modo clássico pede passar esse asset para chaves.
