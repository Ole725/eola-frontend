using System.Collections.Generic;
using Mirror;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Colab.Scripts.AssetLibrary
{
    /// <summary>
    /// This class is attached to every prefab in the AssetLibrary. It handles the outlining of the prefab and the
    /// </summary>
    public class AssetLibraryObject : NetworkBehaviour
    {
        [HideInInspector] [SyncVar] public string spawnerUsername = null;
        [HideInInspector] [SyncVar] public bool isPlaced = false;
        [HideInInspector] [SyncVar] public int assetID;

        protected int myInstanceID;
        protected bool isOutlined = false;
        protected Outline.Mode outlineMode = Outline.Mode.OutlineAndSilhouette;
        protected Color outlineColor = Color.yellow;
        protected Color cantBePlacedColor = Color.red;
        protected float outlineWidth = 3f;
        public Dictionary<int, AssetLibraryObject> collidingObjects = new Dictionary<int, AssetLibraryObject>();
        private bool isTestSpawnObject = false;
        //private bool canbePlaced = true;
        private Rigidbody testRigidbody;
        private List<Outline> outlines = new List<Outline>();


        private void Awake()
        {
            myInstanceID = gameObject.GetInstanceID();
        }

        private void OnEnable()
        {
            AssetLibraryRaycaster.OnObjectHit += HandleOnObjectHit;

        }

        private void OnDisable()
        {
            AssetLibraryRaycaster.OnObjectHit -= HandleOnObjectHit;
        }


        /// <summary>
        /// Assigns the username of the player who spawned this object.
        /// </summary>
        /// <param name="username"></param>
        public void AssignSpawnerUsername(string username)
        {
            spawnerUsername = username;
        }

        /// <summary>
        /// Returns the username of the player who spawned this object.
        /// </summary>
        /// <returns></returns>
        // public bool GetCanBePlaced()
        // {
        //     return canbePlaced;
        // }

        /// <summary>
        /// Returns the username of the player who spawned this object.
        /// </summary>
        /// <param name="state"></param>
        public void SetAsTestSpawnObject(bool state)
        {
            if (state)
            {
                isTestSpawnObject = true;
                var hasRigidbody = this.gameObject.GetComponent<Rigidbody>();
                testRigidbody = (hasRigidbody!=null) ? hasRigidbody : this.gameObject.AddComponent<Rigidbody>();
                testRigidbody.useGravity = false;
                var freezeMode = RigidbodyConstraints.FreezeAll;
                testRigidbody.constraints = freezeMode;
            }
            else
            {
                if(testRigidbody!=null) Destroy(testRigidbody);
            }
        }


        private void OnCollisionEnter(Collision collision)
        {
            if (!isTestSpawnObject) return;
            var isOtherAssetLibraryObject = collision.gameObject.layer == LayerMask.NameToLayer("AssetLibraryPrefab");
            if (!isOtherAssetLibraryObject) return;
            var assetObject = collision.gameObject.GetComponent<AssetLibraryObject>();
            collidingObjects.Add(assetObject.myInstanceID, assetObject);
        }

        private void OnCollisionExit(Collision other)
        {
            if (!isTestSpawnObject) return;

            var assetObject = other.gameObject.GetComponent<AssetLibraryObject>();
            if (assetObject == null) return;
            if (!collidingObjects.ContainsKey(assetObject.myInstanceID)) return;
            collidingObjects.Remove(assetObject.myInstanceID);
        }

        private void HandleOnObjectHit(GameObject hitObject)
        {
            AssetLibraryObject assetLibraryObject = hitObject.GetComponent<AssetLibraryObject>();

            if (!assetLibraryObject)
            {
                //AssetLibraryUIManager.Instance.ResetTooltips();
                HandleObjectOutlining(hitObject);
                return;
            }

            HandleInstructionTooltip(hitObject);
            HandleObjectOutlining(hitObject);
            HandleObjectRemoval(hitObject);
        }

        private void HandleInstructionTooltip(GameObject hitObject)
        {
            if (IsMyID(hitObject))
            {
                if (!isPlaced)
                {
                    if (AssetLibraryManager.Instance.placementBlocked)
                    {
                        AssetLibraryUIManager.Instance.instructionTooltip.ToggleTooltip(true);
                        AssetLibraryUIManager.Instance.instructionTooltip.UpdateTooltipValue("Du kannst hier kein Objekt platzieren!");
                        return;
                    }
                    AssetLibraryUIManager.Instance.instructionTooltip.UpdateTooltipValue("Drücke die linke Maustaste um das Objekt zu platzieren!");
                    AssetLibraryUIManager.Instance.instructionTooltip.ToggleTooltip(true);
                }
                // else if(isPlaced)
                // {
                //     AssetLibraryUIManager.Instance.instructionTooltip.UpdateTooltipValue(
                //         "Drücke Entf um das Objekt zu entfernen!");
                //     AssetLibraryUIManager.Instance.instructionTooltip.ToggleTooltip(true);
                // }
            }
        }

        protected void HandleObjectOutlining(GameObject hitObject)
        {
            if (IsMyID(hitObject) && !isOutlined)
            {
                if(AssetLibraryManager.Instance.isPlacingPrefab && !isTestSpawnObject) return;
                AddOutlineToChildren();
                isOutlined = true;
                return;
            }

            if (!IsMyID(hitObject) && isOutlined)
            {
                if(AssetLibraryManager.Instance.isPlacingPrefab && isTestSpawnObject) return;
                RemoveOutlineFromChildren();
                isOutlined = false;
            }

            if (IsMyID(hitObject) && isOutlined)
            {
                if (AssetLibraryManager.Instance.isPlacingPrefab && isTestSpawnObject)
                {
                    UpdateOutlineColorInChildren();
                }
            }
        }

        private void HandleObjectRemoval(GameObject hitObject)
        {
            if (!IsMyID(hitObject) || !isPlaced) return;

            var userSettings = MainManager.Instance.UserProfileSettings;

            if (userSettings.role is "ROLE_ADMIN" or "ROLE_PROFRESSOR")
            {
                DisplayRemovalInstructions("Drücke Entf um das Objekt zu entfernen!");

                if (Input.GetKeyDown(KeyCode.Delete))
                {
                    AssetLibraryManager.Instance.RequestRemovePrefab(gameObject);
                }
            } else if (userSettings.role is "ROLE_USER" & userSettings.username == spawnerUsername)
            {
                DisplayRemovalInstructions("Drücke Entf um das Objekt zu entfernen!");

                if (Input.GetKeyDown(KeyCode.Delete))
                {
                    AssetLibraryManager.Instance.RequestRemovePrefab(gameObject);
                }
            }
            else
            {
                DisplayRemovalInstructions("Du kannst dieses Objekt nicht entfernen!");
            }
        }

        private void AddOutlineToChildren()
        {
            Debug.Log("AddOutlineToChildren called");
            foreach (MeshRenderer meshObject in gameObject.GetComponentsInChildren<MeshRenderer>())
            {
                if (meshObject.gameObject.GetComponent<TextMeshPro>() != null)
                {
                    continue;
                }

                Outline outlineComp = meshObject.AddComponent<Outline>();
                outlines.Add(outlineComp);
                outlineComp.OutlineMode = outlineMode;
                outlineComp.OutlineColor = AssetLibraryManager.Instance.placementBlocked ? cantBePlacedColor : outlineColor;
                outlineComp.OutlineWidth = outlineWidth;
            }
        }

        private void UpdateOutlineColorInChildren()
        {
            foreach (Outline outline in outlines)
            {
                outline.OutlineColor = AssetLibraryManager.Instance.placementBlocked ? cantBePlacedColor : outlineColor;
            }
        }

        protected void RemoveOutlineFromChildren()
        {
            foreach (Outline outlinedObject in outlines)
            {
                Destroy(outlinedObject);
            }
        }

        private void DisplayRemovalInstructions(string instruction)
        {
            AssetLibraryUIManager.Instance.instructionTooltip.UpdateTooltipValue(instruction);
            AssetLibraryUIManager.Instance.instructionTooltip.ToggleTooltip(true);
            AssetLibraryUIManager.Instance.objectTooltip.ToggleTooltip(true);
            AssetLibraryUIManager.Instance.objectTooltip.UpdateTooltipValue(spawnerUsername);
        }

        protected bool IsMyID(Object hitObject)
        {
            return myInstanceID == hitObject.GetInstanceID();
        }
    }
}