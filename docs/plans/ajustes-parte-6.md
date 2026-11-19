# Ajustes, parte 6: escala, marcos, textos, economia e visual

Pedidos do usuário em 18/11/2026, agrupados para fazer junto o que mexe nos mesmos arquivos. O plano completo, por grupos, foi aprovado pelo usuário. Cada grupo fecha com:
- um ADR;
- os testes e o golden master;
- as builds WebGL e Windows e o teste no navegador;
- um commit.

## Situação
| Grupo | Assunto | Situação |
|---|---|---|
| 1 | Uma pessoa por cartão, atribuição só pelo cartão, resumo da pessoa no menu, dia parcial à vista | Feito (beta.46, [ADR-0077](../decisions/ADR-0077-uma-pessoa-por-cartao-e-contratos-sem-compra.md)) |
| 2 | Contratos sem compra obrigatória; marcos de entrega e mapa de dependências | Feito (beta.46, [ADR-0076](../decisions/ADR-0076-marcos-e-mapa-de-dependencias.md) e ADR-0077) |
| 3 | Central de textos por área, pronta para tradução | Feito (beta.47, [ADR-0078](../decisions/ADR-0078-central-de-textos.md)) |
| 4 | Pessoas: traços melhores, salário mensal; economia mais próxima da real | Feito (beta.48, [ADR-0079](../decisions/ADR-0079-economia-real-e-tracos.md)) |
| 5 | Pixel art (pessoas, escritório, menu), UI/UX e teste automático de texto vazando | Feito (beta.49 a .51, [ADR-0080](../decisions/ADR-0080-pixel-art-e-ui.md)) |
| 6 | Textos mais humanos, com voz de jogo | Feito (beta.52, [ADR-0081](../decisions/ADR-0081-textos-com-voz-de-jogo.md)) |

## 1 e 2. Escala, contratos, marcos e mapa
- [x] Uma pessoa por cartão; a escala automática sem par; o menu troca a pessoa no lugar.
- [x] A programação em par virou o dojo de código (migração de save).
- [x] Rendimento novo (júnior 12, pleno 16, sênior 20) e folga fixa no prazo das propostas.
- [x] O bloco do dia se enche aos poucos e o status mostra a porcentagem.
- [x] O perfil não atribui mais; o menu do cartão mostra rendimento, energia, moral, traço e XP.
- [x] Sem repositório e nuvem obrigatórios; devolução a quem comprou.
- [x] Marcos por camada, com parcela no caixa ao fechar (80% com atraso), selo "PRECISA DE", marco na faixa do quadro, painel MAPA (faixa e briefing), aviso do marco, fala do Téo e parcelas no demonstrativo.

## 3. Central de textos
- [x] Um arquivo por área em `Resources/Text/pt-BR/`; o `Core` instala a tabela antes da primeira cena e o Gameplay lê pelo `GameText`.
- [x] 1.552 textos de tela migrados do código, sem mudar nenhum (golden master igual); constantes e comparações acertadas à mão.
- [x] Linha IDIOMA nas Opções, salva com as opções.
- [x] Testes: arquivos por área, chaves usadas e sobrando, chave no arquivo certo, língua desconhecida e texto de tela no código.
- [x] Subtítulo do mural fala dos marcos.
- [x] Frases em pedaços das telas mais vistas viraram `{0}` (grupo 6); o resto fica para a primeira tradução.

## 4. Pessoas e economia real
- [x] Pesquisa de salários (Código Fonte TV 2025, Robert Half), custo da empresa e valor de projeto (Sebrae), com fontes no ADR.
- [x] Salário mensal de mercado, mês de 21 dias úteis; tela com "R$/mês · R$ por dia".
- [x] Valores fixos da campanha 2,5 vezes maiores; conversão dos saves antigos.
- [x] Dez traços com vantagem e custo em número; mania com fala; frases por traço.
- [x] Simulação das 4 dificuldades comparada com a beta.47 e testes em `EconomyTests`.
- [ ] Rever a curva do fim da campanha: o caixa final cresceu mais que o começo.

## 5. Pixel art e UI/UX
- [x] 5a. Pessoas: visual por hash (`Looks`), 10 cortes, barba, óculos, acessórios, roupa da área, objeto de mesa e Téo novo.
- [x] 5b. Escritório e menu: seis objetos novos, degraus de decoração por porte e cena do menu com janela de dia e de noite.
- [x] 5c. Teste de layout em três resoluções (`LayoutTests`), textos vazando corrigidos e PULAR TOUR que pula a fila toda.
- [ ] Estender o teste de layout ao resultado do projeto, aos eventos e ao mapa.

## 6. Textos com voz de jogo
- [x] Téo: 35 falas do escritório e do quadro reescritas, com a fala do porte novo numa frase só.
- [x] Eventos do Pesadelo e da fase 1 como cenas; escolhas mais diretas.
- [x] Sem gênero presumido e sem "(s)": plural com `GameText.Plural`.
- [x] Mapa, faixa do marco, previsões do mural e fim dos empréstimos com `{0}`.
- [x] Golden master regravado só por texto (só `message` e `title` mudaram).
- [ ] Juntar as frases em pedaços que sobraram (resultado, finanças, quadro) na primeira tradução.
