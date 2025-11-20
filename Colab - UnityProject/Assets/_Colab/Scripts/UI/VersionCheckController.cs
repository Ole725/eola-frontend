using System;
using System.Collections;
using System.Net;
using System.Text;
using _Colab.Scripts.Utility;
using JetBrains.Annotations;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab.Scripts.UI
{
    public class VersionCheckController : UIPanel
    {
        public static VersionCheckController Instance;

        private void Awake()
        {
            base.Awake();
            Instance = this;
        }
        
        public IEnumerator GetServerVersionNumber(Action<ServerConfig> versionCallback)
        {
            var apiURL = $"{Config.Instance.NetworkSettings.url}/api/server_configs/1";
            var request = CreateUnityGetWebRequest(apiURL);
            yield return request.SendWebRequest();

            if (IsRequestError(request))
            {
                versionCallback?.Invoke(new ServerConfig() { Error = true });
            }
            else
            {
                var config = JsonConvert.DeserializeObject<ServerConfig>(request.downloadHandler.text);
                versionCallback?.Invoke(new ServerConfig() { Error = false, version = config.version});
            }
        }

        public static UnityWebRequest CreateUnityGetWebRequest(string apiUrl)
        {
            var request = new UnityWebRequest(apiUrl, "GET");
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("accept", "application/json");
            return request;
        }
        
        public IEnumerator UpdateServerVersionNumber()
        {
            var settings = new ServerConfig()
            {
                version = Application.version,
            };
      
            var request = CreateUnityPatchWebRequest(JsonUtility.ToJson(settings));
            Debug.Log(JsonUtility.ToJson(settings));
            yield return request.SendWebRequest();
      
            if (IsRequestError(request))
            {
                Debug.Log("Server version update failed!");
            }
            else
            {
                Debug.Log("Server version updated: "+ Application.version);
            }
        }
        
        public UnityWebRequest CreateUnityPatchWebRequest(string jsonData)
        {
            var request = new UnityWebRequest($"{Config.Instance.NetworkSettings.url}/api/server_configs/1", "PATCH");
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

[Serializable]
public class ServerConfig
{
    public bool Error;
    public string version;
}