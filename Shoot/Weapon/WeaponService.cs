using UnityEngine;
using Blaster.Target;
using Blaster.Targets;
using Blaster.Bullet;
using Blaster.Event;
using Blaster.Sound;
using Blaster.Effect;
using Blaster.Level;
using Blaster.Grid;
using Blaster.Tutorial;
using Blaster.DOT.Weapon;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;

namespace Blaster.Weapon
{
    public class WeaponService
    {
        private List<WeaponController> weapons = new List<WeaponController>();

        private GameManager game_Manager;
        private BulletService bullet_Service;
        private EventManager event_Manager;
        private SoundService sound_Service;
        private EffectService effect_Service;
        private GridService grid_Service;
        private TutorialService tutorial_Service;

        private WeaponSO weapon_SO;
        private Transform weapon_Container;
        private WeaponHolder weapon_Holder;
        private List<TargetController> target_Controllers = new List<TargetController>(); // target in range
        private List<ShooterStageController> _stages;
        public int EmptyStageCount => _stages?.Count(s => !s.IsFilled) ?? 0;
        public List<ShooterStageController> Stages => _stages;

        private TargetType lastUsedType = null; // using TargetType
        private WeaponQuotaManager _quotaManager;

        private bool _isGameOverTriggered = false;
        private Coroutine _gameOverCheckRoutine;
        private bool _isGameEnded = false;

        public WeaponService(WeaponSO weaponSO, Transform container)
        {
            this.weapon_SO = weaponSO;
            this.weapon_Container = container;
        }

        public void Init(BulletService bulletService,
        WeaponHolder weaponHolder, GameManager gameManager,
        EventManager eventManager, SoundService soundService,
        EffectService effectService, GridService gridService,
        TutorialService tutorialService)
        {
            this.bullet_Service = bulletService;
            this.weapon_Holder = weaponHolder;
            this.game_Manager = gameManager;
            this.event_Manager = eventManager;
            this.sound_Service = soundService;
            this.effect_Service = effectService;
            this.grid_Service = gridService;
            this.tutorial_Service = tutorialService;
            SubscribeToEvents();
        }

        public void SubscribeToEvents()
        {
            event_Manager.OnTargetLoaded.AddListener(SetTargetInRange);
            event_Manager.OnNewColumnTarget.AddListener(AddTarget);
            event_Manager.OnTargetRemoved.AddListener(RemoveTarget);
            event_Manager.OnGameEnd.AddListener(OnGameEnd);

        }
        public void unSubscribeToEvents()
        {
            event_Manager.OnTargetLoaded.RemoveListener(SetTargetInRange);
            event_Manager.OnNewColumnTarget.RemoveListener(AddTarget);
            event_Manager.OnTargetRemoved.RemoveListener(RemoveTarget);
        }

        public WeaponController CreateWeapon(WeaponSO weaponSO, Transform container)
        {
            this.weapon_SO = weaponSO;
            WeaponController weaponController = new WeaponController(weaponSO, container, this);
            weaponController.Init(bullet_Service, weapon_Holder);
            weapons.Add(weaponController);
            return weaponController;
        }

        public List<WeaponController> GetWeapons()
        {
            return weapons;
        }

        public void SetTargetInRange(List<TargetController> targets)
        {
            target_Controllers = new List<TargetController>();

            foreach (var target in targets)
            {
                if (target != null)
                {
                    target_Controllers.Add(target);
                }
            }
        }

        public void AddTarget(TargetController targetController)
        {
            if (targetController != null && !(target_Controllers.Contains(targetController)))
            {
                target_Controllers.Add(targetController);
            }
        }

        public void RemoveTarget(TargetController targetController)
        {
            if (targetController != null)
            {
                target_Controllers.Remove(targetController);

                if (_stages != null)
                {
                    foreach (var stage in _stages)
                    {
                        if (stage.WeaponController != null)
                        {
                            stage.WeaponController?.RemoveTarget(targetController);
                        }
                    }
                }
            }
        }

        public void Update()
        {
            UpdateTargets();

            if (_stages != null)
            {
                foreach (var stage in _stages)
                {
                    stage.WeaponController?.Update();
                }
            }

            if (!_isGameOverTriggered)
            {
                IsGameOver();
            }
        }

        public void SetWeaponToActive()
        {
            var firstWeapon = weapons.FirstOrDefault();
            if (firstWeapon != null)
            {
                firstWeapon.IsActive = true;
            }
        }

        public void AddWeapon(WeaponController weapon)
        {
            weapons.Add(weapon);
        }

        // tạo stage và remove stage
        public void CreateStage(int count, ShooterStageView stagePrefab)
        {
            RemoveStage();
            _stages = new List<ShooterStageController>();

            List<MeshRenderer> newMeshRenderers = new List<MeshRenderer>();

            float spacing = 2.3f;
            float totalWidth = (count - 1) * spacing;
            float startX = -totalWidth / 2;

            for (int i = 0; i < count; i++)
            {
                ShooterStageController stage = new ShooterStageController(stagePrefab, weapon_Container);
                stage.IsActive = true;
                stage.IsFilled = false;

                float xPos = startX + (i * spacing);
                Vector3 position = new Vector3(xPos, 0, 0.5f);

                stage.Position = position;
                stage.SetLocalPosition(position);

                _stages.Add(stage);
            }
        }

        public void RemoveStage()
        {
            if (_stages != null && _stages.Count > 0)
            {
                for (int i = 0; i < _stages.Count; i++)
                {
                    if (_stages[i].IsFilled == true)
                    {
                        _stages[i].WeaponController.IsActive = false;
                        _stages[i].WeaponController.DestroyWeapon();
                        _stages[i].WeaponController = null;
                    }
                    _stages[i].Destroy();
                }
                _stages.Clear();
            }
        }

        private IEnumerator MoveWeaponToPosition(WeaponController weapon, Vector3 targetPosition, float duration, System.Action onComplete = null)
        {
            if (weapon == null || !weapon.IsViewValid()) yield break;

            weapon.IsActive = false;

            var walkCtrl = weapon.GetView().GetComponent<WalkController>();

            if (walkCtrl != null)
            {
                bool hasReached = false;

                walkCtrl.StartAction(targetPosition, () =>
                {
                    weapon.IsActive = true;
                    weapon.SetLocalPosition(targetPosition);

                    // TẮT OUTLINE
                    onComplete?.Invoke();

                    hasReached = true;
                    TryMergeAdjacentThree(weapon);
                });

                yield return new WaitUntil(() => hasReached);
            }
            else
            {
                // Trường hợp dùng DOTween (không có chân)
                weapon.GetTransform().DOMove(targetPosition, duration).SetEase(Ease.Linear).OnComplete(() =>
                {
                    weapon.IsActive = true;
                    onComplete?.Invoke();
                });
                yield return new WaitForSeconds(duration);
            }
        }
        //-------------

        // Gộp weapon 
        public bool TryMergeAdjacentThree(WeaponController clickedWeapon)
        {
            if (clickedWeapon == null || !clickedWeapon.IsActive || clickedWeapon.IsMerging) return false;
            if (clickedWeapon.LinkPartner != null) return false; // Không gộp súng cặp

            TargetType type = clickedWeapon.GetTargetType();

            // Tìm súng cùng loại trên stage
            var matchStages = _stages
                .Where(s => s.IsFilled && s.WeaponController != null &&
                            !s.WeaponController.IsDestroyed() &&
                            s.WeaponController.LinkPartner == null &&
                            s.WeaponController.GetTargetType() == type)
                .OrderBy(s => _stages.IndexOf(s))
                .ToList();

            // Nếu không đủ 3 cây cùng màu thì thoát
            if (matchStages.Count < 3) return false;

            // Xác định 3 súng
            int clickedInMatchIndex = matchStages.FindIndex(s => s.WeaponController == clickedWeapon);
            // Tính toán vị trí bắt đầu để lấy 3 phần tử sao cho bao gồm cả clickedWeapon
            int start = Mathf.Clamp(clickedInMatchIndex - 1, 0, matchStages.Count - 3);
            var mergeGroup = matchStages.GetRange(start, 3);

            var sLeft = mergeGroup[0];
            var sMiddle = mergeGroup[1]; // Súng tâm điểm sẽ là súng được giữ lại
            var sRight = mergeGroup[2];

            // Lưu lại tham chiếu controller trước khi clear stage
            var wLeft = sLeft.WeaponController;
            var wMiddle = sMiddle.WeaponController;
            var wRight = sRight.WeaponController;

            tutorial_Service?.TutorialMerge();

            // Khóa trạng thái
            wLeft.IsMerging = true;
            wRight.IsMerging = true;
            wMiddle.IsMerging = true;

            // Giải phóng 2 ô Stage bên cạnh
            sLeft.IsFilled = false;
            sLeft.WeaponController = null;
            sRight.IsFilled = false;
            sRight.WeaponController = null;

            sound_Service?.PlaySoundEffects(SoundType.MergeFlyUp);

            // VISUAL EFFECT SHOOTER
            VisualEffectShooter.PlayMergeSequence(
                wLeft.GetTransform(),
                wMiddle.GetTransform(),
                wRight.GetTransform(),
                sMiddle.Position,
                onImpact: () =>
                {
                    int totalBullets = wLeft.GetBulletCount() + wMiddle.GetBulletCount() + wRight.GetBulletCount();
                    wMiddle.SetBulletCount(totalBullets);
                },
                onComplete: () =>
                {
                    wMiddle.IsMerging = false;

                    sound_Service?.PlaySoundEffects(SoundType.MergeImpact);

                    // Nháy màu
                    var renderer = wMiddle.GetView().GetComponentInChildren<Renderer>();
                    Color currentColor = renderer.material.color;
                    VisualEffectShooter.PlayFlashEffect(renderer, currentColor);
                    effect_Service?.PlayEffect(EffectType.Bright, wMiddle.GetTransform().position);

                    // Hủy 2 súng phụ
                    wLeft.DestroyWeapon(true);
                    wRight.DestroyWeapon(true);

                    // Cập nhật lại mục tiêu bắn cho súng mớ
                    wMiddle.SetTargetInRange(target_Controllers);

                    // Kiểm tra xem việc trống 2 ô Stage
                    IsGameOver();
                }
            );

            return true;
        }
        //------------------

        // Lấy block Suprise
        public void SetQuotaManager(WeaponQuotaManager manager)
        {
            this._quotaManager = manager;
            this.lastUsedType = null;
        }

        public TargetType ChangeWeaponToRandomBasicColor(WeaponController weapon)
        {
            // Lấy dữ liệu Top Target Counts (Dynamic Quota Weighted Randomness: lấy dữ liệu Top Target Counts)
            Dictionary<TargetType, int> gridCounts = grid_Service?.GetTopTargetCounts();

            if (gridCounts == null || gridCounts.Count == 0)
            {
                // Xử lý lưới rỗng
                return weapon.GetTargetType();
            }

            // Chuẩn bị Weighted Random
            List<TargetType> weightedOptions = new List<TargetType>();

            // LỌC VÀ TÍNH TRỌNG SỐ
            foreach (var pair in gridCounts)
            {
                TargetType type = pair.Key;
                int count = pair.Value;

                // check QUOTA: Nếu màu này đã hết hạn ngạch, BỎ QUA (Chỉ kiểm tra khi QuotaManager tồn tại)
                if (_quotaManager != null && !_quotaManager.IsColorAllowed(type))
                {
                    continue; // Bỏ qua màu đã hết Quota
                }

                // TÍNH W_FINAL (Trọng số Chiến thuật + Hình phạt)
                int weight = count;

                // Using hình phạt (Count - 1) để cho phép lặp lại nhưng vẫn luân phiên
                if (type == this.lastUsedType)
                {
                    weight = Mathf.Max(1, count - 1); // hình phạt
                }

                // Thêm màu vào danh sách theo trọng số
                for (int i = 0; i < weight; i++)
                {
                    weightedOptions.Add(type);
                }
            }

            // Xử lý nếu không còn màu nào hợp lệ (Cả Top Target và Quota đều hết)
            if (weightedOptions.Count == 0)
            {
                return weapon.GetTargetType();
            }

            // RANDOM VÀ CẬP NHẬT
            int selectedIndex = UnityEngine.Random.Range(0, weightedOptions.Count);
            TargetType finalType = weightedOptions[selectedIndex];

            // Cập nhật trạng thái
            this.lastUsedType = finalType;
            if (_quotaManager != null)
            {
                _quotaManager.UseColor(finalType); // Giảm Quota cho màu vừa dùng
            }

            weapon.SetNewTargetType(finalType);

            tutorial_Service.TutorialSuprise();

            return finalType;
        }
        //----------------

        private void RemoveWeaponFromStageAndDestroy(WeaponController weapon, ShooterStageController stage)
        {
            if (stage != null)
            {
                stage.WeaponController = null;
                stage.IsFilled = false;
            }

            if (weapon != null)
            {
                weapon.IsActive = false;
                weapon.DestroyWeapon();
            }
        }

        public void UpdateTargets()
        {
            if (_stages != null)
            {
                foreach (var stage in _stages)
                {
                    stage.WeaponController?.SetTargetInRange(target_Controllers);
                }
            }
        }

        public void RemoveWeaponFromStage(WeaponController weaponController)
        {
            var stage = _stages?.FirstOrDefault(x => x.WeaponController == weaponController);

            if (stage != null)
            {
                stage.WeaponController = null;
                stage.IsFilled = false;
                weaponController.IsActive = false;
            }
        }

        public ShooterStageController GetEmptyWeaponStage()
        {
            var stage = _stages.FirstOrDefault(x => x.IsFilled == false);

            if (stage != null)
            {
                stage.IsFilled = true;
            }
            return stage;
        }

        // Tìm kiếm chỗ trống bắn
        public void FillWeaponStage(WeaponController weaponController, System.Action onComplete = null)
        {
            var stage = GetEmptyWeaponStage();

            if (stage != null)
            {
                tutorial_Service.TutorialBasic();

                FillSpecificStage(weaponController, stage, () =>
                {
                    onComplete?.Invoke();
                    IsGameOver();
                });
            }
        }

        public void FillSpecificStage(WeaponController weapon, ShooterStageController stage, System.Action onComplete = null)
        {
            if (stage == null || weapon == null) return;

            stage.IsFilled = true;
            stage.WeaponController = weapon;
            sound_Service.PlaySoundEffects(SoundType.StageShooter);

            weapon.SetWeaponContainer(weapon_Container);

            game_Manager.StartCoroutine(MoveWeaponToPosition(weapon, stage.Position, 0.3f, onComplete));

            weapon.SetTargetInRange(target_Controllers);
            tutorial_Service.TutorialLink();
        }

        // Tìm 2 ô liền kề, nếu không có thì dồn súng để tạo chỗ
        public List<ShooterStageController> GetTwoAdjacentStages()
        {
            if (_stages == null || _stages.Count < 2) return null;

            for (int i = 0; i < _stages.Count - 1; i++)
            {
                if (!_stages[i].IsFilled && !_stages[i + 1].IsFilled)
                {
                    return new List<ShooterStageController> { _stages[i], _stages[i + 1] };
                }
            }

            // Nếu không có ô liền kề nhưng vẫn còn 2 chỗ trống trở lên
            if (EmptyStageCount >= 2)
            {
                PushWeaponsToSide();

                // Dồn bên phải qua
                return new List<ShooterStageController> {
                    _stages[_stages.Count - 2],
                    _stages[_stages.Count - 1]
                };
            }
            return null;
        }

        // Hàm dồn tất cả súng hiện có về bên trái
        private void PushWeaponsToSide()
        {
            // Lấy danh sách súng đang có theo thứ tự hiện tại
            var activeWeapons = _stages
                .Where(s => s.IsFilled && s.WeaponController != null)
                .Select(s => s.WeaponController)
                .ToList();

            // Reset toàn bộ stage
            foreach (var stage in _stages)
            {
                stage.IsFilled = false;
                stage.WeaponController = null;
            }

            // Gán lại súng vào các ô từ trái sang
            for (int i = 0; i < activeWeapons.Count; i++)
            {
                _stages[i].IsFilled = true;
                _stages[i].WeaponController = activeWeapons[i];

                // Cập nhật vị trí súng trên Stage
                game_Manager.StartCoroutine(MoveWeaponToPosition(activeWeapons[i], _stages[i].Position, 0.2f));
            }
        }

        /// <summary>
        /// Kiểm tra có merge nào đang chạy không
        /// </summary>
        public bool IsAnyWeaponMerging()
        {
            if (_stages == null) return false;
            // Kiểm tra xem có súng nào đang thực hiện logic gộp (bay lên, lao vào nhau) không
            return _stages.Any(s => s.IsFilled && s.WeaponController != null && s.WeaponController.IsMerging);
        }

        public bool CanAnyWeaponMerge()
        {
            if (_stages == null) return false;

            // Lấy danh sách tất cả các loại súng đang có trên stage
            var currentTypes = _stages
                .Where(s => s.IsFilled && s.WeaponController != null && s.WeaponController.LinkPartner == null)
                .Select(s => s.WeaponController.GetTargetType())
                .ToList();

            return false;
        }
        //----------

        public bool IsAllStagesFilled()
        {
            bool allFilled = _stages != null && _stages.All(x => x.IsFilled == true);
            return allFilled;
        }

        public bool IsStageAllWeaponIdle()
        {
            if (_stages == null) return false;

            foreach (var stage in _stages)
            {
                // Check những stage có súng
                if (stage.IsFilled && stage.WeaponController != null)
                {
                    // Nếu súng này CHƯA Idle
                    if (!stage.WeaponController.IsWeaponIdleFor(0.3f))
                    {
                        return false;
                    }

                    // Kiểm tra Partner
                    var partner = stage.WeaponController.LinkPartner;
                    if (partner != null && !partner.IsWeaponIdleFor(0.3f))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Game Over chỉ xảy ra khi:
        /// Không còn súng nào trên Holder có thể đưa lên Stage
        /// Tất cả súng trên Stage đã Idle
        /// Không có animation Merge đang diễn ra
        /// </summary>
        public void IsGameOver()
        {
            if (_isGameEnded || _isGameOverTriggered)
                return;

            int emptySlots = EmptyStageCount;
            bool holderStuck = !weapon_Holder.CanAnyTopWeaponFit(emptySlots);

            if (holderStuck && IsStageAllWeaponIdle() && !IsAnyWeaponMerging())
            {
                if (_gameOverCheckRoutine == null)
                {
                    _gameOverCheckRoutine =
                        game_Manager.StartCoroutine(CheckGameOverDelayed());
                }
            }
            else
            {
                if (_gameOverCheckRoutine != null)
                {
                    game_Manager.StopCoroutine(_gameOverCheckRoutine);
                    _gameOverCheckRoutine = null;
                }
            }
        }

        private void OnGameEnd(bool isWin)
        {
            _isGameEnded = true;

            // Hủy mọi coroutine check thua đang chờ
            if (_gameOverCheckRoutine != null)
            {
                game_Manager.StopCoroutine(_gameOverCheckRoutine);
                _gameOverCheckRoutine = null;
            }
        }

        public void ResetGameOverStatus()
        {
            _isGameOverTriggered = false;
            _isGameEnded = false;

            if (_gameOverCheckRoutine != null)
            {
                game_Manager.StopCoroutine(_gameOverCheckRoutine);
                _gameOverCheckRoutine = null;
            }
        }

        /// <summary>
        /// Delay để tránh false GameOver khi:
        /// Weapon vừa bay xong
        /// Merge vừa giải phóng slot
        /// DOTween / Coroutine chưa update xong state
        /// </summary>
        private IEnumerator CheckGameOverDelayed()
        {
            yield return new WaitForSeconds(0.3f);

            if (_isGameEnded) yield break;

            int emptySlots = EmptyStageCount;
            bool actuallyStuck = !weapon_Holder.CanAnyTopWeaponFit(emptySlots);

            if (actuallyStuck && IsStageAllWeaponIdle() && !IsAnyWeaponMerging())
            {
                _isGameEnded = true;
                _isGameOverTriggered = true;

                event_Manager.OnGameEnd.InvokeEvent(false);
            }
            else
            {
                _gameOverCheckRoutine = null;
            }
        }
        //-------

        public void OnWeaponFire(Vector3 position)
        {
            sound_Service.PlaySoundEffects(SoundType.Shoot);
            effect_Service.PlayEffect(EffectType.SmokeShoot, position);
            // Debug.Log("play effect shoot");
        }

        public void OnWeaponExit()
        {
            sound_Service.PlaySoundEffects(SoundType.Exit);
        }

        ~WeaponService()
        {
            unSubscribeToEvents();
        }
    }
}
