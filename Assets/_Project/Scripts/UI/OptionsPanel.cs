using KanbanFactory.Gameplay;
using System;
using KanbanFactory.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Opções do jogo (Fase 11): volume, velocidade do texto, reduzir movimento, pular a daily, tela cheia no
    /// desktop, política de privacidade e apagar os dados salvos. Tudo é gravado no aparelho na hora.
    /// </summary>
    public class OptionsPanel : MonoBehaviour
    {
        const float Label0 = 40, Control0 = 470, RowHeight = 76, FirstRow = 120;

        public RectTransform Rect { get; private set; }

        Action onErased;
        Text volumeValue, musicValue;
        Ui.UiButton motionButton, fullScreenButton, eraseButton;
        readonly Ui.UiButton[] speedButtons = new Ui.UiButton[3];
        readonly System.Collections.Generic.List<(string language, Ui.UiButton button)> languageButtons = new System.Collections.Generic.List<(string, Ui.UiButton)>();
        RectTransform privacy;
        bool confirmErase;

        public static OptionsPanel Create(RectTransform root, Action onClose, Action onErased)
        {
            var rect = MenuPanels.CreateLarge(root, GameText.Get("options.title"), onClose, out var summary);
            summary.text = GameText.Format("options.summary", GameVersion.Label);
            var panel = rect.gameObject.AddComponent<OptionsPanel>();
            panel.Rect = rect;
            panel.onErased = onErased;
            panel.Build(root);
            return panel;
        }

        void Build(RectTransform root)
        {
            volumeValue = Stepper(0, "options.volume", "options.volume.hint", "Volume", ChangeVolume);
            musicValue = Stepper(1, "options.music", "options.music.hint", "Music", ChangeMusic);
            BuildSpeed(2);
            motionButton = Toggle(3, "options.motion", "options.motion.hint", ToggleMotion);
            BuildLanguage(4);
            // O resumo do dia em janela saiu (ADR-0063): os avisos ficam na barra de baixo, sem opção de pular.
            if (Application.platform != RuntimePlatform.WebGLPlayer)
                fullScreenButton = Toggle(5, "options.fullscreen", "options.fullscreen.hint", ToggleFullScreen);
            BuildPrivacy(root);
            Refresh();
        }

        /// <summary>Linha com título à esquerda e dica curta embaixo.</summary>
        void RowLabel(int row, string key, string hintKey)
        {
            float y = FirstRow + row * RowHeight;
            Ui.Label("Label " + key, Rect, GameText.Get(key), Theme.Display, 26, Theme.Text).rectTransform.HBand(true, y, 30, Label0, 0, 0, 0.36f);
            if (hintKey != null)
                Ui.Label("Hint " + key, Rect, GameText.Get(hintKey), Theme.Body, 15, Theme.TextMuted).rectTransform.HBand(true, y + 32, 22, Label0, 0, 0, 0.36f);
        }

        /// <summary>Linha com menos, valor em % e mais (volume geral e da trilha).</summary>
        Text Stepper(int row, string key, string hintKey, string name, Action<int> change)
        {
            RowLabel(row, key, hintKey);
            float y = -(FirstRow + row * RowHeight);
            Ui.Button(name + "Down", Rect, "-", Ui.ButtonStyle.Secondary, () => change(-1), 30)
                .Rect.Place(new Vector2(0, 1), new Vector2(Control0, y), new Vector2(64, 56));
            var value = Ui.Label(name + "Value", Rect, "", Theme.Display, 30, Theme.Text, TextAnchor.MiddleCenter);
            value.rectTransform.Place(new Vector2(0, 1), new Vector2(Control0 + 72, y), new Vector2(120, 56));
            Ui.Button(name + "Up", Rect, "+", Ui.ButtonStyle.Secondary, () => change(1), 30)
                .Rect.Place(new Vector2(0, 1), new Vector2(Control0 + 200, y), new Vector2(64, 56));
            return value;
        }

        void BuildSpeed(int row)
        {
            RowLabel(row, "options.speed", "options.speed.hint");
            string[] keys = { "options.speed.slow", "options.speed.normal", "options.speed.instant" };
            for (int i = 0; i < keys.Length; i++)
            {
                var speed = (TextSpeed)i;
                var b = Ui.Button("Speed" + i, Rect, GameText.Get(keys[i]), Ui.ButtonStyle.Secondary, () => SetSpeed(speed), 20);
                b.Rect.Place(new Vector2(0, 1), new Vector2(Control0 + i * 196, -(FirstRow + row * RowHeight)), new Vector2(184, 56));
                speedButtons[i] = b;
            }
        }

        /// <summary>Língua dos textos (ADR-0078): um botão por língua com tabela. Trocar recarrega a tela.</summary>
        void BuildLanguage(int row)
        {
            RowLabel(row, "options.language", "options.language.hint");
            for (int i = 0; i < Texts.Languages.Length; i++)
            {
                string language = Texts.Languages[i];
                var b = Ui.Button("Language" + i, Rect, Texts.NameOf(language), Ui.ButtonStyle.Secondary, () => SetLanguage(language), 20);
                b.Rect.Place(new Vector2(0, 1), new Vector2(Control0 + i * 300, -(FirstRow + row * RowHeight)), new Vector2(288, 56));
                languageButtons.Add((language, b));
            }
        }

        void SetLanguage(string language)
        {
            if (language == GameText.Language) return;
            OptionsStore.Current.language = language;
            OptionsStore.Save();
            Texts.Use(language);
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        Ui.UiButton Toggle(int row, string key, string hintKey, Action onClick)
        {
            RowLabel(row, key, hintKey);
            var b = Ui.Button("Toggle " + key, Rect, "", Ui.ButtonStyle.Secondary, onClick, 20);
            b.Rect.Place(new Vector2(0, 1), new Vector2(Control0, -(FirstRow + row * RowHeight)), new Vector2(184, 56));
            return b;
        }

        /// <summary>Faixa de privacidade no pé do painel: resumo, política completa e apagar dados.</summary>
        void BuildPrivacy(RectTransform root)
        {
            Ui.Box("PrivacyRule", Rect, Theme.Rule).rectTransform.HBand(false, 196, 2, Label0, Label0);
            Ui.Label("PrivacyTitle", Rect, GameText.Get("privacy.title"), Theme.MonoBold, 14, Theme.Safety).rectTransform.HBand(false, 160, 20, Label0, Label0);
            var body = Ui.Label("PrivacySummary", Rect, GameText.Get("privacy.summary"), Theme.Body, 18, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            body.rectTransform.HBand(false, 92, 64, Label0, 480);

            var read = Ui.Button("ReadPolicy", Rect, GameText.Get("privacy.read"), Ui.ButtonStyle.Secondary, () => privacy.gameObject.SetActive(true), 20);
            read.Rect.Place(new Vector2(1, 0), new Vector2(-Label0, 96), new Vector2(420, 52));
            eraseButton = Ui.Button("Erase", Rect, "", Ui.ButtonStyle.Ghost, Erase, 20);
            eraseButton.Rect.Place(new Vector2(1, 0), new Vector2(-Label0, 32), new Vector2(420, 52));

            privacy = MenuPanels.CreateLarge(root, GameText.Get("privacy.title.full"), () => privacy.gameObject.SetActive(false), out var summary);
            summary.text = GameText.Get("privacy.updated");
            var policy = Ui.Label("Policy", privacy, GameText.Get("privacy.body"), Theme.Body, 19, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            policy.lineSpacing = 1.2f;
            policy.rectTransform.HBand(true, 120, 640, Label0, Label0);
        }

        public void Show()
        {
            confirmErase = false;
            privacy.gameObject.SetActive(false);
            Refresh();
        }

        void Refresh()
        {
            var o = OptionsStore.Current;
            volumeValue.text = o.volume * 100 / GameOptions.VolumeSteps + "%";
            musicValue.text = o.music * 100 / GameOptions.VolumeSteps + "%";
            for (int i = 0; i < speedButtons.Length; i++)
                speedButtons[i].Label.color = (int)o.textSpeed == i ? Theme.Safety : Theme.TextMuted;
            SetToggle(motionButton, o.reduceMotion);
            foreach (var (language, button) in languageButtons) button.Label.color = language == GameText.Language ? Theme.Safety : Theme.TextMuted;
            if (fullScreenButton != null) SetToggle(fullScreenButton, Screen.fullScreen);
            eraseButton.Label.text = GameText.Get(confirmErase ? "privacy.erase.confirm" : "privacy.erase");
            eraseButton.Label.color = confirmErase ? Theme.Error : Theme.Text;
        }

        static void SetToggle(Ui.UiButton b, bool on)
        {
            b.Label.text = GameText.Get(on ? "options.on" : "options.off");
            b.Label.color = on ? Theme.Safety : Theme.TextMuted;
        }

        void ChangeVolume(int delta)
        {
            var o = OptionsStore.Current;
            o.volume = Mathf.Clamp(o.volume + delta, 0, GameOptions.VolumeSteps);
            Changed();
            SynthAudioService.Instance.Play(Sfx.Click);
        }

        void ChangeMusic(int delta)
        {
            var o = OptionsStore.Current;
            o.music = Mathf.Clamp(o.music + delta, 0, GameOptions.VolumeSteps);
            Changed();
        }

        void SetSpeed(TextSpeed speed)
        {
            OptionsStore.Current.textSpeed = speed;
            Changed();
        }

        void ToggleMotion()
        {
            OptionsStore.Current.reduceMotion = !OptionsStore.Current.reduceMotion;
            Changed();
        }

        void ToggleFullScreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
            // A troca de tela cheia só vale no quadro seguinte: mostra o estado pedido.
            SetToggle(fullScreenButton, !Screen.fullScreen);
        }

        void Changed()
        {
            OptionsStore.Save();
            Refresh();
        }

        /// <summary>Dois cliques: o primeiro pede confirmação, o segundo apaga tudo o que o jogo salvou.</summary>
        void Erase()
        {
            if (!confirmErase)
            {
                confirmErase = true;
                Refresh();
                return;
            }

            SavedData.EraseAll(Storage.Current);
            OptionsStore.Apply();
            confirmErase = false;
            onErased?.Invoke();
        }
    }
}
