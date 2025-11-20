using System;
using System.Collections.Generic;
using UnityEngine;

namespace Colab
{
    /// <summary>
    /// Controller for the avatar preview box which is used to display the selected avatar to the user
    /// </summary>
    public class AvatarPreviewBox : MonoBehaviour
    {
        public static AvatarPreviewBox Instance;

        [Header("Scene References")]
        [SerializeField] private Transform avatarPreviewCamera;
        [SerializeField] private Transform cameraPositionsParent;
        [SerializeField] private Transform halfBodyCameraPosition;
        [SerializeField] private Transform fullBodyCameraPosition;
        [SerializeField] private Transform faceCameraPosition;

        [Header("Settings")]
        [SerializeField]
        private float cameraPositonLerpSpeed = 5;
        [SerializeField]
        private float cameraRotationLerpSpeed = 5;


        // internally used helper variables
        CameraCaptureMode cameraCaptureMode;
        CameraCaptureMode CameraCaputeMode
        {
            get
            {
                return cameraCaptureMode;
            }
            set
            {
                if (cameraCaptureMode != value)
                {
                    cameraCaptureMode = value;
                    switch (cameraCaptureMode)
                    {
                        case CameraCaptureMode.HalfBodyCamera:
                            targetTransform = halfBodyCameraPosition;
                            break;
                        case CameraCaptureMode.FaceCamera:
                            targetTransform = faceCameraPosition;
                            break;
                        case CameraCaptureMode.FullBodyCamera:
                            targetTransform = fullBodyCameraPosition;
                            break;
                    }
                }
            }
        }
        private float targetYCameraRotation;
        Transform targetTransform;
        List<Action<string>> ListenersWaitingForLoad = new List<Action<string>>();
        Vector2 lastPreviewDragPos;
        float dragDelta;
        string previewAvatarUrl;
        GameObject PreviewAvatar
        {
            get
            {
                return previewAvatar;
            }
            set
            {
                if (previewAvatar != value)
                {
                    previewAvatar = value;
                    if (previewAvatar != null)
                    {
                        previewAvatar.transform.SetParent(this.transform);
                        previewAvatar.transform.localPosition = Vector3.zero;
                        previewAvatar.SetGameLayerRecursive(LayerMask.NameToLayer("AvatarPreview"));
                    }
                }
            }
        }
        GameObject previewAvatar;


        private void Awake()
        {
            Instance = this;
            targetTransform = fullBodyCameraPosition;
        }


        private void Start()
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.AvatarPreviewTextureInteractionUpdate, HandleAvatarPreviewTextureInteractionUpdate);
        }


        /// <summary>
        /// Loads and shows a avatar in the preview box depending on the ready player me url handed over, once the avatar preview is loaded, the callback is invoked.
        /// Furthermore a camera capture mode can be defined which controls the preview camera position.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="PreviewLoaded"></param>
        /// <param name="cameraPreviewSetting"></param>
        public void LoadAvatarPreview(string url, Action<string> PreviewLoaded, CameraCaptureMode cameraPreviewSetting)
        {
            GameObject tmp;
            if (UserAvatarManager.Instance.TryGetAvatarInstance(url, out tmp, OnSelectedAvatarLoaded))
            {
                ShowAvatarPreview(tmp, cameraPreviewSetting, url);
                PreviewLoaded?.Invoke(previewAvatarUrl);
            }
            else
            {
                previewAvatarUrl = url;
                ListenersWaitingForLoad.Add(PreviewLoaded);
            }

        }
        /// <summary>
        /// Shows an already loaded avatar thats handed to the method, optionally the according url to the avatar can be passed
        /// </summary>
        /// <param name="avatar"></param>
        /// <param name="cameraPreviewSetting"></param>
        /// <param name="avatarUrl"></param>
        public void ShowAvatarPreview(GameObject avatar, CameraCaptureMode cameraPreviewSetting, string avatarUrl = "")
        {
            Debug.Log("Show Avatar Preview for: " + avatar);
            targetYCameraRotation = 0;
            if (PreviewAvatar != null && !string.IsNullOrEmpty(previewAvatarUrl))
            {
                UserAvatarManager.Instance.PoolAvatar(previewAvatarUrl, PreviewAvatar);
            }
            CameraCaputeMode = cameraPreviewSetting;
            previewAvatarUrl = avatarUrl;
            PreviewAvatar = avatar;
        }

        /// <summary>
        /// Changes the preview camera position to face-cam, half-body, or full-body position
        /// </summary>
        public void SetCameraCaptureMode(CameraCaptureMode newMode)
        {
            CameraCaputeMode = newMode;
        }


        /// <summary>
        /// Handles the camera rotation controlled by the user when dragging the preview image
        /// </summary>
        /// <param name="args"></param>
        void HandleAvatarPreviewTextureInteractionUpdate(object args)
        {
            DragInputArgs inputArgs = ((DragInputArgs)args);
            switch (inputArgs.DragState)
            {
                case DragState.BeginDrag:
                    lastPreviewDragPos = ((DragInputArgs)args).EventData.position;
                    break;
                case DragState.Drag:
                    dragDelta = (lastPreviewDragPos - ((DragInputArgs)args).EventData.position).x;
                    lastPreviewDragPos = ((DragInputArgs)args).EventData.position;
                    targetYCameraRotation += (dragDelta * Time.deltaTime * 15);
                    break;
            }
        }

        /// <summary>
        /// Callback, which gets called once the <see cref="Colab.UserAvatarManager"/> finished loading the avatar that should be shown in the preview box.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="avatar"></param>
        void OnSelectedAvatarLoaded(string url, GameObject avatar)
        {
            if (url == previewAvatarUrl)
            {
                ShowAvatarPreview(avatar, CameraCaptureMode.FullBodyCamera, url);
                foreach (var entry in ListenersWaitingForLoad)
                {
                    entry?.Invoke(previewAvatarUrl);
                }
                ListenersWaitingForLoad.Clear();
            }
        }


        /// <summary>
        /// Handles the camera lerps
        /// </summary>
        private void Update()
        {
            if (PreviewAvatar != null)
            {

                /*
                avatarPreviewCamera.position = Vector3.Lerp(avatarPreviewCamera.position, targetTransform.position, Time.deltaTime * cameraPositonLerpSpeed);
                avatarPreviewCamera.rotation = Quaternion.Lerp(avatarPreviewCamera.rotation, targetTransform.rotation, Time.deltaTime * cameraRotationLerpSpeed);
                */
                avatarPreviewCamera.position = targetTransform.position;
                avatarPreviewCamera.rotation = targetTransform.rotation;
                cameraPositionsParent.rotation = Quaternion.Euler(0, targetYCameraRotation, 0);
            }
        }

    }
    /// <summary>
    /// Enum to define the current camera capture mode of the preview box camera
    /// </summary>
    public enum CameraCaptureMode
    {
        FullBodyCamera,
        HalfBodyCamera,
        FaceCamera
    }

}