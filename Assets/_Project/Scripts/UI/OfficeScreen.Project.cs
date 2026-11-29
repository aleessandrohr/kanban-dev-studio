using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;

namespace KanbanFactory.UI
{
    public partial class OfficeScreen
    {
        void BuildMural()
        {
            var mural = Ui.Button("Mural", root, "", Ui.ButtonStyle.Secondary, ShowOffers);
            mural.Rect.Place(new Vector2(0, 1), new Vector2(Margin, -(TopHeight + 36)), new Vector2(560, 300));
            var cork = Ui.Box("Cork", mural.Rect, Theme.SafetyDark).rectTransform;
            cork.Anchor(0, 0, 1, 1, 14, 14, 14, 52);
            Ui.Label("Heading", mural.Rect, GameText.Get("office.mural"), Theme.Display, 26, Theme.Text).rectTransform.HBand(true, 10, 34, 18, 18);
            muralHint = Ui.Label("Hint", mural.Rect, GameText.Get("office.mural.hint"), Theme.MonoBold, 12, Theme.Safety, TextAnchor.MiddleRight);
            muralHint.rectTransform.HBand(true, 18, 20, 18, 18);
            muralButton = mural.Button;
            muralNotes = Ui.Rect("Notes", cork);
            muralNotes.Fill();
            muralRect = mural.Rect;
            SceneObject.Attach(mural.Rect, GameText.Get("office.hint.mural"));
        }

        /// <summary>
        /// Área de descanso / copa no centro do chão, entre Dev e QA: alinhada aos painéis laterais, centralizada e
        /// evoluindo visualmente conforme a empresa compra as melhorias de energia.
        /// </summary>
        void BuildCenter()
        {
            var area = Ui.Box("Lounge", root, new Color(1, 1, 1, 0.03f)).rectTransform;
            area.Place(new Vector2(0.5f, 1), new Vector2(0, -LoungeTop), new Vector2(HubWidth, LoungeHeight));
            lounge = area;

            loungeAccent = Ui.Box("Accent", area, Theme.Steel);
            loungeAccent.rectTransform.HBand(true, 0, 6);
            Ui.Label("Title", area, GameText.Get("office.lounge"), Theme.MonoBold, 14, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.HBand(true, 16, 20, 16, 16);
            loungeStatus = Ui.Label("Status", area, "", Theme.Body, 14, Theme.TextMuted, TextAnchor.MiddleCenter);
            loungeStatus.rectTransform.HBand(true, 38, 20, 16, 16);

            var rug = Ui.Box("Rug", area, Theme.Panel).rectTransform;
            rug.Anchor(0, 0, 1, 1, 16, 16, 16, 68);
            loungeFloor = Ui.Box("FloorLine", rug, Theme.Rule).rectTransform;
            loungeFloor.HBand(false, 46, 2, 16, 16);

            loungeWindow = LoungeProp("Window", OfficeProps.WindowNow(), rug, new Vector2(0.5f, 1), new Vector2(0, -14), 3);
            coffee = LoungeProp("Prop Coffee", OfficeProps.Prop.Coffee, rug, new Vector2(0, 0), Vector2.zero, PropScale);
            loungeWater = LoungeProp("WaterCooler", OfficeProps.Prop.WaterCooler, rug, new Vector2(0, 0), Vector2.zero, 4);
            loungeSofa = LoungeProp("Sofa", OfficeProps.Prop.Sofa, rug, new Vector2(0, 0), Vector2.zero, PropScale);
            loungeLamp = LoungeProp("Lamp", OfficeProps.Prop.Lamp, rug, new Vector2(0, 0), Vector2.zero, 4);
            loungeArcade = LoungeProp("Arcade", OfficeProps.Prop.Arcade, rug, new Vector2(0, 0), Vector2.zero, 4);
        }

        static RectTransform LoungeProp(string name, OfficeProps.Prop prop, Transform parent, Vector2 anchor, Vector2 pos, int scale)
        {
            var size = (Vector2)OfficeProps.Size(prop) * scale;
            var img = Ui.Rect(name, parent).gameObject.AddComponent<Image>();
            img.sprite = OfficeProps.Get(prop);
            img.raycastTarget = false;
            img.rectTransform.Place(anchor, pos, size);
            return img.rectTransform;
        }

        void RefreshLounge()
        {
            bool pantry = company.HasUpgrade(Tools.Pantry);
            bool ergo = company.HasUpgrade(Tools.Ergonomics);
            bool rest = company.HasUpgrade(Tools.RestRoom);
            bool hybrid = company.HasUpgrade(Tools.Hybrid);

            loungeWater.gameObject.SetActive(pantry);
            loungeLamp.gameObject.SetActive(ergo);
            loungeArcade.gameObject.SetActive(rest);
            loungeWindow.gameObject.SetActive(hybrid);
            loungeAccent.color = rest || hybrid ? Theme.Ok : Theme.Steel;

            // Centraliza os móveis ativos dentro do tapete (368x216), sem deixar vazios de um lado só.
            var active = new System.Collections.Generic.List<RectTransform> { coffee };
            if (pantry) active.Add(loungeWater);
            active.Add(loungeSofa);
            if (ergo) active.Add(loungeLamp);
            if (rest) active.Add(loungeArcade);

            const float rugWidth = HubWidth - 32;
            const float rugHeight = LoungeHeight - 68 - 16;
            float gap = active.Count <= 3 ? 20f : active.Count == 4 ? 12f : 8f;
            float totalWidth = gap * (active.Count - 1);
            float maxHeight = 0;
            foreach (var item in active)
            {
                totalWidth += item.sizeDelta.x;
                if (item.sizeDelta.y > maxHeight) maxHeight = item.sizeDelta.y;
            }
            float baseY = hybrid ? 20f : Mathf.Round((rugHeight - maxHeight) * 0.5f);
            loungeFloor.HBand(false, baseY - 2, 2, 16, 16);
            float x = Mathf.Round((rugWidth - totalWidth) * 0.5f);
            foreach (var item in active)
            {
                item.anchoredPosition = new Vector2(x, baseY);
                x += item.sizeDelta.x + gap;
            }

            string statusKey = hybrid ? "office.lounge.hybrid"
                : rest ? "office.lounge.rest"
                : ergo ? "office.lounge.ergo"
                : pantry ? "office.lounge.pantry"
                : "office.lounge.base";
            loungeStatus.text = GameText.Get(statusKey);
            loungeStatus.color = rest || hybrid ? Theme.Ok : pantry || ergo ? Theme.Text : Theme.TextMuted;
        }

        IEnumerator FoundCompanyNextFrame()
        {
            yield return null;
            NewCompany();
        }

        /// <summary>Abre o quadro do contrato imediatamente.</summary>
        void OpenProjectNow()
        {
            if (openingProject) return;
            openingProject = true;
            GameSession.OfficeRun = true;
            GameSession.TutorialLesson = -1;
            SceneManager.LoadScene(GameSession.GameScene);
        }

        // ---- Intenções do jogador ---------------------------------------------------------

        void ShowOffers()
        {
            if (company.IsBankrupt) return;

            offers.Show();
        }

        void Accept(ProjectOffer offer)
        {
            if (!company.Accept(offer.id)) return;

            SynthAudioService.Instance.Play(Sfx.Coin);

            CompanyStore.Save();
            offers.Hide();
            Refresh();
            OpenProjectNow();
        }

        /// <summary>Depois da falência: o menu abre direto na fundação de outra empresa (a falida continua nos saves).</summary>
        void NewCompany()
        {
            GameSession.OpenNewCampaign = true;
            GoToMenu();
        }

        void GoToMenu()
        {
            GameSession.OfficeRun = false;
            SceneManager.LoadScene(GameSession.MenuScene);
        }
    }
}
