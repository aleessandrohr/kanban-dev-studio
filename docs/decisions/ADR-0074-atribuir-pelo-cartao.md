# ADR-0074: Atribuir pelo próprio cartão

- **Status:** Aceito; implementado em 18/11/2026 (beta.43)
- **Data:** 2026-11-18
- **Origem:** usuário ([ajustes, parte 5](../plans/ajustes-parte-5.md), parte B): "tornando possível por um menu na própria task, poderia ter uma pessoa vazia nela com ghost e a pessoa clicar e então aparecer os dev pra pessoa escolher", olhando como Trello, Linear e Notion fazem.
- **Relacionado a:** ADR-0068 (escala manual), ADR-0069 (escala automática na hora)

## Contexto
Na escala manual, atribuir era clicar na pessoa, abrir o perfil e escolher o cartão. O caminho saía do quadro, e o cartão "SEM RESPONSÁVEL" não oferecia como resolver.

Como as ferramentas de Kanban fazem:
- **Trello:** os avatares dos membros ficam na frente do cartão. "Membros" abre um popover ao lado com a lista, uma marca em quem já está, e clicar põe ou tira. O popover continua aberto para escolher mais de um.
- **Linear:** o cartão tem um espaço de responsável. Vazio, ele mostra um avatar tracejado. Clicar abre a lista das pessoas, com quem já está no topo.
- **Notion:** a propriedade Pessoa abre um seletor com a lista da equipe. Clicar fora fecha.

## Decisão
- **Avatar no cartão.** Numa coluna de trabalho em escala manual, o cartão sem ninguém mostra um avatar fantasma com "+". Com gente, mostra o rosto de quem está e, se houver par, um segundo rosto menor.
- **Menu ao lado do cartão.** Clicar no avatar abre um popover, como o do Trello. Ele lista as pessoas da área da coluna nesta ordem:
  1. quem está no cartão, marcado, com "NO CARTÃO · TIRAR";
  2. quem está livre, com "ATRIBUIR" (ou "ENTRAR EM PAR");
  3. quem está em outro cartão, com "TROCAR P/ CÁ", porque a troca pode custar contexto;
  4. sem clique, "CARTÃO CHEIO" (já tem 2 pessoas) e "NÃO TRABALHA HOJE" (folga, férias ou falta).

  Cada pessoa mostra o nível e o estado: livre, em qual cartão, cansada, exausta ou com moral baixa.
- **Comportamento.** O menu continua aberto depois do clique, para formar par. Fecha com clique fora, com Esc ou quando o cartão deixa de aceitar responsável.
- **Arrasto.** O duplo clique e o arrasto do cartão continuam iguais, porque o clique no avatar é de um botão filho.
- **O perfil da pessoa continua** com a lista de cartões. São dois caminhos para a mesma regra.

## Consequências
- Regra em `GameState.CanStaffCard` e `ToggleAssignee`, e em `TeamState.AssigneesFor` e `OptionFor`, com o enum `AssignOption`. A UI fica em `UI/AssignMenu.cs` e no avatar de `CardView`.
- Testes em `CardAssignTests.cs`. Golden master igual, porque a partida automática não usa o menu.
