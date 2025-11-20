using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ReadyPlayerMe.AvatarCreator;
using ReadyPlayerMe.Core;
using UnityEngine;
using UnityEngine.UI;
using ReadyPlayerMe;
public class EndState : State
{
    public override StateType StateType =>  StateType.End;

    public override StateType NextState => throw new NotImplementedException();

    public override void ActivateState()
    {
        Debug.Log("Reached End State");
    }

    public override void DeactivateState()
    {
        Debug.Log("Deactivate End State");
    }

}
