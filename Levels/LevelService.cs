using Blaster.Bullet;
using Blaster.Grid;
using Blaster.Weapon;
using Blaster.Event;
using Blaster.Target;
using Blaster.Targets;
using Blaster.Tutorial;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Blaster.Level
{
    public class LevelService
    {
        private GridService _gridService;
        private WeaponService weapon_Service;
        private BulletService bullet_Service;
        private WeaponHolder weapon_Holder;
        private EventManager event_Manager;
        private LevelUnlockService level_UnlockService;
        private TargetService _targetService;
        private TutorialService tutorial_Service;

        private GameLevel _gameLevel;
        private LevelSO _currentLevel;
        private Transform _gridContainer;
        private int _currentLevelIndex;

        public LevelService(GameLevel gameLevel, Transform gridContainer)
        {
            _gameLevel = gameLevel;
            _gridContainer = gridContainer;
            // Debug.Log("LevelService created with GameLevel + GridContainer.");
        }

        public void Init(GridService gridService, WeaponService weaponService,
        BulletService bulletService, WeaponHolder weaponHolder, EventManager eventManager,
        LevelUnlockService levelUnlockService, TargetService targetService,
        TutorialService tutorialService)
        {
            _gridService = gridService;
            weapon_Service = weaponService;
            bullet_Service = bulletService;
            weapon_Holder = weaponHolder;
            event_Manager = eventManager;
            level_UnlockService = levelUnlockService;
            _targetService = targetService;
            this.tutorial_Service = tutorialService;
            SubscribeToEvents();
            // Debug.Log("LevelService.Init completed. Dependencies injected.");
        }

        public void SubscribeToEvents()
        {
            event_Manager.OnGameStart.AddListener(OnGameStart);
            event_Manager.OnGameEnd.AddListener(OnGameEnd);
        }
        public void UnsubscribeToEvents()
        {
            event_Manager.OnGameStart.RemoveListener(OnGameStart);
            event_Manager.OnGameEnd.RemoveListener(OnGameEnd);
        }

        public void OnGameStart(int levelIndex)
        {
            _currentLevelIndex = levelIndex;
            LoadLevel();
            weapon_Service.ResetGameOverStatus();
            tutorial_Service.InitTutorial(levelIndex);
            // Debug.Log("Game started...");
        }

        public void OnGameEnd(bool isWin)
        {
            // Debug.Log("Game Ended");
            float percent = level_UnlockService.GetProgressPercentByLevel(_currentLevelIndex);
            event_Manager.OnUpdateNewBlock.InvokeEvent(percent);
        }

        public void LoadLevel()
        {
            _currentLevel = _gameLevel.Levels.Find(level => level.LevelIndex == _currentLevelIndex);

            if (_currentLevel == null)
            {
                return;
            }

            LoadGrid();
            LoadWeapon();
            SetupWeaponQuota();
        }

        private void SetupWeaponQuota()
        {
            if (_currentLevel == null || weapon_Service == null)
            {
                // Debug.LogError("SetupWeaponQuota failed: Level or WeaponService is NULL.");
                return;
            }

            Dictionary<TargetType, int> quotaDefinition = new Dictionary<TargetType, int>();

            if (_currentLevel.RandomWeaponQuota != null)
            {
                foreach (var item in _currentLevel.RandomWeaponQuota)
                {
                    if (item.Type != null && item.MaxCount > 0)
                    {
                        quotaDefinition.Add(item.Type, item.MaxCount);
                    }
                }
            }

            if (quotaDefinition.Count > 0)
            {
                WeaponQuotaManager quotaManager = new WeaponQuotaManager(quotaDefinition);

                // tạo hàm SetQuotaManager trong WeaponService
                weapon_Service.SetQuotaManager(quotaManager);

                // Debug.Log($"Weapon Quota initialized with {quotaDefinition.Count} colors.");
            }
        }

        public void LoadGrid()
        {
            if (_gridService == null)
            {
                return;
            }

            _gridService.ClearGrid();

            _gridService.CreateGrid(
                _currentLevel.Rows,
                _currentLevel.Columns,
                _currentLevel.TileView,
                _gridContainer,
                _currentLevel.TargetTypes,
                _currentLevel.Height
            );

            _gridService.OnTargetLoaded();

            if (_targetService != null)
            {
                _targetService.UpdatePigCount();
            }
        }

        private void LoadWeapon()
        {
            if (weapon_Service == null)
            {
                return;
            }

            if (_currentLevel == null)
            {
                return;
            }

            // Create stages
            weapon_Service.CreateStage(_currentLevel.StageColumns, _currentLevel.ShooterStageView);

            // Clear weapon holder
            weapon_Holder.ClearWeaponHolder();

            // Setup holder size
            weapon_Holder.SetWeaponHolder(_currentLevel.ShooterRows, _currentLevel.ShooterColumns);

            // Fill holder with weapons
            weapon_Holder.FillIntoWeaponHolder(bullet_Service, weapon_Service, _currentLevel.ShooterTypes);
        }

        public void NextLevel()
        {
            event_Manager.OnGameStart.InvokeEvent(_currentLevelIndex + 1);
        }

        public bool HasNextLevel()
        {
            // Kiểm tra xem index tiếp theo có tồn tại trong danh sách Levels không
            return _gameLevel.Levels.Any(level => level.LevelIndex == _currentLevelIndex + 1);
        }

        ~LevelService()
        {
            UnsubscribeToEvents();
        }
    }
}
