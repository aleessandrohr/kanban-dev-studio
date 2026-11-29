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
        public static string Salary(int perWeek) => GameText.Format("pessoas.salary.weekly", Theme.Money(perWeek));

        public static string Asks(int perWeek) => GameText.Format("pessoas.salary.asks_weekly", Theme.Money(perWeek));

        public static string Level(Seniority s) =>
            s == Seniority.Junior ? GameText.Get("pessoas.people_panels.junior") : s == Seniority.Pleno ? "Pleno" : s == Seniority.Senior ? GameText.Get("pessoas.people_panels.senior") : GameText.Get("pessoas.people_panels.tech_lead");

        public static string Area(Skill s) => s == Skill.Development ? "Desenvolvimento" : GameText.Get("pessoas.people_panels.testes_qa");

        /// <summary>
        /// A equipe por nível, em minúsculas ("2 júnior · 1 sênior"), sem números de complexidade (beta.76): o jogador
        /// sente a dificuldade no quadro e decide promover e contratar pelo que vê acontecer.
        /// </summary>
        public static string LevelMix(System.Collections.Generic.IEnumerable<DeveloperDef> team, bool compact = false)
        {
            var parts = new System.Collections.Generic.List<string>();
            for (var s = Seniority.TechLead; s >= Seniority.Junior; s--)
            {
                int n = 0;
                foreach (var m in team) if (m.seniority == s) n++;
                if (n > 0) parts.Add(n + " " + (compact ? ColumnView.SeniorityTag(s) : Level(s).ToLowerInvariant()));
            }
            return string.Join(" · ", parts);
        }

        /// <summary>Retrato grande em moldura: o boneco da pessoa em pixel art, sem filtro.</summary>
        public static RectTransform Portrait(Transform parent, int appearance, int scale, Vector2 pos, Skill? area = null, Pose pose = Pose.Idle)
        {
            var frame = Ui.Box("Portrait", parent, Theme.SafetyDark).rectTransform;
            var size = new Vector2(Crew.W * scale + 24, Crew.H * scale + 24);
            frame.Place(new Vector2(0.5f, 1), pos, size);
            Ui.Box("Back", frame, Theme.Floor).rectTransform.Fill(6);
            var img = Ui.Rect("Figure", frame).gameObject.AddComponent<Image>();
            img.sprite = Crew.Portrait(appearance, area, pose);
            img.raycastTarget = false;
            img.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Crew.W * scale, Crew.H * scale));
            return frame;
        }

        public static Text Label(Transform parent, string text, Font font, int size, Color color, float x, float y, float w, float h, bool wrap = false) =>
            Place(Ui.Label("Text", parent, text, font, size, color, TextAnchor.UpperLeft, wrap: wrap), x, y, w, h);

        public static Pose PortraitPose(Trait trait)
        {
            switch (trait)
            {
                case Trait.Fast:
                case Trait.Tireless:
                case Trait.Communicator:
                case Trait.Mentor:
                    return Pose.Happy;
                case Trait.Careful:
                case Trait.Focused:
                    return Pose.Work;
                default:
                    return Pose.Idle;
            }
        }

        public static RectTransform TeamIdentity(RectTransform parent, DeveloperDef person, float x, float width, float height, Pose pose, bool compact = false)
        {
            var card = Ui.Box("Identity", parent, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(x, 0), new Vector2(width, height));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 5);
            Portrait(card, person.appearance, compact ? 9 : 13, new Vector2(0, compact ? -24 : -32), person.skill, pose);
            Ui.Label("Name", card, person.name, Theme.Display, compact ? 40 : 52, Theme.Ink, TextAnchor.MiddleCenter).Shrink()
                .rectTransform.HBand(true, compact ? 244 : 328, compact ? 46 : 56, 16, 16);
            Ui.Label("Role", card, Area(person.skill) + " · " + Level(person.seniority), Theme.Body, 20, Theme.Ink, TextAnchor.MiddleCenter)
                .Shrink().rectTransform.HBand(true, compact ? 292 : 392, compact ? 44 : 32, 16, 16);
            return card;
        }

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
        Text heading;
        DeveloperDef person;
        bool candidate, confirmFire;

        protected override void OnEscape()
        {
            if (!confirmFire) { base.OnEscape(); return; }
            confirmFire = false;
            Refresh();
        }
        ProfilePanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static ProfilePanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new ProfilePanel(c, onChanged);
            p.BuildFrame(root, "ProfilePanel", GameText.Get("pessoas.people_panels.perfil"), new Vector2(1260, 800), true);
            p.heading = p.Panel.Find("Heading").GetComponent<Text>();
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        public void ShowFor(DeveloperDef d, bool isCandidate)
        {
            person = d;
            candidate = isCandidate;
            confirmFire = false;
            Panel.sizeDelta = candidate ? new Vector2(1260, 800) : new Vector2(1500, 840);
            heading.text = GameText.Get(candidate ? "pessoas.people_panels.perfil" : "pessoas.profile.team_title");
            Show();
        }

        protected override void Refresh()
        {
            Clear(content);
            if (person == null) return;

            if (candidate)
            {
                BuildCard(person);
                BuildAbout(person);
                BuildTrait(person);
                BuildCandidateActions(person);
                return;
            }

            person = Company.Data.team.Find(m => m.id == person.id);
            if (person != null) BuildTeamProfile(person);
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
            string money = PeopleUi.Asks(Economy.WeeklySalary(d, s.salaryPercent));
            Ui.Label("Salary", card, money, Theme.Body, 18, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 432, 26, 12, 12);
            Ui.Label("Ask", card, d.PayPercent < 100 ? GameText.Get("pessoas.people_panels.pede_abaixo_do_mercado") : d.PayPercent > 100 ? GameText.Get("pessoas.people_panels.pede_acima_do_mercado") : GameText.Get("pessoas.people_panels.pede_o_salario_de_mercado"),
                Theme.Body, 16, Theme.InkMuted, TextAnchor.UpperCenter, wrap: true).rectTransform.HBand(true, 476, 40, 20, 20);
            int points = Company.PointsPerWeek(d);
            int areaPoints = Company.AreaPointsPerWeek(d.skill);
            string output = GameText.Format("pessoas.output.candidate", points, PeopleUi.Area(d.skill), areaPoints, areaPoints + points);
            Ui.Label("Output", card, output, Theme.Body, 16, Theme.Ink, TextAnchor.UpperCenter, wrap: true)
                .rectTransform.HBand(true, 528, 72, 20, 20);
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

        void BuildTeamProfile(DeveloperDef d)
        {
            const float identityWidth = 408, summaryX = 440, summaryWidth = 964;
            var identity = PeopleUi.TeamIdentity(content, d, 0, identityWidth, 560, PeopleUi.PortraitPose(d.trait));
            Ui.Box("Divider", identity, Theme.SafetyDark).rectTransform.HBand(true, 448, 3, 24, 24);
            var bio = Profiles.Of(d);
            Ui.Label("Quote", identity, bio.Quote, Theme.BodyBold, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true).Shrink()
                .rectTransform.HBand(true, 472, 64, 24, 24);

            var summary = Ui.Rect("TeamSummary", content);
            summary.Place(new Vector2(0, 1), new Vector2(summaryX, 0), new Vector2(summaryWidth, 692));

            ProfileProduction.Build(summary, Company.ProductionOf(d), d, Company.BuildTeamDef());

            int salary = Economy.WeeklySalary(d, Company.Settings.salaryPercent);
            Ui.Label("Salary", summary, PeopleUi.Salary(salary), Theme.MonoBold, 22, Theme.Text).Shrink()
                .rectTransform.HBand(true, 272, 24);
            BuildPromotion(summary, d, summaryWidth);
            BuildDismissal(summary, d, summaryWidth);
        }

        static void TeamHeading(RectTransform parent, string key, float y)
        {
            Ui.Label("Section", parent, GameText.Get(key), Theme.Display, 34, Theme.Safety).rectTransform.HBand(true, y, 42);
        }

        void BuildPromotion(RectTransform summary, DeveloperDef d, float width)
        {
            if (d.seniority == Seniority.TechLead)
            {
                TeamHeading(summary, "pessoas.people_panels.carreira", 312);
                PeopleUi.Label(summary, GameText.Get("pessoas.people_panels.nivel_maximo_da_carreira"), Theme.Display, 40, Theme.Text, 0, 360, width, 48);
                return;
            }

            TeamHeading(summary, "pessoas.profile.next_promotion", 312);
            var next = Hiring.Next(d.seniority);
            string transition = PeopleUi.Level(d.seniority).ToUpperInvariant() + " → " + PeopleUi.Level(next).ToUpperInvariant();
            PeopleUi.Label(summary, transition, Theme.Display, 46, Theme.Text, 0, 360, width, 56).Shrink();

            int need = Hiring.XpToPromote(d.seniority);
            float fill = Mathf.Clamp01(d.xp / (float)need);
            var track = Ui.Box("XpTrack", summary, Theme.Rule).rectTransform;
            track.Place(new Vector2(0, 1), new Vector2(0, -432), new Vector2(width - 156, 16));
            Ui.Box("Fill", track, fill >= 1f ? Theme.Ok : Theme.Safety).rectTransform.Anchor(0, 0, fill, 1);
            PeopleUi.Label(summary, GameText.Format("pessoas.profile.xp", Mathf.Min(d.xp, need), need),
                Theme.MonoBold, 18, Theme.Text, width - 140, 424, 140, 32).Shrink();

            int gain = Company.PromotionGain(d);
            string gainText = (gain > 0 ? "+" : "") + GameText.Format("pessoas.profile.weekly_points", gain);
            PromotionRow(summary, "pessoas.profile.production_gain", gainText, 464);
            PromotionRow(summary, "pessoas.profile.new_salary",
                PeopleUi.Salary(Economy.WeeklySalary(next, d.skill, Company.Settings.salaryPercent)), 496);

            int cost = Hiring.PromoteCost(d, Company.Settings);
            var promote = SmallButton("Promote", summary, GameText.Format("pessoas.profile.promote_cost", Theme.Money(cost)),
                Company.CanPromote(d), () =>
                {
                    var before = d.seniority;
                    Act(() => Company.Promote(d.id), Sfx.LevelUp);
                    // ADR-0106, etapa 6: a promoção é uma conquista da pessoa, com confete e brilho.
                    if (d.seniority != before)
                    {
                        Fx.Confetti(Panel, 28, 260f);
                        Fx.Glow(Panel);
                        Fx.Float(Panel, GameText.Get("pessoas.fx.promoted"), Theme.Safety);
                    }
                }, Ui.ButtonStyle.Primary);
            promote.Rect.Place(new Vector2(0, 1), new Vector2(0, -544), new Vector2(392, 48));
            PeopleUi.Label(summary, PromotionBlock(d, need, cost), Theme.Body, 17, Theme.TextMuted, 408, 552, width - 408, 40, true).Shrink();
        }

        static void PromotionRow(RectTransform summary, string key, string value, float y)
        {
            PeopleUi.Label(summary, GameText.Get(key), Theme.Body, 20, Theme.TextMuted, 0, y, 234, 28);
            PeopleUi.Label(summary, value, Theme.MonoBold, 21, Theme.Text, 252, y, 550, 29).Shrink();
        }

        string PromotionBlock(DeveloperDef d, int need, int cost)
        {
            if (!Company.CanChangeTeam) return BetweenProjects;
            if (d.seniority == Seniority.Senior && !Tiers.TechLeadFor(Company.Tier))
                return GameText.Get("pessoas.people_panels.tech_lead_so_na") + " " + Tiers.Get(Tiers.Large).Name + ".";
            if (d.seniority == Seniority.Senior && Company.HasTechLeadIn(d.skill))
                return GameText.Get("pessoas.people_panels.a_empresa_ja_tem_um");
            if (d.xp < need) return GameText.Format("pessoas.profile.xp_missing", need - d.xp);
            return Company.Cash < cost ? GameText.Get("pessoas.profile.cash_short") : "";
        }

        void BuildDismissal(RectTransform summary, DeveloperDef d, float width)
        {
            Ui.Box("DismissRule", summary, Theme.Rule).rectTransform.HBand(true, 620, 2);
            int cost = Hiring.FireCost(d, Company.Settings);
            bool canFire = Company.CanChangeTeam && Company.AreaCount(d.skill) > 1 && Company.Cash >= cost;
            string note = confirmFire ? GameText.Format("pessoas.profile.fire_confirm", d.name, Theme.Money(cost))
                : !Company.CanChangeTeam ? BetweenProjects
                : Company.AreaCount(d.skill) <= 1 ? GameText.Get("pessoas.profile.keep_area")
                : Company.Cash < cost ? GameText.Get("pessoas.profile.cash_short") : "";
            PeopleUi.Label(summary, note, Theme.Body, 16, Theme.TextMuted, 0, 647, width - 370, 42, true).Shrink();
            var fire = SmallButton("Fire", summary, GameText.Get(confirmFire ? "pessoas.profile.confirm" : "pessoas.people_panels.demitir"),
                canFire, () =>
                {
                    if (confirmFire) FireNow();
                    else { confirmFire = true; Refresh(); }
                }, Ui.ButtonStyle.Ghost);
            fire.Rect.Place(new Vector2(1, 1), new Vector2(0, -638), new Vector2(238, 48));
            if (canFire) fire.Label.color = Theme.Error;
            if (confirmFire)
            {
                var cancel = SmallButton("CancelFire", summary, GameText.Get("pessoas.profile.cancel"), true,
                    () => { confirmFire = false; Refresh(); }, Ui.ButtonStyle.Ghost);
                cancel.Rect.Place(new Vector2(1, 1), new Vector2(-240, -638), new Vector2(126, 48));
            }
        }

        void FireNow()
        {
            if (!Company.Fire(person.id)) return;

            SynthAudioService.Instance.Play(Sfx.Fire);
            OnChanged?.Invoke();
            Hide();
        }

        void BuildCandidateActions(DeveloperDef d)
        {
            Caption(GameText.Get("pessoas.people_panels.contratacao"), 316);
            bool interviewed = Company.IsInterviewed(d.id);
            var interview = SmallButton("Interview", content, interviewed ? GameText.Get("pessoas.people_panels.entrevistado") : (GameText.Get("pessoas.people_panels.entrevistar") + " ") + Theme.Money(Company.InterviewCost),
                !interviewed && Company.Cash >= Company.InterviewCost && Company.IsRecruiting, () => Act(() => Company.Interview(d.id)), Ui.ButtonStyle.Secondary);
            interview.Rect.Place(new Vector2(0, 1), new Vector2(InfoX, -342), new Vector2(300, 56));
            int cost = Hiring.HireCost(d, Company.Settings);
            var hire = SmallButton("Hire", content, HireLabel(d, cost), Company.CanHire(d),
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
            var open = Ui.Button("OpenVacancy", content, LockedOr((GameText.Get("pessoas.people_panels.abrir_vaga_2") + " ") + Theme.Money(Company.RecruitCost)), Ui.ButtonStyle.Primary, () => Act(Company.OpenVacancy), 22);
            open.Button.interactable = Company.CanOpenVacancy;
            open.Rect.Place(new Vector2(0, 1), new Vector2(0, -250), new Vector2(340, 64));
            PeopleUi.Label(content, why, Theme.Body, 17, Theme.Error, 360, 268, 900, 30);
            PeopleUi.Label(content, GameText.Format("pessoas.vacancy.points", Company.AreaPointsPerWeek(Skill.Development), Company.AreaPointsPerWeek(Skill.Testing)),
                Theme.Body, 20, Theme.Safety, 0, 340, 1300, 60, true);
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
            Ui.Label("Salary", card, PeopleUi.Asks(Economy.WeeklySalary(d, Company.Settings.salaryPercent)) + (d.PayPercent < 100 ? (" " + GameText.Get("pessoas.people_panels.abaixo_do_mercado")) : d.PayPercent > 100 ? (" " + GameText.Get("pessoas.people_panels.acima_do_mercado")) : ""),
                Theme.Body, 14, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.HBand(true, 298, 24, 8, 8);

            bool known = Company.IsInterviewed(d.id);
            var t = Traits.Get(d.trait);
            var trait = Ui.Box("Trait", card, Theme.Panel).rectTransform;
            trait.HBand(true, 334, 96, 20, 20);
            Ui.Label("Name", trait, known ? t.Name.ToUpperInvariant() : GameText.Get("pessoas.people_panels.traco_2"), Theme.Display, 22, known ? Theme.Safety : Theme.TextMuted).rectTransform.HBand(true, 6, 28, 16, 12);
            Ui.Label("Detail", trait, known ? t.Detail : GameText.Get("pessoas.people_panels.entreviste_para_descobrir"), Theme.Body, 14, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true)
                .rectTransform.HBand(true, 36, 60, 16, 12);

            Ui.Label("Gain", card, GameText.Format("pessoas.output.gain", Company.PointsPerWeek(d)),
                Theme.MonoBold, 16, Theme.Ink, TextAnchor.MiddleCenter).Shrink().rectTransform.HBand(true, 436, 26, 16, 16);

            var interview = SmallButton("Interview" + i, card, known ? GameText.Get("pessoas.people_panels.entrevistado") : (GameText.Get("pessoas.people_panels.entrevistar") + " ") + Theme.Money(Company.InterviewCost),
                !known && Company.Cash >= Company.InterviewCost, () => Act(() => Company.Interview(d.id)), Ui.ButtonStyle.Secondary);
            interview.Rect.Place(new Vector2(0, 0), new Vector2(20, 82), new Vector2(CardW / 2 - 26, 50));
            var view = SmallButton("Profile" + i, card, GameText.Get("pessoas.people_panels.ver_perfil"), true, () => profile.ShowFor(d, true), Ui.ButtonStyle.Secondary);
            view.Rect.Place(new Vector2(1, 0), new Vector2(-20, 82), new Vector2(CardW / 2 - 26, 50));
            int cost = Hiring.HireCost(d, Company.Settings);
            var hire = SmallButton("Hire" + i, card, HireLabel(d, cost), Company.CanHire(d), () => HireNow(d.id),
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
