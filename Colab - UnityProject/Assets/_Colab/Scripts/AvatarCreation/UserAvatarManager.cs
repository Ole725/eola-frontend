
using ReadyPlayerMe.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using ReadyPlayerMe.Core.WebView;
using TMPro;

namespace Colab
{

    /// <summary>
    /// This class manages the user avatar and all avatar presets, as well as the downloads of avatars
    /// </summary>
    public class UserAvatarManager : MonoBehaviour
    {
        /// <summary>
        /// Static instance to make it globally accessible
        /// </summary>
        public static UserAvatarManager Instance;


        [Header("Asset References")]
        [SerializeField]
        private UrlConfig urlConfig;
        [SerializeField]
        private RuntimeAnimatorController femaleAnimatorController;
        [SerializeField]
        private Avatar femaleAvatarDefintion;
        [SerializeField]
        private RuntimeAnimatorController maleAnimatorController;
        [SerializeField]
        private Avatar maleAvatarDefintion;



        [Tooltip("List of male preset avatars for quick selection")]
        [SerializeField]
        public List<AvatarPreset> MalePresets = new List<AvatarPreset>();

        [Tooltip("List of female preset avatars for quick selection")]
        [SerializeField]
        public List<AvatarPreset> FemalePresets = new List<AvatarPreset>();


        /// <summary>
        /// The currently selected user avatar url
        /// </summary>
        public string UserAvatar
        {
            get
            {
                return userAvatar;
            }
            set
            {
                if (userAvatar != value)
                {
                    userAvatar = value;
                    MainManager.Instance.UserProfileSettings.avatarUrl = userAvatar;
                    MainManager.Instance.UserProfileSettings.Save();
                    EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.SelectedAvatarChanged, userAvatar);
                }
            }
        }
        string userAvatar;
        [SerializeField] public string defaultAvatar;




        // internal helper variables
        Dictionary<string, AvatarPreset> AvatarLookup = new Dictionary<string, AvatarPreset>();
        Dictionary<string, Queue<GameObject>> AvatarPools = new Dictionary<string, Queue<GameObject>>();
        Dictionary<string, List<Action<string, GameObject>>> AvatarDownloadLoadCallbacks = new Dictionary<string, List<Action<string, GameObject>>>();
        Dictionary<string, List<Action<string, AvatarPreset>>> AvatarPresetDownloadLoadCallbacks = new Dictionary<string, List<Action<string, AvatarPreset>>>();
        Dictionary<string, AvatarDownloadWrapper> DownloadWrappers = new Dictionary<string, AvatarDownloadWrapper>();

        /// <summary>
        /// Can be called to get an avatar instance, when the avatar isn't loaded yet this will return false and start the download of the avatar and invoke the OnAvatarrLoaded callback
        /// once the download is completed. 
        /// </summary>
        /// <param name="avatarUrl"></param>
        /// <param name="avatar"></param>
        /// <param name="OnAvatarLoaded"></param>
        /// <returns></returns>
        public bool TryGetAvatarInstance(string avatarUrl, out GameObject avatar, Action<string, GameObject> OnAvatarLoaded = null)
        {
            // if (string.IsNullOrEmpty(avatarUrl))
            // {
            //     avatarUrl = defaultAvatar;
            //     UserAvatar = avatarUrl;
            // }
            if (AvatarPools.ContainsKey(avatarUrl) && AvatarPools[avatarUrl].Count > 0)
            {
                avatar = AvatarPools[avatarUrl].Dequeue();
                avatar.gameObject.SetActive(true);
                return true;
            }
            else if (AvatarLookup.ContainsKey(avatarUrl))
            {
                avatar = Instantiate(AvatarLookup[avatarUrl].AvatarPrefab);
                avatar.gameObject.SetActive(true);
                switch (AvatarLookup[avatarUrl].AvatarMetadata.OutfitGender)
                {
                    case OutfitGender.Masculine:
                        avatar.GetComponent<Animator>().avatar = maleAvatarDefintion;
                        avatar.GetComponent<Animator>().runtimeAnimatorController = maleAnimatorController;
                        break;
                    default:
                        avatar.GetComponent<Animator>().avatar = femaleAvatarDefintion;
                        avatar.GetComponent<Animator>().runtimeAnimatorController = femaleAnimatorController;
                        break;
                }
                avatar.GetComponent<Animator>().applyRootMotion = false;
                return true;
            }
            else
            {
                DownloadAvatar(avatarUrl, OnAvatarLoaded);
                avatar = null;
                return false;
            }

        }



        /// <summary>
        /// Can be called to get an avatar preset, when the avatar isn't loaded yet this will return false and start the download of the avatar and invoke the OnAvatarPresetLoaded callback
        /// once the download is completed. 
        /// </summary>
        /// <param name="avatarUrl"></param>
        /// <param name="avatarPreset"></param>
        /// <param name="OnAvatarPresetLoaded"></param>
        /// <returns></returns>
        public bool TryGetAvatarPreset(string avatarUrl, out AvatarPreset avatarPreset, Action<string, AvatarPreset> OnAvatarPresetLoaded = null)
        {
            if (AvatarLookup.ContainsKey(avatarUrl))
            {
                avatarPreset = AvatarLookup[avatarUrl];
                return true;
            }
            else
            {
                if (OnAvatarPresetLoaded != null)
                {
                    if (!AvatarPresetDownloadLoadCallbacks.ContainsKey(avatarUrl))
                    {
                        AvatarPresetDownloadLoadCallbacks.Add(avatarUrl, new List<Action<string, AvatarPreset>>());
                    }
                    AvatarPresetDownloadLoadCallbacks[avatarUrl].Add(OnAvatarPresetLoaded);

                }
                DownloadAvatar(avatarUrl);
                avatarPreset = null;
                return false;
            }

        }

        /// <summary>
        /// Should be called once an avatar instance isn't needed anymore, the handed avatar gameObject will than be pooled to avoid unnecessary instantiations
        /// </summary>
        /// <param name="url"></param>
        /// <param name="avatar"></param>
        public void PoolAvatar(string url, GameObject avatar)
        {
            avatar.gameObject.SetActive(false);
            avatar.SetGameLayerRecursive(LayerMask.NameToLayer("Default"));
            avatar.transform.SetParent(this.transform);
            if (!AvatarPools.ContainsKey(url))
            {
                AvatarPools.Add(url, new Queue<GameObject>());
            }
            AvatarPools[url].Enqueue(avatar);
        }


        private void Awake()
        {
            UserAvatarManager.Instance = this;
        }


        private void Start()
        {
            // Sets the user avatar from the save state on start.
            UserAvatar = MainManager.Instance.UserProfileSettings.avatarUrl;

            // add presets to lookup table
            foreach (var entry in MalePresets)
            {
                if (!AvatarLookup.ContainsKey(entry.ReadyPlayerMeURL))
                {
                    AvatarLookup.Add(entry.ReadyPlayerMeURL, entry);
                }
            }

            foreach (var entry in FemalePresets)
            {
                if (!AvatarLookup.ContainsKey(entry.ReadyPlayerMeURL))
                {
                    AvatarLookup.Add(entry.ReadyPlayerMeURL, entry);
                }
            }

            // load user avatar on start when set and not already downloading or present in lookup
            if (!string.IsNullOrEmpty(UserAvatar) && !AvatarLookup.ContainsKey(UserAvatar) && !DownloadWrappers.ContainsKey(UserAvatar))
            {
                DownloadAvatar(UserAvatar);
            }
        }




        /// <summary>
        /// Starts a avatar download
        /// </summary>
        /// <param name="url"></param>
        /// <param name="OnAvatarLoaded"></param>
        void DownloadAvatar(string url, Action<string, GameObject> OnAvatarLoaded = null)
        {
            if (!DownloadWrappers.ContainsKey(url))
            {
                DownloadWrappers.Add(url, new AvatarDownloadWrapper(url));
                DownloadWrappers[url].LoadAvatarData(OnAvatarPresetLoaded, OnAvatarPresetLoadFailed);
            }

            if (OnAvatarLoaded != null)
            {
                if (!AvatarDownloadLoadCallbacks.ContainsKey(url))
                {
                    AvatarDownloadLoadCallbacks.Add(url, new List<Action<string, GameObject>>());
                }
                AvatarDownloadLoadCallbacks[url].Add(OnAvatarLoaded);

            }
        }

        /// <summary>
        /// Gets called one a download is completed
        /// </summary>
        /// <param name="url"></param>
        /// <param name="preset"></param>
        void OnAvatarPresetLoaded(string url, AvatarPreset preset)
        {
            if (!AvatarLookup.ContainsKey(url))
            {
                AvatarLookup.Add(url, preset);
            }
            else
            {
                AvatarLookup[url] = preset;
            }
            AvatarLookup[url].AvatarPrefab.SetActive(false);
            AvatarLookup[url].AvatarPrefab.transform.SetParent(this.transform);

            if (AvatarDownloadLoadCallbacks.ContainsKey(url))
            {
                foreach (var entry in AvatarDownloadLoadCallbacks[url])
                {
                    GameObject tmp;
                    TryGetAvatarInstance(url, out tmp);
                    entry.Invoke(url, tmp);
                }
                AvatarDownloadLoadCallbacks[url].Clear();
            }

            if(AvatarPresetDownloadLoadCallbacks.ContainsKey(url))
            {
                foreach (var entry in AvatarPresetDownloadLoadCallbacks[url])
                {
                    entry.Invoke(url, preset);
                }
                AvatarPresetDownloadLoadCallbacks[url].Clear();
            }


            if (DownloadWrappers.ContainsKey(url))
            {
                DownloadWrappers.Remove(url);
            }
        }
        /// <summary>
        /// Gets called when an avatar download fails
        /// </summary>
        /// <param name="url"></param>
        /// <param name="error"></param>
        void OnAvatarPresetLoadFailed(string url, string error)
        {
            Debug.LogError("Failed to Load Avatar: " + url);
        }


    }

    public enum OutfitGenderFilter
    {
        None,
        Male,
        Female
    }
}