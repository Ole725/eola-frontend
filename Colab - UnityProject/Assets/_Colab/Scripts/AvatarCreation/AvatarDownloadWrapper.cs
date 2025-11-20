using ReadyPlayerMe.Core;
using System;
using UnityEngine;

namespace Colab
{
    /// <summary>
    /// Wrapper class for the ready player me AvatarRenderLoader and AvatarObjectLoader to load preview render and avatar object all together
    /// </summary>
    public class AvatarDownloadWrapper
    {
        public bool LoadingAvatar { get; private set; }
        public bool LoadingPreviewImage { get; private set; }

        private AvatarObjectLoader avatarObjectLoader;
        private AvatarRenderLoader avatarRenderLoader;
        private string avatarUrl;
        AvatarPreset avatarPreset;
        Action<string, AvatarPreset> OnAvatarDataLoadSuccess;
        Action<string, string> OnAvatarDataLoadFailed;

        public AvatarDownloadWrapper(string AvatarUrl)
        {
            avatarUrl = AvatarUrl;
            avatarObjectLoader = new AvatarObjectLoader();
            avatarObjectLoader.AvatarConfig = AvatarLoaderSettings.LoadSettings().AvatarConfig;
            avatarObjectLoader.OnCompleted += OnAvatarLoadCompleted;
            avatarObjectLoader.OnFailed += OnAvatarLoadfailed;

            avatarRenderLoader = new AvatarRenderLoader();
            avatarRenderLoader.OnCompleted += OnAvatarRenderLoadCompleted;
            avatarRenderLoader.OnFailed += OnAvatarRenderLoadfailed;
            avatarPreset = new AvatarPreset(avatarUrl);
        }



        /// <summary>
        /// Starts the download for the avatar object and preview render for the ready player me avatar url specified in the constructor, callbacks are invoked depending on the result
        /// </summary>
        /// <param name="OnSucess"></param>
        /// <param name="OnFailure"></param>
        public void LoadAvatarData(Action<string, AvatarPreset> OnSucess, Action<string, string> OnFailure)
        {
            if (avatarPreset.AvatarProfileImage != null && avatarPreset.AvatarPrefab != null)
            {
                OnSucess?.Invoke(avatarUrl, avatarPreset);
            }
            else
            {
                if (avatarPreset.AvatarProfileImage == null)
                {
                    LoadingPreviewImage = true;
                    AvatarRenderSettings renderSettings = new AvatarRenderSettings();
                    renderSettings.Pose = RenderPose.Relaxed;
                    renderSettings.Background = new Color(0,0,0,0);
                    renderSettings.Camera = RenderCamera.Portrait;
                    avatarRenderLoader.LoadRender(avatarUrl, renderSettings);
                    OnAvatarDataLoadSuccess += OnSucess;
                    OnAvatarDataLoadFailed += OnFailure;
                }
                if (avatarPreset.AvatarPrefab == null)
                {
                    LoadingAvatar = true;
                    avatarObjectLoader.LoadAvatar(avatarUrl);
                    OnAvatarDataLoadSuccess += OnSucess;
                    OnAvatarDataLoadFailed += OnFailure;
                }
            }

        }

        /// <summary>
        /// Gets called once the avatar object download is complete, when the avatar render download is completed as well the OnAvatarDataLoadSuccess is invoked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void OnAvatarLoadCompleted(object sender, CompletionEventArgs args)
        {
            LoadingAvatar = false;
            avatarPreset.AvatarMetadata = args.Metadata;
            avatarPreset.AvatarPrefab = args.Avatar;
            if (!LoadingPreviewImage)
            {
                OnAvatarDataLoadSuccess?.Invoke(avatarUrl, avatarPreset);
            }
        }
        /// <summary>
        /// Gets called when the avatar object download fails and invokes the wrappers own onFailure callback
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void OnAvatarLoadfailed(object sender, FailureEventArgs args)
        {
            LoadingAvatar = false;
            OnAvatarDataLoadFailed?.Invoke(avatarUrl, args.Type + ": " + args.Message);
        }

        /// <summary>
        /// Gets called when the avatar render download completed, when the avatar object download is completed as well the OnAvatarDataLoadSuccess is invoked.
        /// </summary>
        /// <param name="render"></param>
        void OnAvatarRenderLoadCompleted(Texture2D render)
        {
            LoadingPreviewImage = false;
            avatarPreset.AvatarProfileImage = render;
            if (!LoadingAvatar)
            {
                OnAvatarDataLoadSuccess?.Invoke(avatarUrl, avatarPreset);
            }
        }
        /// <summary>
        /// Gets called when the avatar render download fails and invokes the wrappers own onFailure callback
        /// </summary>
        /// <param name="error"></param>
        /// <param name="errorMsg"></param>
        void OnAvatarRenderLoadfailed(FailureType error, string errorMsg)
        {
            LoadingPreviewImage = false;
            OnAvatarDataLoadFailed?.Invoke(avatarUrl, error.ToString() + ": " + errorMsg);
        }

    }
}