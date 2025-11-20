using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


namespace _Colab.Scripts.Utility
{
    /// <summary>
    /// A component that allows clickable links in a TextMeshPro text to open URLs when clicked.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class LinkOpener : MonoBehaviour, IPointerClickHandler
    {
        /// <summary>
        /// Handles the pointer click event to detect and open clickable links in the TextMeshPro text.
        /// </summary>
        /// <param name="eventData">The pointer event data associated with the click.</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            // Get the TextMeshPro component attached to this GameObject
            TMP_Text pTextMeshPro = GetComponent<TMP_Text>();

            // Find the index of the intersecting link at the clicked position
            int linkIndex = TMP_TextUtilities.FindIntersectingLink(pTextMeshPro, eventData.position, null);

            // If a link was clicked, open the corresponding URL
            if (linkIndex != -1)
            {
                TMP_LinkInfo linkInfo = pTextMeshPro.textInfo.linkInfo[linkIndex];

                // Open the URL associated with the clicked link
                Application.OpenURL(linkInfo.GetLinkID());
            }
        }
    }
}
