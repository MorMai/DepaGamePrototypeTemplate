using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Player settings saved with PlayerPrefs (master volume, fullscreen), plus the Settings screen
    /// used by both the Main Menu and the Pause screen (L2.4: Settings always has a way Back).
    /// </summary>
    public static class DKSettings
    {
        private const string k_VolumeKey = "DK.MasterVolume";
        private const string k_FullscreenKey = "DK.Fullscreen";
        private const float k_VolumeStep = 0.1f;

        public static float MasterVolume
        {
            get { return PlayerPrefs.GetFloat(k_VolumeKey, 0.8f); }
            set
            {
                PlayerPrefs.SetFloat(k_VolumeKey, Mathf.Clamp01(value));
                Apply();
            }
        }

        public static bool Fullscreen
        {
            get { return PlayerPrefs.GetInt(k_FullscreenKey, Screen.fullScreen ? 1 : 0) == 1; }
            set
            {
                PlayerPrefs.SetInt(k_FullscreenKey, value ? 1 : 0);
                Apply();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Apply()
        {
            AudioListener.volume = MasterVolume;
#if !UNITY_EDITOR
            Screen.fullScreen = Fullscreen;
#endif
        }

        /// <summary>Wires a settings panel built by <see cref="BuildPanel"/>. Back runs onBack.</summary>
        public class Panel
        {
            public GameObject root;
            public TextMeshProUGUI volumeText;
            public TextMeshProUGUI fullscreenText;
            public Button volumeDown;
            public Button volumeUp;
            public Button fullscreen;
            public Button back;

            public void Wire(UnityEngine.Events.UnityAction onBack)
            {
                volumeDown.onClick.AddListener(() => { MasterVolume -= k_VolumeStep; Refresh(); });
                volumeUp.onClick.AddListener(() => { MasterVolume += k_VolumeStep; Refresh(); });
                fullscreen.onClick.AddListener(() => { Fullscreen = !Fullscreen; Refresh(); });
                back.onClick.AddListener(onBack);
                Refresh();
            }

            public void Refresh()
            {
                if (volumeText != null) volumeText.text = "Volume  " + Mathf.RoundToInt(MasterVolume * 100f) + "%";
                if (fullscreenText != null) fullscreenText.text = "Fullscreen: " + (Fullscreen ? "On" : "Off");
            }
        }

        /// <summary>Builds the Settings screen in the course style (hidden by default).</summary>
        public static Panel BuildPanel(Transform canvasRoot)
        {
            Panel p = new Panel();
            RectTransform screen = DKUIFactory.Stretch(canvasRoot, "Settings Screen");
            DKUIFactory.Panel(screen, new Color(DKPalette.Navy.r, DKPalette.Navy.g, DKPalette.Navy.b, 0.92f));
            TextMeshProUGUI title;
            RectTransform body;
            DKUIFactory.Card(screen, "Card", "Game Designer Course · Design Kit", "Settings", new Vector2(1000f, 640f), out title, out body);

            RectTransform column = DKUIFactory.Rect(body, "Options", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), Vector2.zero, new Vector2(720f, 380f));
            DKUIFactory.VerticalStack(column, 18f);

            RectTransform volumeRow = DKUIFactory.Rect(column, "Volume Row", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 72f));
            p.volumeText = DKUIFactory.Text(volumeRow, "Volume Text", "Volume 80%", 32f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            p.volumeDown = DKUIFactory.Button(volumeRow, "Volume Down", "−", DKPalette.CardLight, Color.white);
            Place(p.volumeDown, new Vector2(-46f - 84f, 0f));
            p.volumeUp = DKUIFactory.Button(volumeRow, "Volume Up", "+", DKPalette.CardLight, Color.white);
            Place(p.volumeUp, new Vector2(-46f, 0f));

            p.fullscreen = DKUIFactory.Button(column, "Fullscreen Button", "Fullscreen: On", DKPalette.CardLight, Color.white);
            ((RectTransform)p.fullscreen.transform).sizeDelta = new Vector2(720f, 72f);
            p.fullscreenText = p.fullscreen.GetComponentInChildren<TextMeshProUGUI>();

            p.back = DKUIFactory.Button(column, "Back Button", "Back", DKPalette.Magenta, DKPalette.Navy);
            ((RectTransform)p.back.transform).sizeDelta = new Vector2(720f, 72f);

            p.root = screen.gameObject;
            p.root.SetActive(false);
            return p;
        }

        /// <summary>Finds the pieces of an existing settings screen (built earlier, possibly edited by a designer).</summary>
        public static Panel FindPanel(Transform settingsScreen)
        {
            if (settingsScreen == null) return null;
            Panel p = new Panel { root = settingsScreen.gameObject };
            p.volumeText = FindText(settingsScreen, "Volume Text");
            p.volumeDown = FindButton(settingsScreen, "Volume Down");
            p.volumeUp = FindButton(settingsScreen, "Volume Up");
            p.fullscreen = FindButton(settingsScreen, "Fullscreen Button");
            p.fullscreenText = p.fullscreen != null ? p.fullscreen.GetComponentInChildren<TextMeshProUGUI>() : null;
            p.back = FindButton(settingsScreen, "Back Button");
            return p.volumeDown != null && p.volumeUp != null && p.fullscreen != null && p.back != null ? p : null;
        }

        private static void Place(Button b, Vector2 fromRight)
        {
            RectTransform rt = (RectTransform)b.transform;
            rt.anchorMin = new Vector2(1f, 0.5f);
            rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = fromRight;
            rt.sizeDelta = new Vector2(72f, 72f);
        }

        private static Button FindButton(Transform root, string name)
        {
            Button[] all = root.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < all.Length; i++) if (all[i].name == name) return all[i];
            return null;
        }

        private static TextMeshProUGUI FindText(Transform root, string name)
        {
            TextMeshProUGUI[] all = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < all.Length; i++) if (all[i].name == name) return all[i];
            return null;
        }
    }
}
