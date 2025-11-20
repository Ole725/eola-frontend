using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
[CreateAssetMenu(fileName = "Config", menuName = "Colab/Settings/Config",
    order = 1)]
public class Config : ScriptableObject
{

    static Config instance;
    public static Config Instance
    {
        get
        {
            if (instance == null)
            {
                foreach (Config entry in Resources.LoadAll("", typeof(Config)))
                {
                    instance = entry;
                    break;
                }
            }
            return instance;
        }
    }


    /* [RuntimeInitializeOnLoadMethod]
      private static void Init()
      {
          foreach (Config entry in Resources.LoadAll("", typeof(Config)))
          {
              instance = entry;
              break;
          }
      }
    */

    public AnimationLibrary AnimationLibrary;

    public AudioMixer MainAudioMixer;

    public DevelopmentSettings DevelopmentSettings;

    public VoiceChatSettings VoiceChatSettings = new VoiceChatSettings();

    public NetworkSettings NetworkSettings;
}
