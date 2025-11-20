using UnityEditor;
using UnityEngine;

namespace LicenseManagement
{
	[CustomEditor(typeof(LicenseManager))]
	public class LicenseManagerInspector : Editor
	{
		private LicenseManager manager;
		
		private void OnEnable()
		{
			manager = (LicenseManager) target;
		}
		
		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			GUILayout.BeginHorizontal();
			if (GUILayout.Button("Find License Files"))
			{
				manager.FindLicenseFiles();
			}
			if (GUILayout.Button("Fill License Page"))
			{
				manager.FillLicensePage();
			}
			GUILayout.EndHorizontal();
		}
	}
}