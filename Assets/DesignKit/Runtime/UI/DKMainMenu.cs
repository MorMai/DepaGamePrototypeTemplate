using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L2.4 Game Screen Architecture, the screens before gameplay:
    ///   Title (press any button) → Main Menu (Play · Settings · Credits · Quit) → Settings / Credits (Back)
    /// Each screen has one job and a way back. Lives in the 00_Title scene.
    /// The title text comes from the Game Concept asset (L1.1).
    /// </summary>
    [DKInfo("L2.4", "Title → Main Menu (Play · Settings · Credits · Quit) → Settings / Credits (Back). Title comes from the Game Concept asset.")]
    [AddComponentMenu("Design Kit/UI/Title and Main Menu")]
    public class DKMainMenu : DKBehaviour
    {
        [Tooltip("Title and pitch come from here (L1.1 One-Page Concept).")]
        public DKGameConcept concept;
        [Tooltip("Scene loaded by Play.")]
        public string playScene = "00_StartHere";
        [Tooltip("Small line above the title (e.g. your studio or course name). Empty = no line. Used when the layout is built.")]
        public string headerText = "";
        [Tooltip("Small label on the Main Menu card. Empty = the game title. Used when the layout is built.")]
        public string menuLabel = "";
        [Tooltip("Shown on the Credits screen. Keep the Kenney line if you use Kenney assets, and add your own names.")]
        [TextArea(4, 14)] public string credits = DefaultCredits;

        public const string DefaultCredits =
            "Made with the DepaGame Design Kit · Game Designer Course\n\n" +
            "3D models, UI, icons, sounds and music: Kenney · www.kenney.nl (CC0)\n" +
            "Platformer Kit, Prototype Kit, Blaster Kit, Brick Kit, Factory Kit, Mini Dungeon, Mini Arena, Mini Arcade, Mini Characters, " +
            "Cube Pets, UI Pack, Game Icons, Emotes, Particle Pack and the Kenney audio packs. Thank you, Kenney!\n\n" +
            "Music: \"Hirusagari Kibun\" and \"Nichiyou no Gogo\" by KK\n" +
            "Starter Kit 3D Platformer (Unity port): Frédéric Batardy · Outlines: Linework Lite by Alexander Ameye\n\n" +
            "Your game: add your name and your team here.";

        [Header("Built parts (edit them freely)")]
        public GameObject titleRoot;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI pitchText;
        public GameObject mainMenuRoot;
        public Button playButton;
        public Button settingsButton;
        public Button quitButton;
        public GameObject settingsRoot;
        public Button creditsButton;
        public GameObject creditsRoot;
        public TextMeshProUGUI creditsText;
        public Button creditsBackButton;

        private DKSettings.Panel m_Settings;

        private void Awake()
        {
            if (titleRoot == null)
            {
                BuildDefaultLayout();
            }

            DKUIFactory.EnsureEventSystem();
            if (playButton != null) playButton.onClick.AddListener(Play);
            if (settingsButton != null) settingsButton.onClick.AddListener(() => Show(settingsRoot));
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            if (creditsButton != null) creditsButton.onClick.AddListener(() => Show(creditsRoot));
            if (creditsBackButton != null) creditsBackButton.onClick.AddListener(() => Show(mainMenuRoot));

            m_Settings = settingsRoot != null ? DKSettings.FindPanel(settingsRoot.transform) : null;
            if (m_Settings != null) m_Settings.Wire(() => Show(mainMenuRoot));

            ApplyConcept();
            Show(titleRoot);
        }

        private void ApplyConcept()
        {
            if (creditsText != null) creditsText.text = credits;
            if (concept == null) return;
            if (titleText != null) titleText.text = concept.title;
            if (pitchText != null) pitchText.text = concept.genre + "  ·  " + concept.CoreLoopText;
        }

        private void Update()
        {
            if (titleRoot != null && titleRoot.activeSelf && AnyPressed())
            {
                Show(mainMenuRoot);
            }
            else if (creditsRoot != null && creditsRoot.activeSelf && DKInput.Pause.WasPressedThisFrame())
            {
                Show(mainMenuRoot);
            }
        }

        private static bool AnyPressed()
        {
            return DKInput.Jump.WasPressedThisFrame() || DKInput.Interact.WasPressedThisFrame() || DKInput.Pause.WasPressedThisFrame() ||
                   (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.anyKey.wasPressedThisFrame) ||
                   (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame);
        }

        private void Show(GameObject screen)
        {
            if (titleRoot != null) titleRoot.SetActive(screen == titleRoot);
            if (mainMenuRoot != null) mainMenuRoot.SetActive(screen == mainMenuRoot);
            if (settingsRoot != null) settingsRoot.SetActive(screen == settingsRoot);
            if (creditsRoot != null) creditsRoot.SetActive(screen == creditsRoot);

            Button first = null;
            if (screen == mainMenuRoot) first = playButton;
            if (screen == settingsRoot && m_Settings != null) { first = m_Settings.back; m_Settings.Refresh(); }
            if (screen == creditsRoot) first = creditsBackButton;
            if (first != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(first.gameObject);
        }

        public void Play()
        {
            if (!Application.CanStreamedLevelBeLoaded(playScene))
            {
                Debug.LogWarning("[Design Kit] '" + playScene + "' is not in the build scene list. Run Design Kit ▸ Build Everything.");
                return;
            }

            SceneManager.LoadScene(playScene);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Builds Title, Main Menu and Settings as normal UI objects (also used by the editor builder).</summary>
        public void BuildDefaultLayout()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
                else DestroyImmediate(transform.GetChild(i).gameObject);
            }

            Canvas canvas = DKUIFactory.CreateCanvas(transform, "Canvas", 0);
            Transform root = canvas.transform;

            // Title
            RectTransform title = DKUIFactory.Stretch(root, "Title Screen");
            DKUIFactory.Panel(title, DKPalette.Navy);
            TextMeshProUGUI head = DKUIFactory.Text(title, "Header", headerText ?? "", 26f,
                DKPalette.Cyan, TextAlignmentOptions.TopLeft, true);
            DKUIFactory.Inset(head.rectTransform, 160f, 330f, 160f, 0f, 40f);
            titleText = DKUIFactory.Text(title, "Title Text", concept != null ? concept.title : "My Game", 120f,
                Color.white, TextAlignmentOptions.TopLeft, true);
            DKUIFactory.Inset(titleText.rectTransform, 160f, 380f, 160f, 0f, 150f);
            RectTransform accent = DKUIFactory.Rect(title, "Accent", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(160f, -560f), new Vector2(120f, 8f));
            DKUIFactory.Panel(accent, DKPalette.Magenta);
            pitchText = DKUIFactory.Text(title, "Pitch Text", "Jump → Coin → Unlock", 34f, Color.white, TextAlignmentOptions.TopLeft, false);
            DKUIFactory.Inset(pitchText.rectTransform, 160f, 600f, 160f, 0f, 60f);
            TextMeshProUGUI press = DKUIFactory.Text(title, "Press Any Button", "Press any button", 30f, DKPalette.Muted,
                TextAlignmentOptions.Bottom, false);
            press.rectTransform.offsetMin = new Vector2(0f, 90f);
            titleRoot = title.gameObject;

            // Main menu
            RectTransform menu = DKUIFactory.Stretch(root, "Main Menu Screen");
            DKUIFactory.Panel(menu, DKPalette.Navy);
            TextMeshProUGUI menuTitle;
            RectTransform body;
            string label = !string.IsNullOrEmpty(menuLabel) ? menuLabel : (concept != null ? concept.title : "My Game");
            DKUIFactory.Card(menu, "Card", label, "Main Menu", new Vector2(900f, 800f), out menuTitle, out body);
            RectTransform column = DKUIFactory.Rect(body, "Buttons", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), Vector2.zero, new Vector2(560f, 480f));
            DKUIFactory.VerticalStack(column, 20f);
            playButton = DKUIFactory.Button(column, "Play Button", "Play", DKPalette.Magenta, DKPalette.Navy);
            settingsButton = DKUIFactory.Button(column, "Settings Button", "Settings", DKPalette.CardLight, Color.white);
            creditsButton = DKUIFactory.Button(column, "Credits Button", "Credits", DKPalette.CardLight, Color.white);
            quitButton = DKUIFactory.Button(column, "Quit Button", "Quit", DKPalette.CardLight, Color.white);
            foreach (Button b in new[] { playButton, settingsButton, creditsButton, quitButton })
            {
                ((RectTransform)b.transform).sizeDelta = new Vector2(560f, 84f);
            }

            mainMenuRoot = menu.gameObject;

            // Credits
            RectTransform cred = DKUIFactory.Stretch(root, "Credits Screen");
            DKUIFactory.Panel(cred, new Color(DKPalette.Navy.r, DKPalette.Navy.g, DKPalette.Navy.b, 0.92f));
            TextMeshProUGUI credTitle;
            RectTransform credBody;
            DKUIFactory.Card(cred, "Card", "", "Credits", new Vector2(1300f, 860f), out credTitle, out credBody);
            creditsText = DKUIFactory.Text(credBody, "Credits Text", credits, 28f, Color.white, TextAlignmentOptions.TopLeft, false);
            RectTransform ct = creditsText.rectTransform;
            ct.anchorMin = Vector2.zero;
            ct.anchorMax = Vector2.one;
            ct.offsetMin = new Vector2(0f, 110f);
            ct.offsetMax = Vector2.zero;
            creditsText.textWrappingMode = TextWrappingModes.Normal;
            creditsBackButton = DKUIFactory.Button(credBody, "Back Button", "Back", DKPalette.Magenta, DKPalette.Navy);
            RectTransform bt = (RectTransform)creditsBackButton.transform;
            bt.anchorMin = new Vector2(0.5f, 0f);
            bt.anchorMax = new Vector2(0.5f, 0f);
            bt.pivot = new Vector2(0.5f, 0f);
            bt.anchoredPosition = Vector2.zero;
            bt.sizeDelta = new Vector2(560f, 84f);
            creditsRoot = cred.gameObject;

            // Settings
            settingsRoot = DKSettings.BuildPanel(root).root;

            mainMenuRoot.SetActive(false);
            settingsRoot.SetActive(false);
            creditsRoot.SetActive(false);
        }

        public override string Explain()
        {
            return "Title (" + (concept != null ? "'" + concept.title + "'" : "no Game Concept") + ") → Main Menu: Play loads '" + playScene +
                   "', Settings (volume, fullscreen) → Back, Credits → Back, Quit.";
        }
    }
}
