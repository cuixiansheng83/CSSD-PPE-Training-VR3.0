using UnityEngine;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Checks the configured PPE donning order. Attach this to an empty scene object
    /// named DonningManager or to the same object as TrainingFlowManager.
    /// </summary>
    public sealed class DonningManager : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private PPETrainingManager ppeTrainingManager;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private UIHintPanel hintPanel;

        [Header("Configurable Donning Sequence")]
        [Tooltip("Drag PPEItem objects here in the expected donning order. Do not hard-code the order in code.")]
        [SerializeField] private PPEItem[] donningSequence;

        [Header("Feedback")]
        [SerializeField] private bool showCorrectStepHint = true;

        public int CurrentStepIndex { get; private set; }
        public bool IsRunning { get; private set; }
        public int TotalSteps => donningSequence == null ? 0 : donningSequence.Length;
        public bool HasCompleted => TotalSteps > 0 && CurrentStepIndex >= TotalSteps;

        public void BeginTraining()
        {
            CurrentStepIndex = 0;
            IsRunning = true;

            if (TotalSteps == 0)
            {
                IsRunning = false;
                hintPanel?.Show("请先在 DonningManager 中配置穿戴顺序。", 0f);
            }
        }

        public bool TrySelectItem(PPEItem selectedItem)
        {
            if (!IsRunning || selectedItem == null)
            {
                return false;
            }

            PPEItem expectedItem = donningSequence[CurrentStepIndex];
            bool isCorrect = selectedItem.HasSameIdentity(expectedItem);
            scoreManager?.RecordDonningStep(isCorrect);

            if (!isCorrect)
            {
                hintPanel?.Show("当前步骤不正确，请重新判断穿戴顺序。", 2.5f);
                return false;
            }

            ppeTrainingManager?.SetWornState(selectedItem, true);
            CurrentStepIndex++;

            if (HasCompleted)
            {
                IsRunning = false;
                hintPanel?.Show("穿戴训练完成，请进入脱卸训练。", 2f);
                return true;
            }

            if (showCorrectStepHint)
            {
                hintPanel?.Show($"穿戴正确：{selectedItem.DisplayName}", 1.5f);
            }

            return false;
        }
    }
}
