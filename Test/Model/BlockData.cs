[System.Serializable]
public class BlockData
{
    public ColorType color;
    public bool IsEmpty => color == ColorType.None;

    public BlockData(ColorType color)
    {
        this.color = color;
    }
}
