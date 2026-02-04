using UnityEngine;

namespace Blaster.Grid
{
    public interface IGridObject
    {
        Transform GetTransform();
        // bool IsReadyToRemove();
    }

    public interface IGridController<T> where T : IGridObject
    {
        int GetItemCount();
        T RemoveItem();
        // T PeekItem();
        void AddItem(T item);
        void SetPosition(Vector2 position);
    }
}