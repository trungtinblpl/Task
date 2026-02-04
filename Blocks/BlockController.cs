using UnityEngine;

namespace Blaster.Target
{
    public class BlockController
    {
        private BlockView blockView;
        private float health;

        public BlockController(BlockView blockView)
        {
            this.blockView = blockView;
            health = 1;
        }

        public void TakeDamage(float dame)
        {
            health -= dame;
            if (health <= 0)
            {
                DestroyBlock();
            }
        }

        private void DestroyBlock()
        {
            Object.Destroy(blockView.gameObject);
        }
    }
}

