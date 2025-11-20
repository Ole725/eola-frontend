
using UnityEngine;
using UnityEngine.EventSystems;
namespace Colab
{
    /// <summary>
    /// Class to handle drag events on the avatar preview texture image and to forward it to any class subscribed
    /// </summary>
    public class AvatarPreviewTextureInputHandler : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        public void OnBeginDrag(PointerEventData eventData)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.AvatarPreviewTextureInteractionUpdate, new DragInputArgs(this.transform,DragState.BeginDrag,eventData));
        }

        public void OnDrag(PointerEventData eventData)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.AvatarPreviewTextureInteractionUpdate, new DragInputArgs(this.transform, DragState.Drag, eventData));
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.AvatarPreviewTextureInteractionUpdate, new DragInputArgs(this.transform, DragState.EndDrag, eventData));
        }
    }



}
