using UnityEngine;

public class ChairClickHandler : MonoBehaviour
{
    [SerializeField] private GameObject mouseTooltip;
    [SerializeField] private Transform tooltipTransform;

    public bool canSit = false;

    public void DisplayMouseTooltip(bool state)
        {
            if (state)
            {
                var cam = Camera.main;

                mouseTooltip.SetActive(true);
                Vector3 screenPos = cam.WorldToScreenPoint(tooltipTransform.position);
                mouseTooltip.transform.position = screenPos;

                var distance = (cam.transform.position - tooltipTransform.position).magnitude;

                var minDistance = 10f;
                var maxDistance = 50f;
                var minScale = 0.5f;
                var maxScale = 0.2f;

                var scale = Mathf.Lerp(minScale, maxScale, Mathf.InverseLerp(minDistance, maxDistance, distance));
                mouseTooltip.transform.localScale = new Vector3(scale, scale, scale);
            }
            else
            {
                mouseTooltip.SetActive(false);
            }
        }
}
