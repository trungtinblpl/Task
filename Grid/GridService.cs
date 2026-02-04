using Blaster.Target;
using Blaster.Targets;
using Blaster.Level;
using Blaster.Event;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Blaster.DOT;

namespace Blaster.Grid
{
    public class GridService
    {
        private List<Queue<TileController>> _columns;
        private int _rows;
        private int _colsCount;
        private EventManager event_Manager;
        private TileView _tileView;
        private Transform _container;
        private TargetService target_Service;
        private List<TargetSO> _allTargetSOs;
        private GameManager game_Manager;

        public GridService(
            int rows,
            int cols,
            TileView tileView,
            Transform container,
            List<TargetSO> allTargetSOs
        )
        {
            _rows = rows;
            _colsCount = cols;
            _tileView = tileView;
            _container = container;
            _allTargetSOs = allTargetSOs;
        }

        public void Init(TargetService targetService, GameManager gameManager, EventManager eventManager)
        {
            this.target_Service = targetService;
            this.game_Manager = gameManager;
            this.event_Manager = eventManager;
        }

        // -----------------------------------------------------------
        //                      CREATE GRID
        // -----------------------------------------------------------
        /// <summary>
        /// Tạo Grid Tile và Target dựa trên dữ liệu level:
        ///     Mỗi Tile chứa Stack Target
        ///     Target được scale theo chiều sâu
        ///     Reset toàn bộ TargetService trước khi tạo
        /// </summary>
        public void CreateGrid(int rows, int columns, TileView tileView, Transform container,
            List<TargetData> targetTypes, int height = 1)
        {
            _rows = rows;
            _colsCount = columns;
            _columns = new List<Queue<TileController>>();

            target_Service.ResetTargetCount();
            target_Service.ResetTargets();

            for (int column = 0; column < columns; column++)
            {
                var columnQueue = new Queue<TileController>();

                for (int row = 0; row < rows; row++)
                {
                    TargetData targetData = targetTypes.Find(p => p.X == column && p.Y == row);

                    int currentTileHeight = (targetData.CustomHeight > 0) ? targetData.CustomHeight : height;

                    // Tìm đúng SO khớp với TargetType từ targetData
                    TargetSO correctSO = _allTargetSOs.Find(so => so.TargetType == targetData.TargetType);

                    // Nếu không tìm thấy, dùng SO mặc định đầu tiên
                    if (correctSO == null && _allTargetSOs.Count > 0)
                    {
                        correctSO = _allTargetSOs[0];
                    }

                    // Nếu null thì return
                    if (correctSO == null) return;

                    var tileController = new TileController(tileView, container, currentTileHeight, target_Service);
                    Stack<TargetController> stack = new Stack<TargetController>();

                    for (int i = 0; i < currentTileHeight; i++)
                    {
                        var targetController = target_Service.CreateTarget(correctSO, tileController._tileView.transform);
                        targetController.GridColumn = column;

                        if (targetData.TargetType != null)
                        {
                            targetController.TargetType = targetData.TargetType;
                            targetController.SetMaterial(targetData.TargetType.Material);
                        }

                        float zOffset = -i * 0.8f;
                        float yOffset = i * 0f;
                        targetController.SetLocalPosition(new Vector3(0, yOffset, zOffset));

                        // Lấy Scale gốc từ Prefab
                        Vector3 originalScale = targetController.GetTransform().localScale;

                        // Tính toán hệ số thu nhỏ dần cho các lớp nằm dưới
                        float depthFactor = 1f - (i * 0.01f);

                        // Nhân Scale gốc với hệ số tầng
                        targetController.SetLocalScale(originalScale * depthFactor);

                        stack.Push(targetController);
                    }

                    tileController.SetTargetControllers(stack);
                    tileController.SetLocalPosition(new Vector2(column, row));
                    columnQueue.Enqueue(tileController);
                }

                _columns.Add(columnQueue);
            }
        }

        // -----------------------------------------------------------
        //                  GET BOTTOM TILE
        // -----------------------------------------------------------
        public TileController GetBottomTile(int column)
        {
            if (column < 0 || column >= _colsCount || _columns[column].Count == 0)
                return null;

            return _columns[column].Peek();
        }

        // -----------------------------------------------------------
        //                  DESTROY BOTTOM TILE
        // -----------------------------------------------------------
        /// <summary>
        /// Phá Target ở Tile:
        ///     Remove Target
        ///     Nếu Tile rỗng, destroy Tile
        ///     Shift column xuống
        ///     Emit OnNewColumnTarget cho WeaponService
        /// </summary>
        public void DestroyBottomTile(int column)
        {
            if (column < 0 || column >= _colsCount || _columns[column].Count == 0)
                return;

            var bottom = _columns[column].Peek();

            if (bottom != null)
            {
                if (bottom.GetTargetCount() > 0)
                {
                    var removed = bottom.RemoveTarget();
                    event_Manager.OnTargetRemoved?.InvokeEvent(removed);

                    if (bottom.GetTargetCount() == 0)
                    {
                        _columns[column].Dequeue();
                        float animDuration = 0.4f;
                        ShrinkAndDestroy(bottom, animDuration);

                        DOVirtual.DelayedCall(0.35f, () =>
                        {
                            ShiftColumnDOTween(column);

                            // Cập nhật Target mới sau khi Grid đã bắt đầu rơi
                            var newBottom = GetBottomTile(column);
                            if (newBottom != null)
                                event_Manager.OnNewColumnTarget?.InvokeEvent(newBottom.GetTopTargetController());
                        });
                    }
                }
                else
                {
                    _columns[column].Dequeue();
                    ShrinkAndDestroy(bottom);
                }
            }

            var newBottom = GetBottomTile(column);

            if (newBottom != null)
            {
                event_Manager.OnNewColumnTarget?.InvokeEvent(newBottom.GetTopTargetController());
            }
            else
            {
                for (int i = 0; i < _colsCount; i++)
                {
                    newBottom = GetBottomTile(i);
                    if (newBottom != null)
                    {
                        event_Manager.OnNewColumnTarget?.InvokeEvent(newBottom.GetTopTargetController());
                    }
                }
            }

        }

        // -----------------------------------------------------------
        //     SHRINK AND DESTROY TILE
        // -----------------------------------------------------------
        private void ShrinkAndDestroy(TileController tile, float duration = 1f)
        {
            if (tile == null || tile._tileView == null) return;

            VisualEffectHelper.PlayShrinkAndVanish(tile._tileView.transform, duration, () =>
            {
                if (tile._tileView != null) Object.Destroy(tile._tileView.gameObject);
            });
        }

        // -----------------------------------------------------------
        //     DOTWEEN SHIFT
        // -----------------------------------------------------------
        private void ShiftColumnDOTween(int column)
        {
            int rowIndex = 0;

            foreach (var tile in _columns[column])
            {
                Vector3 targetPos = new Vector3(column, rowIndex, 0);

                // Tránh tween chồng chéo khi có nhiều block rơi cùng lúc
                tile._tileView.transform.DOKill();

                VisualEffectHelper.PlayGridShift(tile._tileView.transform, targetPos);

                rowIndex++;
            }
        }

        // -----------------------------------------------------------
        //                     CLEAR GRID
        // -----------------------------------------------------------
        public void ClearGrid()
        {
            if (_columns == null) return;

            for (int col = 0; col < _colsCount; col++)
            {
                while (_columns[col].Count > 0)
                {
                    var tile = _columns[col].Dequeue();
                    ShrinkAndDestroy(tile);
                }
            }
        }

        // -----------------------------------------------------------
        //                 LOAD TARGET EVENT
        // -----------------------------------------------------------
        public void OnTargetLoaded()
        {
            List<TargetController> targets = new List<TargetController>();

            for (int column = 0; column < _colsCount; column++)
            {
                var bottom = GetBottomTile(column);

                if (bottom != null)
                    targets.Add(bottom.GetTopTargetController());
            }

            event_Manager.OnTargetLoaded?.InvokeEvent(targets);
        }

        // -----------------------------------------------------------
        //                 RANDOM TARGET COLOR EVENT
        // -----------------------------------------------------------
        /// <summary>
        /// Trả về số lượng TargetType xuất hiện trên TOP của mỗi Tile.
        /// Dùng Weighted Random màu súng.
        /// </summary>
        public Dictionary<TargetType, int> GetTopTargetCounts()
        {
            Dictionary<TargetType, int> counts = new Dictionary<TargetType, int>();

            if (_columns == null || _columns.Count == 0)
            {
                return counts;
            }

            for (int col = 0; col < _columns.Count; col++)
            {
                // Duyệt qua TẤT CẢ các TileController trong cột đó
                // duyệt trực tiếp Queue nếu không bị thay đổi
                foreach (var tile in _columns[col])
                {
                    if (tile == null) continue;

                    // Lấy TargetController nằm trên cùng của Stack (Top Target)
                    // TileController.GetTopTargetController() đã được xác nhận là hoạt động đúng.
                    TargetController topTarget = tile.GetTopTargetController();

                    // Chỉ đếm nếu có Target và Target đó có TargetType hợp lệ
                    if (topTarget != null && topTarget.TargetType != null)
                    {
                        if (topTarget.TargetType.IsFreeHitTarget) continue;

                        TargetType type = topTarget.TargetType;

                        if (counts.ContainsKey(type))
                        {
                            counts[type]++;
                        }
                        else
                        {
                            counts.Add(type, 1);
                        }
                    }
                }
            }
            return counts;
        }
    }
}
