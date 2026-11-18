using System.Collections.Generic;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Avisos do fim do dia (ADR-0063), no lugar do resumo em janela: o que aconteceu com os cartões e com as pessoas,
    /// um aviso por acontecimento, na barra de baixo. O dia já virou quando o relatório chega: <c>state.Day</c> é o dia seguinte.
    /// </summary>
    public static class DayNotices
    {
        public static List<Notice> Build(GameState state, DayReport r)
        {
            var list = new List<Notice>();
            // Logo depois do resumo do dia: quem ficou com cada cartão e como está trabalhando.
            if (state.HasTeam) list.Add(WorkNotice(state, r));
            foreach (var s in r.Setbacks)
            {
                // Com equipe, o atraso ganha o aviso próprio, com quem faz hora extra.
                if (state.HasTeam && s.Title == "ATRASO") continue;
                list.Add(new Notice(s.Title == "DEPENDÊNCIA" ? "TRAVOU" : "IMPREVISTO", Theme.Error, s.Title, s.Text));
            }
            if (!state.HasTeam) return list;

            if (r.Xp.Count > 0) list.Add(XpNotice(state, r));
            if (Core.GameSession.OfficeRun)
                foreach (var d in r.ReadyToPromote)
                    list.Add(new Notice("CARREIRA", Theme.Ok, d.Name + " PODE SER PROMOVIDO",
                        d.Name + " juntou XP para o próximo nível. A promoção é no RH do escritório, entre projetos: sobe o salário e o rendimento."));
            foreach (var card in r.Delayed) list.Add(DelayNotice(state, card, r));
            foreach (var c in r.Unblocked)
                list.Add(new Notice("DESTRAVOU", Theme.Ok, "DEPENDÊNCIA PRONTA · " + c.Id, "\"" + c.Title + "\" já pode terminar: " + c.Def.dependsOn + " ficou desenvolvido."));
            if (r.Unstaffed.Count > 0 && r.Unstaffed.Exists(c => !state.Team.IsAuto(state.Board.Columns[c.ColumnIndex])))
                list.Add(new Notice("SEM GENTE", Theme.Partial, "SEM RESPONSÁVEL · " + Ids(r.Unstaffed),
                    Ids(r.Unstaffed) + " ficou sem ninguém hoje e não andou. Na escala manual, clique numa pessoa livre e escolha o cartão dela. Trabalho começado sem gente só vira fila."));
            else if (r.Unstaffed.Count > 0)
                list.Add(new Notice("SEM GENTE", Theme.Partial, "CARTÃO PARADO · " + Ids(r.Unstaffed),
                    Ids(r.Unstaffed) + " ficou sem ninguém da área hoje. Trabalho começado sem gente só vira fila."));
            foreach (var d in r.Exhausted)
                list.Add(new Notice("EXAUSTÃO", Theme.Partial, d.Name + " ESTÁ EXAUSTO", d.Name + " rende bem menos e erra mais. Clique em " + d.Name + " e dê folga."));
            foreach (var d in r.Absent)
                list.Add(new Notice("FALTA", Theme.Error, d.Name + " FALTOU",
                    d.Name + " não vem no dia " + state.Day.ToString("00") + ", sem aviso." + (d.IsUnhappy ? " Com a moral baixa, faltar fica mais provável." : "")));
            foreach (var d in r.VacationBooked)
                list.Add(new Notice("FÉRIAS", Theme.Steel, d.Name + " MARCOU FÉRIAS",
                    d.Name + " sai de férias no dia " + state.VacationStartDay(d).ToString("00") + " por " + state.Team.Def.vacationDays +
                    " dias. Planeje: a área dele fica com uma pessoa a menos nesses dias."));
            foreach (var d in r.VacationStarts)
                list.Add(new Notice("FÉRIAS", Theme.Steel, d.Name + " SAIU DE FÉRIAS",
                    d.Name + " está de férias até o dia " + state.VacationEndDay(d).ToString("00") + ". O salário continua sendo pago."));
            foreach (var d in r.VacationEnded)
                list.Add(new Notice("VOLTOU", Theme.Ok, d.Name + " VOLTOU DAS FÉRIAS", d.Name + " volta descansado e mais animado."));
            return list;
        }

        static Notice DelayNotice(GameState state, Card card, DayReport r)
        {
            var devs = r.Overtime.FindAll(d => d.LastCardId == card.Id);
            string who = devs.Count == 0 ? "" : " " + GameStateNames(devs) + (devs.Count > 1 ? " fazem" : " faz") +
                         " hora extra amanhã para terminar: rende 150%, cansa o quádruplo, custa 50% a mais e baixa a moral. A moral caiu " + -MoraleDeltas.Delayed + " com o atraso.";
            return new Notice("ATRASO", Theme.Error, "ATRASO · " + card.Id, "\"" + card.Title + "\" não terminou hoje: falta 1 dia na etapa." + who);
        }

        /// <summary>Quem trabalhou em quê e quanto rendeu (o cartão não mostra quem está nele).</summary>
        static Notice WorkNotice(GameState state, DayReport r)
        {
            var parts = new List<string>();
            foreach (var d in state.Team.Members)
                parts.Add(d.LastCardId != null
                    ? d.Name + " em " + d.LastCardId + (d.Helping ? " (par)" : "") + ": +" + d.LastPoints
                    : d.Name + ": sem cartão");
            string text = string.Join(" · ", parts) + ". Um dia de trabalho são " + state.Team.Def.pointsPerDay + " pontos; o rendimento de amanhã está sob cada pessoa.";
            return new Notice("EQUIPE", Theme.Steel, "QUEM FEZ O QUÊ · MORAL " + r.MoraleBefore + " → " + r.MoraleAfter + " · RENDIMENTO " + state.Team.PerformancePercent + "%", text);
        }

        /// <summary>XP do dia por pessoa (ADR-0065): cada etapa concluída vale XP na hora.</summary>
        static Notice XpNotice(GameState state, DayReport r)
        {
            var parts = new List<string>();
            foreach (var d in state.Team.Members)
            {
                int xp = 0;
                foreach (var g in r.Xp)
                    if (g.Developer == d) xp += g.Amount;
                if (xp > 0) parts.Add(d.Name + " +" + xp);
            }
            string text = string.Join(" · ", parts) + ". Cada etapa concluída dá " + Hiring.XpPerStage + " XP, e " + (Hiring.XpPerStage + Hiring.XpBigCardBonus) +
                          " em cartão grande ou crítico. O XP sobe a carreira no fim do projeto.";
            return new Notice("XP", Theme.Safety, "XP DO DIA", text);
        }

        static string GameStateNames(List<Developer> devs)
        {
            var names = new List<string>();
            foreach (var d in devs) names.Add(d.Name);
            return string.Join(" e ", names);
        }

        static string Ids(List<Card> cards)
        {
            var ids = new List<string>();
            foreach (var c in cards) ids.Add(c.Id);
            return string.Join(", ", ids);
        }
    }
}
