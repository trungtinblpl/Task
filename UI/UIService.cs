using Blaster.Event;
using Blaster.Level;
using Blaster.Items;
using Blaster.Sound;
using Blaster.Effect;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Blaster.Grid;
using Blaster.DOT;
using DG.Tweening;
using UnityEngine.EventSystems;

namespace Blaster.UI
{
    /// <summary>
    /// UI tiến trình level
    /// Win / Lose panel
    /// Unlock item & animation
    /// Visual đặc biệt theo level
    /// </summary>
    /// 
    public class UIService : MonoBehaviour
    {
        [System.Serializable]
        public class LevelVisualType
        {
            public int levelIndex;
            public bool isHard;
            public bool hasPig;
            public int materialIndex; // 0: Normal, 1: Hard, 2: Pig
            public List<Color> levelSpriteColors = new List<Color>();
        }

        // Service
        private EventManager event_Manager;
        private LevelService level_Service;
        // private ItemLvService item_LvService;
        private LevelUnlockService level_UnlockService;
        private SoundSO sound_SO;
        private SoundService sound_Service;
        private EffectSO effect_SO;
        private EffectService effect_Service;
        private GridColor grid_Color;
        private List<Material> _gridMaterials;
        private LevelSO level_SO;

        private bool _isPendingFailedPanel = false;


        [Header("Game Play")]
        [SerializeField] private TMPro.TMP_Text progress_LevelText;
        [SerializeField] private Image progress_Image;
        [SerializeField] private TMPro.TMP_Text Level_Text_percent;
        [SerializeField] private Image ui_Lv;

        [Header("Item Unlock UI")]
        [SerializeField] private GameObject magnet_Icon;
        [SerializeField] private GameObject magic_Icon;
        [SerializeField] private GameObject booster_Unlock_Panel;

        [Header("Next Level Panel")]
        [SerializeField] private Button next_LevelButton;
        [SerializeField] private GameObject panel_next_lv;
        [SerializeField] private TMPro.TMP_Text Level_Text;
        [SerializeField] private Image newLv_Image;
        [SerializeField] private Image Image_newLv_fill;
        [SerializeField] private Image Image_newLv;

        [Header("Hard Level")]
        [SerializeField] private Image SetHard_Image;
        [SerializeField] private Image Pig_Image;
        [SerializeField] private TMPro.TMP_Text pig_Count;
        [SerializeField] private GameObject frame;

        [Header("Configs")]
        [SerializeField] private List<LevelVisualType> specialLevels;

        [Header("Faile Level Panel")]
        [SerializeField] private GameObject panel_failed_lv;
        [SerializeField] private Button failed_LevelButton;
        [SerializeField] private TMPro.TMP_Text failed_Level_Text;
        [SerializeField] private GameObject OutOfSpace;


        [Header("Animation Settings")]
        [SerializeField] private float animDuration = 0.5f;

        private int level_Index;

        void Start()
        {
            next_LevelButton.onClick.AddListener(OnNextLevel);
            failed_LevelButton.onClick.AddListener(OnRestart);
        }

        public void Init(EventManager eventManager, LevelService levelService, LevelUnlockService levelUnlockService,
        SoundService soundService, EffectService effectService, GridColor gridColor,
        List<Material> gridMaterials)
        {
            event_Manager = eventManager;
            level_Service = levelService;
            // item_LvService = itemLvService;
            level_UnlockService = levelUnlockService;
            sound_Service = soundService;
            effect_Service = effectService;
            grid_Color = gridColor;
            _gridMaterials = gridMaterials;

            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            event_Manager.OnUpdateProgress.AddListener(SetProgress);
            event_Manager.OnGameStart.AddListener(OnGameStart);
            event_Manager.OnGameEnd.AddListener(OnGameEndResult);
            event_Manager.OnUpdateNewBlock.AddListener(SetNewBlock);
            event_Manager.OnUpdatePigCount.AddListener(PigCount);
        }
        private void UnsubscribeEvents()
        {
            event_Manager.OnUpdateProgress.RemoveListener(SetProgress);
            event_Manager.OnGameStart.RemoveListener(OnGameStart);
            event_Manager.OnGameEnd.RemoveListener(OnGameEndResult);
        }

        public void SetProgress(float progress)
        {
            progress_Image.fillAmount = progress;
        }

        public void SetNewBlock(float percent)
        {
            newLv_Image.fillAmount = percent;
            Level_Text_percent.text = (percent * 100f).ToString("0") + "%";
        }

        public void PigCount(int count)
        {
            if (count > 0)
            {
                pig_Count.text = count.ToString();
                pig_Count.color = new Color(1f, 0.5f, 0f);
            }
            else if (count == 0)
            {
                pig_Count.text = "✓";
                pig_Count.color = Color.green;
            }
        }

        /// <summary>
        /// Reset toàn bộ UI và setup visual cho level mới
        /// </summary>
        public void OnGameStart(int levelIndex)
        {
            level_Index = levelIndex;
            ResetUI(levelIndex);

            // Tìm cấu hình cho Level hiện tại
            LevelVisualType config = specialLevels.Find(x => x.levelIndex == levelIndex);

            UpdateLevelVisuals(config);
            UpdateItemUnlockVisibility(levelIndex);
        }

        private void UpdateItemUnlockVisibility(int levelIndex)
        {
            if (magnet_Icon != null) magnet_Icon.SetActive(levelIndex >= 10);
            if (magic_Icon != null) magic_Icon.SetActive(levelIndex >= 15);

            if (booster_Unlock_Panel != null)
            {
                bool shouldShowShowPanel = (levelIndex == 15);
                booster_Unlock_Panel.SetActive(shouldShowShowPanel);
            }
        }

        // Nút X
        public void CloseBoosterPanel(int index)
        {
            next_LevelButton.transform.DOKill();

            switch (index)
            {
                case 0:
                    if (booster_Unlock_Panel != null)
                        booster_Unlock_Panel.SetActive(false);
                    break;

                case 1:
                    if (OutOfSpace != null)
                    {
                        OutOfSpace.SetActive(false);

                        if (_isPendingFailedPanel == true)
                        {
                            _isPendingFailedPanel = false;
                            ActuallyShowFailedPanel();
                        }
                    }
                    break;

                default:
                    break;
            }
        }

        private void ResetUI(int levelIndex)
        {
            progress_Image.fillAmount = 0;
            progress_LevelText.text = levelIndex.ToString();
            panel_next_lv.SetActive(false);
            OutOfSpace.SetActive(false);
            panel_failed_lv.SetActive(false);

            if (ui_Lv != null)
            {
                ui_Lv.gameObject.SetActive(levelIndex >= 2);
            }
        }

        /// <summary>
        /// Cập nhật visual theo level:
        ///     Hard / Pig icon
        ///     Material sàn
        ///     Màu sprite & frame đặc biệt
        /// </summary>
        private void UpdateLevelVisuals(LevelVisualType config)
        {
            // Nếu không tìm thấy config, đây là Level bình thường
            bool isHard = config != null && config.isHard;
            bool hasPig = config != null && config.hasPig;
            int matIndex = config != null ? config.materialIndex : 0;

            // Cập nhật Icon (Hard/Pig)
            if (SetHard_Image != null) SetHard_Image.gameObject.SetActive(isHard);
            if (Pig_Image != null) Pig_Image.gameObject.SetActive(hasPig);

            // Cập nhật Màu sàn
            if (grid_Color != null && _gridMaterials != null && _gridMaterials.Count > matIndex)
            {
                grid_Color.ChangeMaterialGridPlatform(_gridMaterials[matIndex]);
            }

            if (grid_Color != null)
            {
                List<Color> targetColors = new List<Color>();

                // Màu cho Sprite 0 (Vị trí 0 trong list gridSpriteRenderers)
                Color sprite0Color;
                // Kiểm tra level_Index hiện tại
                if (level_Index == 9 || level_Index == 19)
                {
                    frame.SetActive(true);
                    ColorUtility.TryParseHtmlString("#5F4484", out sprite0Color); // Tím
                }
                else
                {
                    frame.SetActive(false);
                    ColorUtility.TryParseHtmlString("#69BBFA", out sprite0Color); // Xanh
                }
                targetColors.Add(sprite0Color);

                targetColors.Add(Color.black); // Luôn là màu đen

                grid_Color.ChangeColorsFromList(targetColors);
            }
        }

        /// <summary>
        /// Hiện bảng thắng, chạy animation và thanh tiến trình lv mới 
        /// </summary>
        public void ShowNextPanel()
        {
            sound_Service.PlayUISound(SoundType.WaveComplete);
            effect_Service.PlayEffect(EffectType.FireWork, Vector3.zero);

            // Delay 0.2s rồi chạy chuỗi Animation Victory
            DOVirtual.DelayedCall(1.2f, () =>
            {
                PlayWinAnimation();
            });
        }

        private void PlayWinAnimation()
        {
            panel_next_lv.SetActive(true);
            HandleUnlockItemProgress();

            Transform amonTransform = Image_newLv.transform.parent;
            Transform btnTransform = next_LevelButton.transform;
            Vector3 amonFinalPos = amonTransform.localPosition;

            Level_Text_percent.gameObject.SetActive(true);
            Level_Text_percent.transform.localScale = Vector3.one;
            Level_Text.text = level_Index.ToString();

            // CHẠY CHUỖI HIỆU ỨNG THÔNG QUA HELPER
            Sequence winSeq = DOTween.Sequence();

            // AmonFill trượt lên
            winSeq.Append(VisualEffectHelper.SlideUp(amonTransform, amonFinalPos, -1200f, 1f));

            // Chạy số phần trăm song song
            winSeq.Join(DOVirtual.DelayedCall(0.3f, () =>
            {
                float targetPercent = level_UnlockService.GetProgressPercentByLevel(level_Index);
                float lastLevelPercent = (level_Index > 1) ? level_UnlockService.GetProgressPercentByLevel(level_Index - 1) : 0f;
                float startPercent = (lastLevelPercent >= 1f) ? 0f : lastLevelPercent;

                // Thanh Fill
                newLv_Image.fillAmount = startPercent;
                newLv_Image.DOFillAmount(targetPercent, 1.2f).SetEase(Ease.OutQuad);

                // Chạy số phần trăm 
                VisualEffectHelper.AnimateTextCounter(Level_Text_percent, startPercent * 100f, targetPercent * 100f, 1.2f, () =>
                        {
                            if (targetPercent >= 0.99f)
                            {
                                VisualEffectHelper.PlayScaleDown(Level_Text_percent.transform);
                                VisualEffectHelper.PlaySuccessBling(Image_newLv_fill.transform);
                            }
                        });
            }));

            // Nút Next
            winSeq.Append(VisualEffectHelper.PlayUIBounceIn(btnTransform, 0.8f));
        }

        private void HandleUnlockItemProgress()
        {
            Sprite[] newItemSprite = level_UnlockService.GetItemSpriteByLevel(level_Index);
            float percent = level_UnlockService.GetProgressPercentByLevel(level_Index);
            float startPercent = (level_Index > 1) ? level_UnlockService.GetProgressPercentByLevel(level_Index - 1) : 0f;
            if (startPercent >= 1f) startPercent = 0f;

            if (newItemSprite != null && newItemSprite.Length > 0)
            {
                if (percent < 1f)
                {
                    newLv_Image.sprite = newItemSprite[0];
                    Image_newLv_fill.sprite = newItemSprite[0];
                    Image_newLv.sprite = newItemSprite[1];
                    Level_Text_percent.gameObject.SetActive(true);
                    Image_newLv_fill.rectTransform.localScale = Vector3.one * 1f;
                }
                else
                {
                    newLv_Image.sprite = newItemSprite[0];
                    Image_newLv_fill.sprite = newItemSprite[3];
                    Image_newLv.sprite = newItemSprite[2];
                }
            }
        }

        /// <summary>
        /// Hiện panel OutOfSpace trước, sau đó hiện bảng thua
        /// </summary>
        public void ShowFailedPanel()
        {
            DOVirtual.DelayedCall(0.3f, () =>
            {
                if (OutOfSpace != null)
                {
                    OutOfSpace.SetActive(true);

                    // Dùng Helper hiện bảng OutOfSpace núng nính
                    VisualEffectHelper.PlayPanelFadeIn(OutOfSpace.transform, animDuration);

                    _isPendingFailedPanel = true;
                }
                else
                {
                    ActuallyShowFailedPanel();
                }
            });
        }

        private void ActuallyShowFailedPanel()
        {
            DOVirtual.DelayedCall(0.2f, () =>
            {
                panel_failed_lv.SetActive(true);
                failed_Level_Text.text = level_Index.ToString();

                if (ui_Lv != null) ui_Lv.gameObject.SetActive(false);

                VisualEffectHelper.PlayPanelFadeIn(failed_Level_Text.transform, animDuration);
                VisualEffectHelper.PlayTextHighlight(failed_Level_Text.transform);

                // Hiện nút Restart, hiệu ứng nảy Elastic và đập nhẹ liên tục
                VisualEffectHelper.PlayUIBounceIn(failed_LevelButton.transform, 1.0f);

                DOVirtual.DelayedCall(1.0f, () =>
                {
                    VisualEffectHelper.PlayPulse(failed_LevelButton.transform);
                });
            });

        }

        private void OnGameEndResult(bool isWin)
        {
            if (isWin)
            {
                ShowNextPanel();
            }
            else if (!isWin)
            {
                ShowFailedPanel();
            }
        }

        public void OnNextLevel()
        {
            if (level_Service.HasNextLevel())
            {
                // Nếu còn level tiếp theo thì load
                level_Service.NextLevel();
            }
            else
            {
                OnRestart();
            }
        }

        public void OnRestart()
        {
            event_Manager.OnGameStart.InvokeEvent(level_Index);
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        private void PlayNextLevelAnimation()
        {
            Level_Text.transform.localScale = Vector3.zero;
            Image_newLv.transform.localScale = Vector3.zero;
            next_LevelButton.transform.localScale = Vector3.zero;

            Sequence seq = DOTween.Sequence();

            seq.Append(Level_Text.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack));

            // Image hiện từ dưới lên
            seq.Append(newLv_Image.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutCubic));
            seq.Join(Image_newLv.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutCubic));

            // Nút Next hiện "nổi bọt" (Elastic)
            seq.Append(next_LevelButton.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutElastic));
        }

        // Hàm hiệu ứng cho Failed Panel
        private void PlayFailedAnimation()
        {
            panel_failed_lv.transform.localScale = Vector3.zero;
            panel_failed_lv.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack);
        }

        // Hàm hiệu ứng chạy phần trăm từ từ
        private void AnimateProgressUI(float startPercent, float targetPercent)
        {
            // Chạy thanh Fill 
            newLv_Image.DOKill();
            newLv_Image.fillAmount = startPercent;
            newLv_Image.DOFillAmount(targetPercent, 1.2f).SetEase(Ease.OutQuad);
        }

        // void Update()
        // {
        //     if (Input.GetMouseButtonDown(0))
        //     {
        //         PointerEventData eventData = new PointerEventData(EventSystem.current);
        //         eventData.position = Input.mousePosition;
        //         List<RaycastResult> results = new List<RaycastResult>();
        //         EventSystem.current.RaycastAll(eventData, results);

        //         foreach (var result in results)
        //         {
        //             Debug.Log("<color=yellow>UI bị chạm: </color>" + result.gameObject.name, result.gameObject);
        //         }
        //     }
        // }
    }


}
