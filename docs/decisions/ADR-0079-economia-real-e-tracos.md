# ADR-0079: Economia em reais de verdade, salário mensal e traços com custo

- **Status:** Aceito; implementado em 19/11/2026 (beta.48)
- **Data:** 2026-11-19
- **Origem:** usuário ([ajustes, parte 6](../plans/ajustes-parte-6.md), grupo 4). Pediu:
  - "uma referência também dos custos mensais, como o salário por mês além do diário, já que a referência normalmente é mensal";
  - "deixar os preços, salários e custos mais parecidos com a economia real em que vivemos";
  - "uma melhoria nas características e traços" e "mais personalidade dos personagens".
- **Amplia:** ADR-0035 (salário como custo do dia), ADR-0058 (traços e perfis)

## Contexto
- **Salários fora da realidade.** O júnior custava R$ 80 por dia de projeto, cerca de R$ 1.700 por mês, menos de metade do que o mercado paga. O jogo mostrava só o valor do dia, e no Brasil se fala de salário por mês.
- **Traços sem custo.** Quatro dos seis traços só tinham vantagem: incansável, ensina bem, versátil e boa comunicação. Contratar virava escolher o melhor traço, e não um perfil.

## Pesquisa
- **Salário de dev em 2025:**
  - a [Pesquisa Código Fonte TV 2025](https://canaltech.com.br/mercado/quais-as-faixas-salariais-do-mercado-de-tecnologia-em-sao-paulo-em-2025/), com 12.510 respostas, dá médias de cerca de R$ 4.150 para júnior, R$ 7.840 para pleno e R$ 15.600 para sênior;
  - a [Robert Half](https://www.roberthalf.com/br/pt/vagas-detalhes/desenvolvedora-full-stack-senior/salvador) dá, para full-stack, medianas de R$ 6.500, R$ 12.000 e R$ 16.000;
  - os portais de carreira, como o [Gran Cursos](https://faculdade.grancursosonline.com.br/blog/quanto-ganha-um-dev/amp/), dão faixas de R$ 3.000 a 4.800, R$ 5.500 a 9.000 e R$ 9.500 a 16.000.
- **Custo além do salário.** Para a empresa, o CLT custa de 1,7 a 2 vezes o salário bruto, mas fica perto de 1,3 vez no Simples Nacional ([Jornal Contábil](https://jornalcontabil.com.br/noticia/clt-qual-o-custo-efetivo-total-de-um-funcionario/), [Valor Final](https://valorfinal.com.br/guia/custo-funcionario)).
- **Valor de projeto.** O [Sebrae PR](https://sebraepr.com.br/comunidade/artigo/software-house-fatores-que-influenciam-no-orcamento-de-um-software-sob-medida) cita de R$ 15 mil a R$ 40 mil para uma plataforma web com vários módulos.

## Decisão
- **Salário mensal de mercado no Normal.** Um mês tem 21 dias úteis, e o dia de projeto paga um vinte e um avos do mês:

  | Nível | Mês | Dia |
  |---|---|---|
  | Júnior | R$ 4.200 | R$ 200 |
  | Pleno | R$ 7.980 | R$ 380 |
  | Sênior | R$ 13.650 | R$ 650 |
  | Tech lead | R$ 17.850 | R$ 850 |

  - O júnior fica na média de mercado; o sênior, entre a média e a mediana.
  - As dificuldades continuam multiplicando o salário: 80% no Fácil e 120% no Difícil e no Pesadelo.
  - O custo do jogo é o salário, sem encargos, como numa empresa pequena do Simples. Assim, o número que o jogador vê é o mesmo que ele conhece das vagas.
- **A tela fala em mês.** Fichas e perfis mostram "R$ 4.200/mês · R$ 200 por dia", e a escada de carreira mostra o mês. O custo do dia continua no quadro, porque é o que sai do caixa a cada ENCERRAR DIA.
- **Valores fixos da campanha 2,5 vezes maiores**, a mesma proporção da folha inicial (de R$ 240 para R$ 600 por dia). Entram nessa conta:
  - caixa inicial (no Normal, R$ 25.000);
  - crédito, empréstimos e investidores;
  - bônus e metas de caixa do porte;
  - RH e entrevista;
  - preços das melhorias e da IA;
  - ranking de mercado.

  O valor das propostas sai da folha da equipe e acompanha sozinho: o primeiro sistema acadêmico seguro passou de R$ 3.750 para R$ 9.400, e a faixa citada pelo Sebrae cobre os projetos médios.
- **Custos dentro do projeto continuam os mesmos.** Eventos, retrabalho e multa por erro de jogada não mudam, porque o texto do evento cita o valor, como em "custa R$ 1.500". A partida rápida também não muda: ela tem verba própria, e o golden master continua valendo.
- **Saves antigos são convertidos uma vez** (`CompanyData.economyReady`). Caixa, dívida, empréstimos, histórico do caixa, contrato em andamento e ranking sobem 2,5 vezes, para a empresa não quebrar com a folha nova.
- **Dez traços, cada um com vantagem e custo em número:**

  | Traço | Vantagem | Custo |
  |---|---|---|
  | Veloz | rende 20% a mais | 30% mais chance de bug |
  | Detalhista | 30% menos chance de bug | rende 10% a menos |
  | Incansável | a energia cai 30% mais devagar | cada queda de moral pesa 30% a mais |
  | Ensina bem | a equipe ganha 20% a mais de XP | rende 10% a menos |
  | Versátil | rende 75% acima da própria complexidade | ganha 20% menos XP |
  | Boa comunicação | troca de cartão rende 20 pontos a mais | rende 5% a menos |
  | Ambição | ganha 40% a mais de XP | pede 20% a mais de salário |
  | Calma | quedas de moral pesam metade | rende 5% a menos |
  | Hiperfoco | rende 15% a mais | trocar de cartão rende 25 pontos a menos |
  | Início de carreira | pede 15% menos de salário | 20% mais chance de bug |

  Os traços novos entram no fim da lista, e os saves guardam o número do traço.
- **Mania e frase.** Cada pessoa tem uma mania tirada do id (12 manias). A mania não muda nenhum número e aparece no perfil, com uma fala própria no cartão do quadro. Cada traço tem a sua frase no perfil.
- **Textos na central** (ADR-0078). Traços, perfis e salários usam chaves montadas pelo id (`pessoas.trait.<id>.name`), e o teste de chaves passou a reconhecer esses prefixos.

## Consequências
- **Simulação da campanha** (`Tools/Simulator tiers`, 4 sementes por dificuldade, comparada com a beta.47):
  - o porte sobe no mesmo ritmo: microempresa no 2º contrato e gigante do software do 20º ao 21º;
  - as entregas ficam iguais ou melhores (de 27 a 30 de 30);
  - o caixa final cresce cerca de 4,5 vezes, e não 2,5. A folha de sênior e de tech lead subiu mais do que a do júnior, e as propostas acompanham a folha.

  O começo da campanha ficou na mesma proporção de antes; o fim ficou mais folgado. A rebalancear quando a curva do fim da campanha for revista.
- **Mais custo por ponto no sênior.** O sênior agora custa mais por ponto de trabalho do que o júnior (R$ 32 contra R$ 17), como no mercado. O que ele dá em troca é menos bug e cartão complexo sem penalidade.
- **Testes** (`EconomyTests`):
  - faixas por nível e mês igual a 21 diárias;
  - equipe da campanha com o salário de mercado, e partida rápida com a verba antiga;
  - empresa nova sem conversão, e save antigo convertido uma vez só;
  - proposta acima da folha do prazo;
  - todo traço com vantagem e custo, em número e em texto;
  - peso da moral e pedido de salário pelo traço;
  - todos os traços aparecendo entre os candidatos;
  - perfil completo, com mania.
