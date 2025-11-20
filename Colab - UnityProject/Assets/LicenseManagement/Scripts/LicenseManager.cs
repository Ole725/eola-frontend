using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace LicenseManagement
{
	/// <summary>
	/// A Manager which populates a page with the text from an license file. 
	/// </summary>
	public class LicenseManager : MonoBehaviour
	{
		internal static int IconRotation = -90;
		
		[SerializeField]
		private LicenseItemController LicenseItemPrefab;
		
		[SerializeField]
		private GameObject LicenseContainer;
		
		[SerializeField]
		private List<string> LicenseFileNames = new List<string>()
		{
			"License",
			"OFL",
		};
		
		[SerializeField]
		private List<string> FoundLicenses = new List<string>();
		
		[Space]
		public List<License> Licenses;

#if UNITY_EDITOR
		/// <summary>
		/// Searches the project for any file whose name contains the referenced strings.
		/// </summary>
		public void FindLicenseFiles()
		{
			var foundLicenseGUIDs = new List<string>();
			foreach (var licenseFileName in LicenseFileNames)
			{
				foundLicenseGUIDs.AddRange(AssetDatabase.FindAssets($"{licenseFileName} t:TextAsset"));
			}

			if (foundLicenseGUIDs.Count <= 0)
				return;
			
			foreach (var guid in foundLicenseGUIDs)
			{
				var asset = AssetDatabase.GUIDToAssetPath(guid);
				if (!FoundLicenses.Contains(asset))
					FoundLicenses.Add(asset);
			}
		}
		
		/// <summary>
		/// Populate each license as UI element 
		/// </summary>
		public void FillLicensePage()
		{
			foreach (var license in Licenses)
			{
				var licenseItem = (LicenseItemController) PrefabUtility.InstantiatePrefab(LicenseItemPrefab, LicenseContainer.transform);
				licenseItem.Setup(license);
			}
		}
#endif
	}

	/// <summary>
	/// A helper class to better display the licenses 
	/// </summary>
	[Serializable]
	public class License
	{
		public string Name;
		public TextAsset LicenseFile;
	}
}