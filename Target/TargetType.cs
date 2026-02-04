using UnityEngine;

namespace Blaster.Targets
{
    /// <summary>
    /// Quản lý target thường và target đặc biệt
    /// </summary>

    [CreateAssetMenu(fileName = "TargetType", menuName = "Target/TargetType")]
    public class TargetType : ScriptableObject
    {
        public Material Material;
        // public Color Color;
        public bool IsFreeHitTarget = false;
    }
}