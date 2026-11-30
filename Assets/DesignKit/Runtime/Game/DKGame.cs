using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit
{
    public enum DKGameState
    {
        Playing,
        Paused,
        GameOver,
        Result
    }

    /// <summary>
    /// The referee of a level: keeps the coin counter, the respawn point, lives and time,
    /// and moves between the screens from L2.4 (Gameplay ⇄ Pause, Game Over, Result).
    /// One per scene. If you forget it, one is created for you.
    /// </summary>
    [DKInfo("L2.4", "Runs the level: coins, checkpoints, lives, timer, and the Pause / Game Over / Result screens.")]
    [AddComponentMenu("Design Kit/Game/Game Manager")]
    [DefaultExecutionOrder(-100)]
    public class DKGame : DKBehaviour
    {
        [Tooltip("Level parameters (time limit, coin target, lives, next scene). L3.4.")]
        public DKLevelData level;

        [Tooltip("Project-wide feel numbers (message time, shake, signifiers…). Empty = Resources/DesignKit_GameFeel.")]
        public DKGameFeelData feel;

        [Tooltip("Counter that collectibles add to by default. Leave empty and one is made while playing.")]
        public DKVariable coins;

        [Tooltip("Optional score counter shown on the HUD.")]
        public DKVariable score;

        [Tooltip("The player. Found automatically if empty.")]
        public DKPlayerController player;

        public event Action<DKGameState> StateChanged;
        public event Action<DKCheckpoint> CheckpointReached;
        public event Action LevelCompleted;
        public event Action PlayerRespawned;

        private static DKGame s_Current;

        private DKGameState m_State = DKGameState.Playing;
        private Vector3 m_RespawnPosition;
        private Quaternion m_RespawnRotation = Quaternion.identity;
        private DKCheckpoint m_Checkpoint;
        private float m_ElapsedTime;
        private int m_LivesUsed;
        private int m_Falls;
        private int m_Deaths;
        private bool m_Respawning;
        private static DKMusicData s_SimpleMusic;

        /// <summary>The game manager of the open scene, or null.</summary>
        public static DKGame Current
        {
            get
            {
                if (s_Current == null)
                {
                    s_Current = FindFirstObjectByType<DKGame>();
                }

                return s_Current;
            }
        }

        /// <summary>The game manager of the open scene (created if missing).</summary>
        public static DKGame Instance
        {
            get
            {
                DKGame game = Current;
                if (game == null)
                {
                    GameObject go = new GameObject("Game Manager (auto)");
                    game = go.AddComponent<DKGame>();
                    s_Current = game;
                }

                return game;
            }
        }

        /// <summary>The level data, or the class defaults when none is assigned.</summary>
        public DKLevelData Level
        {
            get { return level != null ? level : DKLevelData.Default; }
        }

        public DKGameState State
        {
            get { return m_State; }
        }

        public bool IsPlaying
        {
            get { return m_State == DKGameState.Playing; }
        }

        public float ElapsedTime
        {
            get { return m_ElapsedTime; }
        }

        public float TimeLeft
        {
            get { return level != null && level.timeLimit > 0f ? Mathf.Max(0f, level.timeLimit - m_ElapsedTime) : -1f; }
        }

        public int LivesLeft
        {
            get { return level != null && level.lives > 0 ? Mathf.Max(0, level.lives - m_LivesUsed) : -1; }
        }

        public int Falls
        {
            get { return m_Falls; }
        }

        public int Deaths
        {
            get { return m_Deaths; }
        }

        public int CoinTarget
        {
            get { return level != null ? level.coinTarget : 0; }
        }

        public DKCheckpoint LastCheckpoint
        {
            get { return m_Checkpoint; }
        }

        private void Awake()
        {
            if (s_Current != null && s_Current != this)
            {
                Debug.LogWarning("[Design Kit] Two Game Managers in the scene. Removing the extra one on " + name, this);
                Destroy(this);
                return;
            }

            s_Current = this;
            Time.timeScale = 1f;

            if (coins == null)
            {
                coins = DKVariable.CreateRuntime("Coins", 0);
            }
        }

        private void Start()
        {
            if (player == null)
            {
                player = FindFirstObjectByType<DKPlayerController>();
            }

            DKStartPoint start = FindFirstObjectByType<DKStartPoint>();
            if (start != null)
            {
                m_RespawnPosition = start.transform.position;
                m_RespawnRotation = Quaternion.Euler(0f, start.transform.eulerAngles.y, 0f);
                if (player != null)
                {
                    player.Teleport(m_RespawnPosition, m_RespawnRotation);
                }
            }
            else if (player != null)
            {
                m_RespawnPosition = player.transform.position;
                m_RespawnRotation = player.transform.rotation;
            }

            DKScreens.Ensure();

            PlayLevelMusic();
        }

        /// <summary>L1.3: the level's BGM through the shared music player (keeps playing across scenes, cross-fades on change).</summary>
        private void PlayLevelMusic()
        {
            if (level == null) return;
            if (level.musicTrack != null)
            {
                DKMusicPlayer.Play(level.musicTrack);
            }
            else if (level.music != null)
            {
                if (s_SimpleMusic == null)
                {
                    s_SimpleMusic = ScriptableObject.CreateInstance<DKMusicData>();
                    s_SimpleMusic.name = level.name + " music";
                }

                s_SimpleMusic.clip = level.music;
                s_SimpleMusic.volume = level.musicVolume;
                DKMusicPlayer.Play(s_SimpleMusic);
            }
            else
            {
                DKMusicPlayer.Stop(1f);
            }
        }

        private void OnDestroy()
        {
            if (s_Current == this)
            {
                s_Current = null;
                Time.timeScale = 1f;
            }
        }

        private void Update()
        {
            if (DKInput.Pause.WasPressedThisFrame())
            {
                if (m_State == DKGameState.Playing) Pause();
                else if (m_State == DKGameState.Paused) Resume();
            }

            if (m_State != DKGameState.Playing)
            {
                return;
            }

            m_ElapsedTime += Time.deltaTime;
            if (level != null && level.timeLimit > 0f && m_ElapsedTime >= level.timeLimit)
            {
                GameOver("Time's up!");
            }
        }

        // ---------------------------------------------------------------- state

        private void SetState(DKGameState state)
        {
            if (m_State == state)
            {
                return;
            }

            m_State = state;
            Time.timeScale = state == DKGameState.Playing ? 1f : 0f;
            if (player != null)
            {
                player.LockControls(state != DKGameState.Playing);
            }

            Action<DKGameState> handler = StateChanged;
            if (handler != null) handler(state);
        }

        public void Pause()
        {
            if (m_State == DKGameState.Playing)
            {
                SetState(DKGameState.Paused);
            }
        }

        public void Resume()
        {
            if (m_State == DKGameState.Paused)
            {
                SetState(DKGameState.Playing);
            }
        }

        public void GameOver(string reason)
        {
            if (m_State == DKGameState.GameOver || m_State == DKGameState.Result)
            {
                return;
            }

            DKScreens.SetGameOverReason(reason);
            SetState(DKGameState.GameOver);
        }

        /// <summary>Called by the Goal. Shows the Result screen.</summary>
        public void CompleteLevel()
        {
            if (m_State == DKGameState.Result)
            {
                return;
            }

            SetState(DKGameState.Result);
            Action handler = LevelCompleted;
            if (handler != null) handler();
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex >= 0
                ? SceneManager.GetActiveScene().name
                : SceneManager.GetActiveScene().path);
        }

        public void LoadNext()
        {
            string next = level != null ? level.nextScene : null;
            LoadScene(string.IsNullOrEmpty(next) ? HubScene : next);
        }

        public void QuitToHub()
        {
            LoadScene(HubScene);
        }

        public string HubScene
        {
            get { return level != null && !string.IsNullOrEmpty(level.hubScene) ? level.hubScene : "00_StartHere"; }
        }

        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning("[Design Kit] Scene '" + sceneName + "' is not in File ▸ Build Profiles ▸ Scene List. " +
                                 "Run Design Kit > Build Everything, or add it yourself.");
                DKScreens.ShowMessage("Scene '" + sceneName + "' is not in the build list yet.");
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        // ---------------------------------------------------------------- checkpoints & respawn

        public void SetCheckpoint(DKCheckpoint checkpoint, Vector3 position, Quaternion rotation)
        {
            m_Checkpoint = checkpoint;
            m_RespawnPosition = position;
            m_RespawnRotation = rotation;
            Action<DKCheckpoint> handler = CheckpointReached;
            if (handler != null) handler(checkpoint);
        }

        /// <summary>Fell off the level.</summary>
        public void PlayerFell(DKPlayerController who)
        {
            if (m_Respawning || m_State != DKGameState.Playing)
            {
                return;
            }

            m_Falls++;
            bool fallCostsHealth = Level.fallCostsHealth;
            if (fallCostsHealth && who.Health > 1)
            {
                who.Heal(-1);
                DKScreens.Flash(DKPalette.Red);
                RespawnPlayer(who, false);
                return;
            }

            if (fallCostsHealth)
            {
                PlayerDied(who);
                return;
            }

            RespawnPlayer(who, false);
        }

        /// <summary>Health reached zero (or a fall with 1 health left).</summary>
        public void PlayerDied(DKPlayerController who)
        {
            if (m_Respawning || m_State != DKGameState.Playing)
            {
                return;
            }

            m_Deaths++;
            m_LivesUsed++;
            if (level != null && level.lives > 0 && m_LivesUsed >= level.lives)
            {
                GameOver("Out of lives");
                return;
            }

            RespawnPlayer(who, true);
        }

        /// <summary>Puts the player back at the last checkpoint (or the start).</summary>
        public void RespawnPlayer(DKPlayerController who, bool restoreHealth)
        {
            if (who == null)
            {
                who = player;
            }

            if (who == null || m_Respawning)
            {
                return;
            }

            m_Respawning = true;
            StartCoroutine(RespawnRoutine(who, restoreHealth));
        }

        private IEnumerator RespawnRoutine(DKPlayerController who, bool restoreHealth)
        {
            m_Respawning = true;
            DKScreens.Flash(DKPalette.Navy);
            yield return new WaitForSeconds(DKGameFeelData.Active.respawnDelay);
            who.Teleport(m_RespawnPosition, m_RespawnRotation);
            who.OnRespawned(restoreHealth);
            m_Respawning = false;
            Action handler = PlayerRespawned;
            if (handler != null) handler();
        }

        public override string Explain()
        {
            string s = level != null
                ? "Level '" + level.levelName + "'. Objective: " + level.objective + "."
                : "No Level Data: no time limit, unlimited lives.";
            if (level != null && level.timeLimit > 0f) s += " Time limit " + level.timeLimit + " s.";
            if (level != null && level.coinTarget > 0) s += " Coin target " + level.coinTarget + ".";
            if (level != null && level.lives > 0) s += " " + level.lives + " lives.";
            s += " Esc pauses. Falls return you to the last checkpoint" + (Level.fallCostsHealth ? " and cost 1 health." : ".");
            return s;
        }

        public override void Validate(List<string> warnings)
        {
            if (level == null)
            {
                warnings.Add("Assign Level Data (L3.4: time limit, coin target, next level live in an asset).");
            }

            if (FindFirstObjectByType<DKStartPoint>() == null)
            {
                warnings.Add("No Start Point in the scene: the player starts where it was placed.");
            }

            if (FindFirstObjectByType<DKGoal>() == null)
            {
                warnings.Add("No Goal in the scene: the level cannot be finished.");
            }
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            if (coins != null) reads.Add(coins);
        }
    }
}
