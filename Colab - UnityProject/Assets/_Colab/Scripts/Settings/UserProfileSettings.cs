using System;
using _Colab;
using _Colab.Scripts.UI;
using Colab;
using UnityEngine;


/// <summary>
/// Class to store user specific settngs
/// </summary>
[Serializable]
public class UserProfileSettings
{
    const string PlayerPrefsKey = "UserSettings";

    public string userId;
    
    public string isActive;
   
    public string avatarUrl;
    
    public string username;
    
    public string email;
    
    public string role;

    [Range(0, 1)] public float mouseSensivityX = .5f;

    [Range(0, 1)] public float mouseSensivityY = .5f;

    public bool muteMicrophone = true;

    public bool pushToTalkEnabled = true;

    [Range(0, 1)] public float sfxVolume = .5f;

    [Range(0, 1)] public float chatVolume = .5f;

    [Range(0, 1)] public float musicVolume = .5f;

    public int inputDeviceIndex = 0;

    public void Load()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKey))
        {
            UserProfileSettings loadedData = JsonUtility.FromJson<UserProfileSettings>(PlayerPrefs.GetString(PlayerPrefsKey));
            this.avatarUrl = loadedData.avatarUrl;
            this.username = loadedData.username;
            this.email = loadedData.email;
            this.role = loadedData.role;
            this.isActive = loadedData.isActive;
            this.userId = loadedData.userId;
            this.mouseSensivityX = loadedData.mouseSensivityX;
            this.mouseSensivityY = loadedData.mouseSensivityY;
            this.pushToTalkEnabled = loadedData.pushToTalkEnabled;
            this.sfxVolume = loadedData.sfxVolume;
            this.chatVolume = loadedData.chatVolume;
            this.musicVolume = loadedData.musicVolume;
            this.inputDeviceIndex = loadedData.inputDeviceIndex;
        }
    }
    public bool IsFirstTimeUser()
    {
        return !PlayerPrefs.HasKey(PlayerPrefsKey);
    }

    public void Save()
    {
        if (GameStateManager.Instance.CurrentState != GameState.LoggedOut)
        {
            UserSettingsController userSettingsController = new UserSettingsController();
            userSettingsController.SaveSettingsToBackend(this);
        }
        PlayerPrefs.SetString(PlayerPrefsKey, JsonUtility.ToJson(this));
        
    }
}
