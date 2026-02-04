using Blaster.Bullet;
using Blaster.Grid;
using Blaster.Level;
using Blaster.Target;
using Blaster.Targets;
using Blaster.Weapon;
using Blaster.Event;
using Blaster.Sound;
using Blaster.Items;
using Blaster.Effect;
using Blaster.Tutorial;
using Blaster.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Blaster
{
    public class GameManager : MonoBehaviour
    {
        // Service
        [Header("Service")]
        private GridService grid_Service;
        private LevelService level_Service;
        private TargetService target_Service;
        private WeaponService weapon_Service;
        private WeaponHolder weapon_Holder;
        private BulletService bullet_Service;
        private EventManager event_Manager;
        private GameLevel game_Level;
        private GridColor grid_Color;

        // SO
        [Header("SO")]
        // [SerializeField] private TargetSO block_SO;
        [SerializeField] private TargetSO target_SO;
        [SerializeField] private GameLevel level_SO;
        [SerializeField] private WeaponSO weapon_SO;
        [SerializeField] private BulletSO bullet_SO;
        [SerializeField] private EffectSO effect_SO;
        [SerializeField] private List<TargetSO> allTargetSOs;

        // GameObject
        [Header("GameObject")]
        [SerializeField] private Transform grid_Container;
        [SerializeField] private TileView tile_prefab;
        [SerializeField] private List<Transform> _tagets;
        [SerializeField] private TargetView target_View;
        [SerializeField] private Transform weapon_Container;
        [SerializeField] private Transform stage_Container;
        [SerializeField] private ParticleSystem smoke_Particle;
        [SerializeField] private TutorialService tutorial_Service;

        [Header("Grid Color")]
        [SerializeField] private List<MeshRenderer> gridMeshRenderers;
        [SerializeField] private List<SpriteRenderer> gridSpriteRenderers;
        [SerializeField] private List<Material> gridMaterials;

        // Sound
        [Header("Sound")]
        [SerializeField] private Sound.SoundService sound_Service;
        [SerializeField] private Sound.SoundSO sound_SO;
        [SerializeField] private AudioSource SFX_AudioSource;
        [SerializeField] private AudioSource uiSound_AudioSource;

        // Effect
        [Header("Effect")]
        [SerializeField] private EffectService effect_Service;

        [Header("UI")]
        [SerializeField] private UIService ui_Service;

        [Header("Roots")]
        public Transform uiRoot;
        public Transform worldRoot;

        [Header("Items")]
        [SerializeField] private Items.ItemLvSO item_LvSO;
        // [SerializeField] private Items.ItemLvService item_LvService;

        [Header("LevelGroup")]
        [SerializeField] private Level.LevelUnlockConfigSO level_UnlockConfigSO;
        [SerializeField] private Level.LevelUnlockService level_UnlockService;

        private void Start()
        {
            CreateServices();
            InjectDependencies();
            event_Manager.OnGameStart.InvokeEvent(1);
        }

        private void CreateServices()
        {
            event_Manager = new Event.EventManager();
            sound_Service = new SoundService(sound_SO, SFX_AudioSource, uiSound_AudioSource);

            grid_Service = new GridService(4, 4, tile_prefab, grid_Container, allTargetSOs);
            target_Service = new TargetService(target_SO, smoke_Particle);
            level_Service = new LevelService(level_SO, grid_Container);
            effect_Service = new EffectService(effect_SO, uiRoot, worldRoot);
            weapon_Service = new WeaponService(weapon_SO, stage_Container);
            weapon_Holder = new WeaponHolder(2, 2, weapon_Container);
            bullet_Service = new BulletService(bullet_SO, sound_Service, effect_Service);
            // item_LvService = new Items.ItemLvService(item_LvSO);
            level_UnlockService = new Level.LevelUnlockService(level_UnlockConfigSO);
            grid_Color = new Grid.GridColor(gridMeshRenderers, gridSpriteRenderers);
        }

        private void InjectDependencies()
        {
            grid_Service.Init(target_Service, this, event_Manager);

            target_Service.Init(grid_Service, event_Manager, sound_Service);

            level_Service.Init(grid_Service, weapon_Service, bullet_Service,
            weapon_Holder, event_Manager, level_UnlockService,
            target_Service, tutorial_Service);

            weapon_Service.Init(bullet_Service, weapon_Holder, this,
            event_Manager, sound_Service, effect_Service, grid_Service,
            tutorial_Service);

            weapon_Holder.Init(weapon_Service);

            ui_Service.Init(event_Manager, level_Service, level_UnlockService,
             sound_Service, effect_Service, grid_Color, gridMaterials);
        }

        private void Update()
        {
            weapon_Service.Update();
            bullet_Service.UpdateAllBullets();
        }
    }
}

