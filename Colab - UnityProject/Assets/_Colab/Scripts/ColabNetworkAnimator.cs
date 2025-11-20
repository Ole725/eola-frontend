using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.Playables;
using UnityEngine.Animations;
using AYellowpaper.SerializedCollections;
using System.Linq;
using System;

/// <summary>
/// This class is used to animate players on the network.
/// </summary>
public class ColabNetworkAnimator : NetworkBehaviour
{
    [SerializeField] float aniimationBlendTimes = 0.25f;
    [SerializeField] BlendTreeObject LocomotionBlendTree;

    PlayableGraph playableGraph;

    [SyncVar(hook = nameof(SetFullBodyAnimation))]
    EAnimationID LastFullBodyAnimation;

    [SyncVar(hook = nameof(SetUpperBodyAnimation))]
    EAnimationID LastUpperBodyAnimation;


    public SerializedDictionary<EAnimationLayers, AvatarMask> AnimationLayerMasks = new SerializedDictionary<EAnimationLayers, AvatarMask>();
    Dictionary<EAnimationLayers, AnimationLayer> AnimationLayers = new Dictionary<EAnimationLayers, AnimationLayer>();


    PlayableBlendTree LocomotionBlendTreePlayable;

    Vector3 PrevPosition;


    float CharacterControllerMovementSpeed = 5;

    [SyncVar(hook = nameof(SetisSitting))]
    public bool issitting;





    private void Start()
    {
        PrevPosition = transform.position;
        issitting = false;
    }

    private void Update()
    {
        if (LocomotionBlendTreePlayable != null)
        {
            Vector3 delta = transform.position - PrevPosition;
            PrevPosition = transform.position;
            delta = (delta / Time.deltaTime / CharacterControllerMovementSpeed);
            delta = transform.InverseTransformDirection(delta);
            if(issitting){
                LocomotionBlendTreePlayable.UpdateBlendTree(5, 5, Time.deltaTime, 5);
            }else{
                LocomotionBlendTreePlayable.UpdateBlendTree(Mathf.Clamp(delta.x, -1, 1), Mathf.Clamp(delta.z, -1, 1), Time.deltaTime, 5);
            }

        }
    }
    
    public bool MovementBlocked()
    {
        return AnimationLayers.ContainsKey(EAnimationLayers.FullBody) && AnimationLayers[EAnimationLayers.FullBody].CurrentlyPlayingAnimation;
    }

    public void SetCharacterControllerMovementSpeed(float characterControllerMovementSpeed)
    {
        CharacterControllerMovementSpeed = characterControllerMovementSpeed;
    }



    public void SetupAnimator(Animator outputAnimator)
    {
        if(playableGraph.IsValid())
        {
            playableGraph.Destroy();
            AnimationLayers.Clear();
        }

        playableGraph = PlayableGraph.Create("PlayerGraph_" + netId);
        // Add an AnimationPlayableOutput to the graph.
        var animOutput = AnimationPlayableOutput.Create(playableGraph, "AnimationOutput", outputAnimator);


        AnimationLayerMixerPlayable layerMixer = AnimationLayerMixerPlayable.Create(playableGraph);
        List<EAnimationLayers> animationLayers = AnimationLayerMasks.Keys.ToList();
        for (int i = 0; i < animationLayers.Count; i++)
        {
            if (!AnimationLayers.ContainsKey(animationLayers[i]))
            {
                AnimationLayer layer = new AnimationLayer(animationLayers[i] == EAnimationLayers.Locomotion ? 1 : 0, playableGraph, layerMixer);
                layerMixer.SetLayerMaskFromAvatarMask((uint)i, AnimationLayerMasks[animationLayers[i]]);
                AnimationLayers.Add(animationLayers[i], layer);
                if (animationLayers[i] == EAnimationLayers.Locomotion)
                {
                    LocomotionBlendTreePlayable = layer.AddBlendTree(LocomotionBlendTree);
                }


            }
        }
        animOutput.SetSourcePlayable(layerMixer);


        playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        playableGraph.Play();
    }



    void SetUpperBodyAnimation(EAnimationID prevValue, EAnimationID newValue)
    {
        Debug.Log("SetUpperBodyAnimation called on " + gameObject.name);
        if (newValue != EAnimationID.None)
        {
            PlayAnimation(newValue, 1, EAnimationLayers.UpperBody);
        }
    }
    void SetFullBodyAnimation(EAnimationID prevValue, EAnimationID newValue)
    {
        Debug.Log("SetFullBodyAnimation called on " + gameObject.name);
        if (newValue != EAnimationID.None)
        {
            PlayAnimation(newValue, 1, EAnimationLayers.FullBody);
        }
    }

    void SetisSitting(bool oldValou, bool newValue){
        Debug.Log("isSitting value" + newValue);
        issitting = newValue;
    }

    public void PlayAnimation(EAnimationID animationID, float playbackSpeed = 1, EAnimationLayers onLayer = EAnimationLayers.FullBody, Action onAnimationFinished = null)
    {
        AnimationClip tmp;
        if (Config.Instance.AnimationLibrary.TryGetAnimationByID(animationID, out tmp))
        {
            if (isLocalPlayer)
            {
                switch (onLayer)
                {
                    case EAnimationLayers.UpperBody:
                        LastUpperBodyAnimation = animationID;
                        break;
                    case EAnimationLayers.FullBody:
                        LastFullBodyAnimation = animationID;
                        break;
                }
            }

            StartCoroutine(PlayAnimationCoroutine(tmp, playbackSpeed, onLayer, onAnimationFinished));

        }
        else
        {
            Debug.LogError("Animation Library doesn't contain animation of ID: " + animationID);
        }
    }


    IEnumerator PlayAnimationCoroutine(AnimationClip animation, float playbackSpeed = 1, EAnimationLayers onLayer = EAnimationLayers.FullBody, Action onAnimationFinished = null)
    {
        if (AnimationLayers.ContainsKey(onLayer))
        {
            if (AnimationLayers[onLayer].AnimationCoroutine != null)
            {
                StopCoroutine(AnimationLayers[onLayer].AnimationCoroutine);
            }

            AnimationLayers[onLayer].AnimationCoroutine = StartCoroutine(AnimationLayers[onLayer].PlayAnimation(animation, playbackSpeed, aniimationBlendTimes, onAnimationFinished));
            yield return AnimationLayers[onLayer].AnimationCoroutine;
            if (isLocalPlayer)
            {
                switch (onLayer)
                {
                    case EAnimationLayers.UpperBody:
                        LastUpperBodyAnimation = EAnimationID.None;
                        break;
                    case EAnimationLayers.FullBody:
                        LastFullBodyAnimation = EAnimationID.None;
                        break;
                }
            }
        }
    }



}


public enum EAnimationLayers
{
    Locomotion = 0,
    FullBody = 1,
    UpperBody = 2,
}

public class AnimationLayer
{
    public float TargetWeight;
    public float CurrentWeight;
    public AnimationMixerPlayable OutputMixer;
    public Coroutine AnimationCoroutine;

    //  Dictionary<AnimationClip, AnimationData> CachedAnimations = new Dictionary<AnimationClip, AnimationData>();
    PlayableGraph parentGraph;
    AnimationLayerMixerPlayable parentLayerMixer;
    int layerInputIndex;


    public bool CurrentlyPlayingAnimation
    {
        get; private set;
    }

    public AnimationLayer(float Weight, PlayableGraph graph, AnimationLayerMixerPlayable layerMixer)
    {
        OutputMixer = AnimationMixerPlayable.Create(graph);
        parentLayerMixer = layerMixer;
        layerInputIndex = parentLayerMixer.AddInput(OutputMixer, 0, Weight);
        TargetWeight = Weight;
        CurrentWeight = Weight;
        parentGraph = graph;
    }

    public IEnumerator PlayAnimation(AnimationClip clip, float playbackSpeed = 1, float fadeInTime = 0.25f, Action onAnimationFinished = null)
    {
        Debug.Log("Mixer inputcount: " + OutputMixer.GetInputCount());
        Dictionary<int, float> InputsToFadeOut = new Dictionary<int, float>();
        for (int i = 0; i < OutputMixer.GetInputCount(); i++)
        {
            if (OutputMixer.GetInputWeight(i) > 0 && OutputMixer.GetInput(i).IsValid())
            {
                InputsToFadeOut.Add(i, OutputMixer.GetInputWeight(i));
            }
        }

        CurrentlyPlayingAnimation = true;
        AnimationClipPlayable newPlayable = AnimationClipPlayable.Create(parentGraph, clip);
        int newPlayableIndex = OutputMixer.AddToFreeInput(newPlayable, 0, InputsToFadeOut.Count != 0 ? 0 : 1);

        Debug.Log("Add new playable at: " + newPlayableIndex);


        newPlayable.SetTime(0);
        newPlayable.SetSpeed(playbackSpeed);
        newPlayable.Play();




        float animationLength = clip.length / playbackSpeed;
        float timer = 0;
        float layerStartWeight = parentLayerMixer.GetInputWeight(layerInputIndex);






        //FADE LAYER
        while (timer < animationLength)
        {
            // FADE IN
            if (timer <= fadeInTime)
            {
                float fadeInLerpValue = Mathf.InverseLerp(0, fadeInTime, timer);
                // FADE IN LAYER
                parentLayerMixer.SetInputWeight(layerInputIndex, Mathf.Lerp(layerStartWeight, 1, fadeInLerpValue));

                if (InputsToFadeOut.Count != 0)
                {
                    // FADE IN ANIMATION
                    OutputMixer.SetInputWeight(newPlayableIndex, Mathf.Lerp(0, 1, fadeInLerpValue));
                    // FADE OUT OTHER AIMATIONS
                    foreach (var entry in InputsToFadeOut)
                    {
                        OutputMixer.SetInputWeight(entry.Key, Mathf.Lerp(entry.Value, 0, fadeInLerpValue));
                    }
                }
            }// FADE OUT LAYER
            else if (timer > (animationLength - fadeInTime))
            {
                parentLayerMixer.SetInputWeight(layerInputIndex, Mathf.InverseLerp(animationLength, animationLength - fadeInTime, timer));
            }


            yield return new WaitForEndOfFrame();
            timer += Time.deltaTime;

        }

        Debug.Log("Finished Animation on  " + layerInputIndex);

        for (int i = 0; i < OutputMixer.GetInputCount(); i++)
        {
            Playable tmp = OutputMixer.GetInput(i);
            if (tmp.IsValid())
            {
                tmp.Destroy();
            }
        }
        parentLayerMixer.SetInputWeight(layerInputIndex, 0);
        CurrentlyPlayingAnimation = false;
        onAnimationFinished?.Invoke();
    }


    public PlayableBlendTree AddBlendTree(BlendTreeObject blendTree)
    {
        PlayableBlendTree playableBlendTree = blendTree.InitizalizeBlendTree(parentGraph);
        OutputMixer.AddInput(playableBlendTree.Mixer, 0, 1);
        return playableBlendTree;
    }
}

public class AnimationData
{
    public AnimationClipPlayable animationPlayable;
    public int MixerInputIndex;

    public AnimationData(AnimationClipPlayable animationPlayable, int mixerInputIndex)
    {
        this.animationPlayable = animationPlayable;
        MixerInputIndex = mixerInputIndex;
    }
}