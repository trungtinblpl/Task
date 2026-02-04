using Blaster.Grid;
using Blaster.Targets;
using Blaster.Weapon;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Blaster.Level
{
    [CreateAssetMenu(fileName = "LevelSO", menuName = "Level/LevelSO")]
    public class LevelSO : ScriptableObject
    {
        [Header("Level Info")]
        public int LevelIndex;

        [Header("Grid Settings")]
        [Range(1, 100)]
        public int Rows;
        [Range(1, 100)]
        public int Columns;
        public int Height;
        // public List<int> Height;
        public TileView TileView;     // MUST NOT NULL
        public List<TargetData> TargetTypes;
        public List<ShooterData> ShooterTypes;
        public int StageColumns;

        [Header("Shooter Settings")]
        public ShooterStageView ShooterStageView;
        public int ShooterRows;
        public int ShooterColumns;

        // Danh sách Quota cho các khẩu súng random (Unknown)
        public List<WeaponQuotaData> RandomWeaponQuota;

        private void OnValidate()
        {
            // Nếu chưa có list thì tạo
            if (TargetTypes == null)
                TargetTypes = new List<TargetData>();

            // Đồng bộ số lượng phần tử theo grid
            EnsureTargetDataMatchesGrid();
        }

        /// <summary>
        /// Đảm bảo TargetTypes có đủ cell cho Rows x Columns.
        /// Không mất dữ liệu cũ nếu tồn tại.
        /// </summary>
        private void EnsureTargetDataMatchesGrid()
        {
            // Add nếu thiếu
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    if (!TargetTypes.Exists(t => t.X == col && t.Y == row))
                    {
                        TargetTypes.Add(new TargetData
                        {
                            X = col,
                            Y = row,
                            TargetType = null
                        });
                    }
                }
            }

            // Xoá entry out-of-bounds
            TargetTypes.RemoveAll(t => t.X >= Columns || t.Y >= Rows);
        }

#if UNITY_EDITOR
public void SetTarget(int x, int y, TargetType type)
{
    int index = TargetTypes.FindIndex(t => t.X == x && t.Y == y);
    if (index >= 0)
    {
        TargetTypes[index] = new TargetData
        {
            X = x,
            Y = y,
            TargetType = type
        };

        UnityEditor.EditorUtility.SetDirty(this);
    }
}
#endif

    }

    [Serializable]
    public struct TargetData
    {
        public int X;
        public int Y;
        public TargetType TargetType;
        public int CustomHeight;
    }

    [Serializable]
    public struct ShooterData
    {
        public int X, Y;
        public int BulletCount;
        public WeaponSO WeaponSO;
        public int LinkID;
    }

    [Serializable]
    public struct WeaponQuotaData
    {
        public TargetType Type;
        public int MaxCount;
    }
}
