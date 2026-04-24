using System.Collections;
using TMPro;
using UnityEngine;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Small reusable panel for learning content and training warnings.
    /// Attach this to the root object of a world-space or screen-space hint panel.
    /// </summary>
    public sealed class UIHintPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;

        [Header("Behavior")]
        [Tooltip("Set to 0 to keep messages visible until Hide is called.")]
        [SerializeField] private float defaultAutoHideSeconds = 0f;

        private Coroutine hideRoutine;

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }
        }

        public void Show(string message)
        {
            ShowInfo("提示", message, defaultAutoHideSeconds);
        }

        public void Show(string message, float autoHideSeconds)
        {
            ShowInfo("提示", message, autoHideSeconds);
        }

        public void ShowInfo(string title, string message, float autoHideSeconds)
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            if (titleText != null)
            {
                titleText.text = title;
            }

            if (bodyText != null)
            {
                bodyText.text = message;
            }

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
                hideRoutine = null;
            }

            if (autoHideSeconds > 0f)
            {
                hideRoutine = StartCoroutine(HideAfter(autoHideSeconds));
            }
        }

        public void Hide()
        {
            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
                hideRoutine = null;
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Hide();
        }
    }
}
