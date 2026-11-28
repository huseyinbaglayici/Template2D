using Project.Common.Tween;
using Project.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.UI
{
    /// <summary>Press scale and click sound for any UI button. Add next to a Button.</summary>
    public sealed class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private string _clickSfx = "ui_click";

        public void OnPointerDown(PointerEventData eventData) => TweenPresets.Press(transform);

        public void OnPointerUp(PointerEventData eventData) => TweenPresets.Release(transform);

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Core.Services.Services.TryGet<AudioService>(out var audio)) audio.PlaySfx(_clickSfx);
        }

        private void OnDisable() => transform.localScale = Vector3.one;
    }
}
