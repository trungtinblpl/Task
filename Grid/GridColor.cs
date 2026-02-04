using UnityEngine;
using System.Collections.Generic;

namespace Blaster.Grid
{
    public class GridColor
    {
        private List<MeshRenderer> _platformRenderers = new List<MeshRenderer>();
        private List<SpriteRenderer> _spriteRenderers = new List<SpriteRenderer>();

        // Cập nhật Constructor để nhận cả MeshRenderer và SpriteRenderer (nếu cần)
        public GridColor(List<MeshRenderer> meshRenderers, List<SpriteRenderer> spriteRenderers = null)
        {
            _platformRenderers = meshRenderers;
            _spriteRenderers = spriteRenderers ?? new List<SpriteRenderer>();
        }

        public void ChangeMaterialGridPlatform(Material newMaterial)
        {
            if (_platformRenderers != null && newMaterial != null)
            {
                foreach (var renderer in _platformRenderers)
                {
                    if (renderer != null) renderer.material = newMaterial;
                }
            }
        }

        // Hàm mới để đổi màu cho Sprite
        public void ChangeColorSprite(Color newColor)
        {
            if (_spriteRenderers != null)
            {
                foreach (var sprite in _spriteRenderers)
                {
                    if (sprite != null)
                    {
                        sprite.color = newColor;
                    }
                }
            }
        }


        public void ChangeColorsFromList(List<Color> targetColors)
        {
            if (_spriteRenderers == null || targetColors == null) return;

            for (int i = 0; i < _spriteRenderers.Count; i++)
            {
                if (_spriteRenderers[i] == null) continue;

                // Nếu trong List màu có màu cho vị trí i này thì đổi, không thì giữ nguyên hoặc về trắng
                if (i < targetColors.Count)
                {
                    _spriteRenderers[i].color = targetColors[i];
                    // Nếu muốn mượt: _spriteRenderers[i].DOColor(targetColors[i], 0.5f);
                }
            }
        }
    }
}