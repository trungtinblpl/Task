using UnityEngine;

public class ModelTester : MonoBehaviour
{
    public LevelData testLevel;

    void Start()
    {
        if (testLevel == null)
        {
            Debug.LogError("⚠️ Chưa gán LevelData cho ModelTester!");
            return;
        }

        GridModel grid = new GridModel(10, 12);
        grid.GenerateFromLevel(testLevel);
        PrintGrid(grid);
    }

    void PrintGrid(GridModel grid)
    {
        string result = "";
        for (int y = grid.height - 1; y >= 0; y--)
        {
            for (int x = 0; x < grid.width; x++)
            {
                result += (int)grid.blocks[x, y].color + " ";
            }
            result += "\n";
        }
        Debug.Log(result);
    }
}
