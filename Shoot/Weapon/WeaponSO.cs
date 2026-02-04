using UnityEngine;
using Blaster.Targets;

namespace Blaster.Weapon
{
    /// <summary>
    /// Quản lý các loại súng
    /// </summary>

    [CreateAssetMenu(fileName = "WeaponSO", menuName = "Weapon/WeaponSO")]
    public class WeaponSO : ScriptableObject
    {
        public WeaponView WeaponView;
        public float FireCD;
        public int BulletCount;
        public TargetType TargetType;

        public bool IsTargetTypeMatch(TargetType targetType)
        {
            return TargetType == targetType;
        }
    }
}

