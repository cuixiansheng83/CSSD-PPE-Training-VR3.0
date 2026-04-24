using UnityEngine;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Checks the configured PPE doffing order and hides avatar PPE after each correct step.
    /// Attach this to an empty scene object named DoffingManager or to the same object as TrainingFlowManager.
    /// </summary>
    public sealed class DoffingManager : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private PPETrainingManager ppeTrainingManager;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private UIHintPanel hintPanel;

        [Header("Configurable Doffing Sequence")]
        [Tooltip("Drag PPEItem objects here in the expected doffing order. Follow local infection-control SOP.")]
        [SerializeField] private PPEItem[] doffingSequence;

        [Header("Feedback")]
        [SerializeField] private bool showCorrectStepHint = true;

        public int CurrentStepIndex { get; private set; }
        public bool IsRunning { get; private set; }
        public int TotalSteps => doffingSequence == null ? 0 : doffingSequence.Length;
        public bool HasCompleted => TotalSteps > 0 && CurrentStepIndex >= TotalSteps;

        public void BeginTraining()
        {
            CurrentStepIndex = 0;
            IsRunning = true;

            if (TotalSteps == 0)
            {
                IsRunning = false;
                hintPanel?.Show("请先在 DoffingManager 中配置脱卸顺序。", 0f);
            }
        }

        public bool TrySelectItem(PPEItem selectedItem)
        {
            if (!IsRunning || selectedItem == null)
            {
                return false;
            }

            PPEItem expectedItem = doffingSequence[CurrentStepIndex];
            bool isCorrect = selectedItem.HasSameIdentity(expectedItem);
            scoreManager?.RecordDoffingStep(isCorrect);

            if (!isCorrect)
            {
                hintPanel?.Show("该步骤存在污染风险，请重新判断脱卸顺序。", 2.5f);
                return false;
            }

            ppeTrainingManager?.SetWornState(selectedItem, false);
            CurrentStepIndex++;

            if (HasCompleted)
            {
                IsRunning = false;
                hintPanel?.Show("脱卸训练完成，正在生成评分反馈。", 2f);
                return true;
            }

            if (showCorrectStepHint)
            {
                hintPanel?.Show($"脱卸正确：{selectedItem.DisplayName}", 1.5f);
            }

            return false;
        }
    }
}
