using UnityEngine;

public class BlockView : MonoBehaviour
{
    public Renderer rend;
    private ColorType colorType;

    public void Init(ColorType color)
{
    colorType = color;
    if (rend == null)
        rend = GetComponent<Renderer>();

    if (rend == null)
        Debug.LogError($"Renderer component missing on {gameObject.name}");

    UpdateColor();
}


    public void UpdateColor()
    {
        if (rend == null) return;

        switch (colorType)
        {
            case ColorType.Red: rend.material.color = Color.red; break;
            case ColorType.Blue: rend.material.color = Color.blue; break;
            case ColorType.Green: rend.material.color = Color.green; break;
            case ColorType.Yellow: rend.material.color = Color.yellow; break;
            case ColorType.Purple: rend.material.color = new Color(0.5f, 0f, 0.5f); break;
            default: rend.material.color = Color.gray; break;
        }
    }

    public void SetColor(ColorType newColor)
    {
        colorType = newColor;
        UpdateColor();
    }
}
