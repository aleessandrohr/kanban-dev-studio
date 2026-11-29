using System.Collections;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    public partial class OfficeScreen
    {
        const int WorkerScale = 6, WalkerScale = 4;
        const float DeskGap = 44, WalkSpeed = 220, ErrandEvery = 4f, ErrandPause = 2.2f, CorridorAbove = 72;

        TeamState activeCrew;
        readonly List<WorkerView> workers = new List<WorkerView>();
        readonly List<DeveloperDef> workerDefs = new List<DeveloperDef>();
        readonly List<WorkerView> emptyDesks = new List<WorkerView>();
        WorkerView walker, awayDesk;
        int crewVersion, nextErrand;
        float deskZoneWidth;
        int deskDevEmpty;

        /// <summary>Falas curtas de quem anda pelo escritório, por destino (ADR-0052). Só ambiente.</summary>
        static readonly string[] CoffeeLines = { "office.chat.coffee.0", "office.chat.coffee.1", "office.chat.coffee.2" };
        static readonly string[] MuralLines = { "office.chat.mural.0", "office.chat.mural.1", "office.chat.mural.2" };
        static readonly string[] DeskLines = { "office.chat.desk.0", "office.chat.desk.1", "office.chat.desk.2", "office.chat.desk.3" };
        static readonly string[] ServerLines = { "office.chat.server.0", "office.chat.server.1" };

        /// <summary>A equipe da empresa nas mesas da sua área; o espaço entre as mesas encolhe quando a equipe cresce.</summary>
        void RefreshCrew()
        {
            if (parading) return;

            var team = company.Data.team;
            var devs = team.FindAll(m => m.skill == Skill.Development);
            var testers = team.FindAll(m => m.skill == Skill.Testing);
            // Mesas livres do porte (ADR-0058): vão para a área com mais espaço sobrando.
            int devEmpty = 0, testEmpty = 0;
            for (int i = company.Seats - team.Count; i > 0; i--)
            {
                bool devRoom = devs.Count + devEmpty < CampaignRules.MaxPerArea, testRoom = testers.Count + testEmpty < CampaignRules.MaxPerArea;
                if (!devRoom && !testRoom) break;
                if (devRoom && (!testRoom || devs.Count + devEmpty <= testers.Count + testEmpty)) devEmpty++;
                else testEmpty++;
            }
            float zoneWidth = ZoneWidth;
            if (deskZoneWidth == zoneWidth && deskDevEmpty == devEmpty && emptyDesks.Count == devEmpty + testEmpty &&
                workers.Count == team.Count && OccupiesSameDesks(devs, 0) && OccupiesSameDesks(testers, devs.Count))
            {
                for (int i = 0; i < workers.Count; i++)
                {
                    var desk = workers[i];
                    var member = workerDefs[i];
                    desk.SetName(DeskName(member));
                    if (desk == awayDesk)
                    {
                        var availability = Availability(member);
                        if (!company.IsBankrupt && !availability.OnVacation && availability.Stamina >= TeamState.ExhaustedBelow)
                            continue;
                        StopErrand();
                    }
                    ShowState(desk, member);
                }
                foreach (var desk in emptyDesks) ShowVacancy(desk);
                return;
            }

            StopErrand();
            foreach (var desk in workers) Destroy(desk.gameObject);
            foreach (var desk in emptyDesks) Destroy(desk.gameObject);
            workers.Clear();
            workerDefs.Clear();
            emptyDesks.Clear();
            deskZoneWidth = zoneWidth;
            deskDevEmpty = devEmpty;
            PlaceArea(devs, devEmpty, 0, zoneWidth);
            PlaceArea(testers, testEmpty, 1, zoneWidth);
        }

        bool OccupiesSameDesks(List<DeveloperDef> members, int first)
        {
            for (int i = 0; i < members.Count; i++)
            {
                var member = members[i];
                var desk = workers[first + i];
                if (!ReferenceEquals(workerDefs[first + i], member) || desk.Member != member.appearance || desk.Area != member.skill)
                    return false;
            }
            return true;
        }

        static string DeskName(DeveloperDef member) => member.name + " · " + ColumnView.SeniorityTag(member.seniority);

        /// <summary>
        /// As mesas da área em fatias iguais, cada uma centrada na sua. Com muita gente o boneco encolhe, para sempre
        /// sobrar um vão (<see cref="DeskGap"/>) entre uma mesa e a outra.
        /// </summary>
        void PlaceArea(List<DeveloperDef> members, int empty, float side, float zoneWidth)
        {
            int count = members.Count + empty;
            float slot = zoneWidth / Mathf.Max(1, count);
            int scale = WorkerScale;
            while (scale > 3 && slot - Crew.W * scale < DeskGap) scale--;
            for (int i = 0; i < count; i++)
            {
                var w = i < members.Count ? WorkerView.Create(crew, members[i].appearance, scale, true, members[i].skill) : EmptyDesk(scale);
                if (w.Rect.sizeDelta.x + 28 > slot) w.FitLabelsToSlot();
                float center = slot * (i + 0.5f);
                float half = w.Rect.sizeDelta.x / 2;
                float x = side == 0 ? Margin + center - half : -Margin - zoneWidth + center + half;
                w.Rect.Place(new Vector2(side, 1), new Vector2(x, -(ZoneTop + 70)), w.Rect.sizeDelta);
                if (i >= members.Count) continue;

                var m = members[i];
                w.SetName(DeskName(m));
                ShowState(w, m);
                w.SetClickable(true);
                w.Clicked += () => profile.ShowFor(m, false);
                workers.Add(w);
                workerDefs.Add(m);
            }
        }

        /// <summary>Estação livre: cadeira vazia na mesa; clicar abre a vaga no RH (ADR-0058).</summary>
        WorkerView EmptyDesk(int scale)
        {
            var w = WorkerView.Create(crew, 0, scale, true);
            w.name = "EmptyDesk" + emptyDesks.Count;
            w.SetName(GameText.Get("office.desk.free"));
            ShowVacancy(w);
            var button = w.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => vacancy.Show());
            w.SetClickable(true);
            emptyDesks.Add(w);
            return w;
        }

        void ShowVacancy(WorkerView desk)
        {
            bool open = company.IsRecruiting;
            desk.Set(Pose.Absent, GameText.Get(open ? "office.desk.open" : "office.desk.hire"), open ? Theme.Safety : Theme.TextMuted);
        }

        // ---- Pessoas andando ----------------------------------------------------------------

        enum Errand
        {
            Coffee,
            Mural,
            Desk,
            Server,
            Shelf,
            Plant
        }

        /// <summary>
        /// Entre projetos, uma pessoa por vez levanta da mesa e vai ao café, ao mural, à mesa de um colega ou ao
        /// servidor. As visitas acompanham o porte e mostram uma fala curta no destino.
        /// </summary>
        IEnumerator Errands()
        {
            float waited = 0;
            while (true)
            {
                yield return null;
                waited += Time.deltaTime;
                if (waited < ErrandEvery) continue;

                waited = 0;
                if (parading || company.IsBankrupt || workers.Count == 0 || OptionsStore.Current.reduceMotion) continue;

                int n = nextErrand++;
                int index = (n + n / 12) % workers.Count;
                var member = workerDefs[index];
                var availability = Availability(member);
                if (availability.OnVacation || availability.Stamina < TeamState.ExhaustedBelow) continue;

                // Beta.76: metade das vezes a pessoa fica na mesa, faz um gesto (café, alongar, digitar, comemorar) e fala
                // algo do próprio jeito; na outra metade, vai a um lugar do escritório.
                if (n % 2 == 1)
                {
                    yield return DeskMoment(index, n, crewVersion);
                    continue;
                }
                const int destinations = (int)Errand.Plant + 1;
                int visit = n / 2;
                var errand = (Errand)(visit % destinations);
                if (errand == Errand.Desk && workers.Count < 2) errand = Errand.Coffee;
                yield return Trip(index, errand, visit / destinations, crewVersion);
            }
        }

        static readonly Pose[] DeskGestures = { Pose.Coffee, Pose.Happy, Pose.Work, Pose.Idle };

        /// <summary>
        /// Um momento na mesa (beta.76): um gesto e uma fala da pessoa, pelo traço dela ("office.chat.self.TRAÇO.0|1"),
        /// às vezes pelo nível. Os balões ficam só no escritório; no quadro a equipe só se mexe.
        /// </summary>
        IEnumerator DeskMoment(int index, int n, int version)
        {
            var desk = workers[index];
            var member = workerDefs[index];
            var pose = DeskGestures[(n / 2) % DeskGestures.Length];
            desk.Set(pose, "", Theme.TextMuted);
            var balloon = Balloon(desk.Rect, GameText.Get(SelfLine(member, n)));
            yield return new WaitForSeconds(ErrandPause);
            if (balloon != null) Destroy(balloon.gameObject);
            if (version != crewVersion) yield break;
            ShowState(desk, member);
        }

        static string SelfLine(DeveloperDef member, int n)
        {
            if ((n / 2) % 3 == 2)
                return "office.chat.level." + member.seniority.ToString().ToLowerInvariant() + "." + (n / 6) % 2;
            return "office.chat.self." + Traits.Get(member.trait).Key + "." + (n / 2) % 2;
        }


        IEnumerator Trip(int index, Errand errand, int n, int version)
        {
            var desk = workers[index];
            var member = workerDefs[index];
            // Corredor entre as mesas e as estações; no café a pessoa para logo atrás da máquina.
            float y = LocalOf(coffee, new Vector2(0.5f, 0)).y + CorridorAbove;
            var start = new Vector2(LocalOf(desk.Rect, new Vector2(0.5f, 0)).x, y);
            var spot = new Vector2(DestinationX(errand, index), y);
            string line = GameText.Get(LineOf(errand, n));

            awayDesk = desk;
            desk.Set(Pose.Absent, GameText.Get(errand == Errand.Coffee ? "office.state.coffee" : "office.state.away"), Theme.TextMuted);
            walker = WorkerView.Create(crew, member.appearance, WalkerScale, false, member.skill);
            walker.Rect.anchorMin = walker.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            walker.Rect.pivot = new Vector2(0.5f, 0);
            walker.Rect.anchoredPosition = start;
            walker.Set(Pose.Walk, "", Theme.Text);

            yield return Walk(start, spot, version);
            if (version == crewVersion && walker != null)
            {
                walker.Set(Pose.Walk, "", Theme.Text);
                walker.Hold(true);
                ReactAtProp(errand);
                var balloon = Balloon(walker.Rect, line);
                yield return new WaitForSeconds(ErrandPause);
                if (balloon != null) Destroy(balloon.gameObject);
            }
            if (version == crewVersion && walker != null)
            {
                walker.Hold(false);
                walker.Set(Pose.Walk, "", Theme.Text);
            }
            yield return Walk(spot, start, version);

            if (version != crewVersion) yield break;
            StopErrand();
            ShowState(desk, member);
        }

        void InspectProp(Errand errand)
        {
            ReactAtProp(errand);
            message.text = GameText.Get(LineOf(errand, nextErrand));
        }

        void ReactAtProp(Errand errand)
        {
            switch (errand)
            {
                case Errand.Plant:
                    Tween.Shake(plant, 5f);
                    break;
                case Errand.Shelf:
                    Tween.Pop(shelf, 1.06f);
                    break;
                case Errand.Server:
                    Tween.Flash(server.Find("Art").GetComponent<Image>(), Theme.Steel);
                    break;
            }
        }

        float DestinationX(Errand errand, int index)
        {
            switch (errand)
            {
                case Errand.Mural: return LocalOf(muralRect, new Vector2(0.5f, 0)).x;
                case Errand.Shelf: return LocalOf(shelf, new Vector2(0.5f, 0)).x;
                case Errand.Plant: return LocalOf(plant, new Vector2(0.5f, 0)).x;
                case Errand.Server: return LocalOf(server, new Vector2(0.5f, 0)).x;
                case Errand.Desk:
                    var mate = workers[(index + 1) % workers.Count];
                    return LocalOf(mate.Rect, new Vector2(0.5f, 0)).x + 70;
                default: return LocalOf(coffee, new Vector2(0.5f, 0)).x;
            }
        }

        string LineOf(Errand errand, int n)
        {
            if (errand == Errand.Shelf) return n % 2 == 0 ? "office.chat.shelf.0" : "office.chat.shelf.1";
            if (errand == Errand.Plant) return n % 2 == 0 ? "office.chat.plant.0" : "office.chat.plant.1";
            if (company.HasActive && errand == Errand.Desk) return "office.chat.active.desk";
            if (company.HasActive && errand == Errand.Mural) return "office.chat.active.mural";
            var lines = errand == Errand.Mural ? MuralLines : errand == Errand.Desk ? DeskLines : errand == Errand.Server ? ServerLines : CoffeeLines;
            return lines[n % lines.Length];
        }

        /// <summary>Balão de fala em papel acima da cabeça, com a ponta para baixo.</summary>
        RectTransform Balloon(RectTransform walker, string text)
        {
            const float peak = 1.1f;
            const float edge = 12f;
            const float tailHalfWidth = 6f;
            float width = Mathf.Clamp(text.Length * 9 + 28, 120, 360);
            float headX = walker.rect.center.x;
            float left = walker.InverseTransformPoint(crew.TransformPoint(new Vector3(crew.rect.xMin + edge, 0))).x;
            float right = walker.InverseTransformPoint(crew.TransformPoint(new Vector3(crew.rect.xMax - edge, 0))).x;
            float animatedHalfWidth = width * peak / 2;
            float offset = Mathf.Clamp(headX, left + animatedHalfWidth, right - animatedHalfWidth) - headX;

            var b = Ui.Box("Balloon", walker, Theme.Paper).rectTransform;
            b.anchorMin = b.anchorMax = new Vector2(0.5f, 1);
            b.pivot = new Vector2(0.5f, 0);
            b.sizeDelta = new Vector2(width, 36);
            b.anchoredPosition = new Vector2(offset, 14);
            b.GetComponent<Image>().raycastTarget = false;
            float tailX = Mathf.Clamp(-offset, -width / 2 + tailHalfWidth, width / 2 - tailHalfWidth);
            var tail = Ui.Box("Tail", b, Theme.Paper);
            tail.raycastTarget = false;
            tail.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(tailX, -6), new Vector2(2 * tailHalfWidth, 8));
            var label = Ui.Label("Text", b, text, Theme.MonoBold, 14, Theme.Ink, TextAnchor.MiddleCenter, wrap: true);
            label.raycastTarget = false;
            label.rectTransform.Anchor(0, 0, 1, 1, 8, 4, 8, 4);
            b.sizeDelta = new Vector2(width, Mathf.Max(36, label.preferredHeight + 8));
            Tween.Pop(b, peak, 0.2f);
            SynthAudioService.Instance.Play(Sfx.Chat);
            return b;
        }
        IEnumerator Walk(Vector2 from, Vector2 to, int version)
        {
            float duration = Vector2.Distance(from, to) / WalkSpeed;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                if (version != crewVersion || walker == null) yield break;
                walker.Rect.anchoredPosition = Vector2.Lerp(from, to, t / duration);
                yield return null;
            }
            if (version == crewVersion && walker != null) walker.Rect.anchoredPosition = to;
        }

        /// <summary>Ponto de um retângulo (0..1 dentro dele) no espaço da camada da equipe.</summary>
        Vector2 LocalOf(RectTransform rt, Vector2 normalized)
        {
            var r = rt.rect;
            var local = new Vector2(r.xMin + r.width * normalized.x, r.yMin + r.height * normalized.y);
            return crew.InverseTransformPoint(rt.TransformPoint(local));
        }

        (int Stamina, bool OnVacation, bool VacationBooked, bool AbsentLastWeek) Availability(DeveloperDef member)
        {
            var current = activeCrew?.Find(member.id);
            if (current != null)
                return (current.Stamina, current.OnVacation, current.VacationStartsIn > 0, current.AbsentLastWeek);

            var saved = company.Data.wellbeing.Find(d => d.id == member.id);
            return saved == null
                ? (100, false, false, false)
                : (saved.stamina, saved.vacationWeeksLeft > 0, saved.vacationStartsIn > 0, saved.absentLastWeek);
        }

        void ShowState(WorkerView w, DeveloperDef m)
        {
            var last = company.Last;
            var (stamina, onVacation, vacationBooked, absentLastWeek) = Availability(m);
            if (company.IsBankrupt) w.Set(Pose.Absent, GameText.Get("office.state.bankrupt"), Theme.Error);
            else if (onVacation) w.Set(Pose.Absent, GameText.Get("quadro.column_view_team.ferias"), Theme.Steel);
            else if (stamina < TeamState.ExhaustedBelow) w.Set(Pose.Tired, GameText.Get("crew.exhausted"), Theme.Error);
            else if (vacationBooked) w.Set(Pose.Idle, GameText.Get("pessoas.availability.vacation_next"), Theme.Partial);
            else if (absentLastWeek) w.Set(Pose.Idle, GameText.Get("pessoas.availability.absence_short"), Theme.Partial);
            else if (stamina < TeamState.VacationRecommendedBelow) w.Set(Pose.Tired, GameText.Get("pessoas.availability.vacation_recommended"), Theme.Partial);
            else if (company.HasActive) w.Set(Pose.Work, GameText.Get("office.state.project"), Theme.Safety);
            else if (Hiring.CanPromote(m)) w.Set(Pose.Happy, GameText.Get("office.state.promote"), Theme.Safety);
            else if (last != null && last.completed) w.Set(Pose.Happy, GameText.Get("office.state.delivered"), Theme.Ok);
            else if (last != null) w.Set(Pose.Stuck, GameText.Get("office.state.fined"), Theme.Error);
            else w.Set(Pose.Idle, GameText.Get("office.state.free"), Theme.TextMuted);
        }

        /// <summary>Cancela a animação ambiente. O chamador restaura ou substitui a mesa.</summary>
        void StopErrand()
        {
            crewVersion++;
            if (walker != null) Destroy(walker.gameObject);
            walker = null;
            awayDesk = null;
        }

    }
}
