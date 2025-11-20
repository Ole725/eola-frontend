using System;
using System.Collections;
using System.Collections.Generic;
using _Colab.Scripts.UI;
using _Colab.Scripts.UI.Login;
using Colab;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab
{
    public class LoginController : MonoBehaviour
    {
        public string apiURL;
        public string domain;

        // ReSharper disable Unity.PerformanceAnalysis
        /// <summary>
        /// Send a login request to the remote API.
        /// </summary>
        public IEnumerator LoginRequest(string email, string password)
        {
            apiURL = $"{Config.Instance.NetworkSettings.url}/api/login_check";

            var loginData = new LoginData
            {
                username = email,
                password = password
            };

            var request = BackendUtility.CreateUnityWebRequest(JsonUtility.ToJson(loginData), apiURL);

            yield return request.SendWebRequest();

            if (BackendUtility.IsRequestError(request))
            {
                HandleLoginError(request);
            }
            else
            {
                HandleLoginSuccess(request, email);
                
                EncryptedPlayerPrefs.SetString("LoginEmail", email);
                EncryptedPlayerPrefs.SetString("Password", password);
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void HandleLoginError(UnityWebRequest request)
        {
            gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Zugangsdaten fehlerhaft!";
            Debug.Log(request);
            Debug.Log(request.responseCode);
            Debug.LogError("Login Request Error: " + request.error);
        }

        private void HandleLoginSuccess(UnityWebRequest request, string email)
        {
            MainManager.Instance.JoinGame();
            gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Anmeldung erfolgreich!";
            var responseJson = request.downloadHandler.text;
            Debug.Log("Login Response: " + responseJson);

            GameStateManager.Instance.CurrentState = GameState.Offline;

            StartCoroutine(GetUserDataByEmail(email));

            
            
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.MainMenu, null, true));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
        }

        private IEnumerator GetUserDataByEmail(string emailInputText)
        {
            var request = BackendUtility.CreateUnityGetWebRequest(emailInputText, Config.Instance.NetworkSettings.url);

            yield return request.SendWebRequest();
            var responseJson = request.downloadHandler.text;

            var userInfoObjList = JsonConvert.DeserializeObject<List<UserData>>(responseJson);
            var userInfoObj = userInfoObjList[0];
            BackendUtility.SetUserSettings(userInfoObj);
        }
    }
}

[Serializable]
public class Token
{
    public string token;
}