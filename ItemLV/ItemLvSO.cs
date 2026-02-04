using UnityEngine;
using System;

namespace Blaster.Items
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "ItemLvSO", menuName = "ScriptableObjects/ItemLvSO")]
    public class ItemLvSO : ScriptableObject
    {
        public ItemSpites[] item_Spites;
    }

    [Serializable]
    public struct ItemSpites
    {
        public ItemLvType itemLvType;
        public Sprite sprite;
        public int unlockAtLevel;
    }
}
