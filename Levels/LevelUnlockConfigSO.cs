using UnityEngine;
using System;
using System.Collections.Generic;

namespace Blaster.Level
{
    [CreateAssetMenu(fileName = "LevelUnlockConfigSO", menuName = "ScriptableObjects/LevelUnlockConfigSO")]
    public class LevelUnlockConfigSO : ScriptableObject
    {
        public List<LevelGroup> levelGroups;
    }

    [Serializable]
    public class LevelGroup
    {
        public string groupName;        // Tên nhóm (ví dụ "Group 1: Levels 1-4")
        public int levelsInGroup;       // Số level trong nhóm, ví dụ 4, 3, 8,...
        public Sprite[] itemSprites;       // Sprite đại diện item trong nhóm này
        public List<float> progressPercents;  // % tiến độ từng level trong nhóm (vd: 0.25f, 0.5f, 0.75f...)
    }
}