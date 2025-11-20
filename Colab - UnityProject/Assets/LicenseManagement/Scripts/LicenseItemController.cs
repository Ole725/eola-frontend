using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LicenseManagement
{
	public class LicenseItemController : MonoBehaviour
	{
		public static event EventHandler PropertyChanged;
		
		[SerializeField]
		private TextMeshProUGUI HeaderLabel;

		[SerializeField]
		private Button ToggleButton;
		
		[SerializeField]
		private Image ToggleButtonIcon;
		
		[SerializeField]
		private GameObject DetailContainer;
			
		[SerializeField]
		private TextMeshProUGUI DetailText;

		public void Setup(License license)
		{
			HeaderLabel.SetText(license.Name);
			DetailText.SetText(license.LicenseFile.text);
		}

		private void OnToggleClick()
		{
			PropertyChanged?.Invoke(this, EventArgs.Empty);
		}

		public void ToggleLicenseDetails(bool isVisible)
		{
			isVisible = isVisible && !DetailContainer.activeInHierarchy;
			DetailContainer.SetActive(isVisible);
			ToggleButtonIcon.transform.eulerAngles = !isVisible ? new Vector3(0, 0, LicenseManager.IconRotation) : Vector3.zero;
		}

		private void OnRectTransformDimensionsChange()
		{
			if (transform.parent != null)
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform) transform.parent);
		}


		private void PropertyChangedHandler(object sender, EventArgs args)
		{
			ToggleLicenseDetails(this == sender as LicenseItemController);
		}
		
		private void Awake()
		{
			ToggleButton.onClick.AddListener(OnToggleClick);
			ToggleLicenseDetails(false);
			PropertyChanged += PropertyChangedHandler;
		}

		private void OnDestroy()
		{
			PropertyChanged -= PropertyChangedHandler;
		}
	}
}