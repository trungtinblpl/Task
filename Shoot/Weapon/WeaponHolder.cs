using System.Collections.Generic;
using UnityEngine;
using Blaster.Weapon;
using Blaster.Level;
using Blaster.Bullet;
using Blaster.Targets;
using Blaster.Tutorial;
using DG.Tweening;
using System;

namespace Blaster.Weapon
{
    /// <summary>
    /// Check hàng, cột và check xem là súng đơn hay súng đôi
    /// </summary>

    public class WeaponHolder
    {
        private List<Queue<WeaponController>> _colums;
        private Transform waiting_Area;
        private int _rows;
        private int colums_Count;

        private WeaponService weapon_Service;
        private TutorialService tutorial_Service;


        public WeaponHolder(int rows, int colums, Transform areaState)
        {
            waiting_Area = areaState;
            SetWeaponHolder(rows, colums);
        }

        public void SetWeaponHolder(int rows, int colums)
        {
            _rows = rows;
            colums_Count = colums;

            _colums = new List<Queue<WeaponController>>(colums_Count);

            for (int i = 0; i < colums_Count; i++)
            {
                _colums.Add(new Queue<WeaponController>());
            }
        }

        public void Init(WeaponService weaponService)
        {
            weapon_Service = weaponService;
        }

        public void AddWeapon(int colums, WeaponController weapon)
        {
            if (colums < 0 || colums >= colums_Count) return;

            // weapon waiting spacing
            float columSpacing = 2.3f;
            float rowSpacing = 2.5f;

            // calculate total grid width and height
            float gridWidth = colums_Count * columSpacing;
            float gridHeight = _rows * rowSpacing;

            // startX: Căn giữa theo chiều ngang (X). 
            float startX = -(gridWidth / 2.3f) + (columSpacing / 2.3f); // horizontally center

            float startY = 0; // vertically center

            int currentRow = _colums[colums].Count;
            float xPos = startX + (colums * columSpacing);
            float yPos = startY - (currentRow * rowSpacing);

            Vector3 gridLocalPosition = new Vector3(xPos, yPos, 0f);

            weapon.SetLocalPosition(gridLocalPosition);

            _colums[colums].Enqueue(weapon);

            UpdateWeaponsDimState();
        }

        public void OnWeaponClicked(int colum, System.Action onComplete = null)
        {
            if (colum < 0 || colum >= colums_Count || _colums[colum].Count == 0) return;

            WeaponController weaponA = _colums[colum].Peek();
            WeaponController weaponB = weaponA.LinkPartner;
            int emptySlots = weapon_Service.EmptyStageCount;

            bool canMove = IsPartnerRightBehindTop(weaponA, weaponB, colum, emptySlots);

            if (canMove)
            {
                ExecuteMove(weaponA, weaponB, colum, onComplete);
            }
            else
            {
                PlayLockedFeedback(weaponA, weaponB);
            }

            UpdateWeaponsDimState();
        }

        // Hàm kiểm single and partner weapon
        /// <summary>
        /// Check vũ khí ở top holder có di chuyển được không
        /// Súng đơn cần >= 1 slot
        /// Súng đôi cần >= 2 slot và partner KHÔNG bị kẹt
        /// </summary>
        private bool IsPartnerRightBehindTop(WeaponController a, WeaponController b, int col, int slots)
        {
            if (b == null) return true;

            if (slots < 2) return false;

            // Nếu Partner ở cột khác, nó phải ở trên cùng cột đó
            if (b.ColumnIndex != col) return IsWeaponAtTop(b);

            // Nếu Partner cùng cột, nó phải đứng ngay sau A
            return _colums[col].Count >= 2 && _colums[col].ToArray()[1] == b;
        }

        // Hàm thực hiện di chuyển
        private void ExecuteMove(WeaponController weaponA, WeaponController weaponB, int col, System.Action onComplete = null)
        {
            _colums[col].Dequeue();

            if (weaponB == null)
            {
                weapon_Service.FillWeaponStage(weaponA, onComplete);
            }
            else
            {
                RemovePartnerFromColumns(weaponB);

                var targetStages = weapon_Service.GetTwoAdjacentStages();

                if (targetStages != null && targetStages.Count == 2)
                {
                    weapon_Service.FillSpecificStage(weaponA, targetStages[0], onComplete);
                    weapon_Service.FillSpecificStage(weaponB, targetStages[1], null);
                }
            }

            for (int i = 0; i < colums_Count; i++) ShiftColumnUp(i);
        }

        private void PlayLockedFeedback(WeaponController weaponA, WeaponController weaponB)
        {
            weaponA?.PlayLockedEffect();
            weaponB?.PlayLockedEffect();
        }

        private bool IsWeaponAtTop(WeaponController weapon)
        {
            int col = weapon.ColumnIndex;
            return _colums[col].Count > 0 && _colums[col].Peek() == weapon;
        }

        // Hàm tìm và xóa Partner khỏi hàng đợi bất kỳ
        private void RemovePartnerFromColumns(WeaponController partner)
        {
            for (int i = 0; i < colums_Count; i++)
            {
                if (_colums[i].Contains(partner))
                {
                    // Duyệt lại Queue để loại bỏ object cụ thể
                    List<WeaponController> tempList = new List<WeaponController>(_colums[i]);
                    tempList.Remove(partner);
                    _colums[i] = new Queue<WeaponController>(tempList);

                    // Cập nhật lại vị trí cho cột đó
                    ShiftColumnUp(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Đưa Weapon kế tiếp từ hàng đợi (Queue) lên vị trí sẵn sàng (Top Holder).
        /// Weapon đổi màu từ Unknown sang màu cơ bản.
        /// </summary>
        public void PromoteNextWeaponToReadySlot(WeaponController weaponController)
        {

            string currentTypeName = weaponController.GetTargetType().name;

            if (currentTypeName.Contains("Unknown"))
            {
                weapon_Service.ChangeWeaponToRandomBasicColor(weaponController);
            }
        }

        public void MoveWeaponToStage(WeaponController weaponController)
        {
            weapon_Service.FillWeaponStage(weaponController);
        }

        private void ShiftColumnUp(int colum)
        {
            float columSpacing = 2.3f;
            float rowSpacing = 2.5f;

            float gridWidth = colums_Count * columSpacing;
            float startX = -(gridWidth / 2.3f) + (columSpacing / 2.3f);
            float startY = 0;

            int rowIndex = 0;

            foreach (var weapon in _colums[colum])
            {
                float xPos = startX + (colum * columSpacing);
                float yPos = startY - (rowIndex * rowSpacing);
                Vector3 targetPos = new Vector3(xPos, yPos, 0f);

                weapon.GetTransform().DOLocalMove(targetPos, 1f).SetEase(Ease.OutQuad);

                rowIndex++;
            }
            // Kiểm tra đổi màu cho súng vừa lên Top
            CheckAndPromoteTopWeapon(colum);
        }

        private void CheckAndPromoteTopWeapon(int colum)
        {
            if (_colums[colum].Count > 0)
            {
                WeaponController topWeapon = _colums[colum].Peek();
                string currentTypeName = topWeapon.GetTargetType().name;

                // Nếu là Unknown thì đổi màu
                if (currentTypeName.Contains("Unknown"))
                {
                    weapon_Service.ChangeWeaponToRandomBasicColor(topWeapon);

                    topWeapon.GetTransform().DOPunchScale(Vector3.one * 0.2f, 0.2f);

                    var renderer = topWeapon.GetView()?.GetComponentInChildren<Renderer>();
                    if (renderer != null)
                    {
                        Color originalColor = renderer.material.color;
                        renderer.material.DOColor(Color.white, 0.1f).OnComplete(() =>
                        {
                            renderer.material.DOColor(originalColor, 0.2f);
                        });
                    }
                }
            }
        }

        public void ClearWeaponHolder()
        {
            if (_colums == null) return;

            for (int i = 0; i < colums_Count; i++)
            {
                while (_colums[i].Count > 0)
                {
                    WeaponController weapon = _colums[i].Dequeue();
                    weapon.DestroyWeapon();
                }
            }
        }

        public void FillIntoWeaponHolder(BulletService bulletService, WeaponService weaponService, List<ShooterData> shooterDatas)
        {
            Dictionary<int, WeaponController> linkWaitingList = new Dictionary<int, WeaponController>();

            for (int col = 0; col < colums_Count; col++)
            {
                for (int row = 0; row < _rows; row++)
                {
                    // mapping: X = column, Y = row
                    var weaponSOToSet = shooterDatas.Find(p => p.X == col && p.Y == row);
                    if (weaponSOToSet.WeaponSO == null) continue;

                    WeaponController weaponController = new WeaponController(weaponSOToSet.WeaponSO, waiting_Area, weaponService);
                    weaponController.Init(bulletService, this);
                    weaponController.SetBulletCount(weaponSOToSet.BulletCount);

                    weaponController.ColumnIndex = col;

                    if (weaponSOToSet.LinkID > 0)
                    {
                        if (linkWaitingList.ContainsKey(weaponSOToSet.LinkID))
                        {
                            WeaponController partner = linkWaitingList[weaponSOToSet.LinkID];
                            weaponController.LinkPartner = partner;
                            partner.LinkPartner = weaponController;
                            linkWaitingList.Remove(weaponSOToSet.LinkID);
                        }
                        else
                        {
                            linkWaitingList.Add(weaponSOToSet.LinkID, weaponController);
                        }
                    }

                    AddWeapon(col, weaponController);
                }
                UpdateWeaponsDimState();
            }
        }

        public bool CanAnyTopWeaponFit(int emptySlots)
        {
            if (_colums == null)
            {
                return false;
            }

            for (int i = 0; i < colums_Count; i++)
            {
                if (_colums[i].Count == 0) continue;

                WeaponController weaponA = _colums[i].Peek();
                WeaponController weaponB = weaponA.LinkPartner;

                if (weaponB == null)
                {
                    if (weaponA.IsMerging)
                        continue;

                    if (emptySlots >= 1)
                    {
                        // Debug.Log($"<color=green>[Fit Found]</color> Cột {i}: Súng đơn có thể vào (Ô trống: {emptySlots})");
                        return true;
                    }
                }
                else
                {
                    if (emptySlots < 2)
                    {
                        continue;
                    }

                    // Nếu đủ 2 ô, kiểm tra tiếp Partner có bị kẹt không
                    if (IsPartnerRightBehindTop(weaponA, weaponB, i, emptySlots))
                    {
                        return true;
                    }
                }
            }
            // Debug.Log("<color=red>[GAME OVER]</color> Không tìm thấy súng nào có thể di chuyển!");
            return false;
        }

        public bool CheckWeaponInTopsAndMoveToStage(WeaponController weaponController, System.Action onComplete = null)
        {
            if (weapon_Service.IsAllStagesFilled()) return false;

            for (int colum = 0; colum < colums_Count; colum++)
            {
                if (_colums[colum].Count == 0) continue;

                WeaponController topWeapon = _colums[colum].Peek();

                if (topWeapon == weaponController)
                {
                    OnWeaponClicked(colum, onComplete);
                    return true;
                }
            }
            return false;
        }

        public void UpdateWeaponsDimState()
        {
            for (int col = 0; col < colums_Count; col++)
            {
                int index = 0;
                foreach (var weapon in _colums[col])
                {
                    // Mặc định là mờ
                    bool shouldBeBright = false;

                    if (index == 0)
                    {
                        shouldBeBright = true;
                    }
                    else if (index == 1)
                    {
                        WeaponController firstInCol = _colums[col].Peek();
                        if (firstInCol.LinkPartner == weapon)
                        {
                            shouldBeBright = true;
                        }
                    }

                    weapon.SetDimEffect(!shouldBeBright);
                    index++;
                }
            }
        }
    }
}
