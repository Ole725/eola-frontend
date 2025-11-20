using TMPro;
using UnityEngine;

namespace _Colab.Scripts.UI
{
    public class UITooltip : UIWindow
    {
        public TMP_Text value;

        /// <summary>
        /// Updates the tooltip value.
        /// </summary>
        /// <param name="text"></param>
        public void UpdateTooltipValue(string text)
        {
            value.text = text;
        }

        /// <summary>
        /// Toggles the tooltip on or off.
        /// </summary>
        /// <param name="state"></param>
        public void ToggleTooltip(bool state)
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            if (state)
            {
                canvasGroup.alpha = 1;
                canvasGroup.interactable = true;
            }
            else
            {
                canvasGroup.alpha = 0;
                canvasGroup.interactable = false;
            }
        }
    }
}