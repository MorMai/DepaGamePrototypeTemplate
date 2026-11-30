using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Right-click in the Hierarchy (or GameObject menu) ▸ Design Kit ▸ … to drop a ready-made piece
    /// in front of the Scene camera, as a prefab instance (L3.2: reuse prefabs).
    /// </summary>
    public static class DKMenu
    {
        private const string Base = "GameObject/Design Kit/";
        private const int Order = 10;

        private static void Add(string prefab)
        {
            GameObject asset = DKPrefabFactory.Load(prefab);
            if (asset == null)
            {
                if (!EditorUtility.DisplayDialog("Design Kit", "The Design Kit prefabs are not built yet.\nBuild data assets and prefabs now?", "Build", "Cancel"))
                {
                    return;
                }

                DKAssetFactory.Get();
                DKAnimatorFactory.PlayerController();
                DKPrefabFactory.BuildAll();
                asset = DKPrefabFactory.Load(prefab);
                if (asset == null) return;
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            SceneView view = SceneView.lastActiveSceneView;
            if (view != null)
            {
                Vector3 p = view.pivot;
                go.transform.position = new Vector3(Mathf.Round(p.x), Mathf.Round(p.y), Mathf.Round(p.z));
            }

            if (Selection.activeTransform != null && Selection.activeTransform.gameObject.scene.IsValid())
            {
                go.transform.SetParent(Selection.activeTransform, true);
            }

            Undo.RegisterCreatedObjectUndo(go, "Add " + prefab);
            Selection.activeGameObject = go;
        }

        // Level (L1.3, L3.2)
        [MenuItem(Base + "Level/Start Point", false, Order)] private static void StartPoint() { Add("DK Start Point"); }
        [MenuItem(Base + "Level/Goal Flag", false, Order)] private static void GoalFlag() { Add("DK Goal Flag"); }
        [MenuItem(Base + "Level/Checkpoint", false, Order)] private static void Checkpoint() { Add("DK Checkpoint"); }
        [MenuItem(Base + "Level/Moving Platform", false, Order)] private static void Moving() { Add("DK Moving Platform"); }
        [MenuItem(Base + "Level/Falling Platform", false, Order)] private static void Falling() { Add("DK Falling Platform"); }
        [MenuItem(Base + "Level/Bounce Pad", false, Order)] private static void Bounce() { Add("DK Bounce Pad"); }
        [MenuItem(Base + "Level/Spikes (Hazard)", false, Order)] private static void Spikes() { Add("DK Spikes"); }
        [MenuItem(Base + "Level/Danger Pool (Hazard)", false, Order)] private static void Pool() { Add("DK Danger Pool"); }
        [MenuItem(Base + "Level/Kill Zone", false, Order)] private static void Kill() { Add("DK Kill Zone"); }
        [MenuItem(Base + "Level/Enemy (Patrol)", false, Order)] private static void Enemy() { Add("DK Enemy"); }
        [MenuItem(Base + "Level/Push Box (Rigidbody)", false, Order)] private static void Box() { Add("DK Push Box"); }
        [MenuItem(Base + "Level/Level Beat (sketch label)", false, Order)] private static void Beat() { Add("DK Level Beat"); }
        [MenuItem(Base + "Level/Signpost", false, Order)] private static void Sign() { Add("DK Signpost"); }

        // Traps & Tools (Kenney Platformer Kit)
        [MenuItem(Base + "Traps & Tools/Spike Trap (timed)", false, Order)] private static void SpikeTrap() { Add("DK Spike Trap (timed)"); }
        [MenuItem(Base + "Traps & Tools/Saw (moving hazard)", false, Order)] private static void Saw() { Add("DK Saw"); }
        [MenuItem(Base + "Traps & Tools/Conveyor Belt", false, Order)] private static void Conveyor() { Add("DK Conveyor Belt"); }
        [MenuItem(Base + "Traps & Tools/Ladder", false, Order)] private static void Ladder() { Add("DK Ladder"); }
        [MenuItem(Base + "Traps & Tools/Crate (breakable)", false, Order)] private static void Crate() { Add("DK Crate (breakable)"); }
        [MenuItem(Base + "Traps & Tools/Chest (needs a key)", false, Order)] private static void Chest() { Add("DK Chest"); }

        // Gameplay: blaster, bricks, rope
        [MenuItem(Base + "Gameplay/Blaster (pick-up)", false, Order)] private static void Blaster() { Add("DK Blaster"); }
        [MenuItem(Base + "Gameplay/Target", false, Order)] private static void Target() { Add("DK Target"); }
        [MenuItem(Base + "Gameplay/Brick Pile", false, Order)] private static void BrickPile() { Add("DK Brick Pile"); }
        [MenuItem(Base + "Gameplay/Build Grid", false, Order)] private static void BuildGrid() { Add("DK Build Grid"); }
        [MenuItem(Base + "Gameplay/Rope (carry the end)", false, Order)] private static void Rope() { Add("DK Rope"); }
        [MenuItem(Base + "Gameplay/Rope Socket", false, Order)] private static void RopeSocket() { Add("DK Rope Socket"); }

        // Collectibles
        [MenuItem(Base + "Collectibles/Coin", false, Order)] private static void Coin() { Add("DK Coin"); }
        [MenuItem(Base + "Collectibles/Gem", false, Order)] private static void Gem() { Add("DK Gem"); }
        [MenuItem(Base + "Collectibles/Key", false, Order)] private static void Key() { Add("DK Key"); }

        // Puzzle kit: sensors
        [MenuItem(Base + "Puzzle · Sensors/Pressure Plate", false, Order)] private static void Plate() { Add("DK Pressure Plate"); }
        [MenuItem(Base + "Puzzle · Sensors/Lever (Press E)", false, Order)] private static void Lever() { Add("DK Lever"); }
        [MenuItem(Base + "Puzzle · Sensors/Trigger Zone", false, Order)] private static void Zone() { Add("DK Trigger Zone"); }
        [MenuItem(Base + "Puzzle · Sensors/Timer", false, Order)] private static void Timer() { Add("DK Timer"); }

        [MenuItem(Base + "Puzzle · Sensors/Floor Button", false, Order)] private static void FloorButton() { Add("DK Floor Button"); }

        // Puzzle kit: reactors
        [MenuItem(Base + "Puzzle · Reactors/Sliding Door", false, Order)] private static void SlidingDoor() { Add("DK Sliding Door"); }
        [MenuItem(Base + "Puzzle · Reactors/Door (Mover)", false, Order)] private static void Door() { Add("DK Door"); }
        [MenuItem(Base + "Puzzle · Reactors/Bridge (Show-Hide)", false, Order)] private static void Bridge() { Add("DK Bridge"); }
        [MenuItem(Base + "Puzzle · Reactors/Event (When - Do, logic gate)", false, Order)] private static void Event() { Add("DK Event (When - Do)"); }

        // Game
        [MenuItem(Base + "Game/Player", false, Order)] private static void Player() { Add("DK Player"); }
        [MenuItem(Base + "Game/Game Manager + Screens", false, Order)] private static void Game() { Add("DK Game Manager"); }

        // Learning (L5)
        [MenuItem(Base + "Learning/Challenge", false, Order)] private static void Challenge() { Add("DK Challenge"); }
        [MenuItem(Base + "Learning/Answer Platform", false, Order)] private static void Answer() { Add("DK Answer Platform"); }
        [MenuItem(Base + "Learning/Number Block (carry to a slot)", false, Order)] private static void NumberBlock() { Add("DK Number Block (answer)"); }
        [MenuItem(Base + "Learning/Answer Slot", false, Order)] private static void AnswerSlot() { Add("DK Answer Slot"); }
        [MenuItem(Base + "Learning/Learning Tracker", false, Order)] private static void Tracker() { Add("DK Learning Tracker"); }

        [MenuItem("Design Kit/Open Guide (docs)", false, 200)]
        private static void OpenGuide()
        {
            string path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../docs/DESIGN_KIT_GUIDE.md"));
            if (System.IO.File.Exists(path)) EditorUtility.OpenWithDefaultApp(path);
            else EditorUtility.DisplayDialog("Design Kit", "docs/DESIGN_KIT_GUIDE.md not found next to the Assets folder.", "OK");
        }

        [MenuItem("Design Kit/Select Game Feel Data", false, 201)]
        private static void SelectFeel()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Selection.activeObject = k.feel;
            EditorGUIUtility.PingObject(k.feel);
        }

        [MenuItem("Design Kit/Select My Game Concept (One-Page + Mini GDD)", false, 202)]
        private static void SelectConcept()
        {
            // The learner's own concept in Assets/MyGame (created blank on first use). The kit's filled-in one is an example.
            DKGameConcept mine = DKSceneBuilder.EnsureMyGameConcept();
            Selection.activeObject = mine;
            EditorGUIUtility.PingObject(mine);
        }

        [MenuItem("Design Kit/Select Example Game Concept", false, 203)]
        private static void SelectExampleConcept()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Selection.activeObject = k.concept;
            EditorGUIUtility.PingObject(k.concept);
        }
    }
}
