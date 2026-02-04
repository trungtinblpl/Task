using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public LevelData[] levels;

    public GridModel LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
        {
            Debug.LogError($"❌ Level {index} không tồn tại!");
            return null;
        }

        LevelData level = levels[index];
        GridModel grid = new GridModel(10, 12); // có thể điều chỉnh width/height động
        grid.GenerateFromLevel(level);

        return grid;
    }
}
