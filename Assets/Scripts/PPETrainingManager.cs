using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Owns the PPE item registry, learning-mode content display, and avatar PPE visibility.
    /// Attach this to an empty scene object named PPETrainingManager.
    /// </summary>
    public sealed class PPETrainingManager : MonoBehaviour
    {
        [Header("PPE Registry")]
        [SerializeField] private PPEItem[] ppeItems;

        [Header("Learning UI")]
        [SerializeField] private UIHintPanel learningInfoPanel;

        [Header("Startup")]
        [SerializeField] private bool hideAllWornVisualsOnStart = true;

        public IReadOnlyList<PPEItem> Items => ppeItems;

        public void Initialize(TrainingFlowManager flowManager)
        {
            foreach (PPEItem item in ppeItems)
            {
                if (item == null)
                {
                    continue;
                }

                item.Bind(flowManager);
            }

            if (hideAllWornVisualsOnStart)
            {
                ResetWornVisuals();
            }
        }

        public PPEItem FindById(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            foreach (PPEItem item in ppeItems)
            {
                if (item != null && string.Equals(item.ItemId, itemId, System.StringComparison.Ordinal))
                {
                    return item;
                }
            }

            return null;
        }

        public void ShowLearningInfo(PPEItem item)
        {
            if (item == null || learningInfoPanel == null)
            {
                return;
            }

            StringBuilder body = new StringBuilder();
            body.AppendLine($"用途：{item.Purpose}");
            body.AppendLine($"防护部位：{item.ProtectedArea}");
            body.AppendLine($"注意事项：{item.AttentionNotes}");

            learningInfoPanel.ShowInfo(item.DisplayName, body.ToString(), 0f);
        }

        public void SetWornState(PPEItem item, bool isWorn)
        {
            if (item == null)
            {
                return;
            }

            item.SetWornVisual(isWorn);
        }

        public void SetAllWornState(bool isWorn)
        {
            foreach (PPEItem item in ppeItems)
            {
                if (item != null)
                {
                    item.SetWornVisual(isWorn);
                }
            }
        }

        public void ResetWornVisuals()
        {
            SetAllWornState(false);
        }

        public void SetItemsInteractable(bool interactable)
        {
            foreach (PPEItem item in ppeItems)
            {
                if (item != null)
                {
                    item.SetInteractable(interactable);
                }
            }
        }
    }
}
