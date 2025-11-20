using System;
using UnityEngine.Audio;

[Serializable]
public class VoiceChatSettings
{
    public int SampleSize = 100;
    public int Frequency = 16000;
    public PackageSendType PackageSendType;
    public AudioMixerGroup AudioMixerGroup;
}

public enum PackageSendType
{
    Reliable,
    Unreliable
}
