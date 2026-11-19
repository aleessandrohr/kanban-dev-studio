using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Peças de tela comuns ao perfil e à vaga (ADR-0058).</summary>
    static class PeopleUi
    {
        /// <summary>Salário como o mercado fala (ADR-0079): o mês primeiro, e o dia de projeto, que é o que sai do caixa.</summary>
        public static string Salary(int perDay) => GameText.Format("pessoas.salary.month_day", Theme.Money(Economy.Monthly(perDay)), Theme.Money(perDay));

        public static string Asks(int perDay) => GameText.Format("pessoas.salary.asks", Theme.Money(Economy.Monthly(perDay)), Theme.Money(perDay));

        public static readonly Seniority[] Ladder = { Seniority.Junior, Seniority.Pleno, Seniority.Senior, Seniority.TechLead };

        public static string Level(Seniority s) =>
            s == Seniority.Junior ? GameText.Get("pessoas.people_panels.junior") : s == Seniority.Pleno ? "Pleno" : s == Seniority.Senior ? GameText.Get("pessoas.people_panels.senior") : GameText.Get("pessoas.people_panels.tech_lead");

        public static string Area(Skill s) => s == Skill.Development ? "Desenvolvimento" : GameText.Get("pessoas.people_panels.testes_qa");

        /// <summary>Retrato grande em moldura: o boneco da pessoa em pixel art, sem filtro.</summary>
        public static RectTransform Portrait(Transform parent, int appearance, int scale, Vector2 pos, Skill? area = null)
        {
            var frame = Ui.Box("Portrait", parent, Theme.SafetyDark).rectTransform;
            var size = new Vector2(Crew.W * scale + 24, Crew.H * scale + 24);
            frame.Place(new Vector2(0.5f, 1), pos, size);
            Ui.Box("Back", frame, Theme.Floor).rectTransform.Fill(6);
            var img = Ui.Rect("Figure", frame).gameObject.AddComponent<Image>();
            img.sprite = Crew.Get(appearance, Pose.Happy, 0, area);
            img.raycastTarget = false;
            img.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Crew.W * scale, Crew.H * scale));
            return frame;
        }

        public static Text Label(Transform parent, string text, Font font, int size, Color color, float x, float y, float w, float h, bool wrap = false) =>
            Place(Ui.Label("Text", parent, text, font, size, color, TextAnchor.UpperLeft, wrap: wrap), x, y, w, h);

        static Text Place(Text t, float x, float y, float w, float h)
        {
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, h));
            return t;
        }
    }

    /// <summary>
    /// Perfil de uma pessoa (ADR-0058), aberto ao clicar nela no escritório ou num candidato: retrato grande, de onde
    /// vem e do que gosta, o traço, a carreira (nível, XP, salário) e as decisões de RH (promover, demitir, entrevistar, contratar).
    /// </summary>
    public class ProfilePanel : OfficeModal
    {
        protected override string LockedDuringProject => GameText.Get("pessoas.people_panels.promover_demitir_e_mudar_a");

        const float CardW = 400, InfoX = 440, InfoW = 760;

        RectTransform content;
        DeveloperDef person;
        bool candidate;

        ProfilePanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ProfilePanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ProfilePanel(c, onChanged);
            p.BuildFrame(root, "ProfilePanel", GameText.Get("pessoas.people_panels.perfil"), new Vector2(1260, 800), true);
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        public void ShowFor(DeveloperDef d, bool isCandidate)
        {
            person = d;
            candidate = isCandidate;
            Show();
        }

        protected override void Refresh()
        {
            Clear(content);
            if (person == null) return;

            // Na equipe, pega a versão salva (XP e nível mudam).
            if (!candidate) person = Company.Data.team.Find(m => m.id == person.id) ?? person;
            var d = person;
            BuildCard(d);
            BuildAbout(d);
            BuildTrait(d);
            if (candidate) BuildCandidateActions(d);
            else
            {
                BuildCareer(d);
                BuildMemberActions(d);
            }
        }

        void BuildCard(DeveloperDef d)
        {
            var card = Ui.Box("Card", content, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), Vector2.zero, new Vector2(CardW, 672));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 8);
            PeopleUi.Portrait(card, d.appearance, 14, new Vector2(0, -30), d.skill);
            Ui.Label("Name", card, d.name, Theme.Display, 44, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 344, 52, 12, 12);
            Ui.Label("Role", card, PeopleUi.Area(d.skill).ToUpperInvariant() + " · " + PeopleUi.Level(d.seniority).ToUpperInvariant(), Theme.MonoBold, 15, Theme.InkMuted,
                TextAnchor.MiddleCenter).rectTransform.HBand(true, 398, 22, 12, 12);

            var s = Company.Settings;
            string money = candidate ? PeopleUi.Asks(Hiring.SalaryOf(d, s)) : PeopleUi.Salary(Hiring.SalaryOf(d, s));
            Ui.Label("Salary", card, money, Theme.Body, 18, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 432, 26, 12, 12);
            if (!candidate)
            {
                Ui.Label("Stats", card, d.projects + (d.projects == 1 ? (" " + GameText.Get("pessoas.people_panels.projeto")) : (" " + GameText.Get("pessoas.people_panels.projetos"))) + (" " + GameText.Get("pessoas.people_panels.na_empresa_n")) + d.stagesDone + (" " + GameText.Get("pessoas.people_panels.etapas_de_cartao_terminadas")),
                    Theme.Body, 16, Theme.InkMuted, TextAnchor.UpperCenter, wrap: true).rectTransform.HBand(true, 476, 60, 20, 20);
            }
            else
            {
                Ui.Label("Ask", card, d.PayPercent < 100 ? GameText.Get("pessoas.people_panels.pede_abaixo_do_mercado") : d.PayPercent > 100 ? GameText.Get("pessoas.people_panels.pede_acima_do_mercado") : GameText.Get("pessoas.people_panels.pede_o_salario_de_mercado"),
                    Theme.Body, 16, Theme.InkMuted, TextAnchor.UpperCenter, wrap: true).rectTransform.HBand(true, 476, 40, 20, 20);
            }
        }

        void BuildAbout(DeveloperDef d)
        {
            var p = Profiles.Of(d);
            Caption(GameText.Get("pessoas.people_panels.sobre"), 0);
            PeopleUi.Label(content,
                (GameText.Get("pessoas.people_panels.de") + " ") + p.Hometown + (" " + GameText.Get("pessoas.people_panels.aniversario_em") + " ") + p.Birthday + "\n" +
                (GameText.Get("pessoas.people_panels.gosta_de") + " ") + p.Likes + "\n" +
                (GameText.Get("pessoas.people_panels.nao_larga") + " ") + p.Favorite + "\n" +
                GameText.Format("pessoas.profile.mania_line", p.Mania),
                Theme.Body, 19, Theme.Text, InfoX, 26, InfoW, 100, true).lineSpacing = 1.2f;
            bool known = !candidate || Company.IsInterviewed(d.id);
            PeopleUi.Label(content, known ? p.Quote : GameText.Get("pessoas.people_panels.prazer_quando_comeco"), Theme.Display, 24, Theme.Safety, InfoX, 130, InfoW, 34);
        }

        void BuildTrait(DeveloperDef d)
        {
            Caption(GameText.Get("pessoas.people_panels.traco"), 182);
            var box = Ui.Box("Trait", content, Theme.PanelRaised).rectTransform;
            box.Place(new Vector2(0, 1), new Vector2(InfoX, -208), new Vector2(InfoW, 84));
            Ui.Box("Mark", box, Theme.Safety).rectTransform.VBand(true, 0, 6);
            bool hidden = candidate && !Company.IsInterviewed(d.id);
            var t = Traits.Get(d.trait);
            PeopleUi.Label(box, hidden ? "???" : t.Name.ToUpperInvariant(), Theme.Display, 26, hidden ? Theme.TextMuted : Theme.Text, 22, 10, InfoW - 40, 32);
            PeopleUi.Label(box, hidden ? GameText.Get("pessoas.people_panels.a_entrevista_tecnica_revela_o") : t.Detail, Theme.Body, 15, Theme.TextMuted, 22, 44, InfoW - 40, 38, true);
        }

        void BuildCareer(DeveloperDef d)
        {
            Caption(GameText.Get("pessoas.people_panels.carreira"), 316);
            for (int i = 0; i < PeopleUi.Ladder.Length; i++)
            {
                var level = PeopleUi.Ladder[i];
                bool now = level == d.seniority, passed = level < d.seniority;
                var step = Ui.Box("Step" + i, content, now ? Theme.Safety : passed ? Theme.PanelRaised : Theme.Floor).rectTransform;
                step.Place(new Vector2(0, 1), new Vector2(InfoX + i * (InfoW / 4), -342), new Vector2(InfoW / 4 - 8, 52));
                Ui.Label("Name", step, PeopleUi.Level(level).ToUpperInvariant(), Theme.MonoBold, 15, now ? Theme.Ink : passed ? Theme.Ok : Theme.TextMuted, TextAnchor.MiddleCenter)
                    .rectTransform.HBand(true, 6, 22);
                Ui.Label("Pay", step, Theme.MoneyShort(Economy.Monthly(Hiring.SalaryOf(level, Company.Settings))) + GameText.Get("pessoas.salary.per_month"), Theme.Mono, 12, now ? Theme.Ink : Theme.TextMuted, TextAnchor.MiddleCenter)
                    .rectTransform.HBand(true, 28, 18);
            }

            bool top = d.seniority == Seniority.TechLead;
            int need = Hiring.XpToPromote(d.seniority);
            var track = Ui.Box("XpTrack", content, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(InfoX, -414), new Vector2(InfoW, 14));
            float fill = top ? 1f : Mathf.Clamp01(d.xp / (float)need);
            Ui.Box("Fill", track, fill >= 1f ? Theme.Ok : Theme.Safety).rectTransform.Anchor(0, 0, Mathf.Max(0.02f, fill), 1);
            PeopleUi.Label(content, top ? GameText.Get("pessoas.people_panels.nivel_maximo_da_carreira") : (GameText.Get("pessoas.people_panels.xp") + " ") + Mathf.Min(d.xp, need) + (" " + GameText.Get("pessoas.people_panels.de_2") + " ") + need + (" " + GameText.Get("pessoas.people_panels.para") + " ") + PeopleUi.Level(Hiring.Next(d.seniority)),
                Theme.MonoBold, 14, Theme.TextMuted, InfoX, 436, InfoW, 20);
        }

        void BuildMemberActions(DeveloperDef d)
        {
            var s = Company.Settings;
            bool top = d.seniority == Seniority.TechLead;
            var promote = SmallButton("Promote", content, top ? GameText.Get("pessoas.people_panels.tech_lead_2") : LockedOr((GameText.Get("pessoas.people_panels.promover") + " ") + Theme.Money(Hiring.PromoteCost(d, s))), Company.CanPromote(d),
                () => Act(() => Company.Promote(d.id), Sfx.LevelUp), Ui.ButtonStyle.Primary);
            promote.Rect.Place(new Vector2(0, 1), new Vector2(InfoX, -480), new Vector2(300, 56));
            int fireCost = Hiring.FireCost(d, s);
            var fire = SmallButton("Fire", content, LockedOr((GameText.Get("pessoas.people_panels.demitir") + " ") + Theme.Money(fireCost)), Company.CanChangeTeam && Company.Cash >= fireCost, FireNow, Ui.ButtonStyle.Ghost);
            fire.Rect.Place(new Vector2(0, 1), new Vector2(InfoX + 316, -480), new Vector2(240, 56));
            PeopleUi.Label(content, MemberNote(d), Theme.Body, 16, Theme.TextMuted, InfoX, 552, InfoW, 110, true);
        }

        void FireNow()
        {
            if (!Company.Fire(person.id)) return;

            SynthAudioService.Instance.Play(Sfx.Fire);
            OnChanged?.Invoke();
            Hide();
        }

        string MemberNote(DeveloperDef d)
        {
            if (!Company.CanChangeTeam) return GameText.Get("pessoas.people_panels.durante_um_contrato_a_equipe");
            if (d.seniority == Seniority.Senior && !Tiers.TechLeadFor(Company.Tier)) return (GameText.Get("pessoas.people_panels.tech_lead_so_na") + " ") + Tiers.Get(Tiers.Large).Name + ".";
            if (d.seniority == Seniority.Senior && Company.HasTechLead) return GameText.Get("pessoas.people_panels.a_empresa_ja_tem_um");
            if (d.seniority != Seniority.TechLead && !Hiring.CanPromote(d)) return GameText.Get("pessoas.people_panels.cada_etapa_de_cartao_terminada");
            return GameText.Get("pessoas.people_panels.demitir_custa_mais_quanto_mais");
        }

        void BuildCandidateActions(DeveloperDef d)
        {
            Caption(GameText.Get("pessoas.people_panels.contratacao"), 316);
            bool interviewed = Company.IsInterviewed(d.id);
            var interview = SmallButton("Interview", content, interviewed ? GameText.Get("pessoas.people_panels.entrevistado") : (GameText.Get("pessoas.people_panels.entrevistar") + " ") + Theme.Money(Company.InterviewCost),
                !interviewed && Company.Cash >= Company.InterviewCost && Company.IsRecruiting, () => Act(() => Company.Interview(d.id)), Ui.ButtonStyle.Secondary);
            interview.Rect.Place(new Vector2(0, 1), new Vector2(InfoX, -342), new Vector2(300, 56));
            int cost = Hiring.HireCost(d, Company.Settings);
            var hire = SmallButton("Hire", content, LockedOr((GameText.Get("pessoas.people_panels.contratar") + " ") + Theme.Money(cost)), Company.CanChangeTeam && Company.HasFreeSeat && Company.IsRecruiting && Company.Cash >= cost,
                HireNow, Ui.ButtonStyle.Primary);
            hire.Rect.Place(new Vector2(0, 1), new Vector2(InfoX + 316, -342), new Vector2(300, 56));
            PeopleUi.Label(content, GameText.Get("pessoas.people_panels.contratar_custa_uma_semana_do"),
                Theme.Body, 16, Theme.TextMuted, InfoX, 414, InfoW, 60, true);
        }

        void HireNow()
        {
            if (!Company.Hire(person.id)) return;

            SynthAudioService.Instance.Play(Sfx.Purchase);
            OnChanged?.Invoke();
            Hide();
        }

        void Caption(string text, float y) =>
            Ui.Label("Caption", content, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(InfoX, -y), new Vector2(InfoW, 18));
    }

    /// <summary>
    /// Mesa vazia (ADR-0058): abrir a vaga paga o RH (anúncio e triagem); depois os candidatos da rodada aparecem em
    /// fichas, com entrevista para revelar o traço e o botão de contratar.
    /// </summary>
    public class VacancyPanel : OfficeModal
    {
        protected override string LockedDuringProject => GameText.Get("pessoas.people_panels.abrir_vaga_e_contratar_so");

        const float CardW = 440, CardH = 600, CardGap = 22;

        RectTransform content;
        ProfilePanel profile;

        VacancyPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static VacancyPanel Create(RectTransform root, Company c, Action onChanged, ProfilePanel profile)
        {
            var p = new VacancyPanel(c, onChanged) { profile = profile };
            p.BuildFrame(root, "VacancyPanel", GameText.Get("pessoas.people_panels.mesa_livre"), new Vector2(1500, 800), true);
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        protected override void Refresh()
        {
            Clear(content);
            if (!Company.IsRecruiting)
            {
                BuildClosed();
                return;
            }

            var list = Company.Candidates;
            if (list.Count == 0)
            {
                PeopleUi.Label(content, GameText.Get("pessoas.people_panels.os_candidatos_desta_rodada_ja"),
                    Theme.Body, 20, Theme.TextMuted, 0, 0, 1300, 60, true);
                return;
            }
            for (int i = 0; i < list.Count; i++) CandidateCard(list[i], i);
        }

        void BuildClosed()
        {
            PeopleUi.Label(content,
                (GameText.Get("pessoas.people_panels.esta_mesa_esta_pronta_para") + " ") +
                GameText.Get("pessoas.people_panels.em_fichas_e_cada_um"),
                Theme.Body, 22, Theme.Text, 0, 0, 1300, 120, true).lineSpacing = 1.25f;
            PeopleUi.Label(content,
                (GameText.Get("pessoas.people_panels.a_vaga_vale_ate_alguem") + " ") +
                (GameText.Get("pessoas.people_panels.abrir_vaga") + " ") + Theme.Money(Company.RecruitCost) + (" " + GameText.Get("pessoas.people_panels.entrevista") + " ") + Theme.Money(Company.InterviewCost) + (" " + GameText.Get("pessoas.people_panels.por_candidato_contratacao_uma_semana")),
                Theme.Body, 18, Theme.TextMuted, 0, 140, 1300, 80, true);

            string why = !Company.CanChangeTeam ? GameText.Get("pessoas.people_panels.durante_um_contrato_a_equipe_2") : Company.Cash < Company.RecruitCost ? GameText.Get("pessoas.people_panels.falta_caixa_para_abrir_a") : "";
            var open = SmallButton("OpenVacancy", content, LockedOr((GameText.Get("pessoas.people_panels.abrir_vaga_2") + " ") + Theme.Money(Company.RecruitCost)), Company.CanOpenVacancy, () => Act(Company.OpenVacancy), Ui.ButtonStyle.Primary);
            open.Rect.Place(new Vector2(0, 1), new Vector2(0, -250), new Vector2(340, 64));
            PeopleUi.Label(content, why, Theme.Body, 17, Theme.Error, 360, 268, 900, 30);
        }

        void CandidateCard(DeveloperDef d, int i)
        {
            var card = Ui.Box("Candidate" + i, content, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(i * (CardW + CardGap), 0), new Vector2(CardW, CardH));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 8);
            PeopleUi.Portrait(card, d.appearance, 8, new Vector2(0, -24), d.skill);
            Ui.Label("Name", card, d.name, Theme.Display, 36, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 226, 44, 12, 12);
            Ui.Label("Role", card, PeopleUi.Area(d.skill).ToUpperInvariant() + " · " + PeopleUi.Level(d.seniority).ToUpperInvariant(), Theme.MonoBold, 14, Theme.InkMuted,
                TextAnchor.MiddleCenter).rectTransform.HBand(true, 272, 20, 12, 12);
            Ui.Label("Salary", card, PeopleUi.Asks(Hiring.SalaryOf(d, Company.Settings)) + (d.PayPercent < 100 ? (" " + GameText.Get("pessoas.people_panels.abaixo_do_mercado")) : d.PayPercent > 100 ? (" " + GameText.Get("pessoas.people_panels.acima_do_mercado")) : ""),
                Theme.Body, 14, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 298, 24, 8, 8);

            bool known = Company.IsInterviewed(d.id);
            var t = Traits.Get(d.trait);
            var trait = Ui.Box("Trait", card, Theme.Panel).rectTransform;
            trait.HBand(true, 334, 96, 20, 20);
            Ui.Label("Name", trait, known ? t.Name.ToUpperInvariant() : GameText.Get("pessoas.people_panels.traco_2"), Theme.Display, 22, known ? Theme.Safety : Theme.TextMuted).rectTransform.HBand(true, 10, 28, 16, 12);
            Ui.Label("Detail", trait, known ? t.Detail : GameText.Get("pessoas.people_panels.entreviste_para_descobrir"), Theme.Body, 14, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 42, 48, 16, 12);

            var interview = SmallButton("Interview" + i, card, known ? GameText.Get("pessoas.people_panels.entrevistado") : (GameText.Get("pessoas.people_panels.entrevistar") + " ") + Theme.Money(Company.InterviewCost),
                !known && Company.Cash >= Company.InterviewCost, () => Act(() => Company.Interview(d.id)), Ui.ButtonStyle.Secondary);
            interview.Rect.Place(new Vector2(0, 0), new Vector2(20, 82), new Vector2(CardW / 2 - 26, 50));
            var view = SmallButton("Profile" + i, card, GameText.Get("pessoas.people_panels.ver_perfil"), true, () => profile.ShowFor(d, true), Ui.ButtonStyle.Secondary);
            view.Rect.Place(new Vector2(1, 0), new Vector2(-20, 82), new Vector2(CardW / 2 - 26, 50));
            int cost = Hiring.HireCost(d, Company.Settings);
            var hire = SmallButton("Hire" + i, card, LockedOr((GameText.Get("pessoas.people_panels.contratar") + " ") + Theme.Money(cost)), Company.CanChangeTeam && Company.HasFreeSeat && Company.Cash >= cost, () => HireNow(d.id),
                Ui.ButtonStyle.Primary);
            hire.Rect.Place(new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(CardW - 40, 54));
        }

        void HireNow(string id)
        {
            if (!Company.Hire(id)) return;

            SynthAudioService.Instance.Play(Sfx.Purchase);
            OnChanged?.Invoke();
            Hide();
        }
    }
}
