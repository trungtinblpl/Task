using UnityEngine;
using Blaster.Effect;

namespace Blaster.Bullet
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "BulletSO", menuName = "ScriptableObjects/BulletSO")]
    public class BulletSO : ScriptableObject
    {
        public float Damage;
        public float Speed;
        public BulletView BulletView;
        public EffectType BulletEffect;
    }
}

