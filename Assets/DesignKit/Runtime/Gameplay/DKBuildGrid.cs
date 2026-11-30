using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// An area where bricks snap into a grid and stack up. Counts the bricks in a Variable and runs
    /// 'When complete' once enough are placed. Size and target are placement content, set per grid.
    /// The yellow box in the Scene view shows the area; the grid starts at this object's corner.
    /// </summary>
    [DKInfo("L3.3", "Build area: dropped bricks snap to cells and stack. Writes the brick count to a Variable; runs 'When complete' at the target.")]
    [AddComponentMenu("Design Kit/Gameplay/Build Grid")]
    public class DKBuildGrid : DKBehaviour
    {
        [Tooltip("Cells along X (right) and Z (forward).")]
        public Vector2Int cells = new Vector2Int(3, 2);
        [Tooltip("Cell width in metres (match the brick size).")]
        [Min(0.2f)] public float cellSize = 1f;
        [Tooltip("Height of one brick in metres.")]
        [Min(0.1f)] public float brickHeight = 0.7f;
        [Tooltip("Most bricks in one stack.")]
        [Min(1)] public int maxStack = 4;
        [Tooltip("Optional wiring: the number of bricks placed is written here.")]
        public DKVariable counter;
        [Tooltip("Bricks needed for 'When complete'. 0 = never.")]
        [Min(0)] public int target = 6;
        [Tooltip("Played when a brick snaps in.")]
        public DKFeedbackData placeFeedback;

        [Header("When complete…")]
        public DKActionList onComplete = new DKActionList();

        private static readonly List<DKBuildGrid> s_All = new List<DKBuildGrid>();
        private readonly Dictionary<Vector2Int, List<DKBrick>> m_Stacks = new Dictionary<Vector2Int, List<DKBrick>>();
        private int m_Count;
        private bool m_Completed;
        private readonly Dictionary<Vector2Int, Renderer> m_Markers = new Dictionary<Vector2Int, Renderer>();
        private Renderer m_Lit;
        private MaterialPropertyBlock m_Block;

        private void Awake()
        {
            m_Block = new MaterialPropertyBlock();
            // Cell markers made by the prefab are named "Cell marker x,z".
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform t = transform.GetChild(i);
                if (!t.name.StartsWith("Cell marker ")) continue;
                string[] xz = t.name.Substring("Cell marker ".Length).Split(',');
                int x, z;
                if (xz.Length == 2 && int.TryParse(xz[0], out x) && int.TryParse(xz[1], out z))
                {
                    Renderer r = t.GetComponent<Renderer>();
                    if (r != null) m_Markers[new Vector2Int(x, z)] = r;
                }
            }
        }

        /// <summary>While the player carries a brick over this grid, the cell it will snap to lights up.</summary>
        private void Update()
        {
            Renderer target = null;
            DKBrick held = DKCarryable.Held as DKBrick;
            if (held != null && At(held.transform.position) == this)
            {
                m_Markers.TryGetValue(CellOf(held.transform.position), out target);
            }

            if (target == m_Lit) return;
            if (m_Lit != null)
            {
                m_Lit.GetPropertyBlock(m_Block);
                m_Block.Clear();
                m_Lit.SetPropertyBlock(m_Block);
            }

            m_Lit = target;
            if (m_Lit != null) DKUtil.SetTint(m_Lit, m_Block, DKGameFeelData.Active.platePressedColor);
        }

        public int Count
        {
            get { return m_Count; }
        }

        private void OnEnable()
        {
            s_All.Add(this);
        }

        private void OnDisable()
        {
            s_All.Remove(this);
        }

        /// <summary>The grid whose area (with some height) contains this point.</summary>
        public static DKBuildGrid At(Vector3 world)
        {
            for (int i = 0; i < s_All.Count; i++)
            {
                DKBuildGrid g = s_All[i];
                if (g == null) continue;
                Vector3 local = g.transform.InverseTransformPoint(world);
                // A little margin so 'just next to it' still counts.
                float m = g.cellSize * 0.9f;
                if (local.x >= -m && local.z >= -m && local.x <= g.cells.x * g.cellSize + m && local.z <= g.cells.y * g.cellSize + m &&
                    local.y > -1f && local.y < g.maxStack * g.brickHeight + 2.5f)
                {
                    return g;
                }
            }

            return null;
        }

        private Vector2Int CellOf(Vector3 world)
        {
            Vector3 local = transform.InverseTransformPoint(world);
            int x = Mathf.Clamp(Mathf.FloorToInt(local.x / cellSize), 0, cells.x - 1);
            int z = Mathf.Clamp(Mathf.FloorToInt(local.z / cellSize), 0, cells.y - 1);
            return new Vector2Int(x, z);
        }

        public bool TryPlace(DKBrick brick)
        {
            Vector2Int cell = CellOf(brick.transform.position);
            List<DKBrick> stack;
            if (!m_Stacks.TryGetValue(cell, out stack))
            {
                stack = new List<DKBrick>();
                m_Stacks[cell] = stack;
            }

            if (stack.Count >= maxStack)
            {
                DKScreens.ShowMessage("That stack is full. Try another spot.");
                return false;
            }

            Vector3 local = new Vector3((cell.x + 0.5f) * cellSize, stack.Count * brickHeight, (cell.y + 0.5f) * cellSize);
            brick.transform.position = transform.TransformPoint(local);
            brick.transform.rotation = transform.rotation;
            Rigidbody rb = brick.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;
            stack.Add(brick);
            m_Count++;
            if (counter != null) counter.Set(m_Count);
            if (placeFeedback != null) placeFeedback.Play(brick.transform.position, brick.transform, null);
            if (!m_Completed && target > 0 && m_Count >= target)
            {
                m_Completed = true;
                onComplete.Run(gameObject);
            }

            return true;
        }

        public bool IsTop(DKBrick brick)
        {
            foreach (KeyValuePair<Vector2Int, List<DKBrick>> pair in m_Stacks)
            {
                List<DKBrick> s = pair.Value;
                if (s.Count > 0 && s[s.Count - 1] == brick) return true;
            }

            return false;
        }

        public void Remove(DKBrick brick)
        {
            foreach (KeyValuePair<Vector2Int, List<DKBrick>> pair in m_Stacks)
            {
                if (pair.Value.Remove(brick))
                {
                    m_Count--;
                    if (counter != null) counter.Set(m_Count);
                    Rigidbody rb = brick.GetComponent<Rigidbody>();
                    if (rb != null) rb.isKinematic = false;
                    return;
                }
            }
        }

        public override string Explain()
        {
            return cells.x + " × " + cells.y + " cells of " + cellSize + " m, stacks up to " + maxStack + ". " +
                   (counter != null ? "Writes the count to '" + counter.name + "'. " : "") +
                   (target > 0 ? "At " + target + " bricks: " + onComplete.Describe() + "." : "");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            if (counter != null) writes.Add(counter);
            onComplete.CollectWrites(writes);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Yellow;
            Gizmos.matrix = transform.localToWorldMatrix;
            for (int x = 0; x < cells.x; x++)
            {
                for (int z = 0; z < cells.y; z++)
                {
                    Gizmos.DrawWireCube(new Vector3((x + 0.5f) * cellSize, 0.02f, (z + 0.5f) * cellSize), new Vector3(cellSize * 0.95f, 0.02f, cellSize * 0.95f));
                }
            }
        }
    }
}
