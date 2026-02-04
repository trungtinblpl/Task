using UnityEngine;
using DG.Tweening;

namespace Blaster.DOT
{
    public class TextureScroll : MonoBehaviour
    {
        [Header("Cấu hình cuộn")]
        public float scrollSpeedX = 0.1f;
        public float scrollSpeedY = 0.1f;

        [Header("Cấu hình hiệu ứng Thở")]
        public float scaleMultiplier = 1.05f;
        public float duration = 0.8f;

        private Renderer rend;
        private Material mat;
        private Vector3 originalScale;

        void Start()
        {
            rend = GetComponent<Renderer>();
            // Sử dụng .material sẽ tạo ra một bản sao instance riêng cho object này,
            // giúp các block khác nhau không bị cuộn giống hệt nhau.
            mat = rend.material;

            originalScale = transform.localScale;

            // Hiệu ứng Thở (Pulse)
            transform.DOScale(originalScale * scaleMultiplier, duration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }

        void Update()
        {
            // Tính toán offset dựa trên thời gian
            float offsetX = Time.time * scrollSpeedX;
            float offsetY = Time.time * scrollSpeedY;

            // Cập nhật offset vào Material
            mat.mainTextureOffset = new Vector2(offsetX, offsetY);
        }

        // Dọn dẹp material khi object bị xóa để tránh leak bộ nhớ
        private void OnDestroy()
        {
            if (mat != null) Destroy(mat);
        }
    }
}
