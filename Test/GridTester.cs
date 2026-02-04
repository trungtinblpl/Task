using UnityEngine;

public class GridTester : MonoBehaviour
{
    public GridView gridView;
    public LevelManager levelManager;
    public int levelIndex = 0;

    private GridModel model;

    void Start()
    {
        model = levelManager.LoadLevel(levelIndex);
        if (model != null)
        {
            gridView.Render(model);
        }
    }
}

