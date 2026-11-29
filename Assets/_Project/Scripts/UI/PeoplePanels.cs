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
    /// Perfil de uma pessoa da equipe no escritório.
    /// </summary>
    public class ProfilePanel : OfficeModal
    {

        static readonly Vector2 TeamSize = new Vector2(1200, 840);

        RectTransform content;
        DeveloperDef person;
        bool confirmFire;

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
            p.BuildFrame(root, "ProfilePanel", GameText.Get("pessoas.profile.team_title"), TeamSize, true);
            p.content = Ui.Rect("Content", p.Body);
            p.content.Fill();
            return p;
        }

        public void ShowFor(DeveloperDef d)
        {
            person = d;
            confirmFire = false;
            Show();
        }

        protected override void Refresh()
        {
            Clear(content);
            if (person == null) return;

            person = Company.Data.team.Find(m => m.id == person.id);
            if (person != null) BuildTeamProfile(person);
        }

        void BuildTeamProfile(DeveloperDef d)
        {
            const float identityWidth = 336, summaryX = identityWidth + 32;
            var identity = PeopleUi.TeamIdentity(content, d, 0, identityWidth, 560, PeopleUi.PortraitPose(d.trait));
            Ui.Box("Divider", identity, Theme.SafetyDark).rectTransform.HBand(true, 448, 3, 24, 24);
            var bio = Profiles.Of(d);
            Ui.Label("Quote", identity, bio.Quote, Theme.BodyBold, 21, Theme.Ink, TextAnchor.UpperLeft, wrap: true).Shrink()
                .rectTransform.HBand(true, 472, 64, 24, 24);

            var summary = Ui.Rect("TeamSummary", content);
            summary.HBand(true, 0, 692, summaryX);
            float summaryWidth = summary.rect.width;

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
            const float buttonWidth = 304, noteX = buttonWidth + 16;
            promote.Rect.Place(new Vector2(0, 1), new Vector2(0, -544), new Vector2(buttonWidth, 48));
            PeopleUi.Label(summary, PromotionBlock(d, need, cost), Theme.Body, 17, Theme.TextMuted, noteX, 552, width - noteX, 40, true).Shrink();
        }

        static void PromotionRow(RectTransform summary, string key, string value, float y)
        {
            PeopleUi.Label(summary, GameText.Get(key), Theme.Body, 20, Theme.TextMuted, 0, y, 234, 28);
            Ui.Label("Value", summary, value, Theme.MonoBold, 21, Theme.Text, TextAnchor.UpperLeft)
                .Shrink().rectTransform.HBand(true, y, 29, 252);
        }

        string PromotionBlock(DeveloperDef d, int need, int cost)
        {
            if (d.seniority == Seniority.Senior && !Tiers.TechLeadFor(Company.Tier))
                return GameText.Get("pessoas.people_panels.tech_lead_so_na") + " " + Tiers.Get(Tiers.Large).Name + ".";
            if (d.seniority == Seniority.Senior && Company.HasTechLeadIn(d.skill))
                return GameText.Get("pessoas.people_panels.a_empresa_ja_tem_um");
            if (d.xp < need) return GameText.Format("pessoas.profile.xp_missing", need - d.xp);
            return Company.Cash < cost ? GameText.Get("pessoas.profile.cash_short") : "";
        }

        void BuildDismissal(RectTransform summary, DeveloperDef d, float width)
        {
            const float fireWidth = 176, cancelWidth = 120, gap = 16;
            Ui.Box("DismissRule", summary, Theme.Rule).rectTransform.HBand(true, 620, 2);
            int cost = Hiring.FireCost(d, Company.Settings);
            bool canFire = !Company.IsBankrupt && Company.AreaCount(d.skill) > 1 && Company.Cash >= cost;
            string note = confirmFire ? GameText.Format("pessoas.profile.fire_confirm", d.name, Theme.Money(cost))
                : Company.AreaCount(d.skill) <= 1 ? GameText.Get("pessoas.profile.keep_area")
                : Company.Cash < cost ? GameText.Get("pessoas.profile.cash_short") : "";
            float actionsWidth = confirmFire ? fireWidth + gap + cancelWidth : fireWidth;
            PeopleUi.Label(summary, note, Theme.Body, 16, Theme.TextMuted, 0, 647, width - actionsWidth - gap, 42, true).Shrink();
            var fire = SmallButton("Fire", summary, GameText.Get(confirmFire ? "pessoas.profile.confirm" : "pessoas.people_panels.demitir"),
                canFire, () =>
                {
                    if (confirmFire) FireNow();
                    else { confirmFire = true; Refresh(); }
                }, Ui.ButtonStyle.Ghost);
            fire.Rect.Place(new Vector2(1, 1), new Vector2(0, -638), new Vector2(fireWidth, 48));
            if (canFire) fire.Label.color = Theme.Error;
            if (confirmFire)
            {
                var cancel = SmallButton("CancelFire", summary, GameText.Get("pessoas.profile.cancel"), true,
                    () => { confirmFire = false; Refresh(); }, Ui.ButtonStyle.Ghost);
                cancel.Rect.Place(new Vector2(1, 1), new Vector2(-fireWidth - gap, -638), new Vector2(cancelWidth, 48));
            }
        }

        void FireNow()
        {
            if (!Company.Fire(person.id)) return;

            SynthAudioService.Instance.Play(Sfx.Fire);
            OnChanged?.Invoke();
            Hide();
        }

    }

    /// <summary>Recrutamento direto pela mesa livre, com fichas reveladas individualmente na entrevista.</summary>
    public class VacancyPanel : OfficeModal
    {

        const float CardW = 392, CardH = 504, CardGap = 24, CardInset = 20;
        RectTransform content;
        Text heading;
        Skill area;
        string failedHireId;

        VacancyPanel(Company company, Action onChanged) : base(company, onChanged) { }

        public static VacancyPanel Create(RectTransform root, Company company, Action onChanged)
        {
            var panel = new VacancyPanel(company, onChanged);
            panel.BuildFrame(root, "VacancyPanel", GameText.Get("pessoas.recruit.title"), new Vector2(1320, 644), true);
            panel.heading = panel.Panel.Find("Heading").GetComponent<Text>().Shrink();
            panel.heading.rectTransform.Place(new Vector2(0, 1), new Vector2(48, -22), new Vector2(408, 46));
            panel.content = Ui.Rect("Content", panel.Body);
            panel.content.Fill();
            return panel;
        }

        public void Open(Skill selectedArea)
        {
            area = selectedArea;
            heading.text = GameText.Format("pessoas.recruit.area_title", PeopleUi.Area(area).ToUpperInvariant());
            failedHireId = null;
            if (Company.PrepareRecruitment()) OnChanged?.Invoke();
            Show();
        }

        protected override void Refresh()
        {
            Clear(content);
            var candidates = Company.CandidatesForArea(area);
            if (candidates.Count == 0)
            {
                Ui.Label("Empty", content, GameText.Get("pessoas.people_panels.os_candidatos_desta_rodada_ja"),
                    Theme.Body, 20, Theme.TextMuted, wrap: true).rectTransform.HBand(true, 0, 64);
                return;
            }

            int interviewCost = Company.InterviewCost;
            for (int i = 0; i < candidates.Count; i++) CandidateCard(candidates[i], i, interviewCost);
        }

        void CandidateCard(DeveloperDef person, int index, int interviewCost)
        {
            var card = Ui.Box("Candidate" + index, content, Theme.Paper).rectTransform;
            card.Place(new Vector2(0, 1), new Vector2(index * (CardW + CardGap), 0), new Vector2(CardW, CardH));
            Ui.Box("Stripe", card, Theme.Safety).rectTransform.HBand(true, 0, 5);
            PeopleUi.Portrait(card, person.appearance, 6, new Vector2(0, -16), person.skill);
            Ui.Label("Name", card, person.name, Theme.Display, 36, Theme.Ink, TextAnchor.MiddleCenter)
                .Shrink().rectTransform.HBand(true, 164, 40, CardInset, CardInset);
            Ui.Label("Area", card, PeopleUi.Area(person.skill), Theme.BodyBold, 17, Theme.InkMuted, TextAnchor.MiddleCenter)
                .Shrink().rectTransform.HBand(true, 206, 24, CardInset, CardInset);

            bool known = Company.IsInterviewed(person.id);
            bool eligible = Company.CanConsider(person);
            if (known) BuildDetails(card, person);
            else
            {
                var hidden = Ui.Box("HiddenDetails", card, Theme.PaperDone).rectTransform;
                hidden.HBand(true, 248, 104, CardInset, CardInset);
                Ui.Label("Locked", hidden, GameText.Get("pessoas.recruit.hidden"), Theme.BodyBold, 17, Theme.Ink, TextAnchor.MiddleCenter)
                    .Shrink().rectTransform.Fill(12);
                if (failedHireId == person.id)
                    Ui.Label("HireFailure", card, GameText.Get("pessoas.recruit.no_cash"), Theme.Body, 15, Theme.Error, TextAnchor.MiddleCenter)
                        .Shrink().rectTransform.HBand(true, 356, 28, CardInset, CardInset);

                var interview = SmallButton("Interview" + index, card, GameText.Format("pessoas.recruit.interview",
                    Theme.Money(interviewCost)), eligible && Company.Cash >= interviewCost,
                    () => Act(() => Interview(person.id)));
                interview.Rect.HBand(false, 68, 44, CardInset, CardInset);
            }

            string label = Company.AreaFull(person.skill) ? GameText.Get("pessoas.recruit.area_full")
                : !known ? GameText.Get("pessoas.recruit.blind_hire")
                : Company.CanHire(person) ? GameText.Format("pessoas.recruit.hire", Theme.Money(Hiring.HireCost(person, Company.Settings)))
                : GameText.Get("pessoas.profile.cash_short");
            var hire = SmallButton("Hire" + index, card, label, eligible && (!known || Company.CanHire(person)),
                () => HireNow(person.id), Ui.ButtonStyle.Primary);
            hire.Rect.HBand(false, 16, 44, CardInset, CardInset);
        }

        void BuildDetails(RectTransform card, DeveloperDef person)
        {
            const float columnWidth = 164;
            var data = Ui.Rect("Details", card);
            data.HBand(true, 234, 206, CardInset, CardInset);
            var output = Company.ProductionOf(person);
            var trait = Traits.Get(person.trait);

            PeopleUi.Label(data, GameText.Get("pessoas.recruit.level"), Theme.MonoBold, 13, Theme.InkMuted, 0, 0, columnWidth, 18);
            PeopleUi.Label(data, PeopleUi.Level(person.seniority), Theme.BodyBold, 19, Theme.Ink, 0, 20, columnWidth, 28).Shrink();
            PeopleUi.Label(data, GameText.Get("pessoas.recruit.salary"), Theme.MonoBold, 13, Theme.InkMuted, 184, 0, columnWidth, 18);
            PeopleUi.Label(data, Theme.Money(Hiring.HireCost(person, Company.Settings)), Theme.MonoBold, 19, Theme.Ink,
                184, 20, columnWidth, 28).Shrink();

            Ui.Box("Rule", data, Theme.PaperDone).rectTransform.HBand(true, 50, 2);
            Ui.Label("Points", data, GameText.Format("pessoas.profile.weekly_points", output.WithTrait), Theme.Display, 27, Theme.Ink)
                .Shrink().rectTransform.HBand(true, 56, 32);
            string delta = (output.WithTrait - output.Level).ToString("+0;-0;0");
            Ui.Label("PointsBreakdown", data, GameText.Format("pessoas.recruit.points_breakdown", output.Level, delta),
                Theme.Mono, 14, Theme.InkMuted).Shrink().rectTransform.HBand(true, 88, 22);
            Ui.Label("Trait", data, trait.Name, Theme.BodyBold, 17, Theme.Ink)
                .Shrink().rectTransform.HBand(true, 108, 22);
            Ui.Label("TraitDetail", data, trait.Detail, Theme.Body, 15, Theme.Ink, TextAnchor.UpperLeft, wrap: true)
                .Shrink().rectTransform.HBand(true, 130, 76);
        }

        bool Interview(string id)
        {
            if (!Company.Interview(id)) return false;
            failedHireId = null;
            return true;
        }

        void HireNow(string id)
        {
            if (!Company.Hire(id))
            {
                failedHireId = id;
                Refresh();
                return;
            }

            SynthAudioService.Instance.Play(Sfx.Purchase);
            OnChanged?.Invoke();
            Hide();
        }
    }
}
