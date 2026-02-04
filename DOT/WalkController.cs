using UnityEngine;
using DG.Tweening;

namespace Blaster.DOT.Weapon
{
    public class WalkController : MonoBehaviour
    {
        [Header("Cấu hình Chân")]
        public Transform legLeft;
        public Transform legRight;

        [Header("Mục tiêu di chuyển")]
        public float moveSpeed = 4f;

        [Header("Thông số bước chân")]
        public float stepSpeed = 0.15f;
        public float jumpPower = 0.3f;
        public float zOffset = -0.5f;
        public Vector3 originalScale = new Vector3(2f, 4f, 2f);

        private Sequence walkSeq;
        private bool isMoving = false;

        void Start()
        {
            legLeft.localScale = Vector3.zero;
            legRight.localScale = Vector3.zero;
        }


        public void StartAction(Vector3 targetPos, System.Action onReached = null)
        {
            // Dọn dẹp tween cũ để tránh bị chồng animation
            transform.DOKill();
            legLeft.DOKill();
            legRight.DOKill();
            walkSeq?.Kill();

            isMoving = true;

            // --- Xoay về hướng đi ---
            Vector3 direction = (targetPos - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.DORotate(new Vector3(0, 0, angle - 90f), 0.2f);
            }

            // Tính thời gian di chuyển dựa trên khoảng cách và tốc độ
            float distance = Vector3.Distance(transform.position, targetPos);
            float duration = distance / moveSpeed;

            // --- HIỆN CHÂN ---
            Sequence appearanceSeq = DOTween.Sequence();
            appearanceSeq.Append(legLeft.DOScale(originalScale, 0.2f).SetEase(Ease.OutBack));
            appearanceSeq.Join(legLeft.DOLocalMoveZ(zOffset, 0.2f));
            appearanceSeq.Join(legRight.DOScale(originalScale, 0.2f).SetEase(Ease.OutBack));
            appearanceSeq.Join(legRight.DOLocalMoveZ(zOffset, 0.2f));

            appearanceSeq.OnComplete(() =>
            {
                PlayWalkEffect();

                // --- DI CHUYỂN ---
                transform.DOMove(targetPos, duration).SetEase(Ease.Linear).OnComplete(() =>
                {
                    isMoving = false;
                    StopAction();
                    transform.DORotate(Vector3.zero, 0.2f);

                    onReached?.Invoke();
                });
            });
        }

        private void PlayWalkEffect()
        {
            walkSeq?.Kill();
            walkSeq = DOTween.Sequence();

            // Chân trái
            Vector3 leftJumpPos = new Vector3(legLeft.localPosition.x, 0, zOffset);
            walkSeq.Append(legLeft.DOLocalJump(leftJumpPos, jumpPower, 1, stepSpeed));
            walkSeq.Join(legRight.DOLocalMoveY(0, stepSpeed));

            // Chân phải
            Vector3 rightJumpPos = new Vector3(legRight.localPosition.x, 0, zOffset);
            walkSeq.Append(legRight.DOLocalJump(rightJumpPos, jumpPower, 1, stepSpeed));
            walkSeq.Join(legLeft.DOLocalMoveY(0, stepSpeed));

            walkSeq.SetLoops(-1);
        }

        public void StopAction()
        {
            walkSeq?.Kill();

            Sequence disappearanceSeq = DOTween.Sequence();
            disappearanceSeq.Append(legLeft.DOLocalMoveZ(0, 0.2f));
            disappearanceSeq.Join(legLeft.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack));
            disappearanceSeq.Join(legRight.DOLocalMoveZ(0, 0.2f));
            disappearanceSeq.Join(legRight.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack));

            disappearanceSeq.OnComplete(() =>
            {
                ResetLegsToDefault();
            });
        }

        private void ResetLegsToDefault()
        {
            legLeft.DOLocalRotate(new Vector3(0, 0, 0), 0.1f);
            legRight.DOLocalRotate(new Vector3(0, 0, 0), 0.1f);
            legLeft.DOLocalMoveY(0, 0.1f);
            legRight.DOLocalMoveY(0, 0.1f);
        }
    }
}
