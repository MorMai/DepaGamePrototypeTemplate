using TMPro;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>The floating "+1" text. Spawned by code: DKNumberPop.Spawn(position, "+1", colour).</summary>
    [AddComponentMenu("")]
    public class DKNumberPop : MonoBehaviour
    {
        private TextMeshPro m_Text;
        private float m_Age;
        private float m_Life = 0.9f;

        public static void Spawn(Vector3 position, string text, Color color)
        {
            GameObject go = new GameObject("Pop " + text);
            go.transform.position = position;
            DKNumberPop pop = go.AddComponent<DKNumberPop>();
            pop.m_Text = go.AddComponent<TextMeshPro>();
            pop.m_Text.text = "<b>" + text + "</b>";
            DKGameFeelData feel = DKGameFeelData.Active;
            pop.m_Life = feel.popTextSeconds;
            pop.m_Text.fontSize = feel.popTextSize;
            pop.m_Text.alignment = TextAlignmentOptions.Center;
            pop.m_Text.color = color;
            pop.m_Text.outlineWidth = 0.2f;
            pop.m_Text.outlineColor = new Color32(0, 15, 51, 255);
            pop.m_Text.rectTransform.sizeDelta = new Vector2(4f, 1.5f);
        }

        private void LateUpdate()
        {
            m_Age += Time.deltaTime;
            float k = m_Age / m_Life;
            transform.position += Vector3.up * (Time.deltaTime * 1.5f);
            transform.localScale = Vector3.one * (k < 0.15f ? Mathf.Lerp(0.4f, 1.15f, k / 0.15f) : Mathf.Lerp(1.15f, 1f, k));

            Camera cam = Camera.main;
            if (cam != null)
            {
                transform.rotation = cam.transform.rotation;
            }

            if (m_Text != null)
            {
                Color c = m_Text.color;
                c.a = 1f - Mathf.Clamp01((k - 0.6f) / 0.4f);
                m_Text.color = c;
            }

            if (m_Age >= m_Life)
            {
                Destroy(gameObject);
            }
        }
    }
}
