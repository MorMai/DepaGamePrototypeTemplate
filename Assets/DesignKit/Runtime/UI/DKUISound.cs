using UnityEngine;
using UnityEngine.EventSystems;

namespace DepaGame.DesignKit
{
    /// <summary>Plays the UI Skin's click and hover sounds on a button (mouse, keyboard and gamepad).</summary>
    [DKInfo("L2.3", "Button sounds: click and hover from the UI Skin. Every action gets a sound, menus too.")]
    [AddComponentMenu("Design Kit/UI/UI Sound")]
    public class DKUISound : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IPointerClickHandler, ISubmitHandler
    {
        public void OnPointerEnter(PointerEventData eventData)
        {
            Play(false);
        }

        public void OnSelect(BaseEventData eventData)
        {
            Play(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Play(true);
        }

        public void OnSubmit(BaseEventData eventData)
        {
            Play(true);
        }

        private static void Play(bool click)
        {
            DKUISkin skin = DKUISkin.Active;
            if (skin == null) return;
            AudioClip clip = click ? skin.buttonClick : skin.buttonHover;
            if (clip != null) DKRuntime.PlaySound(clip, click ? 0.8f : 0.4f, 0.98f, 1.02f);
        }
    }
}
