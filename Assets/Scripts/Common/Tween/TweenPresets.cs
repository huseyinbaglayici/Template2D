using DG.Tweening;
using UnityEngine;

namespace Project.Common.Tween
{
    /// <summary>
    /// Shared UI motion so every popup and button animates the same way. All presets ignore
    /// Time.timeScale, so they keep working while the game is paused, and replace any tween
    /// already running on the same target.
    /// </summary>
    public static class TweenPresets
    {
        private const float PopDuration = 0.25f;
        private const float FadeDuration = 0.2f;

        public static Tweener PopIn(Transform target)
        {
            target.DOKill();
            target.localScale = Vector3.one * 0.8f;
            return target.DOScale(1f, PopDuration).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public static Tweener PopOut(Transform target)
        {
            target.DOKill();
            return target.DOScale(0.8f, PopDuration * 0.7f).SetEase(Ease.InBack).SetUpdate(true);
        }

        public static Tweener FadeIn(CanvasGroup group)
        {
            group.alpha = 0f;
            return Fade(group, 1f).SetEase(Ease.OutQuad);
        }

        public static Tweener FadeOut(CanvasGroup group) => Fade(group, 0f).SetEase(Ease.InQuad);

        public static Tweener Press(Transform target)
        {
            target.DOKill();
            return target.DOScale(0.92f, 0.08f).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        public static Tweener Release(Transform target)
        {
            target.DOKill();
            return target.DOScale(1f, 0.15f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public static Tweener Punch(Transform target, float strength = 0.15f)
        {
            target.DOKill(complete: true);
            return target.DOPunchScale(Vector3.one * strength, 0.3f).SetUpdate(true);
        }

        /// <summary>Waits until the tween completes or is killed.</summary>
        public static async Awaitable AwaitCompletion(this DG.Tweening.Tween tween)
        {
            while (tween.IsActive() && !tween.IsComplete()) await Awaitable.NextFrameAsync();
        }

        // CanvasGroup.DOFade lives in DOTween's optional UI module; the core API keeps this assembly module-free.
        private static Tweener Fade(CanvasGroup group, float alpha)
        {
            group.DOKill();
            return DOTween.To(() => group.alpha, a => group.alpha = a, alpha, FadeDuration)
                .SetTarget(group)
                .SetUpdate(true);
        }
    }
}
