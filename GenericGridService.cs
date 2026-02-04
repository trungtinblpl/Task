using UnityEngine;
using System.Collections.Generic;

namespace Blaster.Grid
{
    // Generic service quản lý lưới (grid) theo dạng cột
    // Mỗi cột là một Queue các controller, bottom nằm ở đầu Queue

    public class GenericGridService<TController, TObject>
        where TController : IGridController<TObject>
        where TObject : IGridObject

    {

        // Danh sách các cột, mỗi cột là một Queue controller
        private List<Queue<TController>> _columns;
        private int _rows;
        private int columns_Count;

        public GenericGridService(int rows, int columns)
        {
            _rows = rows;
            columns_Count = columns;
            _columns = new List<Queue<TController>>();

            // Khởi tạo các cột rỗng
            for (int i = 0; i < columns; i++)
            {
                _columns.Add(new Queue<TController>());
            }
        }

        /// <summary>
        /// Tạo/sinh grid controller cho từng ô
        /// Controller được enqueue theo thứ tự từ dưới lên trên
        /// </summary>
        public void CreateGrid(System.Func<int, int, TController> createControllerFunc)
        {
            for (int columns = 0; columns < columns_Count; columns++)
            {
                for (int rows = 0; rows < _rows; rows++)
                {
                    var controller = createControllerFunc(columns, rows);
                    _columns[columns].Enqueue(controller);
                }
            }
        }

        /// <summary>
        /// Lấy controller nằm dưới cùng của một cột
        /// </summary>
        public TController GetBottomController(int column)
        {
            if (column < 0 || column >= columns_Count || _columns[column].Count == 0)
            {
                return default;
            }
            return _columns[column].Peek();
        }

        /// <summary>
        /// Xoá item ở bottom controller của cột
        /// Nếu controller rỗng thì loại bỏ controller đó
        /// </summary>
        public void RemoveBottomItem(int column)
        {
            if (column < 0 || column >= columns_Count || _columns[column].Count == 0)
            {
                return;
            }

            var bottomController = _columns[column].Peek();

            // Xoá item bên trong controller
            if (bottomController != null && bottomController.GetItemCount() > 0)
            {
                var removedItem = bottomController.RemoveItem();
                // Debug.Log($"Removed item: {removedItem.GetTransform().name}");
            }

            // Nếu không còn item bên trong controller thì loại
            if (bottomController.GetItemCount() == 0)
            {
                _columns[column].Dequeue();
                // Debug.Log($"Removed bottom controller in column {column}");
            }
            ShiftColumn(column);
        }

        /// <summary>
        /// Dịch lại vị trí các controller trong cột
        /// </summary>
        private void ShiftColumn(int column)
        {
            int rowIndex = 0;
            foreach (var controller in _columns[column])
            {
                controller.SetPosition(new Vector2(column, rowIndex));
                rowIndex++;
            }
        }
    }
}

