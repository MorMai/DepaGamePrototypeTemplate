using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A building brick. Carry it with E and put it down on a Build Grid: it snaps into the grid and stacks,
    /// so the player can build stairs or a bridge. Only the top brick of a stack can be taken back.
    /// </summary>
    [DKInfo("L1.2", "Carryable brick. Put it down on a Build Grid and it snaps into place and stacks.")]
    [AddComponentMenu("Design Kit/Gameplay/Brick")]
    public class DKBrick : DKCarryable
    {
        [Tooltip("Each brick gets one of these colours at random (empty = the model's own colour).")]
        public Color[] colors =
        {
            new Color(0.94f, 0.31f, 0.35f), new Color(0.98f, 0.79f, 0.23f), new Color(0.2f, 0.6f, 0.95f), new Color(0.42f, 0.8f, 0.35f), new Color(0.91f, 0.42f, 0.99f)
        };

        private DKBuildGrid m_Grid;

        public DKBuildGrid Grid
        {
            get { return m_Grid; }
        }

        protected override void Awake()
        {
            base.Awake();
            if (prompt == "Press E to pick up") prompt = "Press E to pick up the brick";
            if (colors != null && colors.Length > 0)
            {
                Color c = colors[Random.Range(0, colors.Length)];
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                Renderer[] rs = GetComponentsInChildren<Renderer>();
                for (int i = 0; i < rs.Length; i++) DKUtil.SetTint(rs[i], block, c);
            }
        }

        protected override bool CanFocus()
        {
            if (m_Grid != null && !m_Grid.IsTop(this)) return false;
            return base.CanFocus();
        }

        protected override void OnPickedUp()
        {
            if (m_Grid != null)
            {
                m_Grid.Remove(this);
                m_Grid = null;
            }
        }

        protected override void OnDropped()
        {
            DKBuildGrid grid = DKBuildGrid.At(transform.position);
            if (grid != null && grid.TryPlace(this)) m_Grid = grid;
        }

        public override string Explain()
        {
            return "Press E to carry it. Put it down over a Build Grid to snap it in" + (m_Grid != null ? " (placed in '" + m_Grid.name + "')." : ".");
        }
    }
}
