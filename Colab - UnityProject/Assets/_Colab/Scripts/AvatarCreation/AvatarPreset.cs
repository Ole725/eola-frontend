using ReadyPlayerMe.Core;
using System;
using UnityEngine;
namespace Colab
{
    /// <summary>
    ///  Data type to store all relevant avatar data in one type
    /// </summary>
    [Serializable]
    public class AvatarPreset
    {
        public string ReadyPlayerMeURL;
        public GameObject AvatarPrefab;
        public Texture2D AvatarProfileImage;
        public AvatarMetadata AvatarMetadata;
        Sprite avatarProfileSprite;
        public AvatarPreset(string readyPlayerMeURL)
        {
            ReadyPlayerMeURL = readyPlayerMeURL;
        }

        /// <summary>
        /// Returns the avatar preview texture as a Sprite 
        /// </summary>
        public Sprite GetAvatarProfileImage()
        {
            if (avatarProfileSprite == null && AvatarProfileImage != null)
            {
                avatarProfileSprite = Sprite.Create(AvatarProfileImage, new Rect(0.0f, 0.0f, AvatarProfileImage.width, AvatarProfileImage.height), new Vector2(0.5f, 0.5f));
            }

            return avatarProfileSprite;
        }
    }
}