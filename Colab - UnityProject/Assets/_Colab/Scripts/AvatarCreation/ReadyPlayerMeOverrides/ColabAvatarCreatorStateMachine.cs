using ReadyPlayerMe;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ColabAvatarCreatorStateMachine : AvatarCreatorStateMachine
{
    public void ResetState()
    {
        SetState(startingState);
       // ClearPreviousStates();
    }

    public override void GoToPreviousState()
    {
        if (previousStates.Count == 0)
        {
            // EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(PanelID.AvatarCreation, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, true));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
        }
        base.GoToPreviousState();
    }
}
