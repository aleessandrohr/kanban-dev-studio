using KanbanFactory.Gameplay;
using System;
using KanbanFactory.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Opções do jogo: volume, velocidade do texto, reduzir movimento, idioma e tela cheia no desktop.
    /// Tudo é gravado no aparelho na hora.
    /// </summary>
    public class OptionsPanel : MonoBehaviour
    {
        const float Label0 = 40, Control0 = 470, RowHeight = 76, FirstRow = 120;

        public RectTransform Rect { get; private set; }

        Text volumeValue, musicValue;
        Ui.UiButton motionButton, fullScreenButton;
        readonly Ui.UiButton[] speedButtons = new Ui.UiButton[3];
        readonly System.Collections.Generic.List<(string language, Ui.UiButton button)> languageButtons = new System.Collections.Generic.List<(string, Ui.UiButton)>();

        public static OptionsPanel Create(RectTransform root, Action onClose)
        {
            int rows = Application.platform != RuntimePlatform.WebGLPlayer ? 6 : 5;
            var size = new Vector2(1100, FirstRow + rows * RowHeight + 24);
            var rect = MenuPanels.Create(root, GameText.Get("options.title"), size, onClose, out var summary);
            summary.text = GameText.Format("options.summary", GameVersion.Label);
            var panel = rect.gameObject.AddComponent<OptionsPanel>();
            panel.Rect = rect;
            panel.Build();
            return panel;
        }

        void Build()
        {
            volumeValue = Stepper(0, "options.volume", "options.volume.hint", "Volume", ChangeVolume);
            musicValue = Stepper(1, "options.music", "options.music.hint", "Music", ChangeMusic);
            BuildSpeed(2);
            motionButton = Toggle(3, "options.motion", "options.motion.hint", ToggleMotion);
            BuildLanguage(4);
            // O resumo do dia em janela saiu (ADR-0063): os avisos ficam na barra de baixo, sem opção de pular.
            if (Application.platform != RuntimePlatform.WebGLPlayer)
                fullScreenButton = Toggle(5, "options.fullscreen", "options.fullscreen.hint", ToggleFullScreen);
            Refresh();
        }

        /// <summary>Linha com título à esquerda e dica curta embaixo.</summary>
        void RowLabel(int row, string key, string hintKey)
        {
            float y = FirstRow + row * RowHeight;
            float width = Control0 - Label0 - 14;
            Ui.Label("Label " + key, Rect, GameText.Get(key), Theme.Display, 26, Theme.Text)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(Label0, -y), new Vector2(width, 30));
            if (hintKey != null)
                Ui.Label("Hint " + key, Rect, GameText.Get(hintKey), Theme.Body, 15, Theme.TextMuted)
                    .rectTransform.Place(new Vector2(0, 1), new Vector2(Label0, -(y + 32)), new Vector2(width, 22));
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

        public void Show() => Refresh();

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
    }
}
