using UnityEngine;

namespace Blaster.Target
{
    public class BlockViews : TargetView
    {
        public void SetColor(Color color)
        {
            _renderer.material.color = color;
        }
    }
}

