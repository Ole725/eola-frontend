using _Colab.Scripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

namespace _Colab.Scripts.AssetLibrary
{
    /// <summary>
    /// Class handling Hover Scaling the UI Buttons of the AssetLibraryObject Prefabs in the UI.
    /// </summary>
    public class HoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private float scaleFactor = 1.1f;
        private float duration = 0.2f;
        private Vector3 originalScale;


        void Start()
        {
            originalScale = transform.localScale; // Store the original scale
        }


        /// <summary>
        /// Scales the button up when the cursor enters the button.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            transform.DOScale(originalScale * scaleFactor, duration);
        }

        /// <summary>
        /// Scales the button down when the cursor exits the button.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOScale(originalScale, duration);
        }
    }

    /// <summary>
    /// Class handling the UI Panel of the AssetLibrary.
    /// </summary>
    public class AssetLibraryUIManager : UIWindow, IPointerEnterHandler, IPointerExitHandler
    {
        public static AssetLibraryUIManager Instance;

        [SerializeField] private GameObject previewPrefab;
        [SerializeField] private Transform contentArea;
        [SerializeField] public UITooltip instructionTooltip;
        [SerializeField] public UITooltip objectTooltip;
        [SerializeField] private Button closeButton;

        private bool localPlayerSpawned = true;
        public bool cursorOnWindow = false;


        private void Awake()
        {
            base.Awake();
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIWindow, OnCloseUIWindow);
            closeButton.onClick.AddListener(ToggleAssetLibraryUI);
        }

        private void Start()
        {
            objectTooltip.ToggleTooltip(false);
            instructionTooltip.ToggleTooltip(false);
        }


        #region Event Handlers
        private void OnCloseUIWindow(object obj)
        {
            CloseAssetLibraryUI();
        }
        private void OnLocalPlayerObjectSpawned(object args)
        {
            localPlayerSpawned = true;
            LoadPreviews();
        }
        private void OnLocalPlayerObjectDestroyed(object obj)
        {
            localPlayerSpawned = false;
            RemoveAllPreviews();
        }
        #endregion

        #region Public Functions
        /// <summary>
        /// Resets the tooltips to their default values.
        /// </summary>
        public void ResetTooltips()
        {
            objectTooltip.UpdateTooltipValue("");
            objectTooltip.ToggleTooltip(false);
            instructionTooltip.UpdateTooltipValue("");
            instructionTooltip.ToggleTooltip(false);
        }

        /// <summary>
        /// Toggles the AssetLibraryUI.
        /// </summary>
        public void ToggleAssetLibraryUI()
        {
            if (Active)
            {
                CloseAssetLibraryUI();
            }
            else
            {
                OpenAssetLibraryUI();
            }
        }

        /// <summary>
        /// Blocks the camera zoom when the cursor is on the AssetLibraryUI.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            cursorOnWindow = true;
            SimplePlayerMovement.Instance.BlockCameraZoom(true);
        }

        /// <summary>
        /// Unblocks the camera zoom when the cursor exits the AssetLibraryUI.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerExit(PointerEventData eventData)
        {
            cursorOnWindow = false;
            if(AssetLibraryManager.Instance.isPlacingPrefab) return;
            SimplePlayerMovement.Instance.BlockCameraZoom(false);
        }
        #endregion

        #region Private Functions
        private void LoadPreviews()
        {
            foreach (var asset in AssetLibraryManager.Instance.AssetLibrary.Assets)
            {
                var prefab = asset;
                if (prefab != null)
                {
                    CreatePreviewImage(prefab.gameObject);
                }
            }
        }
        private void CreatePreviewImage(GameObject prefab)
        {
            RuntimePreviewGenerator.OrthographicMode = true;
            RuntimePreviewGenerator.GenerateModelPreviewAsync((texture) =>
            {
                GameObject instantiatedPreview = Instantiate(previewPrefab, contentArea);
                Image imageComponent = instantiatedPreview.GetComponent<Image>();
                imageComponent.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                Button btn = instantiatedPreview.AddComponent<Button>();
                btn.onClick.AddListener(() => OnPrefabClicked(instantiatedPreview, prefab));

                // Add hover effect script
                instantiatedPreview.AddComponent<HoverEffect>();

            }, prefab.gameObject.transform, 180, 180, false, true);
        }
        private void RemoveAllPreviews()
        {
            foreach (Transform child in contentArea)
            {
                if(child) Destroy(child.gameObject);
            }
        }
        private void OnPrefabClicked(GameObject clickedPrefab, GameObject assetPrefab)
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.SpawnPlacementTestPrefab, assetPrefab);
        }
        private void OpenAssetLibraryUI()
        {
            Activate();
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.BuildMode);
        }
        private void CloseAssetLibraryUI()
        {
            Deactivate();
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Normal);
        }
        #endregion
    }
}
