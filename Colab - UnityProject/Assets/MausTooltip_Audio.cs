using System.Collections;
using System.Collections.Generic;
using _Colab.Scripts.AssetLibrary;
using UnityEngine;

public class MausTooltip_Audio : MonoBehaviour
{
    [Header("NPC Audio")]
    [SerializeField] AudioClip audioClip;
    private AudioSource audioSource;

    
    [Header("Mouse Tooltip")]
    [SerializeField] private GameObject mouseTooltip;
    [SerializeField] private GameObject mouseTooltipIcon;
    [SerializeField] private Transform tooltipTransform;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;
    }
    void OnEnable()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        audioSource.clip = audioClip;
        AssetLibraryRaycaster.OnObjectHit += HandleOnObjectHit;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, HanldeOpenUIPanelEvent);
    }
    private void OnDisable()
    {
        AssetLibraryRaycaster.OnObjectHit -= HandleOnObjectHit;
    }
     private void HanldeOpenUIPanelEvent(object args)
    {
        OpenPanelEventArgs eventArgs = (OpenPanelEventArgs)args;
        if (eventArgs.PanelID != PanelID.None)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
    }
    private void HandleOnObjectHit(GameObject hitObject)
    {
        Debug.Log("Radio  HandleOnObjectHit0: " + hitObject.name);
        if (!hitObject.GetComponent<MausTooltip_Audio>())
        {
            Debug.Log("Radio  HandleOnObjectHit1: " + hitObject.name);
            AssetLibraryUIManager.Instance.ResetTooltips();
            DisplayMouseTooltip(false);
            return;
        }
        if(!CheckHit(hitObject))
        {
            Debug.Log("Radio  HandleOnObjectHit2: " + hitObject.name);
            return;
        }
        Debug.Log("Radio  HandleOnObjectHit3: " + hitObject.name);
        DisplayMouseTooltip(true);
        HandleObjectClick(hitObject);
    }
    private bool CheckHit(GameObject hitObject)
    {
        return hitObject == this.gameObject;
    }
    private void HandleObjectClick(GameObject hitObject)
    {
        if (!CheckHit(hitObject)) 
            return;

        if (Input.GetMouseButtonUp(0))
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (audioSource.isPlaying)
            {
                audioSource.Pause();
            }
            DisplayMouseTooltip(false);
        }
    }
   private void DisplayMouseTooltip(bool state)
    {
        if (state)
        {
            var cam = Camera.main;

            mouseTooltip.SetActive(true);
            Vector3 screenPos = cam.WorldToScreenPoint(tooltipTransform.position);
            mouseTooltipIcon.transform.position = screenPos;

            var distance = (cam.transform.position - tooltipTransform.position).magnitude;

            var minDistance = 10f;
            var maxDistance = 50f;
            var minScale = 0.5f;
            var maxScale = 0.2f;

            var scale = Mathf.Lerp(minScale, maxScale, Mathf.InverseLerp(minDistance, maxDistance, distance));
            mouseTooltipIcon.transform.localScale = new Vector3(scale, scale, scale);
        }
        else
        {
            mouseTooltip.SetActive(false);
        }
    }
}
