using System.Text;
using _Colab.Scripts.Utility;
using Colab;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab
{
    public class BackendUtility
    {
        public static void SetUserSettings(UserData userInfoObj)
        {
            if (!string.IsNullOrEmpty(userInfoObj.userSettings))
            {
                PlayerPrefs.SetString("UserSettings", userInfoObj.userSettings);
            }

            MainManager.Instance.UserProfileSettings.role = userInfoObj.roles[0];
            MainManager.Instance.UserProfileSettings.username = userInfoObj.Username;
            MainManager.Instance.UserProfileSettings.isActive = userInfoObj.isActive;
            MainManager.Instance.UserProfileSettings.email = userInfoObj.email;
            MainManager.Instance.UserProfileSettings.Save();
        }

        public static UnityWebRequest CreateUnityWebRequest(string jsonData, string apiURL)
        {
            var request = new UnityWebRequest(apiURL, "POST");
            var bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("accept", "application/json");
            return request;
        }

        public static UnityWebRequest CreateUnityGetWebRequest(string email, string domain)
        {
            var request = new UnityWebRequest(domain+ "/api/users?page=1&email="+email, "GET");
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("accept", "application/json");
            return request;
        }

        public static UnityWebRequest CreateUnityPatchWebRequest(string jsonData, string domain, string userId)
        {
            var request = new UnityWebRequest(domain+"/api/users/" + userId, "PATCH");
            var bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/merge-patch+json");
            request.SetRequestHeader("accept", "application/json");
            return request;
        }
        
        public static bool IsRequestError(UnityWebRequest request)
        {
            return request.result == UnityWebRequest.Result.ConnectionError ||
                   request.result == UnityWebRequest.Result.ProtocolError;
        }
    }
}