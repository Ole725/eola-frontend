using System;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab
{
    public class UserSettingsController : MonoBehaviour
    {
        public string apiURL;
        public string domain;

        public void SaveSettingsToBackend(UserProfileSettings profile)
          {
              var settings = new UserSettings
              {
                  userSettings = JsonUtility.ToJson(profile),
              };
      
              var request = BackendUtility.CreateUnityPatchWebRequest(JsonUtility.ToJson(settings),domain,profile.userId);
              Debug.Log(JsonUtility.ToJson(settings));
              request.SendWebRequest();
      
              if (BackendUtility.IsRequestError(request))
              {
                  HandleSaveError(request);
              }
              else
              {
                  HandleSaveSuccess(request);
              }
          }
          
          
          // ReSharper disable Unity.PerformanceAnalysis
          private void HandleSaveError(UnityWebRequest request)
          {
              Debug.LogError("Save Error: " + request.error);
          }
      
          private void HandleSaveSuccess(UnityWebRequest request)
          {
              var responseJson = request.downloadHandler.text;
              Debug.Log("Save Response: " + responseJson);
          }
          
        
    }
}
[Serializable]
public class UserSettings
{
    public string userSettings;
}