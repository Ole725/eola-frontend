using System;
using UnityEngine;

[Serializable]
public class RectTransformData
{
    public Vector3 AnchoredPosition;
    public Vector2 Size;
    public Vector2 minAnchor;
    public Vector2 maxAnchor;
    public Vector2 Pivot;
    public Vector3 Rotation;
    public Vector3 Scale;
    public Vector3 OffsetMin;
    public Vector3 OffsetMax;

    public RectTransformData(RectTransform rect)
    {
        if (rect != null)
        {
            AnchoredPosition = rect.anchoredPosition;
            Size = rect.sizeDelta;
            minAnchor = rect.anchorMin;
            maxAnchor = rect.anchorMax;
            Pivot = rect.pivot;
            Rotation = rect.localEulerAngles;
            Scale = rect.localScale;
            OffsetMin = rect.offsetMin;
            OffsetMax = rect.offsetMax;

        }
    }
}