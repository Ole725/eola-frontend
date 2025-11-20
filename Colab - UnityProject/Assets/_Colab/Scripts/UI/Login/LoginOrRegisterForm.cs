using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Colab;
using Mirror;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

namespace _Colab.Scripts.UI.Login
{
    public class LoginOrRegisterForm : UIPanel
    {
        // [SerializeField] private string domain = "https://127.0.0.1:8000";
        public TMP_Text headerText;
        public GameObject upperDivider;
        public GameObject lowerDivider;
        public Button loginButton;
        public Button registerButton;
        public Button cancelButton;
        public Button closeButton;
        public TMP_InputField usernameInput;
        public TMP_InputField emailInput;
        public TMP_InputField passwordInput;
        public TMP_InputField passwordRepeatInput;

        public VerticalLayoutGroup containerLayout;
        private string apiURL;
        [Header("Debug")] [SerializeField] private bool debug;

        private readonly string loginHeaderText = "Anmelden";
        private readonly string registerHeaderText = "Registrieren";

        private UserProfileSettings profileSettings;

        private List<TMP_InputField> loginFields;
        private List<TMP_InputField> registerFields;
        private int fieldIndexer;
        
        private bool loginSelected = true;
        private bool loginCorrect = false;
        private bool registerCorrect = false;


        private void Awake()
        {
            base.Awake();
            closeButton.onClick.AddListener(Application.Quit);
            registerButton.onClick.AddListener(OnRegisterClicked);
            loginButton.onClick.AddListener(OnLoginClicked);
            cancelButton.onClick.AddListener(OnCancelClicked);
        }

        private void OnCancelClicked()
        {
            ToggleLoginSetup();
        }
        private void Start()
        {
            ToggleLoginSetup();
            loginFields = new List<TMP_InputField> { emailInput, passwordInput };
            registerFields = new List<TMP_InputField> { emailInput, usernameInput, passwordInput, passwordRepeatInput };
        }

        private void Update()
        {
            if(Active)
            {
                loginCorrect = EnableLoginButtonWhenInputsFilled();
                registerCorrect = EnableRegisterButtonWhenInputsFilled();

                if (Input.GetKeyDown(KeyCode.Return))
                {
                    if (loginButton is { isActiveAndEnabled: true } && loginCorrect)
                    {
                        loginButton.onClick?.Invoke();
                    }
                    else if (registerButton is { isActiveAndEnabled: true } && registerCorrect)
                    {
                        registerButton.onClick?.Invoke();
                    }
                    else
                    {
                        return;
                    }
                    // (loginButton is { isActiveAndEnabled: true } ? loginButton : registerButton)?.onClick
                    //     .Invoke();
                }

                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    if (loginButton is { isActiveAndEnabled: true })
                    {
                        SelectInputField(loginFields);
                    }
                    else
                    {
                        SelectInputField(registerFields);
                    }
                }
            }
        }

        private bool EnableLoginButtonWhenInputsFilled()
        {
            var filledCorrectly = false;

            if (loginSelected)
            {
                bool emailFilled = !string.IsNullOrEmpty(emailInput.text) && IsEmailValid(emailInput.text);
                bool passwordFilled = !string.IsNullOrEmpty(passwordInput.text);

                loginButton.interactable = emailFilled && passwordFilled;

                filledCorrectly = emailFilled && passwordFilled;
            }

            return filledCorrectly;
        }

        private bool EnableRegisterButtonWhenInputsFilled()
        {
            var filledCorrectly = false;
            if (!loginSelected)
            {
                bool usernameFilled = !string.IsNullOrEmpty(usernameInput.text);
                bool emailFilled = !string.IsNullOrEmpty(emailInput.text) && IsEmailValid(emailInput.text);
                bool passwordFilled = !string.IsNullOrEmpty(passwordInput.text) && !string.IsNullOrEmpty(passwordRepeatInput.text) && passwordInput.text == passwordRepeatInput.text;

                bool allFieldsFilled = usernameFilled && emailFilled && passwordFilled;

                registerButton.interactable = allFieldsFilled;

                filledCorrectly = allFieldsFilled;
            }

            return filledCorrectly;
        }

        private bool IsEmailValid(string email)
        {
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, emailPattern);
        }

        private void SelectInputField(List<TMP_InputField> inputFields)
        {
            if (inputFields.Count <= fieldIndexer)
            {
                fieldIndexer = 0;
            }

            inputFields[fieldIndexer].Select();
            fieldIndexer++;
        }

        private void OnLoginClicked()
        {
            if (loginSelected)
                if (debug)
                {
                    gameObject.GetComponent<LoginOrRegisterForm>().headerText.text = "Anmeldung erfolgreich!";
                    GameStateManager.Instance.CurrentState = GameState.Offline;
                    EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                        new OpenPanelEventArgs(PanelID.MainMenu, null, true));
                    EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                        new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
                    MainManager.Instance.JoinGame();
                }
                else
                {
                    OnLoginSubmit();
                }
            else
                ToggleLoginSetup();
        }

        private void OnRegisterClicked()
        {
            if (loginSelected)
            {
                ToggleRegisterSetup();
            }
            else
            {
                OnRegisterSubmit();
            }
        }
        
        

        public void ToggleLoginSetup()
        {
            // Configure UI elements for login
            headerText.text = loginHeaderText;

            //Set Inputfields
            emailInput.gameObject.SetActive(true);
            passwordInput.gameObject.SetActive(true);
            loginButton.gameObject.SetActive(true);

            usernameInput.gameObject.SetActive(false);
            passwordRepeatInput.gameObject.SetActive(false);

            //Set Buttons and Divider
            upperDivider.SetActive(true);
            lowerDivider.SetActive(false);

            loginButton.gameObject.SetActive(true);
            cancelButton.gameObject.SetActive(false);

            loginButton.interactable = false;
            registerButton.interactable = true;


            if (EncryptedPlayerPrefs.HasKey("LoginEmail"))
            {
                emailInput.SetTextWithoutNotify(EncryptedPlayerPrefs.GetString("LoginEmail"));
            }

            if (EncryptedPlayerPrefs.HasKey("Password"))
            {
                passwordInput.SetTextWithoutNotify(EncryptedPlayerPrefs.GetString("Password"));
            }

            loginSelected = true;

            // Force layout update for UI
            ForceLayoutUpdate();

            fieldIndexer = 0;
        }

        public void ToggleRegisterSetup()
        {
            // Configure UI elements for login
            headerText.text = registerHeaderText;

            //Enable Login Fields and Buttons
            usernameInput.gameObject.SetActive(true);
            usernameInput.text = string.Empty;
            emailInput.gameObject.SetActive(true);
            emailInput.text = string.Empty;
            passwordInput.gameObject.SetActive(true);
            passwordInput.text = string.Empty;
            passwordRepeatInput.gameObject.SetActive(true);
            passwordRepeatInput.text = string.Empty;

            //Set Register Button
            registerButton.interactable = false;

            loginButton.gameObject.SetActive(false);
            upperDivider.SetActive(false);

            lowerDivider.SetActive(true);
            cancelButton.gameObject.SetActive(true);

            loginSelected = false;

            // Force layout update for UI
            ForceLayoutUpdate();

            fieldIndexer = 0;
        }

        private void ForceLayoutUpdate()
        {
            Canvas.ForceUpdateCanvases();
            containerLayout.enabled = false;
            containerLayout.enabled = true;
        }

        /// <summary>
        /// Handle the login submission.
        /// </summary>
        public void OnLoginSubmit()
        {
            LoginController loginController = gameObject.AddComponent<LoginController>();
            loginController.domain = Config.Instance.NetworkSettings.url;
            StartCoroutine(loginController.LoginRequest(emailInput.text, passwordInput.text));
        }


        /// <summary>
        /// Handle the registration submission.
        /// </summary>
        public void OnRegisterSubmit()
        {
            if (passwordRepeatInput.text == passwordInput.text)
            {
                RegisterController registerController = gameObject.AddComponent<RegisterController>();
                registerController.domain = Config.Instance.NetworkSettings.url;
                StartCoroutine(registerController.RegisterRequest(emailInput.text, usernameInput.text,
                    passwordInput.text));
            }
            else
            {
                headerText.text = "Passwörter stimmen nicht überein!";
            }
        }
    }
}