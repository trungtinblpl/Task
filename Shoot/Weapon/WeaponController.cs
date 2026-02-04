using Blaster.Target;
using Blaster.Targets;
using Blaster.Bullet;
using Blaster.Interface;
using Blaster.DOT.Weapon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;

namespace Blaster.Weapon
{
    public class WeaponController : IFireable
    {
        private WeaponService weapon_Service;
        private WeaponHolder weapon_Holder;
        private BulletService bullet_Service;

        private WeaponView weapon_View;
        private BulletPool bullet_Pool;
        private TargetType current_TargetType;
        private float fire_cd;
        private WeaponSO weapon_SO;
        private readonly List<TargetController> targets_InRange; // list target in range
        private TargetController targetController; // current target unlocked and shoot

        private bool is_Active = false;
        public bool IsActive
        {
            get => is_Active;
            set => is_Active = value;
        }

        private bool is_Merging = false;
        public bool IsMerging
        {
            get => is_Merging;
            set => is_Merging = value;
        }

        private bool has_Fired = false;
        private bool _isDestroyed = false;
        private int bullet_Count;
        private float idle_Time = 0f;
        private Transform out_Target; // shooter local destroyed
        // private TargetType target_Type => weapon_SO.TargetType;

        // throttling timers
        private float targetSelectTimer = 0f;
        private const float targetSelectInterval = 0.12f; // check for new target ~120ms
        private float rotateTimer = 0f;
        private const float rotateInterval = 0.05f; // rotate at most every 50ms

        // linkshooter
        private WeaponController _linkPartner;
        public WeaponController LinkPartner { get => _linkPartner; set => _linkPartner = value; }
        public int ColumnIndex { get; set; }

        private bool _isWaitingDestroy;
        public bool IsWaitingDestroy => _isWaitingDestroy;

        public WeaponState CurrentWeaponState { get => current_WeaponState; }
        private WeaponState current_WeaponState; // current status

        public bool CanFire => is_Active && fire_cd <= 0f && bullet_Count > 0 && !has_Fired;

        public WeaponController(WeaponSO weaponSO, Transform containner, WeaponService weaponService)
        {
            targets_InRange = new List<TargetController>();
            this.weapon_SO = weaponSO;

            this.weapon_View = GameObject.Instantiate(weaponSO.WeaponView, containner);
            weapon_View.Controller = this;

            fire_cd = weaponSO.FireCD;
            current_WeaponState = WeaponState.Waiting;
            weapon_Service = weaponService;

            bullet_Count = weaponSO.BulletCount;
            // weapon_View.SetColor(weapon_SO.TargetType.Color);
            current_TargetType = weaponSO.TargetType;
            weapon_View.SetMaterial(weapon_SO.TargetType.Material);
            weapon_View.SetHitText(weapon_SO.BulletCount.ToString());
            out_Target = weapon_View.OutTarget;
        }

        public void Init(BulletService bulletService, WeaponHolder weaponHolder)
        {
            bullet_Service = bulletService;
            weapon_Holder = weaponHolder;
            bullet_Pool = bulletService.BulletPool;
        }

        public void Fire(Vector3 fireDirection)
        {
            // Kiểm tra an toàn cơ bản
            if (!CanFire || targetController == null) return;

            bool isPig = targetController.TargetType.IsFreeHitTarget;
            Transform targetTf = targetController.GetTransform();

            if (targetTf == null)
            {
                targetController = null;
                return;
            }

            Vector3 targetPos = targetTf.position;

            ResetAttackTimer();

            BulletController bulletController = bullet_Service.GetBullet();
            if (bulletController != null)
            {
                bulletController.ConfigureBullet(
                    weapon_View.GunPoint.position,
                    fireDirection.normalized, // Đảm bảo normalized trên Vector3
                    targetPos);
            }

            var currentTarget = targetController;
            currentTarget.TakeDamage(1);

            if (isPig)
            {
                if (currentTarget == null || !currentTarget.IsActive)
                {
                    ResetFireState();
                }
                else
                {
                    current_WeaponState = WeaponState.Idle;
                }
            }
            else
            {
                has_Fired = true;
                bullet_Count--;

                if (weapon_View != null)
                    weapon_View.SetHitText(bullet_Count.ToString());

                if (bullet_Count == 0)
                {
                    var renderer = GetView().GetComponentInChildren<Renderer>();
                    if (renderer != null)
                    {
                        Color originalColor = renderer.material.color; // Lưu màu gốc

                        // Nháy sang trắng trong 0.1s rồi quay về màu gốc trong 0.2s
                        renderer.material.DOColor(Color.white, 0.2f).OnComplete(() =>
                        {
                            renderer.material.DOColor(originalColor, 0.3f);
                        });
                    }

                    HandleWeaponDepleted();
                }

                ResetFireState();
            }

            if (weapon_View != null)
                weapon_View.PlaySmoked();
        }

        private void HandleWeaponDepleted()
        {
            // Súng đơn bình thường
            if (_linkPartner == null)
            {
                ExitAndDestroy();
                return;
            }

            // Súng có cặp
            _isWaitingDestroy = true;
            is_Active = false; // Ngừng tìm mục tiêu mới

            // Kiểm tra xem đối tác đã hết đạn và đang chờ hủy chưa
            if (_linkPartner.IsWaitingDestroy)
            {
                // Cả hai cùng hết đạn -> Cùng biến mất
                this.ExitAndDestroy();
                _linkPartner.ExitAndDestroy();
            }
        }

        public void ExitAndDestroy()
        {
            weapon_Service.OnWeaponExit();
            weapon_Service.RemoveWeaponFromStage(this);
            DestroyWeapon();
        }

        public void PlayLockedEffect()
        {
            // Kiểm tra xem view có tồn tại không
            if (weapon_View != null)
            {
                weapon_View.PlayLockedShake();
            }
        }

        public void SetDimEffect(bool isDim)
        {
            weapon_View.SetDimState(isDim);
        }

        public void OnWeaponFireEffect()
        {
            if (weapon_Service != null)
            {
                Vector3 pos = weapon_View.GunPoint.position;
                weapon_Service.OnWeaponFire(pos);
            }
        }

        public void OnWeaponExitEffect()
        {
            weapon_Service?.OnWeaponExit();
        }

        public void DestroyWeapon(bool isMerging = false)
        {
            if (_isDestroyed) return;
            _isDestroyed = true;

            is_Active = false;
            UnlockTarget();

            // Nếu là gộp súng, hủy ngay lập tức không cần đi bộ
            if (isMerging)
            {
                if (weapon_View != null)
                {
                    // Có thể thêm hiệu ứng nhỏ như Scale về 0 trước khi Destroy
                    weapon_View.transform.DOScale(Vector3.zero, 0.1f).OnComplete(() =>
                    {
                        GameObject.Destroy(weapon_View.gameObject);
                    });
                }
                return;
            }

            // Logic đi bộ ra ngoài khi hết đạn (giữ nguyên)
            Vector3 exitPos = out_Target != null ? out_Target.position : weapon_View.transform.position + Vector3.up * 5f;

            var walkCtrl = weapon_View.GetComponent<WalkController>();
            if (walkCtrl != null)
            {
                walkCtrl.StartAction(exitPos, () =>
                {
                    if (weapon_View != null)
                        GameObject.Destroy(weapon_View.gameObject);
                });
            }
            else
            {
                if (weapon_View != null)
                    GameObject.Destroy(weapon_View.gameObject);
            }
        }

        public bool IsDestroyed()
        {
            // Kiểm tra cả biến flag và sự tồn tại vật lý của View
            return _isDestroyed || weapon_View == null;
        }

        public TargetType GetTargetType()
        {
            // return weapon_SO.TargetType;
            return current_TargetType;
        }

        public int GetBulletCount()
        {
            return bullet_Count;
        }

        public Transform GetTransform()
        {
            if (weapon_View == null) return null;
            return weapon_View.transform;
        }

        public void TryMergeOnStage()
        {
            weapon_Service.TryMergeAdjacentThree(this);
        }

        public WeaponView GetView()
        {
            return weapon_View;
        }

        public void SetNewTargetType(TargetType newType)
        {
            current_TargetType = newType;
            if (weapon_View != null)
            {
                weapon_View.SetMaterial(newType.Material);
                // Cập nhật text, nếu là Unknown (dấu ?) thì không hiển thị
                weapon_View.SetHitText(bullet_Count.ToString());
            }
        }

        private IEnumerator MoveToTargetDestroy(Vector3 targetPoisition, float duration = 0.7f)
        {
            Vector3 startPosition = weapon_View.transform.position;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;

                weapon_View.transform.position = Vector3.Lerp(startPosition, targetPoisition, t);
                yield return null;
            }

            weapon_View.transform.position = targetPoisition;
            GameObject.Destroy(weapon_View.gameObject);
        }

        private void UnlockTarget()
        {
            for (int i = 0; i < targets_InRange.Count; i++)
            {
                var target = targets_InRange[i];
                if (target.TargetLockedBy == this)
                {
                    target.IsLocked = false;
                    target.TargetLockedBy = null;
                }
            }
        }

        // public API rotate with direction (kept light)
        public void Rotate(Vector2 direction)
        {
            if (direction.sqrMagnitude <= 0f) return;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            weapon_View.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void RotateTowardsTarget()
        {
            if (targetController == null) return;

            Transform t = targetController.GetTransform();
            if (t == null) return;

            // Tính hướng từ GunPoint tới mục tiêu
            Vector3 direction = t.position - weapon_View.GunPoint.position;

            // Tính góc
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float angleOffset = angle - 90f;

            Quaternion targetRotation = Quaternion.Euler(0f, 0f, angleOffset);

            // Tốc độ xoay
            weapon_View.transform.rotation = Quaternion.Slerp(
                weapon_View.transform.rotation,
                targetRotation,
                Time.deltaTime * 5f
            );
        }


        // Called every frame by WeaponService but lightweight
        public void Update()
        {
            if (weapon_View == null || !is_Active) return;
            targets_InRange.RemoveAll(t => t == null || !t.IsActive || t.IsTargetHit);

            if (is_Merging)
            {
                // RotateTowardsTarget(); // Súng vẫn xoay nhìn theo địch lúc đang bay vào giữa
                return; // Dừng lại ở đây, không bắn đạn
            }

            // Giảm Cooldown
            if (fire_cd > 0f) fire_cd -= Time.deltaTime;

            if (targetController != null && (!targetController.IsActive || targetController.GetTransform() == null))
            {
                ResetFireState();
            }

            // Tìm mục tiêu
            if (targetController == null)
            {
                SelectTarget();
            }

            // Xoay & Bắn
            if (targetController != null)
            {
                RotateTowardsTarget();

                if (current_WeaponState != WeaponState.Shooting && fire_cd <= 0f)
                {
                    bool isPig = targetController.TargetType.IsFreeHitTarget;

                    if (isPig || !has_Fired)
                    {
                        ShootAtTarget(targetController);
                    }
                }
            }
        }

        private void SelectTarget()
        {
            // Xóa những block đã biến mất khỏi danh sách bộ nhớ của súng
            targets_InRange.RemoveAll(t => t == null || !t.IsActive || t.GetTransform() == null);

            if (targets_InRange.Count == 0) return;

            // Ưu tiên Pig
            var pig = targets_InRange.Find(t => t.TargetType.IsFreeHitTarget && (!t.IsLocked || t.TargetLockedBy == this));
            if (pig != null)
            {
                targetController = pig;
                return;
            }

            // Nếu không có pig, chọn bia thường gần nhất hoặc đầu danh sách
            targetController = targets_InRange.Find(t => !t.IsLocked || t.TargetLockedBy == this);
        }

        private void ShootAtTarget(TargetController targetEnemy)
        {
            if (!CanFire || targetEnemy == null || !targetEnemy.IsActive) return;

            // Lấy Transform an toàn
            Transform t = targetEnemy.GetTransform();
            if (t == null)
            {
                targetController = null;
                return;
            }

            targetEnemy.IsLocked = true;
            targetEnemy.TargetLockedBy = this;
            current_WeaponState = WeaponState.Shooting;

            // Tính hướng dựa trên vị trí thực tế tại Frame này
            Vector3 fireDirection = (targetEnemy.GetTransform().position - weapon_View.GunPoint.position).normalized;

            Fire(fireDirection);
        }

        private void ResetFireState()
        {
            // Nếu đang giữ mục tiêu, mở khóa cho súng khác bắn
            if (targetController != null)
            {
                targetController.IsLocked = false;
                targetController.TargetLockedBy = null;
            }

            targetController = null;
            has_Fired = false;
            current_WeaponState = WeaponState.Idle;
        }

        public void RemoveTarget(TargetController target)
        {
            if (target == null) return;
            target.IsActive = false;
            target.IsLocked = false;
            target.TargetLockedBy = null;
            targets_InRange.Remove(target);

            if (targetController == target)
            {
                targetController = null;
            }
            ResetFireState();
        }

        private void ResetAttackTimer() => fire_cd = weapon_SO.FireCD;

        // Called by WeaponService when targets list updated (via events)
        public void SetTargetInRange(List<TargetController> targets)
        {
            if (targets == null) return;
            for (int i = 0; i < targets.Count; i++)
            {
                var t = targets[i];
                if (t == null) continue;

                bool isCompatible = t.TargetType.IsFreeHitTarget || t.TargetType == current_TargetType;

                // Quan trọng: Chỉ thêm vào danh sách bắn nếu bia chưa bị tiêu diệt
                if (isCompatible && !t.IsTargetHit && !targets_InRange.Contains(t))
                {
                    targets_InRange.Add(t);
                }
            }
        }

        public bool CheckWeaponInTopRow()
        {
            if (current_WeaponState == WeaponState.Waiting)
            {
                // Gửi callback tắt outline vào hàm Move
                bool moved = weapon_Holder.CheckWeaponInTopsAndMoveToStage(this, () =>
                {
                    // Callback này sẽ chạy KHI SÚNG ĐÃ ĐẾN VỊ TRÍ TRÊN STAGE
                    weapon_View.SetOutlineActive(false);

                    if (_linkPartner != null && _linkPartner.GetView() != null)
                    {
                        _linkPartner.GetView().SetOutlineActive(false);
                    }
                });

                return moved;
            }
            return false;
        }

        // public bool CheckWeaponInTopRow()
        // {
        //     if (current_WeaponState == WeaponState.Waiting)
        //     {
        //         bool moved = weapon_Holder.CheckWeaponInTopsAndMoveToStage(this);
        //         if (moved)
        //         {
        //             weapon_View.SetOutlineActive(false);

        //             // Tắt outline của đối tác (nếu là súng cặp)
        //             if (_linkPartner != null && _linkPartner.GetView() != null)
        //             {
        //                 _linkPartner.GetView().SetOutlineActive(false);
        //             }
        //         }
        //         return moved;
        //     }
        //     return false;
        // }

        public void SetWeaponContainer(Transform container)
        {
            weapon_View.transform.parent = container;
        }

        public Vector3 GetLocalPosition()
        {
            return weapon_View.transform.localPosition;
        }

        public void SetLocalPosition(Vector3 position)
        {
            weapon_View.transform.localPosition = position;
        }

        public void SetBulletCount(int bulletCount)
        {
            bullet_Count = bulletCount;
            weapon_View.SetHitText(bulletCount.ToString());
        }

        public bool IsWeaponIdleFor(float duration)
        {
            // Kiểm tra xem mục tiêu hiện tại còn sống không
            bool hasActiveTarget = targetController != null && targetController.IsActive;

            // Tìm xem trong tầm bắn có block nào hợp lệ khác không
            bool hasValidTargetInRange = targets_InRange.Any(t =>
                t != null &&
                t.IsActive &&
                !t.IsTargetHit &&
                (t.TargetType.IsFreeHitTarget || t.TargetType == current_TargetType) &&
                (!t.IsLocked || t.TargetLockedBy == this)
            );

            // Súng thực sự nghỉ khi:
            // 1. Không trong hành động bắn
            // 2. Không có mục tiêu hiện tại đang sống
            // 3. (Hết đạn HOẶC không tìm thấy bất kỳ mục tiêu hợp lệ nào khác trong tầm)
            bool isActuallyIdle = (current_WeaponState != WeaponState.Shooting) &&
                                  (!hasActiveTarget) &&
                                  (bullet_Count <= 0 || !hasValidTargetInRange);

            if (isActuallyIdle)
            {
                idle_Time += Time.deltaTime;
                return idle_Time >= duration;
            }

            idle_Time = 0f;
            return false;
        }

        // public bool IsWeaponIdleFor(float duration)
        // {
        //     // Tìm xem trong tầm bắn có block nào hợp lệ để bắn không
        //     bool hasValidTarget = targets_InRange.Any(t =>
        //         t != null &&
        //         t.IsActive &&
        //         !t.IsTargetHit &&
        //         (t.TargetType.IsFreeHitTarget || t.TargetType == current_TargetType) &&
        //         (!t.IsLocked || t.TargetLockedBy == this)
        //     );

        //     bool isActuallyIdle = (current_WeaponState != WeaponState.Shooting) &&
        //                           (targetController == null) &&
        //                           (!hasValidTarget || bullet_Count <= 0);

        //     if (isActuallyIdle)
        //     {
        //         idle_Time += Time.deltaTime;
        //         return idle_Time >= duration;
        //     }

        //     idle_Time = 0f;
        //     return false;
        // }

        public bool IsViewValid()
        {
            // Kiểm tra xem đối tượng còn tồn tại không
            return weapon_View != null && weapon_View.gameObject != null;
        }

        public void Reload()
        {
            // implement reload if needed
        }

        public void MoveWithWalk(Vector3 targetPos, float speed, System.Action onComplete)
        {
            var walker = weapon_View.walkController;
            if (walker != null)
            {
                walker.moveSpeed = speed;

                // Truyền onComplete trực tiếp vào làm Callback của StartAction
                walker.StartAction(targetPos, () =>
                {
                    onComplete?.Invoke();
                });
            }
            else
            {
                // Fallback nếu không có chân (trượt bình thường)
                float distance = Vector3.Distance(weapon_View.transform.position, targetPos);
                float duration = distance / speed;
                weapon_View.transform.DOMove(targetPos, duration).OnComplete(() => onComplete?.Invoke());
            }
        }
    }

    public enum WeaponState
    {
        Waiting,
        Shooting,
        Idle
    }
}
