using UnityEngine;

namespace CSSD.PPETrainingVR
{
    public enum TrainingMode
    {
        Learning,
        Donning,
        Doffing,
        Result
    }

    /// <summary>
    /// Coordinates learning, donning, doffing, and scoring. Attach this to a root scene
    /// object named TrainingFlowManager and wire the manager references in the Inspector.
    /// </summary>
    public sealed class TrainingFlowManager : MonoBehaviour
    {
        [Header("Core Managers")]
        [SerializeField] private PPETrainingManager ppeTrainingManager;
        [SerializeField] private DonningManager donningManager;
        [SerializeField] private DoffingManager doffingManager;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private UIHintPanel hintPanel;

        [Header("Mode UI Roots")]
        [SerializeField] private GameObject learningRoot;
        [SerializeField] private GameObject donningRoot;
        [SerializeField] private GameObject doffingRoot;
        [SerializeField] private GameObject resultRoot;

        [Header("Startup")]
        [SerializeField] private bool startInLearningMode = true;

        public TrainingMode CurrentMode { get; private set; }

        private void Awake()
        {
            ppeTrainingManager ??= GetComponent<PPETrainingManager>();
            donningManager ??= GetComponent<DonningManager>();
            doffingManager ??= GetComponent<DoffingManager>();
            scoreManager ??= GetComponent<ScoreManager>();
            hintPanel ??= GetComponentInChildren<UIHintPanel>(true);

            ppeTrainingManager?.Initialize(this);
        }

        private void Start()
        {
            if (startInLearningMode)
            {
                BeginLearningMode();
            }
        }

        public void HandlePPESelection(PPEItem item)
        {
            switch (CurrentMode)
            {
                case TrainingMode.Learning:
                    ppeTrainingManager?.ShowLearningInfo(item);
                    break;
                case TrainingMode.Donning:
                    if (donningManager != null && donningManager.TrySelectItem(item))
                    {
                        BeginDoffingMode();
                    }
                    break;
                case TrainingMode.Doffing:
                    if (doffingManager != null && doffingManager.TrySelectItem(item))
                    {
                        FinishTraining();
                    }
                    break;
                case TrainingMode.Result:
                    break;
            }
        }

        public void BeginLearningMode()
        {
            CurrentMode = TrainingMode.Learning;
            ToggleModeRoots(learning: true, donning: false, doffing: false, result: false);
            ppeTrainingManager?.SetItemsInteractable(true);
            hintPanel?.Show("请选择任意防护用品，查看用途、防护部位和注意事项。", 0f);
        }

        public void BeginDonningMode()
        {
            CurrentMode = TrainingMode.Donning;
            ToggleModeRoots(learning: false, donning: true, doffing: false, result: false);

            ppeTrainingManager?.ResetWornVisuals();
            ppeTrainingManager?.SetItemsInteractable(true);
            scoreManager?.StartTimer();
            donningManager?.BeginTraining();
            hintPanel?.Show("请按正确顺序选择需要穿戴的个人防护用品。", 0f);
        }

        public void BeginDoffingMode()
        {
            CurrentMode = TrainingMode.Doffing;
            ToggleModeRoots(learning: false, donning: false, doffing: true, result: false);

            doffingManager?.BeginTraining();
            hintPanel?.Show("请按正确顺序选择需要脱卸的个人防护用品。", 0f);
        }

        public void FinishTraining()
        {
            CurrentMode = TrainingMode.Result;
            ToggleModeRoots(learning: false, donning: false, doffing: false, result: true);

            ppeTrainingManager?.SetItemsInteractable(false);
            scoreManager?.ShowResult();
        }

        public void RestartTraining()
        {
            scoreManager?.ResetScore();
            ppeTrainingManager?.ResetWornVisuals();
            BeginLearningMode();
        }

        private void ToggleModeRoots(bool learning, bool donning, bool doffing, bool result)
        {
            if (learningRoot != null)
            {
                learningRoot.SetActive(learning);
            }

            if (donningRoot != null)
            {
                donningRoot.SetActive(donning);
            }

            if (doffingRoot != null)
            {
                doffingRoot.SetActive(doffing);
            }

            if (resultRoot != null)
            {
                resultRoot.SetActive(result);
            }
        }
    }
}
