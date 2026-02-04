using UnityEditor;
using UnityEngine;
using Blaster.Level;
using Blaster.Targets;
using System.Collections.Generic;

public class LevelEditorWindow : EditorWindow
{
    public static LevelSO EditingLevel; // Level đang được sửa
    public static TargetType SelectedTarget; // TargetType được chọn để tô

    private static bool isPainting = false; // Trạng thái tô khi kéo chuột

    // Tọa độ ô trước đó
    private static int lastX = -1;
    private static int lastY = -1;

    // Biến lưu trữ vị trí cuộn
    private Vector2 scrollPosition;

    [MenuItem("Tools/Level Editor")]
    static void Open()
    {
        GetWindow<LevelEditorWindow>("Level Grid Editor");
    }

    // Gán TargetType cho ô (x, y) thông qua LevelSO
    void PaintCell(int x, int y)
    {
        if (EditingLevel != null && SelectedTarget != null)
        {
            EditingLevel.SetTarget(x, y, SelectedTarget);
        }
    }

    // Thuật toán Line đơn giản hóa (DDA), vẽ nhiều ô liên tục
    void DrawLine(int x0, int y0, int x1, int y1)
    {
        // Nếu là lần đầu tiên (lastX/Y = -1), chỉ cần tô ô hiện tại.
        if (x0 == -1 || y0 == -1)
        {
            PaintCell(x1, y1);
            return;
        }

        // Thuật toán vẽ đường thẳng (Simple Line Algorithm)
        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int steps = (dx > dy) ? dx : dy;

        float xIncrement = (x1 - x0) / (float)steps;
        float yIncrement = (y1 - y0) / (float)steps;

        float x = x0;
        float y = y0;

        for (int i = 0; i <= steps; i++)
        {
            // Tô màu cho ô
            PaintCell(Mathf.RoundToInt(x), Mathf.RoundToInt(y));

            x += xIncrement;
            y += yIncrement;
        }
    }


    void OnGUI()
    {
        GUILayout.Label("Level Configuration", EditorStyles.boldLabel);

        // ----------------------------------------------------
        // KHU VỰC CẤU HÌNH 
        // ----------------------------------------------------
        EditingLevel = (LevelSO)EditorGUILayout.ObjectField(
            "Editing Level", EditingLevel, typeof(LevelSO), false);

        SelectedTarget = (TargetType)EditorGUILayout.ObjectField(
            "Paint Target", SelectedTarget, typeof(TargetType), false);

        if (EditingLevel == null)
        {
            EditorGUILayout.HelpBox("Select a LevelSO", MessageType.Warning);
            // Reset trạng thái tô khi không có Level
            isPainting = false;
            lastX = -1;
            lastY = -1;
            return;
        }

        GUILayout.Space(10);
        GUILayout.Label($"Grid: {EditingLevel.Columns} x {EditingLevel.Rows}");

        // Lấy sự kiện chuột hiện tại
        Event e = Event.current;
        bool hasChanges = false;

        // Xử lý sự kiện MouseUp để dừng tô vẽ
        if (e.type == EventType.MouseUp)
        {
            if (isPainting)
            {
                EditorUtility.SetDirty(EditingLevel); // Lưu thay đổi cuối cùng
                hasChanges = true;
            }
            isPainting = false;
            lastX = -1;
            lastY = -1;
        }

        // ----------------------------------------------------
        // SCROLL VIEW
        // ----------------------------------------------------

        // Scroll View
        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition,
            GUILayout.ExpandWidth(true),
            GUILayout.ExpandHeight(true)
        );

        // Style cho các nút lưới
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.margin = new RectOffset(1, 1, 1, 1);

        EditorGUILayout.BeginVertical();

        // Lưới vẽ từ trên xuống dưới
        for (int y = EditingLevel.Rows - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < EditingLevel.Columns; x++)
            {
                int dataIndex = EditingLevel.TargetTypes.FindIndex(t => t.X == x && t.Y == y);
                TargetType currentType = null;

                if (dataIndex >= 0)
                {
                    // Lấy TargetType từ TargetData nếu tìm thấy
                    currentType = EditingLevel.TargetTypes[dataIndex].TargetType;
                }

                // Lấy màu hiển thị
                Color c = currentType != null && currentType.Material != null
                    ? currentType.Material.color
                    : Color.white; // Màu trắng cho ô trống

                GUI.backgroundColor = c;

                // Tạo vùng tương tác (không dùng GUILayout.Button)
                Rect cellRect = EditorGUILayout.GetControlRect(false, 30, GUILayout.Width(30));
                GUI.Box(cellRect, "", buttonStyle); // Vẽ nền ô

                // Xử lý sự kiện chuột trên vùng ô
                if (e.isMouse && e.button == 0 && cellRect.Contains(e.mousePosition))
                {
                    if (e.type == EventType.MouseDown)
                    {
                        isPainting = true;
                        DrawLine(lastX, lastY, x, y); // Tô ô đầu tiên
                        lastX = x;
                        lastY = y;
                        hasChanges = true;
                        e.Use();
                    }
                    else if (e.type == EventType.MouseDrag && isPainting)
                    {
                        // Tô khi kéo chuột
                        if (x != lastX || y != lastY)
                        {
                            DrawLine(lastX, lastY, x, y);
                            lastX = x;
                            lastY = y;
                            hasChanges = true;
                        }
                        e.Use();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();

        // Kết thúc Scroll View
        EditorGUILayout.EndScrollView();

        GUI.backgroundColor = Color.white;

        // Nếu có thay đổi trong quá trình tô vẽ, gọi Repaint
        if (hasChanges)
        {
            Repaint();
        }
    }
}