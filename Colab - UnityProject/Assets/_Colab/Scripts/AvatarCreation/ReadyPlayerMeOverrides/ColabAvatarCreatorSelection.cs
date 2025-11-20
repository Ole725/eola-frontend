using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ReadyPlayerMe;
using Colab;

public class ColabAvatarCreatorSelection : AvatarCreatorSelection
{
    protected override void OnSaveButton()
    {
        Save();
    }

    protected override void ProcessAvatar(GameObject avatar)
    {
        AvatarPreviewBox.Instance.ShowAvatarPreview(avatar, CameraCaptureMode.FullBodyCamera);
        base.ProcessAvatar(avatar);
    }
}
