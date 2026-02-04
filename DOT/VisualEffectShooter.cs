using DG.Tweening;
using UnityEngine;

namespace Blaster.DOT.Weapon
{
    public static class VisualEffectShooter
    {
        // -----------------------------------------------------------
        //                      MERGE EFFECTS
        // -----------------------------------------------------------

        public static void PlayMergeSequence(
            Transform wLeft,
            Transform wMiddle,
            Transform wRight,
            Vector3 centerPos,
            System.Action onImpact,
            System.Action onComplete)
        {
            wLeft.DOKill();
            wMiddle.DOKill();
            wRight.DOKill();

            float jumpZOffset = -1.7f;
            float jumpDuration = 0.25f;
            float mergeDuration = 0.2f;
            Vector3 mergeAirPos = new Vector3(centerPos.x, centerPos.y, centerPos.z + jumpZOffset);

            Sequence mergeSeq = DOTween.Sequence();

            // Nhảy lên không trung
            mergeSeq.Append(wLeft.DOLocalMoveZ(centerPos.z + jumpZOffset, jumpDuration).SetEase(Ease.OutQuad));
            mergeSeq.Join(wRight.DOLocalMoveZ(centerPos.z + jumpZOffset, jumpDuration).SetEase(Ease.OutQuad));
            mergeSeq.Join(wMiddle.DOLocalMoveZ(centerPos.z + jumpZOffset, jumpDuration).SetEase(Ease.OutQuad));

            // Lao vào tâm điểm
            mergeSeq.Append(wLeft.DOLocalMove(mergeAirPos, mergeDuration).SetEase(Ease.InQuad));
            mergeSeq.Join(wRight.DOLocalMove(mergeAirPos, mergeDuration).SetEase(Ease.InQuad));

            mergeSeq.OnComplete(() =>
            {
                onImpact?.Invoke(); // Gọi callback để cộng đạn, xóa súng phụ

                // Hiệu ứng súng chính rơi xuống sàn
                wMiddle.DOPunchScale(Vector3.one * 0.3f, 0.25f);
                wMiddle.DOLocalMoveZ(centerPos.z, 0.15f).SetEase(Ease.InQuad)
                    .OnComplete(() => onComplete?.Invoke());

                // Súng phụ mất
                wLeft.DOScale(Vector3.zero, 0.1f);
                wRight.DOScale(Vector3.zero, 0.1f);
            });
        }

        // -----------------------------------------------------------
        //                      MOVEMENT & FEEDBACK
        // -----------------------------------------------------------

        // Hiệu ứng súng trượt vào vị trí (Stage hoặc Holder)
        public static void PlaySlideIn(Transform target, Vector3 endPos, float duration = 0.4f, System.Action onComplete = null)
        {
            target.DOKill();
            target.DOLocalMove(endPos, duration)
                  .SetEase(Ease.OutBack)
                  .OnComplete(() => onComplete?.Invoke());
        }

        // Nháy trắng khi gộp và hết đạn
        public static void PlayFlashEffect(Renderer renderer, Color originalColor)
        {
            if (renderer == null) return;
            renderer.material.DOKill();
            renderer.material.DOColor(Color.white, 0.1f).OnComplete(() =>
            {
                renderer.material.DOColor(originalColor, 0.25f);
            });
        }

        // Rung nhẹ khi súng bị kẹt (không thể di chuyển)
        public static void PlayLockedShake(Transform target)
        {
            target.DOKill();
            target.DOShakePosition(0.4f, new Vector3(0.2f, 0, 0), 15, 90);
        }
    }
}