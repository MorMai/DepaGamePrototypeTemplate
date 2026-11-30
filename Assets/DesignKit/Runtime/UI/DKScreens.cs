using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L2.4 Player Flow & Interface: the HUD and every screen of a level, each with one job
    /// and a way back (max 2 presses back to play):
    ///   Gameplay (HUD) ⇄ Pause (Resume · Restart · Quit) → Game Over (Retry · Quit) → Result (Next · Retry · Menu · Teacher View)
    /// Built automatically if missing. The scene builder pre-builds it so you can move the boxes around (wireframe!).
    /// </summary>
    [DKInfo("L2.4", "HUD + Pause / Game Over / Result / Teacher screens, message box and prompts. Every screen has a way back.")]
    [AddComponentMenu("Design Kit/UI/Screens and HUD")]
    [DefaultExecutionOrder(-90)]
    public class DKScreens : DKBehaviour
    {
        [Header("HUD (L2.4: corners for status, keep the centre clear)")]
        public GameObject hudRoot;
        public Image healthFill;
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI coinsText;
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI timerText;
        public TextMeshProUGUI objectiveText;

        [Header("Item slot: shown only when it matters")]
        public GameObject itemRoot;
        public TextMeshProUGUI itemText;
        [Tooltip("Counter shown in the item slot, e.g. Keys. Hidden while it is 0.")]
        public DKVariable itemCounter;
        public string itemLabel = "Keys";

        [Header("Screens")]
        public GameObject pauseRoot;
        public Button resumeButton;
        public Button pauseSettingsButton;
        public Button pauseRestartButton;
        public Button pauseQuitButton;

        [Tooltip("Settings screen (opened from Pause; Back returns to Pause).")]
        public GameObject settingsRoot;

        public GameObject gameOverRoot;
        public TextMeshProUGUI gameOverReasonText;
        public Button retryButton;
        public Button gameOverHubButton;

        public GameObject resultRoot;
        public TextMeshProUGUI resultStatsText;
        public Button nextButton;
        public Button resultRetryButton;
        public Button resultHubButton;
        public Button teacherButton;

        public GameObject teacherRoot;
        public TextMeshProUGUI teacherText;
        public Button teacherCloseButton;
        public Button teacherExportButton;

        [Header("Messages")]
        public GameObject messageRoot;
        public TextMeshProUGUI messageText;
        public TextMeshProUGUI toastText;
        public GameObject promptRoot;
        public TextMeshProUGUI promptText;
        public Image flashImage;

        [Header("Game look (Kenney UI skin)")]
        [Tooltip("Row of heart icons for health (made from the 'Heart' template child).")]
        public RectTransform heartsRoot;
        [Tooltip("Shown in front of the prompt text: the key to press.")]
        public GameObject promptKeyCap;


        private static DKScreens s_Instance;
        private static string s_GameOverReason = "Game Over";

        private float m_MessageUntil;
        private float m_ToastUntil;
        private float m_FlashAlpha;
        private Color m_FlashColor;
        private Object m_PromptOwner;
        private DKGame m_Game;
        private bool m_TeacherFromResult;
        private readonly Queue<string> m_Messages = new Queue<string>();
        private DKSettings.Panel m_Settings;
        private readonly List<Image> m_Hearts = new List<Image>();
        private float m_MessagePop = 1f;

        public static DKScreens Instance
        {
            get { return s_Instance; }
        }

        /// <summary>Makes sure the scene has screens (creates the default layout if not).</summary>
        public static DKScreens Ensure()
        {
            if (s_Instance != null)
            {
                return s_Instance;
            }

            s_Instance = FindFirstObjectByType<DKScreens>();
            if (s_Instance == null && Application.isPlaying)
            {
                GameObject go = new GameObject("Screens & HUD (auto)");
                // Awake builds the default layout because nothing is assigned yet.
                s_Instance = go.AddComponent<DKScreens>();
            }

            return s_Instance;
        }

        // ---------------------------------------------------------------- static API used by components

        public static void ShowMessage(string text)
        {
            DKScreens s = Ensure();
            if (s != null) s.EnqueueMessage(text);
        }

        public static void Toast(string text, Color color)
        {
            DKScreens s = Ensure();
            if (s == null || s.toastText == null) return;
            s.toastText.text = text;
            s.toastText.color = color;
            s.toastText.gameObject.SetActive(true);
            s.m_ToastUntil = Time.unscaledTime + DKGameFeelData.Active.toastSeconds;
        }

        public static void ShowPrompt(Object owner, string text)
        {
            DKScreens s = Ensure();
            if (s == null || s.promptRoot == null) return;
            s.m_PromptOwner = owner;
            // With a key cap showing "E", "Press E to pull the lever" reads better as "Pull the lever".
            if (s.promptKeyCap != null && text != null && text.StartsWith("Press E to "))
            {
                string rest = text.Substring("Press E to ".Length);
                text = rest.Length > 0 ? char.ToUpper(rest[0]) + rest.Substring(1) : rest;
            }

            if (s.promptText != null) s.promptText.text = text;
            s.promptRoot.SetActive(true);
        }

        public static void HidePrompt(Object owner)
        {
            DKScreens s = s_Instance;
            if (s == null || s.promptRoot == null || s.m_PromptOwner != owner) return;
            s.m_PromptOwner = null;
            s.promptRoot.SetActive(false);
        }

        public static void Flash(Color color)
        {
            DKScreens s = Ensure();
            if (s == null) return;
            s.m_FlashColor = color;
            s.m_FlashAlpha = DKGameFeelData.Active.flashStrength;
        }

        public static void SetGameOverReason(string reason)
        {
            s_GameOverReason = string.IsNullOrEmpty(reason) ? "Game Over" : reason;
        }

        // ---------------------------------------------------------------- lifecycle

        private void Awake()
        {
            if (s_Instance != null && s_Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_Instance = this;
            if (hudRoot == null)
            {
                BuildDefaultLayout();
            }

            DKUIFactory.EnsureEventSystem();
            Wire(resumeButton, () => Game.Resume());
            Wire(pauseSettingsButton, () => ShowSettings(true));
            m_Settings = settingsRoot != null ? DKSettings.FindPanel(settingsRoot.transform) : null;
            if (m_Settings != null) m_Settings.Wire(() => ShowSettings(false));
            Wire(pauseRestartButton, () => Game.Restart());
            Wire(pauseQuitButton, () => Game.QuitToHub());
            Wire(retryButton, () => Game.Restart());
            Wire(gameOverHubButton, () => Game.QuitToHub());
            Wire(nextButton, () => Game.LoadNext());
            Wire(resultRetryButton, () => Game.Restart());
            Wire(resultHubButton, () => Game.QuitToHub());
            Wire(teacherButton, () => ShowTeacher(true));
            Wire(teacherCloseButton, () => ShowTeacher(false));
            Wire(teacherExportButton, ExportCsv);

            SetActive(pauseRoot, false);
            SetActive(settingsRoot, false);
            SetActive(gameOverRoot, false);
            SetActive(resultRoot, false);
            SetActive(teacherRoot, false);
            SetActive(messageRoot, false);
            SetActive(promptRoot, false);
            if (toastText != null) toastText.gameObject.SetActive(false);
        }

        private void Start()
        {
            m_Game = DKGame.Instance;
            m_Game.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (m_Game != null)
            {
                m_Game.StateChanged -= OnStateChanged;
            }

            if (s_Instance == this)
            {
                s_Instance = null;
            }
        }

        private DKGame Game
        {
            get { return m_Game != null ? m_Game : (m_Game = DKGame.Instance); }
        }

        private static void Wire(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
            {
                button.onClick.AddListener(action);
            }
        }

        private static void SetActive(GameObject go, bool on)
        {
            if (go != null) go.SetActive(on);
        }

        private void Update()
        {
            RefreshHud();

            float now = Time.unscaledTime;
            if (messageRoot != null && messageRoot.activeSelf && now >= m_MessageUntil)
            {
                if (m_Messages.Count > 0) ShowNextMessage();
                else messageRoot.SetActive(false);
            }

            // The message box pops in (a little overshoot) so a new message is noticed.
            if (messageRoot != null && m_MessagePop < 1f)
            {
                m_MessagePop = Mathf.Min(1f, m_MessagePop + Time.unscaledDeltaTime / 0.25f);
                float t = m_MessagePop;
                float k = t < 1f ? Mathf.SmoothStep(0.85f, 1f, t) + Mathf.Sin(t * Mathf.PI) * 0.06f : 1f;
                messageRoot.transform.localScale = new Vector3(k, k, 1f);
            }

            if (toastText != null && toastText.gameObject.activeSelf && now >= m_ToastUntil)
            {
                toastText.gameObject.SetActive(false);
            }

            if (flashImage != null)
            {
                m_FlashAlpha = Mathf.MoveTowards(m_FlashAlpha, 0f, Time.unscaledDeltaTime * DKGameFeelData.Active.flashFadeSpeed);
                Color c = m_FlashColor;
                c.a = m_FlashAlpha;
                flashImage.color = c;
                flashImage.enabled = m_FlashAlpha > 0.001f;
            }

            if (DKInput.TeacherView.WasPressedThisFrame())
            {
                ShowTeacher(teacherRoot == null || !teacherRoot.activeSelf);
            }
        }

        private void RefreshHud()
        {
            DKGame game = DKGame.Current;
            if (game == null)
            {
                return;
            }

            DKPlayerController player = game.player;
            if (player != null)
            {
                if (healthFill != null)
                {
                    // Plain (sprite-less) images cannot use Fill Amount, so the bar is scaled with its anchor.
                    float fraction = player.MaxHealth > 0 ? player.Health / (float)player.MaxHealth : 0f;
                    RectTransform fill = healthFill.rectTransform;
                    fill.anchorMax = new Vector2(Mathf.Lerp(fill.anchorMax.x, fraction, Time.unscaledDeltaTime * 10f), 1f);
                    healthFill.color = fraction <= 0.34f ? DKPalette.Red : DKPalette.Green;
                }
                if (heartsRoot != null) RefreshHearts(player.Health, player.MaxHealth);
                if (healthText != null)
                {
                    if (heartsRoot != null) healthText.text = game.LivesLeft >= 0 ? "Lives " + game.LivesLeft : "";
                    else
                    {
                        string lives = game.LivesLeft >= 0 ? "   <size=70%>LIVES " + game.LivesLeft + "</size>" : "";
                        healthText.text = "HP " + player.Health + "/" + player.MaxHealth + lives;
                    }
                }
            }

            bool skinned = heartsRoot != null;
            if (coinsText != null && game.coins != null)
            {
                string label = skinned ? "" : "COINS  ";
                coinsText.text = game.CoinTarget > 0
                    ? label + game.coins.Value + " / " + game.CoinTarget
                    : label + game.coins.Value;
            }

            if (scoreText != null)
            {
                GameObject box = skinned && scoreText.transform.parent != null ? scoreText.transform.parent.gameObject : scoreText.gameObject;
                box.SetActive(game.score != null);
                if (game.score != null) scoreText.text = (skinned ? "" : "SCORE  ") + game.score.Value;
            }

            if (timerText != null)
            {
                float left = game.TimeLeft;
                float shown = left >= 0f ? left : game.ElapsedTime;
                int minutes = Mathf.FloorToInt(shown / 60f);
                int seconds = Mathf.FloorToInt(shown % 60f);
                string label = skinned ? "" : (left >= 0f ? "TIME LEFT  " : "TIME  ");
                timerText.text = label + minutes + ":" + seconds.ToString("00");
                timerText.color = left >= 0f && left < 10f ? DKPalette.Red : (skinned ? Color.white : DKPalette.Muted);
            }

            if (objectiveText != null)
            {
                string objective = game.level != null ? game.level.objective : "Reach the goal";
                if (objectiveText.text != objective) objectiveText.text = objective;
            }

            if (itemRoot != null)
            {
                bool show = itemCounter != null && itemCounter.Value > 0;
                if (itemRoot.activeSelf != show) itemRoot.SetActive(show);
                if (show && itemText != null) itemText.text = (skinned ? itemLabel : itemLabel.ToUpper()) + "  ×" + itemCounter.Value;
            }
        }

        /// <summary>One heart per health point: full hearts in colour, lost hearts dimmed. Made from the 'Heart' template.</summary>
        private void RefreshHearts(int health, int max)
        {
            if (m_Hearts.Count == 0)
            {
                for (int i = 0; i < heartsRoot.childCount; i++)
                {
                    Image img = heartsRoot.GetChild(i).GetComponent<Image>();
                    if (img != null) m_Hearts.Add(img);
                }
            }

            if (m_Hearts.Count == 0) return;
            while (m_Hearts.Count < max)
            {
                Image copy = Instantiate(m_Hearts[0], heartsRoot);
                copy.name = "Heart " + (m_Hearts.Count + 1);
                m_Hearts.Add(copy);
            }

            DKUISkin skin = DKUISkin.Active;
            Color full = skin != null ? skin.heartFull : DKPalette.Red;
            Color empty = skin != null ? skin.heartEmpty : new Color(0f, 0f, 0f, 0.4f);
            for (int i = 0; i < m_Hearts.Count; i++)
            {
                Image h = m_Hearts[i];
                bool shown = i < max;
                if (h.gameObject.activeSelf != shown) h.gameObject.SetActive(shown);
                Color target = i < health ? full : empty;
                if (h.color != target)
                {
                    // A heart that was just lost blinks smaller first (feedback for damage).
                    bool lost = h.color == full && target == empty;
                    h.color = target;
                    if (lost) h.transform.localScale = Vector3.one * 0.6f;
                }

                h.transform.localScale = Vector3.Lerp(h.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 10f);
            }
        }

        private void OnStateChanged(DKGameState state)
        {
            SetActive(hudRoot, state == DKGameState.Playing || state == DKGameState.Paused);
            SetActive(pauseRoot, state == DKGameState.Paused);
            SetActive(settingsRoot, false);
            SetActive(gameOverRoot, state == DKGameState.GameOver);
            SetActive(resultRoot, state == DKGameState.Result);
            SetActive(promptRoot, false);
            if (state != DKGameState.Result) SetActive(teacherRoot, false);

            if (state == DKGameState.GameOver && gameOverReasonText != null)
            {
                gameOverReasonText.text = s_GameOverReason;
            }

            if (state == DKGameState.Result && resultStatsText != null)
            {
                resultStatsText.text = BuildResultText();
            }

            Button first = null;
            if (state == DKGameState.Paused) first = resumeButton;
            if (state == DKGameState.GameOver) first = retryButton;
            if (state == DKGameState.Result) first = nextButton;
            Select(first);
        }

        private static void Select(Button button)
        {
            if (button != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(button.gameObject);
            }
        }

        private string BuildResultText()
        {
            DKGame game = Game;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            int minutes = Mathf.FloorToInt(game.ElapsedTime / 60f);
            int seconds = Mathf.FloorToInt(game.ElapsedTime % 60f);
            sb.AppendLine("<color=" + DKPalette.ToHtml(DKPalette.Cyan) + ">TIME</color>   " + minutes + ":" + seconds.ToString("00"));
            sb.AppendLine("<color=" + DKPalette.ToHtml(DKPalette.Cyan) + ">COINS</color>  " + game.coins.Value +
                          (game.CoinTarget > 0 ? " / " + game.CoinTarget : ""));
            if (game.score != null)
            {
                sb.AppendLine("<color=" + DKPalette.ToHtml(DKPalette.Cyan) + ">SCORE</color>  " + game.score.Value);
            }

            sb.AppendLine("<color=" + DKPalette.ToHtml(DKPalette.Cyan) + ">FALLS</color>  " + game.Falls +
                          "    <color=" + DKPalette.ToHtml(DKPalette.Cyan) + ">RESPAWNS</color>  " + game.Deaths);

            DKLearningTracker tracker = DKLearningTracker.Current;
            if (tracker != null && tracker.HasData)
            {
                sb.AppendLine();
                sb.Append(tracker.BuildSummaryLine());
            }

            return sb.ToString();
        }

        // ---------------------------------------------------------------- messages

        private void EnqueueMessage(string text)
        {
            if (messageRoot == null || messageText == null)
            {
                Debug.Log("[Design Kit] " + text);
                return;
            }

            if (messageRoot.activeSelf && messageText.text == text)
            {
                m_MessageUntil = Time.unscaledTime + DKGameFeelData.Active.messageSeconds;
                return;
            }

            m_Messages.Enqueue(text);
            if (!messageRoot.activeSelf)
            {
                ShowNextMessage();
            }
        }

        private void ShowNextMessage()
        {
            if (m_Messages.Count == 0) return;
            messageText.text = m_Messages.Dequeue();
            messageRoot.SetActive(true);
            m_MessagePop = 0f;
            DKUISkin skin = DKUISkin.Active;
            if (skin != null && skin.messagePop != null) DKRuntime.PlaySound(skin.messagePop, 0.6f, 0.98f, 1.02f);
            m_MessageUntil = Time.unscaledTime + DKGameFeelData.Active.messageSeconds;
        }

        // ---------------------------------------------------------------- settings (L2.4: way back = Back → Pause)

        private void ShowSettings(bool show)
        {
            if (settingsRoot == null) return;
            settingsRoot.SetActive(show);
            SetActive(pauseRoot, !show && Game.State == DKGameState.Paused);
            if (show && m_Settings != null)
            {
                m_Settings.Refresh();
                Select(m_Settings.back);
            }
            else
            {
                Select(pauseSettingsButton);
            }
        }

        // ---------------------------------------------------------------- teacher view (L5.4)

        public void ShowTeacher(bool show)
        {
            if (teacherRoot == null)
            {
                return;
            }

            if (show)
            {
                m_TeacherFromResult = resultRoot != null && resultRoot.activeSelf;
                DKLearningTracker tracker = DKLearningTracker.Current;
                if (teacherText != null)
                {
                    teacherText.text = tracker != null ? tracker.BuildReport() : "No learning data in this level.\nAdd a Learning Tracker and a Challenge (L5).";
                }

                // Pause first: the pause state change hides every other screen, so the Teacher View opens after it.
                if (Game.IsPlaying) Game.Pause();
                SetActive(resultRoot, false);
                SetActive(pauseRoot, false);
                SetActive(settingsRoot, false);
                teacherRoot.SetActive(true);
                Select(teacherCloseButton);
            }
            else
            {
                teacherRoot.SetActive(false);
                if (m_TeacherFromResult)
                {
                    SetActive(resultRoot, true);
                    Select(nextButton);
                }
                else if (Game.State == DKGameState.Paused)
                {
                    Game.Resume();
                }
            }
        }

        private void ExportCsv()
        {
            DKLearningTracker tracker = DKLearningTracker.Current;
            if (tracker == null)
            {
                Toast("No learning data to export", DKPalette.Orange);
                return;
            }

            string path = tracker.ExportCsv();
            Toast("Saved: " + path, DKPalette.Green);
            Debug.Log("[Design Kit] Learning data exported to " + path);
        }

        // ---------------------------------------------------------------- default layout

        /// <summary>Creates the default HUD and screens as child objects (also used by the editor builder).</summary>
        public void BuildDefaultLayout()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
                else DestroyImmediate(transform.GetChild(i).gameObject);
            }

            Canvas canvas = DKUIFactory.CreateCanvas(transform, "Canvas", 10);
            Transform root = canvas.transform;

            // ---------- HUD
            RectTransform hud = DKUIFactory.Stretch(root, "HUD");
            hudRoot = hud.gameObject;
            DKUISkin skin = DKUISkin.Active;
            if (skin != null && skin.panel != null) BuildSkinnedHud(hud, skin);
            else BuildFlatHud(hud);

            // ---------- Screens
            Button[] pauseButtons;
            TextMeshProUGUI pauseHint;
            pauseRoot = BuildScreen(root, "Pause Screen", "Paused", "Take a break. Press Esc to resume.",
                new[] { "Resume", "Settings", "Restart", "Quit" }, out pauseButtons, out pauseHint);
            resumeButton = pauseButtons[0];
            pauseSettingsButton = pauseButtons[1];
            pauseRestartButton = pauseButtons[2];
            pauseQuitButton = pauseButtons[3];

            settingsRoot = DKSettings.BuildPanel(root).root;

            Button[] overButtons;
            gameOverRoot = BuildScreen(root, "Game Over Screen", "Game Over", "Out of lives",
                new[] { "Retry", "Quit" }, out overButtons, out gameOverReasonText);
            retryButton = overButtons[0];
            gameOverHubButton = overButtons[1];

            Button[] resultButtons;
            resultRoot = BuildScreen(root, "Result Screen", "Level Clear!", "Stats",
                new[] { "Next", "Retry", "Menu", "Teacher View" }, out resultButtons, out resultStatsText);
            nextButton = resultButtons[0];
            resultRetryButton = resultButtons[1];
            resultHubButton = resultButtons[2];
            teacherButton = resultButtons[3];
            resultStatsText.alignment = TextAlignmentOptions.TopLeft;

            Button[] teacherButtons;
            teacherRoot = BuildScreen(root, "Teacher View", "Teacher View", "Report",
                new[] { "Close", "Export CSV" }, out teacherButtons, out teacherText, "Design Kit · for teachers");
            teacherCloseButton = teacherButtons[0];
            teacherExportButton = teacherButtons[1];
            teacherText.fontSize = 24f;
            teacherText.alignment = TextAlignmentOptions.TopLeft;

            // ---------- Flash (top-most)
            RectTransform flash = DKUIFactory.Stretch(root, "Screen Flash");
            flashImage = DKUIFactory.Panel(flash, new Color(1f, 1f, 1f, 0f));
            flashImage.raycastTarget = false;
            flashImage.enabled = false;

            SetActive(pauseRoot, false);
            SetActive(settingsRoot, false);
            SetActive(gameOverRoot, false);
            SetActive(resultRoot, false);
            SetActive(teacherRoot, false);
            SetActive(messageRoot, false);
            SetActive(promptRoot, false);
            SetActive(itemRoot, false);
            toastText.gameObject.SetActive(false);
        }

        /// <summary>
        /// Game-style HUD from the UI Skin (Kenney UI Pack): hearts top-left, a coin counter with small time and score
        /// pills top-right, the objective on a light strip, a key-cap prompt and a speech-bubble message box.
        /// </summary>
        private void BuildSkinnedHud(RectTransform hud, DKUISkin skin)
        {
            // Hearts (health) on a blue pill.
            RectTransform status = DKUIFactory.Rect(hud, "Health (top-left)", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(36f, -30f), new Vector2(330f, 86f));
            DKUIFactory.SkinPanel(status, skin.panel, skin.panelColor, DKPalette.Card);
            heartsRoot = DKUIFactory.Rect(status, "Hearts", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(22f, 4f), new Vector2(290f, 54f));
            HorizontalLayoutGroup row = heartsRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 8f;
            row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = false;
            row.childControlHeight = false;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;
            Image heart = DKUIFactory.Icon(heartsRoot, "Heart", skin.heart, new Vector2(0f, 0.5f), Vector2.zero, 48f, skin.heartFull);
            if (heart == null) heart = DKUIFactory.Panel(DKUIFactory.Rect(heartsRoot, "Heart", Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(40f, 40f)), skin.heartFull);
            healthText = DKUIFactory.Text(status, "Lives Text", "", 24f, skin.textOnPanel, TextAlignmentOptions.BottomRight, false);
            healthText.margin = new Vector4(0f, 0f, 22f, 14f);
            healthFill = null;

            // Coins: the main counter, on the accent (yellow) pill with the coin icon.
            RectTransform coins = DKUIFactory.Rect(hud, "Coins (top-right)", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-36f, -30f), new Vector2(300f, 86f));
            DKUIFactory.SkinPanel(coins, skin.panelAccent, Color.white, DKPalette.Yellow);
            DKUIFactory.Icon(coins, "Coin Icon", skin.coin, new Vector2(0f, 0.5f), new Vector2(52f, 4f), 56f, Color.white);
            coinsText = DKUIFactory.Text(coins, "Coins Text", "0", 46f, skin.textOnAccent, TextAlignmentOptions.MidlineRight, true);
            coinsText.margin = new Vector4(90f, 0f, 26f, 8f);

            // Time and score: two small pills under the coins.
            timerText = SmallPill(hud, skin, "Time (top-right)", skin.timer, new Vector2(-36f, -128f), "0:00");
            scoreText = SmallPill(hud, skin, "Score (top-right)", skin.star, new Vector2(-196f, -128f), "0");

            // Objective: dark text on a light strip, centred at the top.
            RectTransform objective = DKUIFactory.Rect(hud, "Objective (top-centre)", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(880f, 70f));
            DKUIFactory.SkinPanel(objective, skin.panelLight, Color.white, DKPalette.Navy);
            objectiveText = DKUIFactory.Text(objective, "Objective Text", "Reach the goal", 28f, skin.textOnLight, TextAlignmentOptions.Center, false);
            objectiveText.enableAutoSizing = true;
            objectiveText.fontSizeMin = 18f;
            objectiveText.fontSizeMax = 28f;
            objectiveText.margin = new Vector4(28f, 0f, 28f, 6f);

            // Item slot (keys): only shown while the counter is above 0.
            RectTransform item = DKUIFactory.Rect(hud, "Item (bottom-right)", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(1f, 0f), new Vector2(-36f, 36f), new Vector2(260f, 78f));
            DKUIFactory.SkinPanel(item, skin.panelAccent, Color.white, DKPalette.Magenta);
            DKUIFactory.Icon(item, "Item Icon", skin.item, new Vector2(0f, 0.5f), new Vector2(46f, 4f), 44f, skin.textOnAccent);
            itemText = DKUIFactory.Text(item, "Item Text", "Keys  ×1", 30f, skin.textOnAccent, TextAlignmentOptions.MidlineRight, true);
            itemText.margin = new Vector4(80f, 0f, 24f, 8f);
            itemRoot = item.gameObject;

            // Toast (checkpoint saved…): big outlined text under the objective.
            toastText = DKUIFactory.Text(hud, "Toast", "Checkpoint!", 50f, DKPalette.Green, TextAlignmentOptions.Center, true);
            toastText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            toastText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            toastText.rectTransform.pivot = new Vector2(0.5f, 1f);
            toastText.rectTransform.anchoredPosition = new Vector2(0f, -128f);
            toastText.rectTransform.sizeDelta = new Vector2(1000f, 80f);

            // Prompt: a key cap with "E" plus what it does.
            RectTransform prompt = DKUIFactory.Rect(hud, "Prompt (bottom-centre)", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 250f), new Vector2(560f, 76f));
            DKUIFactory.SkinPanel(prompt, skin.panelLight, Color.white, DKPalette.Yellow);
            RectTransform cap = DKUIFactory.Rect(prompt, "Key Cap", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(10f, 3f), new Vector2(64f, 64f));
            DKUIFactory.SkinPanel(cap, skin.keyCap != null ? skin.keyCap : skin.panelAccent, Color.white, DKPalette.Yellow);
            TextMeshProUGUI capText = DKUIFactory.Text(cap, "Key", "E", 34f, skin.textOnAccent, TextAlignmentOptions.Center, true);
            capText.margin = new Vector4(0f, 0f, 0f, 6f);
            promptKeyCap = cap.gameObject;
            promptText = DKUIFactory.Text(prompt, "Prompt Text", "Pull the lever", 28f, skin.textOnLight, TextAlignmentOptions.MidlineLeft, false);
            promptText.margin = new Vector4(92f, 0f, 20f, 6f);
            promptRoot = prompt.gameObject;

            // Message box: a light speech panel with a speech-bubble icon, bottom-centre.
            RectTransform message = DKUIFactory.Rect(hud, "Message Box (bottom)", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1120f, 176f));
            DKUIFactory.SkinPanel(message, skin.panelLight, Color.white, DKPalette.Card);
            message.pivot = new Vector2(0.5f, 0f);
            Image bubble = DKUIFactory.Icon(message, "Speech Icon", skin.speech, new Vector2(0f, 1f), new Vector2(64f, -58f), 64f, Color.white);
            if (bubble != null) bubble.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 6f);
            messageText = DKUIFactory.Text(message, "Message Text", "Message", 32f, skin.textOnLight, TextAlignmentOptions.MidlineLeft, false);
            messageText.margin = new Vector4(bubble != null ? 128f : 40f, 18f, 40f, 24f);
            messageRoot = message.gameObject;
        }

        private static TextMeshProUGUI SmallPill(RectTransform hud, DKUISkin skin, string name, Sprite icon, Vector2 position, string text)
        {
            RectTransform pill = DKUIFactory.Rect(hud, name, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), position, new Vector2(146f, 56f));
            DKUIFactory.SkinPanel(pill, skin.panel, skin.panelColor, DKPalette.Card);
            DKUIFactory.Icon(pill, "Icon", icon, new Vector2(0f, 0.5f), new Vector2(30f, 3f), 30f, Color.white);
            TextMeshProUGUI t = DKUIFactory.Text(pill, "Text", text, 26f, skin.textOnPanel, TextAlignmentOptions.MidlineRight, true);
            t.margin = new Vector4(52f, 0f, 18f, 6f);
            return t;
        }

        /// <summary>The original flat HUD in the course colours (used when there is no UI Skin).</summary>
        private void BuildFlatHud(RectTransform hud)
        {
            heartsRoot = null;
            promptKeyCap = null;

            RectTransform status = DKUIFactory.Rect(hud, "Status (top-left)", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(40f, -36f), new Vector2(420f, 92f));
            DKUIFactory.Panel(status, DKPalette.Card);
            healthText = DKUIFactory.Text(status, "Health Text", "HP 3/3", 30f, Color.white, TextAlignmentOptions.TopLeft, true);
            DKUIFactory.Inset(healthText.rectTransform, 22f, 12f, 22f, 0f, 40f);
            RectTransform barBack = DKUIFactory.Rect(status, "Health Bar", new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(-44f, 16f));
            DKUIFactory.Panel(barBack, DKPalette.Navy);
            RectTransform barFill = DKUIFactory.Stretch(barBack, "Fill");
            healthFill = DKUIFactory.Panel(barFill, DKPalette.Green);

            RectTransform score = DKUIFactory.Rect(hud, "Score (top-right)", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-40f, -36f), new Vector2(420f, 140f));
            DKUIFactory.Panel(score, DKPalette.Card);
            coinsText = DKUIFactory.Text(score, "Coins Text", "COINS  0", 34f, DKPalette.Yellow, TextAlignmentOptions.TopRight, true);
            DKUIFactory.Inset(coinsText.rectTransform, 22f, 12f, 22f, 0f, 44f);
            scoreText = DKUIFactory.Text(score, "Score Text", "SCORE  0", 26f, Color.white, TextAlignmentOptions.TopRight, true);
            DKUIFactory.Inset(scoreText.rectTransform, 22f, 56f, 22f, 0f, 34f);
            timerText = DKUIFactory.Text(score, "Timer Text", "TIME  0:00", 24f, DKPalette.Muted, TextAlignmentOptions.TopRight, false);
            DKUIFactory.Inset(timerText.rectTransform, 22f, 94f, 22f, 0f, 34f);

            RectTransform objective = DKUIFactory.Rect(hud, "Objective (top-centre)", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(900f, 64f));
            DKUIFactory.Panel(objective, new Color(DKPalette.Navy.r, DKPalette.Navy.g, DKPalette.Navy.b, 0.9f));
            objectiveText = DKUIFactory.Text(objective, "Objective Text", "Reach the goal", 28f, Color.white, TextAlignmentOptions.Center, true);
            // Long objectives shrink to fit on one line instead of spilling out of the box (L2.2 clarity).
            objectiveText.enableAutoSizing = true;
            objectiveText.fontSizeMin = 18f;
            objectiveText.fontSizeMax = 28f;
            objectiveText.margin = new Vector4(20f, 0f, 20f, 0f);

            RectTransform item = DKUIFactory.Rect(hud, "Item (bottom-right)", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(1f, 0f), new Vector2(-40f, 36f), new Vector2(300f, 70f));
            DKUIFactory.Panel(item, DKPalette.Magenta);
            itemText = DKUIFactory.Text(item, "Item Text", "KEYS  ×1", 30f, DKPalette.Navy, TextAlignmentOptions.Center, true);
            itemRoot = item.gameObject;

            toastText = DKUIFactory.Text(hud, "Toast", "Checkpoint!", 44f, DKPalette.Green, TextAlignmentOptions.Center, true);
            toastText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            toastText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            toastText.rectTransform.pivot = new Vector2(0.5f, 1f);
            toastText.rectTransform.anchoredPosition = new Vector2(0f, -120f);
            toastText.rectTransform.sizeDelta = new Vector2(1000f, 70f);
            toastText.outlineWidth = 0.2f;
            toastText.outlineColor = new Color32(0, 15, 51, 255);

            RectTransform prompt = DKUIFactory.Rect(hud, "Prompt (bottom-centre)", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 240f), new Vector2(520f, 64f));
            DKUIFactory.Panel(prompt, DKPalette.Yellow);
            promptText = DKUIFactory.Text(prompt, "Prompt Text", "Press E to use", 28f, DKPalette.Navy, TextAlignmentOptions.Center, true);
            promptRoot = prompt.gameObject;

            RectTransform message = DKUIFactory.Rect(hud, "Message Box (bottom)", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(1100f, 170f));
            DKUIFactory.Panel(message, new Color(DKPalette.Card.r, DKPalette.Card.g, DKPalette.Card.b, 0.95f));
            RectTransform messageAccent = DKUIFactory.Rect(message, "Accent", new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(0f, 0.5f), Vector2.zero, new Vector2(8f, 0f));
            DKUIFactory.Panel(messageAccent, DKPalette.Magenta);
            messageText = DKUIFactory.Text(message, "Message Text", "Message", 32f, Color.white, TextAlignmentOptions.MidlineLeft, false);
            messageText.margin = new Vector4(40f, 16f, 32f, 16f);
            messageRoot = message.gameObject;
        }

        private static GameObject BuildScreen(Transform root, string name, string title, string bodyText, string[] buttons,
            out Button[] created, out TextMeshProUGUI body, string label = "")
        {
            RectTransform screen = DKUIFactory.Stretch(root, name);
            DKUISkin skin = DKUISkin.Active;
            DKUIFactory.Panel(screen, skin != null ? skin.backdrop : new Color(DKPalette.Navy.r, DKPalette.Navy.g, DKPalette.Navy.b, 0.88f));

            TextMeshProUGUI titleText;
            RectTransform bodyRect;
            DKUIFactory.Card(screen, "Card", label, title, new Vector2(1200f, 760f),
                out titleText, out bodyRect);

            body = DKUIFactory.Text(bodyRect, "Body Text", bodyText, 34f, Color.white, TextAlignmentOptions.TopLeft, false);
            RectTransform bt = body.rectTransform;
            bt.anchorMin = new Vector2(0f, 0f);
            bt.anchorMax = new Vector2(0.58f, 1f);
            bt.offsetMin = Vector2.zero;
            bt.offsetMax = Vector2.zero;

            RectTransform column = DKUIFactory.Rect(bodyRect, "Buttons", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), Vector2.zero, new Vector2(380f, 420f));
            DKUIFactory.VerticalStack(column, 18f);

            created = new Button[buttons.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                bool primary = i == 0;
                created[i] = DKUIFactory.Button(column, buttons[i] + " Button", buttons[i],
                    primary ? DKPalette.Magenta : DKPalette.CardLight, primary ? DKPalette.Navy : Color.white);
            }

            return screen.gameObject;
        }

        public override string Explain()
        {
            return "HUD: health top-left, coins/score/time top-right, objective top-centre, item bottom-right (only when > 0). " +
                   "Screens: Pause (Esc), Game Over, Result, Teacher View (Tab). Edit the boxes under 'Canvas' to make your own wireframe.";
        }
    }
}
