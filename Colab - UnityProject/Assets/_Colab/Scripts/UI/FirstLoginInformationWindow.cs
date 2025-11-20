using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Colab.Scripts.UI
{
    public class FirstLoginInformationWindow : UIWindow
    {
        [Header("Button")]
        [SerializeField] private Button closeButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button fertigButton;

        private List<GameObject> pages = new List<GameObject>();
        private List<Toggle> toggles = new List<Toggle>();
        [SerializeField] private List<string> headertext;
        [SerializeField] private int currentPage;

        [SerializeField] private Transform pagesParent;
        [SerializeField] private Transform togglesParent;

        [SerializeField] private TextMeshProUGUI header;

        private new void Awake()
        {
            base.Awake();
            SetupPagesAndToggels();
            SetupButtons();
        }
        private void OnCloseButtonClicked()
        {
            Deactivate();
        }
        private void SetupButtons()
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(OnCloseButtonClicked);

            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextButtonClicked);

            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButtonClicked);

            fertigButton.onClick.RemoveAllListeners();
            fertigButton.onClick.AddListener(OnCloseButtonClicked);
        }

        private void SetupPagesAndToggels()
        {
            pages.Clear();
            toggles.Clear();


            foreach (Transform child in pagesParent)
            {
                pages.Add(child.gameObject);
            }

            for (int i = 0; i < pages.Count; i++)
            {
                if (pages[i] != null)
                    pages[i].SetActive(i == 0);
            }


            foreach (Transform child in togglesParent)
            {
                Toggle toggle = child.GetComponent<Toggle>();
                if (toggle != null)
                    toggles.Add(toggle);
            }

            for (int i = 0; i < toggles.Count; i++)
            {
                if (toggles[i] != null)
                    toggles[i].isOn = (i == 0);
            }

            currentPage = 0;

            DisableEnableAllChildren(backButton, false);
            replaceButtons(nextButton);
            DisableEnableAllChildren(nextButton, true);

        }
        private void replaceButtons(Button buttonToActivate)
        {
            if (buttonToActivate == fertigButton)
            {
                nextButton.gameObject.SetActive(false);
                fertigButton.gameObject.SetActive(true);
            }
            else
            {
                fertigButton.gameObject.SetActive(false);
                nextButton.gameObject.SetActive(true);
            }
        }

        private void OnNextButtonClicked()
        {
            toggles[currentPage].isOn = false;
            pages[currentPage].SetActive(false);
            currentPage++;
            toggles[currentPage].isOn = true;
            pages[currentPage].SetActive(true);
            header.SetText(headertext[currentPage]);


            nextButton.interactable = false;
            nextButton.interactable = true;

            if (currentPage == 1)
            {
                DisableEnableAllChildren(backButton, true);
            }

            if (currentPage == pages.Count - 1)
            {
                replaceButtons(fertigButton);
                DisableEnableAllChildren(fertigButton, true);
            }

        }
        private void OnBackButtonClicked()
        {
            toggles[currentPage].isOn = false;
            pages[currentPage].SetActive(false);
            currentPage--;
            toggles[currentPage].isOn = true;
            pages[currentPage].SetActive(true);
            header.SetText(headertext[currentPage]);

            backButton.interactable = false;
            backButton.interactable = true;

            if (currentPage == 0)
            {
                DisableEnableAllChildren(backButton, false);
            }

            if (currentPage == pages.Count - 2)
            {
                replaceButtons(nextButton);
                DisableEnableAllChildren(nextButton, true);

            }
        }

        public void DisableEnableAllChildren(Button button, bool enable)
        {
            button.interactable = enable;

            foreach (Transform child in button.transform)
            {

                if (child.gameObject.GetComponent<Image>() != null)
                {
                    Color color = child.gameObject.GetComponent<Image>().color;
                    color.a = enable ? 1f : 0f;
                    child.gameObject.GetComponent<Image>().color = color;
                }
                if (child.gameObject.GetComponent<Text>() != null)
                {
                    Color color = child.gameObject.GetComponent<Text>().color;
                    color.a = enable ? 1f : 0f;
                    child.gameObject.GetComponent<Text>().color = color;
                }
            }
        }

    }

}
