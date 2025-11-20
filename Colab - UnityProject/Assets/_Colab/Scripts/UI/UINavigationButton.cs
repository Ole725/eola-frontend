using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UINavigationButton : Button
{
    [SerializeField]
    private PanelID OpenPanelOnClick;
    [SerializeField]
    private bool CloseOpenWindows;

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(OpenPanelOnClick,null, CloseOpenWindows)) ;
    }

}
