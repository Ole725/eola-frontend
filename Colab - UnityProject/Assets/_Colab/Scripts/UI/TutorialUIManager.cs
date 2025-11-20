using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialUIManager : UIWindow
{
    public static TutorialUIManager Instance;
    [SerializeField] private KeyCode tutorialKey;

    private bool localPlayerSpawned = false;


    private void Awake()
    {
        base.Awake();
        Instance = this;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
    }

    private void OnLocalPlayerObjectSpawned(object obj)
    {
        localPlayerSpawned = true;
    }
    private void OnLocalPlayerObjectDestroyed(object obj)
    {
        localPlayerSpawned = false;
    }
    public void ToggleTutorialWindow()
    {
        if (Active)
        {
            Deactivate();
        }
        else
        {
            Activate();
        }
    }
}
