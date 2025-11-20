using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Colab
{
    public struct DragInputArgs
    {
        public Transform DragTarget;
        public DragState DragState;
        public PointerEventData EventData;

        public DragInputArgs(Transform dragTarget, DragState dragState, PointerEventData eventData)
        {
            DragTarget = dragTarget;
            DragState = dragState;
            EventData = eventData;
        }
    }

    public enum DragState
    {
        BeginDrag,
        Drag,
        EndDrag
    }
}