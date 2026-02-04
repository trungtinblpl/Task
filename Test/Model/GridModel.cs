using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GridModel
{
    public int width;
    public int height;
    public BlockData[,] blocks;

    public GridModel(int width, int height)
    {
        this.width = width;
        this.height = height;
        blocks = new BlockData[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                blocks[x, y] = new BlockData(ColorType.None);
            }
        }
    }


    public void GenerateFromLevel(LevelData level)
    {
        if (level == null)
        {
            Debug.LogError("⚠️ LevelData null trong GenerateFromLevel!");
            return;
        }

        ColorType[,] pattern = level.GetColorPattern(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                ColorType color = pattern[x, y];
                blocks[x, y] = new BlockData(color);
            }
        }


        Debug.Log($"✅ GridModel sinh thành công từ LevelData: {level.name}");
    }



    // 🔹 Lấy block tại vị trí
    public BlockData GetBlock(int x, int y)
    {
        if (IsValid(x, y))
            return blocks[x, y];
        return null;
    }

    // 🔹 Set block tại vị trí
    public void SetBlock(int x, int y, ColorType color)
    {
        if (IsValid(x, y))
            blocks[x, y].color = color;
    }

    // 🔹 Kiểm tra hợp lệ trong grid
    private bool IsValid(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    // 🔹 Tìm cụm màu liên thông (Flood Fill)
    public List<Vector2Int> FindCluster(int startX, int startY)
    {
        List<Vector2Int> cluster = new();
        var startBlock = GetBlock(startX, startY);
        if (startBlock == null || startBlock.IsEmpty) return cluster;

        ColorType targetColor = startBlock.color;
        Queue<Vector2Int> queue = new();
        HashSet<Vector2Int> visited = new();

        queue.Enqueue(new Vector2Int(startX, startY));
        visited.Add(new Vector2Int(startX, startY));

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();
            cluster.Add(cur);

            foreach (var dir in dirs)
            {
                Vector2Int next = cur + dir;
                if (!IsValid(next.x, next.y)) continue;
                if (visited.Contains(next)) continue;

                var block = GetBlock(next.x, next.y);
                if (block != null && block.color == targetColor)
                {
                    queue.Enqueue(next);
                    visited.Add(next);
                }
            }
        }

        return cluster;
    }

    // 🔹 Xóa cụm màu
    public void RemoveCluster(List<Vector2Int> cluster)
    {
        foreach (var pos in cluster)
        {
            blocks[pos.x, pos.y].color = ColorType.None;
        }

        ApplyGravity();
    }

    // 🔹 Cho block rơi xuống
    public void ApplyGravity()
    {
        for (int x = 0; x < width; x++)
        {
            int writeY = 0;
            for (int y = 0; y < height; y++)
            {
                var block = blocks[x, y];
                if (!block.IsEmpty)
                {
                    if (y != writeY)
                    {
                        blocks[x, writeY].color = block.color;
                        blocks[x, y].color = ColorType.None;
                    }
                    writeY++;
                }
            }
        }
    }
}
