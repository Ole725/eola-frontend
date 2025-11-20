using Colab;
using ReadyPlayerMe;
using ReadyPlayerMe.AvatarCreator;
using ReadyPlayerMe.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColabCategoryUICreator : CategoryUICreator
{
    protected override void DefaultZoom()
    {
        if (bodyType == ReadyPlayerMe.Core.BodyType.HalfBody)
        {
            AvatarPreviewBox.Instance.SetCameraCaptureMode(CameraCaptureMode.HalfBodyCamera);
        }
        else
        {
            AvatarPreviewBox.Instance.SetCameraCaptureMode(CameraCaptureMode.FullBodyCamera);
        }
    }
    protected override void SwitchZoomByCategory(Category category)
    {
        if (bodyType != ReadyPlayerMe.Core.BodyType.HalfBody)
        {
            if (category == Category.Outfit)
            {
                AvatarPreviewBox.Instance.SetCameraCaptureMode(CameraCaptureMode.FullBodyCamera);
            }
            else
            {
                AvatarPreviewBox.Instance.SetCameraCaptureMode(CameraCaptureMode.FaceCamera);
            }
        }
    }
}
