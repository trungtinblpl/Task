using UnityEngine;
using DG.Tweening;
using Blaster.DOT;

namespace Blaster.Target
{
    public class TargetView : MonoBehaviour
    {
        [SerializeField] protected Renderer _renderer;
        // [SerializeField] private Animator animator;
        [SerializeField] private ParticleSystem _sleepEffect;

        private Vector3 _originalScale;
        private float _currentScaleMultiplier = 1f;

        public TargetController Controller;

        void Awake()
        {
            _originalScale = transform.localScale;
        }

        public void TakeDamage(float dameToTake)
        {
            Controller?.TakeDamage(dameToTake);
        }

        public void StopSleepEffect()
        {
            if (_sleepEffect != null && _sleepEffect.isPlaying)
            {
                _sleepEffect.Stop();
                _sleepEffect.Clear();
            }
        }

        public void PuffUp()
        {
            // Mỗi viên đạn làm heo to thêm 5% (có thể chỉnh số này)
            _currentScaleMultiplier += 0.015f;

            transform.DOKill();
            transform.DOScale(_originalScale * _currentScaleMultiplier, 0.1f)
                .SetEase(Ease.OutBack);
        }

        public virtual void SetMaterial(Material material)
        {
            // Lấy tất cả renderer ở các con
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
            {
                if (r is ParticleSystemRenderer)
                    continue;

                r.material = material;
            }
        }

        public void PlayDestroyEffect(bool isPig, System.Action onComplete = null)
        {
            StopSleepEffect();
            transform.DOKill();

            if (isPig)
            {
                // Pig nổ: Phình to thêm tí nữa rồi biến mất
                VisualEffectHelper.PlayPigVanish(transform, _originalScale, _currentScaleMultiplier, onComplete);
            }
            else
            {
                VisualEffectHelper.PlaySquashAndVanish(transform, _originalScale, onComplete);
            }
        }
    }
}

