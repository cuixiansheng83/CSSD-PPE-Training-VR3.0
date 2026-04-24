using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Describes one personal protective equipment item and forwards ray/button clicks
    /// to the active training flow. Attach this to each PPE option object or UI button.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PPEItem : MonoBehaviour
    {
        [Header("PPE Identity")]
        [SerializeField] private string itemId = "";
        [SerializeField] private string displayName = "";

        [Header("Learning Content")]
        [TextArea(2, 5)]
        [SerializeField] private string purpose = "";

        [TextArea(2, 5)]
        [SerializeField] private string protectedArea = "";

        [TextArea(2, 5)]
        [SerializeField] private string attentionNotes = "";

        [Header("Optional Scene References")]
        [Tooltip("The visible PPE object on the virtual character. It is enabled after a correct donning step and disabled after a correct doffing step.")]
        [SerializeField] private GameObject wornVisual;

        [Tooltip("Optional UI Button used by flat canvases or world-space canvases.")]
        [SerializeField] private Button button;

        [Tooltip("Optional label that will show the PPE display name.")]
        [SerializeField] private TMP_Text label;

        private TrainingFlowManager flowManager;
        private bool isInteractable = true;

        public string ItemId => itemId;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? gameObject.name : displayName;
        public string Purpose => purpose;
        public string ProtectedArea => protectedArea;
        public string AttentionNotes => attentionNotes;

        private void Reset()
        {
            button = GetComponent<Button>();
            label = GetComponentInChildren<TMP_Text>();
            displayName = gameObject.name;
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = gameObject.name;
            }

            if (label != null)
            {
                label.text = DisplayName;
            }
        }

        public void Bind(TrainingFlowManager owner)
        {
            flowManager = owner;

            if (button != null)
            {
                button.onClick.RemoveListener(Select);
                button.onClick.AddListener(Select);
            }

            if (label != null)
            {
                label.text = DisplayName;
            }
        }

        /// <summary>
        /// Hook this method to Button.onClick or XR Simple Interactable Select Entered.
        /// </summary>
        public void Select()
        {
            if (!isInteractable)
            {
                return;
            }

            if (flowManager == null)
            {
                Debug.LogWarning($"PPEItem '{DisplayName}' has no TrainingFlowManager binding.", this);
                return;
            }

            flowManager.HandlePPESelection(this);
        }

        public void SetInteractable(bool interactable)
        {
            isInteractable = interactable;

            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        public void SetWornVisual(bool visible)
        {
            if (wornVisual != null)
            {
                wornVisual.SetActive(visible);
            }
        }

        public bool HasSameIdentity(PPEItem other)
        {
            if (other == null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return !string.IsNullOrWhiteSpace(itemId)
                && string.Equals(itemId, other.itemId, System.StringComparison.Ordinal);
        }
    }
}
