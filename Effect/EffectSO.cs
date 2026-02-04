using System;
using UnityEngine;

namespace Blaster.Effect
{
    [CreateAssetMenu(fileName = "EffectSO", menuName = "Effect/EffectSO")]
    public class EffectSO : ScriptableObject
    {
        public EffectPrefab[] effects;
    }

    [Serializable]
    public struct EffectPrefab
    {
        public EffectType effectType;
        public GameObject prefab;
        public float lifeTime;
        public bool isUIEffect;      // UI hay World
    }
}
