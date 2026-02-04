using DG.Tweening;
using UnityEngine;

namespace Blaster.DOT
{
    /// <summary>
    /// Helper chứa các hiệu ứng DOTween dùng chung cho:
    /// - Target (Normal / Pig)
    /// - Grid shift
    /// - UI Win / Fail
    /// </summary>

    public static class VisualEffectHelper
    {
        // -----------------------------------------------------------
        //                      NORMAL Target
        // -----------------------------------------------------------
        public static void PlayJellyImpact(Transform target, Vector3 originalScale)
        {
            target.DOKill();
            target.localScale = originalScale;
            // Nén trục Y, phình trục XZ rồi rung động
            target.DOPunchScale(new Vector3(0.1f, -0.2f, 0.2f), 0.3f, 10, 0.5f);
        }

        // Hiệu ứng rơi có độ nảy
        public static void PlayBounceFall(Transform target, Vector3 endPos, float duration = 0.4f)
        {
            target.DOLocalMove(endPos, duration).SetEase(Ease.OutBounce);
        }

        // Hiệu ứng nén rồi biến mất khi Target chết
        public static void PlaySquashAndVanish(Transform target, Vector3 originalScale, System.Action onComplete)
        {
            target.DOKill();
            target.localScale = originalScale;

            Sequence seq = DOTween.Sequence();

            // Giật mạnh
            seq.Append(target.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), 0.25f, 12, 1f));

            // Khoảng nghỉ nhỏ
            seq.AppendInterval(0.1f);

            // Thu nhỏ và biến mất
            seq.Append(target.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack));

            // Callback này sẽ báo cho GridService dịch chuyển
            seq.OnComplete(() => onComplete?.Invoke());
        }

        public static void PlayShrinkAndVanish(Transform target, float duration, System.Action onComplete)
        {
            // Dừng các tween cũ để tránh xung đột
            target.DOKill();

            // Thu nhỏ đều cả 3 trục (X, Y, Z) về 0
            target.DOScale(Vector3.zero, duration)
                .SetEase(Ease.InBack) // Hiệu ứng phình nhẹ rồi mới thu nhỏ
                .OnComplete(() => onComplete?.Invoke()); // Gọi hành động xóa Object sau khi xong
        }
        //--------

        // -----------------------------------------------------------
        //                      PIG Target
        // -----------------------------------------------------------
        // Hiệu ứng núng nính khi trúng đạn (Target Pig)
        public static void PlayPigPuff(Transform target, Vector3 originalScale, float currentMultiplier)
        {
            target.DOKill();
            // Nảy nhẹ ra phía sau một chút (OutBack) để tạo cảm giác núng nính
            target.DOScale(originalScale * currentMultiplier, 0.1f).SetEase(Ease.OutBack);
        }

        public static void PlayPigVanish(Transform target, Vector3 originalScale, float currentMultiplier, System.Action onComplete)
        {
            target.DOKill();
            Sequence seq = DOTween.Sequence();

            // Phình to thêm 0.3 so với kích thước hiện tại
            seq.Append(target.DOScale(originalScale * (currentMultiplier + 0.3f), 0.1f));
            // Thu nhỏ
            seq.Append(target.DOScale(Vector3.zero, 0.05f).SetEase(Ease.InQuad));

            seq.OnComplete(() => onComplete?.Invoke());
        }

        // -----------------------------------------------------------
        //     DOTWEEN GRID SHIFT
        // -----------------------------------------------------------
        public static void PlayGridShift(Transform target, Vector3 endPos)
        {
            target.DOKill(); // Tránh chồng chéo Tween khi bắn nhanh

            // Sử dụng OutBounce để tạo độ nảy "đẩy ra" khi chạm đất
            target.DOLocalMove(endPos, 0.4f)
                .SetEase(Ease.OutBounce);
        }

        // -----------------------------------------------------------
        //                      UI EFFECTS
        // -----------------------------------------------------------

        //----------WIN----------//
        // Hiệu ứng hiện bảng thông báo (Pop-up) nảy nhẹ
        public static Tween SlideUp(Transform target, Vector3 endPos, float startYOffset, float duration = 1f)
        {
            target.DOKill();
            target.localPosition = new Vector3(endPos.x, startYOffset, endPos.z);
            return target.DOLocalMove(endPos, duration).SetEase(Ease.OutCubic);
        }

        // Hiệu ứng hiện nút bấm
        public static Tween PlayUIBounceIn(Transform target, float duration = 0.5f)
        {
            target.DOKill();
            target.localScale = Vector3.zero;
            return target.DOScale(Vector3.one, duration).SetEase(Ease.OutElastic);
        }

        // Chạy số phần trăm
        public static void AnimateTextCounter(TMPro.TMP_Text text, float startPercent, float targetPercent, float duration = 1.2f, System.Action onComplete = null)
        {
            if (text == null) return;
            text.DOKill();
            float displayValue = startPercent;
            DOTween.To(() => displayValue, x =>
            {
                displayValue = x;
                if (text != null) text.text = x.ToString("0") + "%";
            }, targetPercent, duration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => onComplete?.Invoke()); // Thêm callback này
        }

        public static void PlayScaleDown(Transform target, float duration = 0.3f, System.Action onComplete = null)
        {
            if (target == null) return;
            target.DOKill();
            target.DOScale(Vector3.zero, duration)
                  .SetEase(Ease.InBack)
                  .OnComplete(() =>
                  {
                      target.gameObject.SetActive(false);
                      onComplete?.Invoke();
                  });
        }

        public static void PlaySuccessBling(Transform target)
        {
            if (target == null) return;
            target.DOKill();
            // Phình to nhẹ (OutBack)
            target.DOScale(Vector3.one * 1.25f, 0.5f).SetEase(Ease.OutBack);
        }
        //----------WIN----------//

        //----------Fail----------//
        // Hiệu ứng xuất hiện bảng thông báo
        public static void PlayPanelFadeIn(Transform target, float duration = 0.5f)
        {
            target.DOKill();
            target.localScale = Vector3.zero;
            target.DOScale(Vector3.one, duration).SetEase(Ease.OutBack);
        }

        // Hiệu ứng cho nút Restart
        public static void PlayPulse(Transform target, float scaleAmount = 1.1f, float duration = 0.6f)
        {
            target.DOKill();
            target.DOScale(Vector3.one * scaleAmount, duration)
                  .SetLoops(-1, LoopType.Yoyo)
                  .SetEase(Ease.Linear);
        }

        // Hiệu ứng chữ "LEVEL"
        public static void PlayTextHighlight(Transform target)
        {
            target.DOKill();
            target.localScale = Vector3.one;
            target.DOPunchScale(Vector3.one * 0.2f, 0.4f, 10, 1f);
        }
        //----------Fail----------//

    }
}
