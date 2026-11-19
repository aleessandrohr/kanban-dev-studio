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
| 4 | Pessoas: traços melhores, salário mensal; economia mais próxima da real | A fazer |
| 5 | Pixel art (pessoas, escritório, menu), UI/UX e teste automático de texto vazando | A fazer |
| 6 | Textos mais humanos, com voz de jogo | A fazer |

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
- [ ] Frases em pedaços viram `{0}` na reescrita (grupo 6).
