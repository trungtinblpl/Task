using System;
using System.Collections.Generic;

namespace Blaster.Utilities
{
    /// <summary>
    /// Object Pool generic với các chức năng cơ bản,
    /// có thể được kế thừa để triển khai object pool cho bất kỳ loại object nào.
    /// </summary>
    /// <typeparam name="T">
    /// Kiểu dữ liệu của object được quản lý trong pool
    /// </typeparam>
    public class GenericObjectPool<T> where T : class
    {
        // Danh sách các object trong pool  (both active and inactive)
        public List<PooledItem<T>> pooledItems = new List<PooledItem<T>>();

        /// <summary>
        /// Lấy một object từ pool để sử dụng.
        /// Nếu có object chưa dùng thì lấy lại, nếu không thì tạo mới.
        /// </summary>
        protected T GetItem()
        {
            PooledItem<T> item = pooledItems.Find(i => !i.isUsed);
            if (item != null)
            {
                item.isUsed = true;
                return item.Item;
            }

            return CreateNewItem();
        }

        /// <summary>
        /// Tạo 1 object mới và thêm vào pool.
        /// </summary>
        private T CreateNewItem()
        {
            PooledItem<T> newItem = new PooledItem<T>();
            newItem.Item = CreateItem(); // implemented by subclasses
            newItem.isUsed = true;
            pooledItems.Add(newItem);
            return newItem.Item;
        }

        /// <summary>
        /// Hàm tạo object mới.
        /// Bắt buộc phải được override ở class kế thừa.
        /// </summary>
        protected virtual T CreateItem()
        {
            throw new NotImplementedException("CreateItem() must be implemented in a derived class.");
        }

        /// <summary>
        /// Trả object về pool để tái sử dụng.
        /// </summary>
        public void ReturnItem(T item)
        {
            PooledItem<T> pooledItem = pooledItems.Find(i => i.Item.Equals(item));
            if (pooledItem != null)
                pooledItem.isUsed = false;
        }

        /// <summary>
        /// Đại diện cho 1 obj cụ thể trông pool.
        /// </summary>
        public class PooledItem<TItem>
        {
            public TItem Item;
            public bool isUsed;
        }
    }
}

