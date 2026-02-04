using UnityEngine;

namespace Blaster.Interface
{
    public interface Bullet_Interface
    {
        public void UpdateBulletMotion();
        public void OnBulletEnteredTrigger(GameObject gameObject);
    }
}

