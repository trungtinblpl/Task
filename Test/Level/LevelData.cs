// using UnityEngine;

// [CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
// public class LevelData : ScriptableObject
// {
//     [Header("Colors & Grid Settings")]
//     public Color[] availableColors;
//     // public int maxFallingBlocks = 10;
//     // public float fallSpeed = 1.0f;

//     [Header("Pattern")]
//     [TextArea(5, 20)]
//     public string patternString;

//     // [Header("User Settings")]
//     // public int totalBullets = 60;
//     // public int userBlocksAllowed = 2;

//     // [Header("Zone")]
//     // public int zone = 1;

//     public int[,] GetColorPattern(int width, int height)
//     {
//         int[,] pattern = new int[width, height];
//         string[] rows = patternString.Trim().Split('\n');
//         int rowCount = Mathf.Min(rows.Length, height);

//         for (int y = 0; y < rowCount; y++)
//         {
//             string row = rows[y].Trim();
//             int arrayY = rowCount - 1 - y;

//             for (int x = 0; x < Mathf.Min(row.Length, width); x++)
//             {
//                 char c = row[x];
//                 pattern[x, arrayY] = char.IsDigit(c) ? c - '0' : 0;
//             }
//         }
//         return pattern;
//     }
// }

using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Colors & Grid Settings")]
    public ColorType[] availableColors;

    [Header("Grid Size")]
    public int width = 10;
    public int height = 12;

    [Header("Pattern (số đại diện cho ColorType)")]
    [TextArea(5, 20)]
    public string patternString;

    public ColorType[,] GetColorPattern(int width, int height)
    {
        ColorType[,] pattern = new ColorType[width, height];
        string[] rows = patternString.Trim().Split('\n');
        int rowCount = Mathf.Min(rows.Length, height);

        for (int y = 0; y < rowCount; y++)
        {
            string row = rows[y].Trim();
            int arrayY = rowCount - 1 - y;

            for (int x = 0; x < Mathf.Min(row.Length, width); x++)
            {
                char c = row[x];
                if (char.IsDigit(c))
                {
                    int colorIndex = c - '0';
                    pattern[x, arrayY] = (ColorType)colorIndex;
                }
                else
                {
                    pattern[x, arrayY] = ColorType.None;
                }
            }
        }

        return pattern;
    }
}
