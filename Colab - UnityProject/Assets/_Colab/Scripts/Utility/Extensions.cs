
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Settings;
using UnityEngine.Playables;

public static class Extensions
{

    static PointerEventData eventData;
    static List<RaycastResult> results;
    public static float Diff(this float nr1, float nr2)
    {
        return Mathf.Abs(nr1 - nr2);
    }
    public static Transform FindDeepChild(this Transform aParent, string aName)
    {
        Queue<Transform> queue = new Queue<Transform>();
        queue.Enqueue(aParent);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            if (c.name == aName)
                return c;
            foreach (Transform t in c)
                queue.Enqueue(t);
        }
        return null;
    }
    public static void AddEventTriggerListener(this EventTrigger trigger,
                                           EventTriggerType eventType,
                                           System.Action<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = eventType;
        entry.callback = new EventTrigger.TriggerEvent();
        entry.callback.AddListener(new UnityEngine.Events.UnityAction<BaseEventData>(callback));
        trigger.triggers.Add(entry);
    }
    public static float GetAspectRatio(this Texture tex)
    {
        return (float)tex.width / (float)tex.height;
    }
    public static void RemoveAllListener(this EventTrigger trigger)
    {
        trigger.triggers.Clear();
    }
    public static byte[] ToRawBytes<T>(this NativeArray<T> arr) where T : struct
    {
        var slice = new NativeSlice<T>(arr).SliceConvert<byte>();
        var bytes = new byte[slice.Length];
        slice.CopyTo(bytes);
        return bytes;
    }

    public static void SetGameLayerRecursive(this GameObject gameObject, int layer)
    {
        gameObject.layer = layer;
        foreach (Transform child in gameObject.transform)
        {
            SetGameLayerRecursive(child.gameObject, layer);
        }
    }
    public static bool IsPointerOverUIElement()
    {
        eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var entry in results)
        {
            if (entry.gameObject.layer == 5)
            {
                return true;
            }
        }
        return false;
    }
    public static void Apply(this RectTransform rect, RectTransformData data)
    {
        rect.pivot = data.Pivot;
        rect.anchorMin = data.minAnchor;
        rect.anchorMax = data.maxAnchor;
        rect.localScale = data.Scale;
        rect.localRotation = Quaternion.Euler(data.Rotation);
        rect.offsetMin = data.OffsetMin;
        rect.offsetMax = data.OffsetMax;
        rect.anchoredPosition = data.AnchoredPosition;
        rect.sizeDelta = data.Size;

    }

    public static bool AlmostEqual(this Vector3 value, Vector3 b)
    {
        return Vector3.SqrMagnitude(value - b) < 0.001;
    }

    public static bool AlmostEqual(this Vector2 value, Vector2 b, float accuracy = 0.01f)
    {
        return Vector2.Distance(value, b) < accuracy;
    }

    public static bool AlmostEqual(this float value, float b, float accuracy = 0.01f)
    {
        return Mathf.Abs(value - b) < accuracy;
    }

    public static bool AlmostEqual(this float value, float b)
    {
        return Mathf.Abs(value - b) < 0.01;
    }

    public static bool IsEven(this int value)
    {
        return value % 2 == 0;
    }

    public static bool IsOdd(this int value)
    {
        return value % 2 != 0;
    }


    public static void SetLeft(this RectTransform rt, float left)
    {
        rt.offsetMin = new Vector2(left, rt.offsetMin.y);
    }

    public static void SetRight(this RectTransform rt, float right)
    {
        rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
    }

    public static void SetTop(this RectTransform rt, float top)
    {
        rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
    }

    public static void SetBottom(this RectTransform rt, float bottom)
    {
        rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
    }

    public static void SetOffsetToZero(this RectTransform rt)
    {
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static void SetOffsetsTo(this RectTransform rt, float value)
    {
        rt.offsetMin = new Vector2(value, value);
        rt.offsetMax = new Vector2(-value, -value);
    }



    public static GameObject FindChild(this GameObject GO, string name)
    {
        foreach (Transform trans in GO.GetComponentsInChildren<Transform>(true))
        {
            if (trans.gameObject.name == name)
                return trans.gameObject;
        }
        return null;
    }





    /// <summary>
    /// Set pivot without changing the position of the element
    /// </summary>
    public static void SetPivot(this RectTransform rectTransform, Vector2 pivot)
    {
        Vector3 deltaPosition = rectTransform.pivot - pivot;    // get change in pivot
        deltaPosition.Scale(rectTransform.rect.size);           // apply sizing
        deltaPosition.Scale(rectTransform.localScale);          // apply scaling
        deltaPosition = rectTransform.rotation * deltaPosition; // apply rotation

        rectTransform.pivot = pivot;                            // change the pivot
        rectTransform.localPosition -= deltaPosition;           // reverse the position change
    }

    public static bool Overlaps(this RectTransform a, RectTransform b)
    {
        return a.WorldRect().Overlaps(b.WorldRect());
    }

    public static Rect WorldRect(this RectTransform rectTransform)
    {
        Vector2 sizeDelta = rectTransform.sizeDelta;
        float rectTransformWidth = sizeDelta.x * rectTransform.lossyScale.x;
        float rectTransformHeight = sizeDelta.y * rectTransform.lossyScale.y;

        Vector3 position = rectTransform.position;
        return new Rect(position.x - rectTransformWidth / 2f, position.y - rectTransformHeight / 2f, rectTransformWidth, rectTransformHeight);
    }

    public static Rect RectTransformToScreenSpace(this RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }
    public static string GetLocalizedText(this string LocaKey)
    {
        try
        {
            return LocalizationSettings.Instance.GetStringDatabase().GetTable("ColabStringLocaTable").GetEntry(LocaKey).GetLocalizedString();
        }
        catch
        {
            return LocaKey;
        }
    }

    public static void SetGlobalScale(this Transform transform, Vector3 globalScale)
    {
        transform.localScale = Vector3.one;
        transform.localScale = new Vector3(globalScale.x / transform.lossyScale.x, globalScale.y / transform.lossyScale.y, globalScale.z / transform.lossyScale.z);
    }

    public static void ZeroOutTransform(this Transform transform)
    {
        transform.localScale = Vector3.one;
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public static int AddToFreeInput(this AnimationMixerPlayable mixer, AnimationClipPlayable playable, int sourceOutputIndex=0,float weight =0)
    {
        for (int i = 0; i < mixer.GetInputCount(); i++)
        {
            if (!mixer.GetInput(i).IsValid())
            {     
                mixer.ConnectInput(i,playable, sourceOutputIndex, weight);
                return i;
            }
        }
        return mixer.AddInput(playable, sourceOutputIndex, weight);
    }

}

