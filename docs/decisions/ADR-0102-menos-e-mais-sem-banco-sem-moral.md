# ADR-0102: Menos é mais — sem banco, sem moral e sem capacidade de mercado; contratos que crescem com o porte

- **Status:** Aceito; implementado em 26/11/2026 (beta.76)
- **Data:** 2026-11-25
- **Origem:** usuário, depois da beta.75, numa lista de ajustes por tela. Pediu:
  - propostas sem a métrica de capacidade de mercado, com contratos mais robustos conforme o porte e riscos proporcionais a ele;
  - melhorias com progressão objetiva (números exatos por nível, ou o que cada nível destrava);
  - portes renomeados (Startup a Multinacional) e consultáveis mesmo bloqueados;
  - escritório com card de Projetos, Financeiro pelo ranking, visão geral só informativa, menos móveis, animações e falas na mesa;
  - finanças sem banco, empréstimos e investidores;
  - quadro com pontos por pessoa, sem moral e sem média da equipe, "energia" no lugar de "stamina";
  - histórico de projetos com medalhas, justificativa e progressão, e estrelas de verdade;
  - calibragem do dinheiro (um amigo achou fácil demais ficar milionário), dos riscos, multas, prazos e tamanho dos contratos.
- **Substitui em parte:** ADR-0025 e ADR-0026 (banco e falência), ADR-0050 (empréstimos), ADR-0058 (investidores), ADR-0034 e ADR-0063 (moral), ADR-0098 (capacidade de mercado), ADR-0099 (caixa e banco pela visão geral), ADR-0067 (níveis que somam)
- **Relacionado a:** ADR-0101

## Decisão

### Sem banco
- Saem `CreditLine`, `Loans`, `Investors`, o empréstimo de emergência, os juros e os campos de dívida e participação. O save passa à versão 5; saves antigos viram empresa nova.
- No quadro da campanha o caixa pode ficar negativo (`GameState.UseCompanyCash`), com um aviso único. A falência acontece quando o contrato fecha com o caixa abaixo de zero.
- Valor da empresa = caixa + R$ 1.250 × reputação. A meta "sem dívidas" da Pequena vira "2 contratos seguidos no prazo".
- A Evolução da empresa abre pelo ranking: caixa, reputação e valor da empresa projeto a projeto, fôlego, despesas e, com o ERP, a projeção.

### Sem moral
- O rendimento do dia é a média entre a energia e um foco fixo da equipe (`TeamDef.focusPercent`, 80; 100 no tutorial). Saem a moral por pessoa, o bug e a falta a mais com moral baixa e os ganhos e perdas por evento.
- Calmo passa a errar 15% menos; Incansável pede 15% a mais de salário.
- O quadro e o perfil mostram pontos por semana (`TeamState.PointsPerDayOf`), sem porcentagem e sem média da equipe.

### Sem capacidade de mercado
- O mural mostra até que complexidade cada área faz (`Company.TeamMaxComplexity`) e o que cada proposta pede; o Téo avisa quando a proposta passa do nível da equipe.
- A equipe de mercado continua definindo prazo e valor, agora com a IA que o porte libera (`Tiers.MarketAi`) e mais sênior na Grande e na Multinacional.

### Risco pelo porte
- Multa de 10% (Startup, Segura) a 40% (Multinacional, Ambiciosa) (`OfficeContent.FinePercent`).
- Chance de atraso e de bug × 0,8 na Startup até × 1,3 na Multinacional.
- Eventos por porte (`OfficeContent.EventTier`): auditoria e falha de segurança só a partir da Média.

### Melhorias por nível
- O efeito de cada nível é o total da linha e substitui o anterior (`Tools.EffectsOf` usa o nível mais alto de cada linha); linhas diferentes somam. Os textos dizem o número exato.
- A Escala destrava em passos: Dev; Dev e QA; Dev, QA e revisão; e, no nível IV, férias automáticas (quem fica abaixo de 40 de energia e sem cartão sai na semana seguinte, uma pessoa por semana).

### Contratos e dinheiro
- Cartões por porte (Segura / No tamanho / Ambiciosa): 3/4/5, 5/6/8, 7/9/11, 10/13/16, 14/18/24, 20/28/36. Acima de 10 cartões, o catálogo volta em versões (`ProjectCatalog.AddReleases`). Prazo de até 52 semanas.
- Margem sobre a folha das semanas planejadas: 100%, 110% e 120% (antes 150, 170 e 190). A reserva entra no piso inteira na Startup e na Micro, pela metade na Pequena e não entra da Média em diante; a reputação soma até 10%. O mural mostra o lucro no plano e o resultado usando o prazo inteiro.

### Portes e escritório
- Startup, Microempresa, Pequena Empresa, Média Empresa, Grande Empresa e Multinacional. Cada degrau do painel de Porte abre o porte: metas com o progresso de agora, projetos do mural, o que libera e o bônus.
- Parede: mural, card de Projetos (estrelas, medalhas, lucro e reputação; abre o histórico), ranking (abre a Evolução da empresa), visão geral só informativa e os blocos Melhorias e Porte. Saem os móveis do chão; as pessoas fazem gestos e falam pelo próprio traço e nível, só no escritório.
- A ficha do projeto guarda e mostra medalhas com o critério, a conta das estrelas e os cartões prontos semana a semana.

## Consequências
- **Simulador `tiers`, 16 campanhas por estratégia, 30 contratos:**
  - Cresce chega à Multinacional nos contratos 20 ou 21; 16 de 16 sem falência; caixa final de 1,2 a 3,9 milhões (antes, 8 a 12); lucro médio da campanha Normal de 22% do valor (antes, 53%).
  - Só contrata e Parada ficam na Pequena; quem não contrata nem promove pode quebrar.
- **`probe`:** 432 contratos, nenhuma semana travada.
- **Golden master:** os 25 cenários clássicos iguais; os 8 de equipe regravados, porque a saída da moral muda bugs, atrasos e faltas.
- O robô do simulador passou a contratar com 6 semanas de folha de reserva quando a equipe é menor que a do mercado.

## Revisão de 26/11/2026: a complexidade fica por dentro
Por decisão do usuário, a escala C1–C5 deixa de aparecer na tela. Ela continua como regra interna: cada cartão tem complexidade, cada nível faz até um teto sem penalidade, e acima dele a pessoa rende metade e erra o dobro. O jogador sente isso pelos pontos de cada pessoa no cartão, pelos bugs e pelos atrasos, e aprende sozinho a promover, contratar e comprar melhorias, como nos tycoons de estúdio.
- Saem o "· C2" do cartão, o "pede até C4" do mural, o "até C2" da visão geral e do perfil e o "até C5" do porte.
- O mural e a visão geral mostram a equipe por área e por nível ("2 em Dev · 1 em Testes", "3 júnior").
- O Téo fala de tarefas pesadas e de experiência, sem números.
