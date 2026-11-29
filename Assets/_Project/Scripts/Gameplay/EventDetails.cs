using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// O que cada saída de evento significa na prática (ADR-0063), mostrado no cartão da opção antes de escolher.
    /// Explica a ação sem dizer se é certa nem quanto custa: o resultado só aparece depois da escolha.
    /// A chave é o rótulo da opção, para servir também aos eventos do asset da fase.
    /// </summary>
    public static class EventDetails
    {
        static readonly Dictionary<string, string> ByLabel = new Dictionary<string, string>
        {
            // Defeito crítico nos testes
            ["Investigar"] = "A equipe para o cartão, procura a causa do defeito e corrige antes de seguir. O problema fica à vista no quadro.",
            ["Realocar profissional"] = "Alguém de outro projeto vem ajudar a apagar o incêndio, sem que a equipe olhe a causa.",
            ["Ignorar"] = "O cartão segue como está e o defeito fica para depois, fora do quadro.",
            // Pressão para começar mais tarefas
            ["Mostrar o quadro e negociar"] = "Você mostra ao gestor o que já está em andamento e combina o que entra quando abrir vaga.",
            ["Aceitar e fazer tudo junto"] = "A equipe começa o pedido novo junto com o que já está em Desenvolvimento, dividindo a atenção.",
            ["Começar fora do quadro"] = "O pedido é feito por fora, sem cartão: ninguém vê, mas a equipe gasta tempo nele.",
            // Pedido urgente da reitoria
            ["Topo do A Fazer"] = "O pedido vira cartão no topo da fila e é puxado assim que abrir vaga no trabalho.",
            ["Fim do Backlog"] = "O pedido vira cartão no fim do Backlog e espera a vez como qualquer outro.",
            ["Parar uma tarefa em andamento"] = "Um cartão em andamento é deixado de lado para atender o pedido na hora.",
            // Revisão do cliente
            ["Ajuste no topo do Backlog"] = "O ajuste vira um cartão novo no topo do Backlog e passa pelo fluxo inteiro.",
            ["Corrigir por fora, sem cartão"] = "Alguém corrige às pressas, fora do quadro, sem passar por Desenvolvimento e Testes.",
            ["Recusar o ajuste"] = "Você mantém a entrega como está e o cliente fica sem o ajuste.",
            // Pesadelo
            ["Renegociar o escopo"] = "Você conversa com o cliente: a mudança entra no cartão com o prazo combinado à vista.",
            ["Aceitar tudo"] = "A mudança entra inteira no cartão, do jeito que o cliente pediu, sem conversa.",
            ["Ignorar a mudança"] = "A equipe segue o requisito antigo e a mudança fica de fora.",
            ["Pagar o conserto"] = "Um técnico de fora conserta o ambiente na hora e a equipe segue testando.",
            ["Esperar o suporte"] = "A equipe espera o suporte do fornecedor, e os testes andam mais devagar até lá.",
            ["Colocar no topo do A Fazer"] = "A correção vira cartão no topo da fila e passa na frente dos outros quando abrir vaga.",
            ["Reduzir o WIP para 2"] = "Com uma pessoa a menos, Desenvolvimento passa a aceitar menos cartões ao mesmo tempo.",
            ["Contratar temporário"] = "Uma pessoa de fora cobre as férias e o limite fica como está.",
            ["Fingir que nada mudou"] = "O quadro continua como se a equipe estivesse completa.",
            ["Mostrar o que está pronto"] = "A demo usa o que já chegou em Pronto, e a equipe não para.",
            ["Parar para preparar"] = "A equipe interrompe o trabalho para montar uma apresentação.",
            ["Fazer tela falsa"] = "A equipe monta uma tela que parece pronta, mas não funciona de verdade.",
            ["Contratar consultoria"] = "Uma consultoria cuida da auditoria e a equipe segue no quadro.",
            ["Equipe atende"] = "A própria equipe para para responder à auditoria.",
            ["Escalar o impedimento"] = "Você cobra o fornecedor e deixa o impedimento à vista no cartão.",
            ["Esperar calado"] = "A equipe espera a API chegar, sem avisar ninguém.",
            ["Negociar para depois"] = "Você mostra o quadro e combina a tela nova para a próxima entrega.",
            ["Aceitar no Backlog"] = "A tela nova vira cartão no Backlog deste projeto."
        };

        /// <summary>
        /// Campanha (ADR-0106): o custo da troca, mostrado antes da escolha: dinheiro, trabalho no quadro e relação com o
        /// cliente. Não diz qual opção é melhor.
        /// </summary>
        public static string Costs(EventOptionDef option)
        {
            var parts = new List<string>();
            if (option.budgetDelta != 0)
                parts.Add(GameText.Format(option.budgetDelta < 0 ? "eventos.costs.money_out" : "eventos.costs.money_in", Math.Abs(option.budgetDelta).ToString("N0", Pt)));
            int n = Math.Max(1, option.effectAmount);
            switch (option.effect)
            {
                case EventEffect.AddWorkToTarget: parts.Add(GameText.Plural("eventos.costs.work_card", n)); break;
                case EventEffect.AddWorkToColumn: parts.Add(GameText.Plural("eventos.costs.work_column", n)); break;
                case EventEffect.AddWorkToAllColumns: parts.Add(GameText.Plural("eventos.costs.work_all", n)); break;
                case EventEffect.InjectCard: parts.Add(GameText.Get("eventos.costs.new_card")); break;
                case EventEffect.ReduceWip: parts.Add(GameText.Format("eventos.costs.wip", n)); break;
                case EventEffect.ExtendDeadline: parts.Add(GameText.Plural("eventos.costs.deadline", n)); break;
                case EventEffect.ChangeContractValue:
                    parts.Add(GameText.Format(option.effectAmount < 0 ? "eventos.costs.value_down" : "eventos.costs.value_up", Math.Abs(option.effectAmount).ToString("N0", Pt)));
                    break;
                case EventEffect.BugRisk:
                    parts.Add(GameText.Format(option.effectAmount < 0 ? "eventos.costs.bugs_down" : "eventos.costs.bugs_up", Math.Abs(option.effectAmount)));
                    break;
                case EventEffect.PrioritizeTarget: parts.Add(GameText.Get("eventos.costs.priority")); break;
            }
            if (option.clientDelta != 0)
                parts.Add(GameText.Get(option.clientDelta >= 2 ? "eventos.costs.client_up_2" : option.clientDelta == 1 ? "eventos.costs.client_up"
                    : option.clientDelta == -1 ? "eventos.costs.client_down" : "eventos.costs.client_down_2"));
            return parts.Count == 0 ? GameText.Get("eventos.costs.none") : string.Join(" · ", parts);
        }

        static readonly System.Globalization.CultureInfo Pt = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");

        /// <summary>O detalhe da opção; sem detalhe escrito, uma frase a partir do efeito no quadro.</summary>
        public static string For(EventOptionDef option)
        {
            if (!string.IsNullOrEmpty(option.detail)) return option.detail;
            if (option.label != null && ByLabel.TryGetValue(option.label, out var text)) return text;

            switch (option.effect)
            {
                case EventEffect.AddWorkToTarget: return GameText.Get("eventos.event_details.o_cartao_afetado_ganha_trabalho");
                case EventEffect.AddWorkToColumn: return GameText.Get("eventos.event_details.os_cartoes_de_uma_coluna");
                case EventEffect.AddWorkToAllColumns: return GameText.Get("eventos.event_details.todos_os_cartoes_em_andamento");
                case EventEffect.InjectCard: return GameText.Get("eventos.event_details.entra_um_cartao_novo_no");
                case EventEffect.ReduceWip: return GameText.Get("eventos.event_details.o_limite_de_wip_de");
                default: return GameText.Get("eventos.event_details.nada_muda_no_quadro_agora");
            }
        }
    }
}
