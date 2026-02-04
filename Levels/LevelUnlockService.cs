using UnityEngine;

namespace Blaster.Level
{
    public class LevelUnlockService
    {
        private LevelUnlockConfigSO config;

        public LevelUnlockService(LevelUnlockConfigSO configSO)
        {
            config = configSO;
        }

        // Lấy sprite item theo level hiện tại
        public Sprite[] GetItemSpriteByLevel(int level)
        {
            var group = GetGroupByLevel(level);
            return group != null ? group.itemSprites : null;
        }


        // Lấy % tiến độ mở khóa theo level hiện tại
        public float GetProgressPercentByLevel(int level)
        {
            var group = GetGroupByLevel(level);
            if (group == null) return 0f;

            int levelIndexInGroup = GetLevelIndexInGroup(level, group);
            if (levelIndexInGroup < 0 || levelIndexInGroup >= group.progressPercents.Count)
                return 0f;

            return group.progressPercents[levelIndexInGroup];
        }

        private LevelGroup GetGroupByLevel(int level)
        {
            int levelCounted = 0;
            foreach (var group in config.levelGroups)
            {
                levelCounted += group.levelsInGroup;
                if (level <= levelCounted)
                    return group;
            }
            return null;
        }

        private int GetLevelIndexInGroup(int level, LevelGroup group)
        {
            int prevLevels = 0;
            foreach (var g in config.levelGroups)
            {
                if (g == group) break;
                prevLevels += g.levelsInGroup;
            }
            return level - prevLevels - 1;
        }
    }

}