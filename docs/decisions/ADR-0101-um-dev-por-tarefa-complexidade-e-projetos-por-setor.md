# ADR-0101: Um dev por tarefa, complexidade de 1 a 5 e projetos de vários setores

- **Status:** Aceito; implementado em 23/11/2026 (beta.75). A escala C1–C5 saiu da tela na revisão de 26/11 da [ADR-0102](ADR-0102-menos-e-mais-sem-banco-sem-moral.md) e ficou só como regra interna
- **Data:** 2026-11-23
- **Origem:** usuário, depois da beta.71. Pediu:
  - cada dev com no máximo uma tarefa, mantendo o quadro como está;
  - que dê para tirar uma pessoa da tarefa para outra pessoa livre assumir, ou reorganizar a tarefa no quadro;
  - que o Tech Lead tenha menos problemas e mais pontos por semana, e que o júnior leve mais semanas nas tarefas difíceis;
  - tarefas com dificuldade lógica;
  - projetos além do sistema acadêmico, cada vez mais trabalhosos conforme o porte, pedindo gente mais experiente e mais gente;
  - os builds por padrão em `Documents\Unity`.
- **Substitui em parte:** ADR-0062 (WIP pela soma de vagas por senioridade) e ADR-0077 (rendimento do Tech Lead igual ao do sênior)
- **Relacionado a:** ADR-0098 (o porte exige uma equipe à altura), ADR-0099

## Contexto
Na beta.71, `TeamState.AssignmentLimit` dava 1 cartão ao júnior, 2 ao pleno e ao sênior e 3 ao Tech Lead. O WIP da coluna era a soma dessas vagas. Assim, promover aumentava o trabalho em andamento, o contrário do que o Kanban ensina. Além disso:
- o Tech Lead rendia o mesmo que o sênior;
- a complexidade ia só até 3, e o júnior já fazia até 2, então a diferença entre os níveis quase não aparecia;
- os três projetos da campanha eram do setor educacional.

## Decisão

### Um cartão por pessoa, com ajuda ao colega
- **WIP:** cada pessoa segura um cartão em qualquer nível, e o WIP da coluna é o número de pessoas da área.
- **Ajuda (swarming):** quem termina o próprio cartão com tempo sobrando na semana usa o resto no cartão de um colega da mesma coluna. Rende como a segunda pessoa no cartão (50%).
  - A ajuda vale só na campanha. Pessoa livre não ajuda sozinha, porque escalar continua sendo escolha do jogador.
  - O resumo da semana mostra o aviso AJUDA.
- **Tirar e trocar:**
  - o X no rosto do responsável deixa o cartão livre;
  - escolher uma pessoa que está em outro cartão a traz (TRAZER): o cartão antigo fica livre e, se a etapa já tinha começado, a troca de contexto pesa;
  - voltar o cartão para a fila continua liberando a pessoa.

### Escada de senioridade da campanha (`Hiring.LevelsFor`)

| | Júnior | Pleno | Sênior | Tech Lead |
|---|---|---|---|---|
| Pontos por dia | 12 | 16 | 20 | 24 |
| Complexidade sem penalidade | até C2 | até C3 | até C4 | até C5 |
| Bug | ×1,5 | ×1,0 | ×0,6 | ×0,4 |
| Atraso no último dia | ×1,3 | ×1,0 | ×0,7 | ×0,5 |

- **Acima do nível:** a pessoa rende metade e o bug dobra.
- **Modo clássico e golden master:** seguem com `TeamDef.DefaultLevels`.

### Complexidade de 1 a 5 e catálogo por porte
O `ProjectCatalog` traz seis projetos novos. Cada cartão tem complexidade pelo tipo de trabalho:
- 1 e 2: tela, cadastro, relatório simples;
- 3: regra de negócio e integração;
- 4: pagamento, segurança e desempenho;
- 5: arquitetura e alta disponibilidade.

O trabalho é Dev = 1 + C e Testes = metade de C. Cada cartão tem camada e dependência, e cada projeto tem clientes fictícios. O cartão mostra a complexidade junto do tipo (C1 a C5), e o perfil diz até onde a pessoa vai sem penalidade e o que a promoção libera.

| Porte | Projetos (a Segura usa o primeiro, a Ambiciosa o último) |
|---|---|
| Garagem | Sistema acadêmico e site institucional (C1–C2) |
| Micro | Portal do aluno e loja virtual (até C3) |
| Pequena | App de matrícula e agenda de clínica (até C3, com integrações) |
| Média | Agenda de clínica e gestão para varejo (primeiros C4) |
| Grande | Gestão para varejo e marketplace (vários C4 e um C5) |
| Gigante | Marketplace e plataforma de pagamentos (muitos C4 e C5) |

### Téo
O Téo explica três coisas na primeira vez que aparecem no quadro:
- um cartão por pessoa, com TRAZER e X;
- o primeiro cartão C4 e a escada de níveis;
- a primeira ajuda (swarming).

### Builds
Os builds saem em `C:\Users\topri\Documents\Unity\Builds\WebGL` e `...\Builds\Windows`, fora da pasta do projeto. Os caminhos ficam em `ProjectSetup` (`../Builds/...`), e o `Tools/serve-webgl.ps1` serve a nova pasta.

**Revisão de 24/11/2026.** Por decisão do usuário, o destino vigente é `C:\Users\topri\Documents\Unity\Kanban\Builds`. O Unity grava em `Builds/WebGL` e `Builds/Windows` a partir da raiz do projeto. O servidor local usa o mesmo WebGL.

## Consequências
- **Simulador `tiers`**, 16 campanhas por estratégia:
  - "Cresce" chega à Gigante entre os contratos 20 e 24, em 16 de 16, sem falência, com caixa final de 8 a 12 milhões (antes, 10 a 16);
  - "Parada" fica na Pequena;
  - "Só contrata" para antes da Média, por falta de promoção.
- **`probe`:** 432 contratos, sem semana bloqueada por dependência nem Encerrar semana sem efeito.
- **Golden master:** 33/33 sem regravar.
- **Builds antigas:** as que ficaram em `Kanban\Builds` estão desatualizadas e não são mais geradas.
