using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[Serializable]
[CreateAssetMenu(fileName = "LocomotionBlendTree", menuName = "Colab/Animation/LocomotionBlendTree", order = 1)]
public class BlendTreeObject : ScriptableObject
{
    public List<BlendTreeEntry2D> BlendTreeEntrys = new List<BlendTreeEntry2D>();

    public PlayableBlendTree InitizalizeBlendTree(PlayableGraph playableGraph)
    {
        return new PlayableBlendTree(this, playableGraph);
    }

}

[Serializable]
public class PlayableBlendTree
{

    public string Name;
    public AnimationMixerPlayable Mixer;
    public List<AnimationClipPlayable> Playables = new List<AnimationClipPlayable>();
    BlendTreeObject BlendTreeObject;

    List<BlendTreeEntry2D> Entrys;
    List<float> Weights;
    float Damper = 0;

    public PlayableBlendTree(BlendTreeObject blendTreeObj, PlayableGraph playableGraph)
    {
        this.BlendTreeObject = blendTreeObj;
        this.Weights = new List<float>();
        this.Entrys = new List<BlendTreeEntry2D>();

        Mixer = AnimationMixerPlayable.Create(playableGraph, this.BlendTreeObject.BlendTreeEntrys.Count);
        for (int i = 0; i < this.BlendTreeObject.BlendTreeEntrys.Count; i++)
        {
            Entrys.Add(this.BlendTreeObject.BlendTreeEntrys[i]);
            Weights.Add(0);
            AnimationClipPlayable tempPlayable = AnimationClipPlayable.Create(playableGraph, this.BlendTreeObject.BlendTreeEntrys[i].Animation);
            playableGraph.Connect(tempPlayable, 0, Mixer, i);
            Playables.Add(tempPlayable);
        }
        Name = this.BlendTreeObject.name;
        CalculateWeights(Vector2.zero);

    }
    public void UpdateBlendTree(float PosX, float PosY, float deltaTime,float damping = 0)
    {
        CalculateWeights(new Vector2(PosX, PosY));
        ApplyWeights(deltaTime,damping);
    }
    public void UpdateBlendTree(Vector2 value, float deltaTime, float damping = 0)
    {
        CalculateWeights(value);
        ApplyWeights(deltaTime, damping);
    }


    void ApplyWeights(float deltaTime,float damping = 0)
    {
        float currentWeight;
        for (int i = 0; i < Weights.Count; ++i)
        {
            if (damping != 0)
            {
                currentWeight = Mixer.GetInputWeight(i);
                currentWeight = Mathf.Lerp(currentWeight, Weights[i], deltaTime * damping);
                if (Mathf.Abs(currentWeight - Weights[i]) < 0.001)
                {
                    currentWeight = Weights[i];
                }
                Mixer.SetInputWeight(i, currentWeight);
            }
            else
            {
                Mixer.SetInputWeight(i, Weights[i]);
            }
        }
    }

    public void CalculateWeights(Vector2 sample_point)
    {
        float total_weight = 0.0f;
        for (int i = 0; i < Entrys.Count; ++i)
        {
            // Calc vec i -> sample
            Vector2 point_i = Entrys[i].Threshold;
            Vector2 vec_is = sample_point - point_i;
            float weight = 1.0f;

            for (int j = 0; j < Entrys.Count; ++j)
            {
                if (j == i)
                    continue;

                // Calc vec i -> j
                Vector2 vec_ij = Entrys[j].Threshold - point_i;

                // Calc Weight
                float lensq_ij = Vector2.Dot(vec_ij, vec_ij);
                float new_weight = Vector2.Dot(vec_is, vec_ij) / lensq_ij;
                new_weight = 1.0f - new_weight;
                new_weight = Mathf.Clamp01(new_weight);

                weight = Mathf.Min(weight, new_weight);
            }
            Weights[i] = weight;
            total_weight += weight;
        }
        for (int i = 0; i < Entrys.Count; ++i)
        {
            Weights[i] = Weights[i] / total_weight;
        }
    }
    public void Clear()
    {
        //Debug.Log("CleanUp Blend tree" + Name);
        Playable aP;
        for (int i = 0; i < Mixer.GetInputCount(); i++)
        {
            aP = Mixer.GetInput(i);
            Mixer.DisconnectInput(i);
            if (aP.IsValid())
            {
                aP.Destroy();
            }
        }
        if (Mixer.IsValid())
        {
            Mixer.Destroy();
        }
    }

    public void SetTime(double time)
    {
        for (int i = 0; i < Playables.Count; i++)
        {
            Playables[i].SetTime(time);
        }
    }
    
}




[Serializable]
public class BlendTreeEntry2D
{
    public Vector2 Threshold;
    public AnimationClip Animation;
}