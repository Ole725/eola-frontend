
using System.Collections;
using _Colab.Scripts.UI;
using _Colab.Scripts.UI.Login;
using Colab;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab
{
    public class RegisterController : MonoBehaviour
    {
        public string apiURL;
        public string domain;

        // ReSharper disable Unity.PerformanceAnalysis
        /// <summary>
        /// Send a registration request to the remote API.
        /// </summary>
        public IEnumerator RegisterRequest(string email, string username, string password)
        {
            apiURL = $"{domain}/api/users";

            var registerData = new RegisterData
            {
                email = email,
                Username = username,
                plainPassword = password
            };

            var request = BackendUtility.CreateUnityWebRequest(JsonUtility.ToJson(registerData), apiURL);

            yield return request.SendWebRequest();

            if (BackendUtility.IsRequestError(request))
            {
                HandleRegistrationError(request);
            }
            else
            {
                HandleRegistrationSuccess(request);
            }
        }

        public void HandleRegistrationError(UnityWebRequest request)
        {
            if (request.responseCode == 422)
            {
                gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Email wurde bereits verwendet!";
            }
            else
            {
                gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Registrierung fehlgeschlagen!";
            }

            Debug.Log(request.downloadHandler.text);
            Debug.Log(request.responseCode);
            Debug.LogError("Registrierung Request Error: " + request.error);
        }

        public void HandleRegistrationSuccess(UnityWebRequest request)
        {
            gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Registrierung erfolgreich!";
            var responseJson = request.downloadHandler.text;
            Debug.Log("Registrierung response: " + responseJson);

            GameStateManager.Instance.CurrentState = GameState.Offline;

            var userInfoObj = JsonConvert.DeserializeObject<UserData>(responseJson);
            BackendUtility.SetUserSettings(userInfoObj);

            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.MainMenu, null, true));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
        }
    }
}