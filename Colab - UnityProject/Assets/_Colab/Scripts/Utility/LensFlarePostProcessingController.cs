using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LensFlarePostProcessingController : MonoBehaviour
{
    [SerializeField] public Volume postProcessingVolume;
    [SerializeField] private AnimationCurve animationCurve;

    private Transform mainCamTransform;
    private LensFlareComponentSRP lensFlareComponentSRP;
    private VolumeProfile volumeProfile;

    private bool localPlayerSpawned = false;

    private void Awake()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
    }

    private void OnLocalPlayerObjectDestroyed(object obj)
    {
        localPlayerSpawned = false;
    }

    private void Update()
    {
        if (!localPlayerSpawned) return;
        if (mainCamTransform != null && lensFlareComponentSRP.intensity > 0)
        {

            volumeProfile.TryGet(out ChromaticAberration chromaticAberration);
            volumeProfile.TryGet(out ColorAdjustments colorAdjustments);
            chromaticAberration.intensity.value = animationCurve.Evaluate(CalculateCameraLightDotProduct());
        }

        HandleLensFlareSunOcclusion();
    }

    private void HandleLensFlareSunOcclusion()
    {
        if (lensFlareComponentSRP != null)
        {
            if (Physics.Raycast(mainCamTransform.position, -transform.forward, 100))
            {
                DOTween.To(x => lensFlareComponentSRP.intensity = x, lensFlareComponentSRP.intensity, 0, 0.05f);
            }
            else if (lensFlareComponentSRP.intensity < 1)
            {
                DOTween.To(x => lensFlareComponentSRP.intensity = x, lensFlareComponentSRP.intensity, 1, 0.5f);
            }
        }
    }
    private void OnLocalPlayerObjectSpawned(object obj)
    {
        localPlayerSpawned = true;
        volumeProfile = postProcessingVolume.profile;
        mainCamTransform = Camera.main.transform;
        lensFlareComponentSRP = GetComponent<LensFlareComponentSRP>();
    }
    private float CalculateCameraLightDotProduct()
    {
        float dotProduct = Vector3.Dot(mainCamTransform.forward, transform.forward)*-1;
        float scaledDotProduct = (dotProduct+1) / 2;
        return scaledDotProduct;
    }
}
