// using System.Collections.Generic;
// using UnityEngine;

// public class GridView : MonoBehaviour
// {
//     public GameObject blockPrefab;
//     public float spacing = 1.1f;
//     private Dictionary<Vector2Int, BlockView> blocks = new();

//     public void Render(GridModel model)
//     {
//         ClearOldBlocks();

//         for (int x = 0; x < model.width; x++)
//         {
//             for (int y = 0; y < model.height; y++)
//             {
//                 var data = model.blocks[x, y];
//                 if (!data.IsEmpty)
//                 {
//                     Vector3 pos = new Vector3(x * spacing, y * spacing, 0f);
//                     var go = Instantiate(blockPrefab, pos, Quaternion.identity, transform);
//                     var view = go.GetComponent<BlockView>();
//                     view.Init(data.color);
//                     blocks[new Vector2Int(x, y)] = view;
//                 }
//             }
//         }
//     }

//     private void ClearOldBlocks()
//     {
//         foreach (Transform child in transform)
//         {
//             Destroy(child.gameObject);
//         }
//         blocks.Clear();
//     }
// }

using UnityEngine;

public class GridView : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform container;

    public void Render(GridModel model)
    {
        if (model == null || blockPrefab == null || container == null)
        {
            Debug.LogError("⚠️ GridView thiếu dữ liệu render!");
            return;
        }

        for (int x = 0; x < model.width; x++)
        {
            for (int y = 0; y < model.height; y++)
            {
                var block = model.blocks[x, y];
                if (block == null) continue;

                var obj = Instantiate(blockPrefab, container);
                obj.transform.localPosition = new Vector3(x, y, 0);
            }
        }
    }
}
