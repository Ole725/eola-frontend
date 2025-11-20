using UnityEngine;
using _Colab.Scripts.AssetLibrary;
using _Colab.Scripts.UI;

public class SitzClickableGameobject : MonoBehaviour
{
    [SerializeField] GameObject FormManager;
    [SerializeField] private GameObject LiveCamera;

    [Header("Mouse Tooltip")]
    [SerializeField] private GameObject mouseTooltip;
    [SerializeField] private GameObject mouseTooltipIcon;
    [SerializeField] private Transform tooltipTransform;
    void OnEnable()
    {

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
            FormManager.SetActive(false);
            DisplayMouseTooltip(false);
        }
    }
    private void HandleOnObjectHit(GameObject hitObject)
    {
        if (hitObject.tag != "Clickable")
        {
            AssetLibraryUIManager.Instance.ResetTooltips();
            DisplayMouseTooltip(false);
            return;
        }

        if (hitObject != this.gameObject)
        {
            return;
        }

        DisplayMouseTooltip(true);

        if (Input.GetMouseButtonUp(0))
        {
            FormManager.SetActive(true);
            LiveCamera.SetActive(true);
            DisplayMouseTooltip(false);
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Sitzplaner);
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
