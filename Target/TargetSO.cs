using UnityEngine;
using Blaster.Target;

namespace Blaster.Targets
{
    [CreateAssetMenu(fileName = "TargetSO", menuName = "Target/TargetSO")]
    public class TargetSO : ScriptableObject
    {
        public int Health;
        public int Score;
        public TargetView TargetPrefab;
        public TargetType TargetType;
    }
}

