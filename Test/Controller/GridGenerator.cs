// using UnityEngine;

// public static class GridGenerator
// {
//     public static void GenerateLevelPattern(BlockData[,] blocks, int width, int height, float difficulty)
//     {
//         // Độ khó càng cao → cụm càng nhỏ, màu càng rối
//         int minCluster = Mathf.RoundToInt(Mathf.Lerp(4, 2, difficulty));

//         // Xóa sạch grid trước khi fill
//         for (int x = 0; x < width; x++)
//         {
//             for (int y = 0; y < height; y++)
//             {
//                 blocks[x, y] = new BlockData(ColorType.None);
//             }
//         }

//         // Các màu khả dụng
//         ColorType[] colors = { ColorType.Red, ColorType.Blue, ColorType.Green, ColorType.Yellow, ColorType.Purple };

//         int xPos = 0;
//         while (xPos < width)
//         {
//             int yPos = 0;
//             while (yPos < height)
//             {
//                 // Chọn màu ngẫu nhiên
//                 ColorType color = colors[Random.Range(0, colors.Length)];

//                 // Kích thước cụm ngẫu nhiên
//                 int clusterW = Random.Range(minCluster, Mathf.Min(width - xPos + 1, minCluster + 1));
//                 int clusterH = Random.Range(minCluster, Mathf.Min(height - yPos + 1, minCluster + 1));

//                 clusterW = Mathf.Min(clusterW, width - xPos);
//                 clusterH = Mathf.Min(clusterH, height - yPos);

//                 // Tô màu cụm
//                 for (int i = 0; i < clusterW; i++)
//                 {
//                     for (int j = 0; j < clusterH; j++)
//                     {
//                         blocks[xPos + i, yPos + j] = new BlockData(color);
//                     }
//                 }

//                 yPos += clusterH;
//             }
//             xPos += minCluster;
//         }
//     }
// }
