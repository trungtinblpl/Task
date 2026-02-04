// using UnityEditor;
// using UnityEngine;
// using Blaster.Level;
// using Blaster.Targets;

// [InitializeOnLoad]
// public static class LevelScenePainter
// {
//     // Lưu vị trí (X, Y) của ô cuối cùng đã tô
//     private static int lastX = -1;
//     private static int lastY = -1;

//     static LevelScenePainter()
//     {
//         SceneView.duringSceneGui += OnSceneGUI;
//     }

//     static void OnSceneGUI(SceneView scene)
//     {
//         if (LevelEditorWindow.EditingLevel == null) return;
//         if (LevelEditorWindow.SelectedTarget == null) return;

//         Event events = Event.current;
//         if (events.button != 0) return;

//         // Thoát và reset lại nếu không phải MouseDown/MouseDrag/MouseUp
//         if (events.type != EventType.MouseDown && events.type != EventType.MouseDrag)
//         {
//             if (events.type == EventType.MouseUp && lastX != -1)
//             {
//                 // Gọi SetDirty một lần cuối khi nhả chuột
//                 EditorUtility.SetDirty(LevelEditorWindow.EditingLevel);
//                 SceneView.RepaintAll();
//             }
//             lastX = -1;
//             lastY = -1;
//             return;
//         }

//         Ray ray = HandleUtility.GUIPointToWorldRay(events.mousePosition);

//         // Raycast kiểm tra va chạm
//         if (!Physics.Raycast(ray, out RaycastHit hit, 1000f))
//         {
//             // Reset nếu tia không va chạm với gì
//             lastX = -1;
//             lastY = -1;
//             return;
//         }

//         var tile = hit.collider.GetComponent<EditorTileMarker>();
//         if (tile == null)
//         {
//             // Reset nếu va chạm nhưng không phải tile
//             lastX = -1;
//             lastY = -1;
//             return;
//         }

//         bool changesMade = false;

//         // --- Tô Kéo Thả ---
//         if (events.type == EventType.MouseDrag && lastX != -1)
//         {
//             // Chỉ tô nếu vị trí mới khác vị trí cũ
//             if (tile.X != lastX || tile.Y != lastY)
//             {
//                 DrawLine(lastX, lastY, tile.X, tile.Y);
//                 changesMade = true;
//             }
//         }
//         else if (events.type == EventType.MouseDown)
//         {
//             // Tô ô đầu tiên khi nhấn chuột
//             Paint(tile.X, tile.Y);
//             changesMade = true;
//         }

//         // Cập nhật vị trí cuối cùng
//         lastX = tile.X;
//         lastY = tile.Y;

//         // Cập nhật hiển thị 
//         if (changesMade)
//         {
//             // gọi Repaint để thấy thay đổi
//             SceneView.RepaintAll();
//         }

//         events.Use();
//     }

//     // Thuật toán vẽ đường thẳng đơn giản hóa
//     static void DrawLine(int x0, int y0, int x1, int y1)
//     {
//         int dx = Mathf.Abs(x1 - x0);
//         int dy = Mathf.Abs(y1 - y0);
//         int steps = (dx > dy) ? dx : dy;

//         float xIncrement = (x1 - x0) / (float)steps;
//         float yIncrement = (y1 - y0) / (float)steps;

//         float x = x0;
//         float y = y0;

//         for (int i = 0; i <= steps; i++)
//         {
//             // Tô ô
//             Paint(Mathf.RoundToInt(x), Mathf.RoundToInt(y));

//             x += xIncrement;
//             y += yIncrement;
//         }
//     }

//     static void Paint(int x, int y)
//     {
//         var level = LevelEditorWindow.EditingLevel;
//         var selectedTarget = LevelEditorWindow.SelectedTarget;

//         if (level == null || selectedTarget == null) return;

//         int index = level.TargetTypes.FindIndex(t => t.X == x && t.Y == y);
//         if (index < 0) return;

//         // Chỉ cập nhật nếu loại đích khác nhau
//         if (level.TargetTypes[index].TargetType != selectedTarget)
//         {
//             level.TargetTypes[index] = new TargetData
//             {
//                 X = x,
//                 Y = y,
//                 TargetType = selectedTarget
//             };
//         }
//     }
// }