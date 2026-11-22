# ADR-0091 — Cenários de campanha no modo desenvolvedor

**Status** — Adotado na beta.62. Atualiza o seletor do modo desenvolvedor do ADR-0055.

Com F2 ou Ctrl+Shift+D no escritório, escolher um porte abre uma empresa temporária na dificuldade da campanha atual. A simulação parte da Garagem e usa as mesmas propostas, turnos semanais, acertos e metas da campanha. A Garagem abre após a primeira entrega. Cada porte posterior abre quando a empresa cumpre suas metas reais. A gestão conserva uma reserva de folha, contrata para equilibrar desenvolvimento e testes, promove pelo XP obtido e compra melhorias quando o caixa e o porte permitem. As sementes são fixas para facilitar a reprodução.

O painel atualiza o andamento entre contratos. Fechar o painel cancela a geração. Ao concluir, o escritório abre no ponto escolhido, entre contratos. O cenário permite aceitar uma proposta e jogar normalmente. Ele fica em memória, sem ocupar um espaço na lista de empresas ou gerar registros de pesquisa e conquistas. **Voltar à campanha**, no mesmo painel, reabre a empresa original, inclusive se havia um contrato em andamento.

Os atalhos de caixa, XP e contratos continuam atuando na empresa aberta. O seletor pode ser validado nas quatro dificuldades com `dotnet run --project Tools/Simulator -- scenario`.
