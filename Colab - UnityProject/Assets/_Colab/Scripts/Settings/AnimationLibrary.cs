using AYellowpaper.SerializedCollections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimationLibrary", menuName = "Colab/Animation/AnimationLibrary",
    order = 1)]
public class AnimationLibrary : ScriptableObject
{
    public SerializedDictionary<EAnimationID, AnimationClip> AnimationLookup;

    public bool TryGetAnimationByID(EAnimationID ID, out AnimationClip clip)
    {
        if(AnimationLookup.ContainsKey(ID))
        {
            clip = AnimationLookup[ID];
            return true;
        }
        clip = null;
        return false;
    }

}


public enum EAnimationID
{
    None,
    Idle,
    Clap, 
    Wave, 
    Dance,
    Thumbs_up, 
    I_dont_know, 
    Thumbs_down,
}
