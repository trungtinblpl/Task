using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;

namespace Blaster.Tutorial
{

    /// <summary>
    /// Quản lý Tutorial theo Level:
    ///     Hiện panel hướng dẫn
    ///     Tắt tutorial khi hoàn thành step
    /// </summary>

    [System.Serializable]
    public class TutorialStep
    {
        public int LevelIndex;
        public GameObject Panel;

        public Vector2 HolePosition;
        public Vector2 HoleSize;
        public Sprite HoleSprite;

        [Header("Settings")]
        public bool HideDarkPanelOnComplete = true;
    }

    public class TutorialService : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject darkPanel;
        [SerializeField] private RectTransform highlightHole;
        [SerializeField] private CanvasGroup darkPanelGroup;

        [Header("Animation Settings")]
        [SerializeField] private float fadeDuration = 0.5f;

        [Header("Tutorial Configurations")]
        [SerializeField] private List<TutorialStep> tutorialSteps;

        private TutorialStep _currentActiveStep;

        public void InitTutorial(int levelIndex)
        {
            foreach (var step in tutorialSteps)
            {
                if (step.Panel != null) step.Panel.SetActive(false);
            }

            _currentActiveStep = tutorialSteps.Find(s => s.LevelIndex == levelIndex);

            if (_currentActiveStep != null)
            {
                if (_currentActiveStep.Panel != null) _currentActiveStep.Panel.SetActive(true);

                if (darkPanel != null)
                {
                    darkPanel.SetActive(true);
                    // Reset Alpha về 1 khi bắt đầu Tutorial mới
                    if (darkPanelGroup != null) darkPanelGroup.alpha = 1f;
                }

                if (highlightHole != null)
                {
                    highlightHole.gameObject.SetActive(true);
                    highlightHole.anchoredPosition = _currentActiveStep.HolePosition;
                    highlightHole.sizeDelta = _currentActiveStep.HoleSize;

                    Image holeImage = highlightHole.GetComponent<Image>();
                    if (holeImage != null && _currentActiveStep.HoleSprite != null)
                    {
                        holeImage.sprite = _currentActiveStep.HoleSprite;
                    }
                }
            }
            else
            {
                CloseAll();
            }
        }

        public void CompleteTutorialStep(int levelIndex)
        {
            if (_currentActiveStep != null && _currentActiveStep.LevelIndex == levelIndex)
            {
                if (_currentActiveStep.Panel != null)
                    _currentActiveStep.Panel.SetActive(false);

                if (_currentActiveStep.HideDarkPanelOnComplete)
                {
                    FadeOutDarkPanel();
                }

                _currentActiveStep = null;
            }
        }

        private void FadeOutDarkPanel()
        {
            if (darkPanelGroup != null)
            {
                // Dùng DOTween để giảm Alpha về 0
                darkPanelGroup.DOFade(0, fadeDuration).OnComplete(() =>
                {
                    if (darkPanel != null) darkPanel.SetActive(false);
                    if (highlightHole != null) highlightHole.gameObject.SetActive(false);
                });
            }
            else
            {
                if (darkPanel != null) darkPanel.SetActive(false);
                if (highlightHole != null) highlightHole.gameObject.SetActive(false);
            }
        }

        // --- Các hàm tắt trước khi play---
        public void TutorialBasic() => CompleteTutorialStep(1);
        public void TutorialMerge() => CompleteTutorialStep(4);
        public void TutorialHeight() => CompleteTutorialStep(5);
        public void TutorialSuprise() => CompleteTutorialStep(8);
        public void TutorialPig() => CompleteTutorialStep(11);
        public void TutorialLink() => CompleteTutorialStep(16);
        public void TutorialPig_1() => CompleteTutorialStep(17);

        private void CloseAll()
        {
            if (darkPanel != null) darkPanel.SetActive(false);
            if (highlightHole != null) highlightHole.gameObject.SetActive(false);
            foreach (var step in tutorialSteps)
            {
                if (step.Panel != null) step.Panel.SetActive(false);
            }
        }
    }
}