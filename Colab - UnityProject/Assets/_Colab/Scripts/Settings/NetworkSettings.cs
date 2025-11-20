using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "NetworkSettings ", menuName = "Colab/Settings/NetworkSettings ", order = 3)]
public class NetworkSettings : ScriptableObject
{
    public string url;
    public int maxPlayers;
}