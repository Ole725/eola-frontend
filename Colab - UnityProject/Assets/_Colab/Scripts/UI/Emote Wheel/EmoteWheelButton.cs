
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Colab
{
    /// <summary>
    /// Controls the behavior of an emote button that triggers a dance animation on the player character.
    /// </summary>
    public class EmoteWheelButton : MonoBehaviour , IPointerClickHandler, IPointerEnterHandler,IPointerExitHandler
    {
        PlayerComponent localPlayerComponent;

        [SerializeField] Color selectedColor;
        [SerializeField] Color deselectedColor;

        [SerializeField] private EAnimationID animationdID; // Index specifying the dance animation to play.
        [SerializeField] private bool selected = false; // Indicates if the button is selected.

        Image imageComp;


        // Start is called before the first frame update
        void Start()
        {
            imageComp = GetComponent<Image>();
            if (imageComp != null)
            {
                imageComp.color = deselectedColor;
            }
            // Initialization code can be placed here if needed.
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, HandleLocalPlayerObjectSpawnedEvent);
        }

        void HandleLocalPlayerObjectSpawnedEvent(object obj)
        {
            localPlayerComponent = (PlayerComponent)obj;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if(localPlayerComponent!=null)
            {
                localPlayerComponent.PlayAnimation(animationdID);
                EmoteWheelController.Instance.ToggleEmoteWheel();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if(imageComp!=null)
            {
                imageComp.color = selectedColor;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (imageComp != null)
            {
                imageComp.color = deselectedColor;
            }
        }
    }
}