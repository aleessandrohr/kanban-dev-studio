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
                if (state.HasTeam && s.Title == GameText.Get("quadro.game_state_day.atraso")) continue;
                list.Add(new Notice(s.Title == GameText.Get("quadro.game_state_team.dependencia_2") ? GameText.Get("quadro.day_notices.travou") : GameText.Get("quadro.day_notices.imprevisto"), Theme.Error, s.Title, s.Text));
            }
            if (!state.HasTeam) return list;

            if (r.Xp.Count > 0) list.Add(XpNotice(state, r));
            if (Core.GameSession.OfficeRun)
                foreach (var d in r.ReadyToPromote)
                    list.Add(new Notice(GameText.Get("quadro.day_notices.carreira"), Theme.Ok, d.Name + (" " + GameText.Get("quadro.day_notices.pode_ser_promovido")),
                        d.Name + (" " + GameText.Get("quadro.day_notices.juntou_xp_para_o_proximo"))));
            foreach (var card in r.Delayed) list.Add(DelayNotice(state, card, r));
            foreach (var c in r.Unblocked)
                list.Add(new Notice(GameText.Get("quadro.day_notices.destravou"), Theme.Ok, (GameText.Get("quadro.day_notices.dependencia_pronta") + " ") + c.Id, "\"" + c.Title + (GameText.Get("quadro.day_notices.ja_pode_terminar") + " ") + c.Def.dependsOn + (" " + GameText.Get("quadro.day_notices.ficou_desenvolvido"))));
            if (r.Unstaffed.Count > 0 && r.Unstaffed.Exists(c => !state.Team.IsAuto(state.Board.Columns[c.ColumnIndex])))
                list.Add(new Notice(GameText.Get("quadro.day_notices.sem_gente"), Theme.Partial, (GameText.Get("quadro.day_notices.sem_responsavel") + " ") + Ids(r.Unstaffed),
                    Ids(r.Unstaffed) + (" " + GameText.Get("quadro.day_notices.ficou_sem_ninguem_hoje_e"))));
            else if (r.Unstaffed.Count > 0)
                list.Add(new Notice(GameText.Get("quadro.day_notices.sem_gente"), Theme.Partial, (GameText.Get("quadro.day_notices.cartao_parado") + " ") + Ids(r.Unstaffed),
                    Ids(r.Unstaffed) + (" " + GameText.Get("quadro.day_notices.ficou_sem_ninguem_da_area"))));
            // Swarming (beta.72): quem terminou o próprio cartão ajudou um colega com o resto da semana.
            foreach (var h in r.Helps)
                list.Add(new Notice(GameText.Get("quadro.help.stamp"), Theme.Ok, GameText.Format("quadro.help.title", h.Helper.Name, h.Card.Id),
                    GameText.Format("quadro.help.body", h.Helper.Name, h.Card.Title)));
            foreach (var d in r.Exhausted)
                list.Add(new Notice(GameText.Get("quadro.day_notices.exaustao"), Theme.Partial, d.Name + (" " + GameText.Get("quadro.day_notices.esta_exausto")), (state.UsesWeeklyAvailability ? GameText.Format("quadro.availability.exhausted", d.Name) : state.Def.restInOffice ? GameText.Format("quadro.day_notices.tired_office", d.Name) : d.Name + (" " + GameText.Get("quadro.day_notices.rende_bem_menos_e_erra") + " ") + d.Name + (" " + GameText.Get("quadro.day_notices.e_de_folga")))));
            foreach (var d in r.Absent)
                list.Add(new Notice(GameText.Get("quadro.day_notices.falta"), Theme.Error, d.Name + (" " + GameText.Get("quadro.day_notices.faltou")),
                    state.UsesWeeklyAvailability ? GameText.Format("quadro.availability.partial_absence", d.Name, r.Day) : d.Name + (" " + GameText.Get("quadro.day_notices.nao_vem_no_dia") + " ") + state.Day.ToString("00") + GameText.Get("quadro.day_notices.sem_aviso")));
            foreach (var d in r.VacationBooked)
                list.Add(new Notice(GameText.Get("quadro.day_notices.ferias"), Theme.Steel, d.Name + (" " + GameText.Get("quadro.day_notices.marcou_ferias")),
                    state.UsesWeeklyAvailability ? GameText.Format("quadro.availability.auto_vacation", d.Name) :
                    d.Name + (" " + GameText.Get("quadro.day_notices.sai_de_ferias_no_dia") + " ") + state.VacationStartDay(d).ToString("00") + (" " + GameText.Get("quadro.day_notices.por") + " ") + state.Team.Def.vacationDays +
                    (" " + GameText.Get("quadro.day_notices.dias_planeje_a_area_dele"))));
            foreach (var d in r.VacationStarts)
                list.Add(new Notice(GameText.Get("quadro.day_notices.ferias"), Theme.Steel, d.Name + (" " + GameText.Get("quadro.day_notices.saiu_de_ferias")),
                    state.UsesWeeklyAvailability ? GameText.Format("quadro.availability.vacation_started", d.Name, state.Day) : d.Name + (" " + GameText.Get("quadro.day_notices.esta_de_ferias_ate_o") + " ") + state.VacationEndDay(d).ToString("00") + GameText.Get("quadro.day_notices.o_salario_continua_sendo_pago")));
            foreach (var d in r.VacationEnded)
                list.Add(new Notice(GameText.Get("quadro.day_notices.voltou"), Theme.Ok, d.Name + (" " + GameText.Get("quadro.day_notices.voltou_das_ferias")), state.UsesWeeklyAvailability ? GameText.Format("quadro.availability.vacation_return", d.Name) : d.Name + (" " + GameText.Get("quadro.day_notices.volta_descansado_e_mais_animado"))));
            return list;
        }

        static Notice DelayNotice(GameState state, Card card, DayReport r)
        {
            if (state.Def.weeklyPlanning)
            {
                var column = state.Board.Columns[card.ColumnIndex];
                string body = GameText.Format("quadro.week.delay_detail", column.Title, state.WorkPointsRemaining(card, column.WorkStage));
                if (!string.IsNullOrEmpty(card.DelayFeedback)) body += " " + card.DelayFeedback;
                return new Notice(GameText.Get("quadro.day_notices.atraso"), Theme.Error, card.Title, body);
            }
            var devs = r.Overtime.FindAll(d => d.LastCardId == card.Id);
            string who = devs.Count == 0 ? "" : " " + GameStateNames(devs) + (devs.Count > 1 ? (" " + GameText.Get("quadro.day_notices.fazem")) : (" " + GameText.Get("quadro.day_notices.faz"))) +
                         (" " + GameText.Get("quadro.day_notices.hora_extra_amanha_para_terminar"));
            return new Notice(GameText.Get("quadro.day_notices.atraso"), Theme.Error, (GameText.Get("quadro.day_notices.atraso_2") + " ") + card.Id, "\"" + card.Title + GameText.Get("quadro.day_notices.nao_terminou_hoje_falta_1") + who);
        }

        /// <summary>Quem trabalhou em quê e quanto rendeu (o cartão não mostra quem está nele).</summary>
        static Notice WorkNotice(GameState state, DayReport r)
        {
            var parts = new List<string>();
            foreach (var d in state.Team.Members)
                parts.Add(d.LastCardId != null
                    ? d.Name + (" " + GameText.Get("quadro.day_notices.em") + " ") + d.LastCardId + ": +" + d.LastPoints
                    : d.Name + GameText.Get("quadro.day_notices.sem_cartao"));
            string text = string.Join(" · ", parts) + (GameText.Get("quadro.day_notices.um_dia_de_trabalho_sao") + " ") + state.Team.Def.pointsPerDay + (" " + GameText.Get("quadro.day_notices.pontos_o_rendimento_de_amanha"));
            return new Notice(GameText.Get("quadro.day_notices.equipe"), Theme.Steel, GameText.Get("quadro.day_notices.quem_fez_o_que"), text);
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
            string text = string.Join(" · ", parts) + (GameText.Get("quadro.day_notices.cada_etapa_concluida_da") + " ") + Hiring.XpPerStage + (" " + GameText.Get("quadro.day_notices.xp_e") + " ") + (Hiring.XpPerStage + Hiring.XpBigCardBonus) +
                          (" " + GameText.Get("quadro.day_notices.em_cartao_grande_ou_critico"));
            return new Notice(GameText.Get("quadro.day_notices.xp"), Theme.Safety, GameText.Get("quadro.day_notices.xp_do_dia"), text);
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
