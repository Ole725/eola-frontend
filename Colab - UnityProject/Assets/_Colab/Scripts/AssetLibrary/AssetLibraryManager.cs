using System.Collections;
using System.Collections.Generic;
using _Colab.Scripts.UniNet;
using Mirror;
using UnityEngine;

namespace _Colab.Scripts.AssetLibrary
{
    /// <summary>
    /// This struct is used to send a request to the server to spawn a prefab.
    /// </summary>
    public struct PrefabSpawnRequest : NetworkMessage
    {
        public string spawnerUsername;
        public int assetID;
        public Vector3 targetPosition;
        public Quaternion targetRotation;
    }

    /// <summary>
    /// This struct is used to send a request to the server to despawn a prefab.
    /// </summary>
    public struct PrefabDespawnRequest : NetworkMessage
    {
        public uint netId;
    }

    /// <summary>
    /// This class is responsible for spawning and despawning prefabs from the AssetLibrary.
    /// </summary>
    public class AssetLibraryManager : MonoBehaviour
    {
        public static AssetLibraryManager Instance;

        [SerializeField] public AssetLibrary AssetLibrary;
        [SerializeField] private LayerMask raycastLayerMask;

        private AssetLibraryObject currentPlacementTestPrefab;
        private Dictionary<string, List<int>> userSpawnedItems = new();

        /// <summary>
        /// This bool is used to check if the player is currently placing a prefab.
        /// </summary>
        public bool isPlacingPrefab = false;

        /// <summary>
        /// This bool is used to check if the Placement of the Prefab is currently Blocked.
        /// </summary>
        public bool placementBlocked = false;


        private void Awake()
        {
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.NetworkEvent, OnNetworkEvent);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.SpawnPlacementTestPrefab, OnSpawnPlacementTestPrefab);
        }


        #region Public Functions
        /// <summary>
        /// This method is used to request the server to spawn a prefab.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="assetId"></param>
        public void RequestSpawnPrefab(Vector3 position, Quaternion rotation, int assetId)
        {
            NetworkClient.Send(new PrefabSpawnRequest
            {
                spawnerUsername = MainManager.Instance.UserProfileSettings.username,
                assetID = assetId,
                targetPosition = position,
                targetRotation = rotation
            });
            Debug.Log("Spawning Prefab from:" + MainManager.Instance.UserProfileSettings.username);
        }

        /// <summary>
        /// This method is used to request the server to despawn a prefab.
        /// </summary>
        /// <param name="prefabToRemove"></param>
        public void RequestRemovePrefab(GameObject prefabToRemove)
        {
            var spawnerUsername = prefabToRemove.GetComponent<AssetLibraryObject>().spawnerUsername;
            if (HasRemovalRights(spawnerUsername))
            {
                NetworkClient.Send(new PrefabDespawnRequest
                {
                    netId = prefabToRemove.GetComponent<NetworkIdentity>().netId,
                });
                AssetLibraryUIManager.Instance.ResetTooltips();
            }
            else
            {
                Debug.Log("You do not have the rights to remove this object!");
            }
        }

        /// <summary>
        /// This method is used to find a GameObject by its netId.
        /// </summary>
        /// <param name="netId"></param>
        /// <returns></returns>
        public GameObject FindGameObjectByNetId(uint netId)
        {
            if (NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity networkIdentity))
            {
                return networkIdentity.gameObject;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// This method is used to find a GameObject by User.
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public List<int> GetSpawnedItemIDsByUser(string username)
        {
            return userSpawnedItems.ContainsKey(username) ? userSpawnedItems[username] : null;
        }

        /// <summary>
        /// This methods is used to Spawn and Move a Prefab.
        /// </summary>
        /// <param name="prefab"></param>
        /// <returns></returns>
        public IEnumerator RaycastPlacement(GameObject prefab)
        {
            var assetObject = prefab.GetComponent<AssetLibraryObject>();
            while (prefab && !assetObject.isPlaced)
            {
                SimplePlayerMovement.Instance.BlockCameraZoom(true);
                HandleRaycastPlacement(prefab);
                HandlePrefabRotation(prefab);
                HandlePrefabPlacementConfirmation(prefab);
                HandlePrefabPlacementAbort(prefab);
                yield return null;
            }
        }
        #endregion

        #region Private Functions
        private void OnNetworkEvent(object args)
        {
            var netArgs = (NetworkEventArgs)args;

            switch (netArgs.networkEventType)
            {
                case NetworkEventType.OnStartServer:
                    NetworkServer.RegisterHandler<PrefabSpawnRequest>(OnPrefabSpawnRequestReceivedOnServer);
                    NetworkServer.RegisterHandler<PrefabDespawnRequest>(OnPrefabDespawnRequestReceivedOnServer);
                    break;
                case NetworkEventType.OnStopServer:
                    NetworkServer.UnregisterHandler<PrefabSpawnRequest>();
                    NetworkServer.UnregisterHandler<PrefabDespawnRequest>();
                    break;
            }
        }

        private void OnPrefabSpawnRequestReceivedOnServer(NetworkConnectionToClient clientConnection, PrefabSpawnRequest args)
        {
            var instancedAsset = InstantiateAssetLibraryObject(args);
            NetworkServer.Spawn(instancedAsset);
            RegisterSpawnedItem(args.spawnerUsername, instancedAsset.GetInstanceID());
        }

        private void OnPrefabDespawnRequestReceivedOnServer(NetworkConnectionToClient clientConnection, PrefabDespawnRequest args)
        {
            var prefab = FindGameObjectByNetId(args.netId);
            NetworkServer.Destroy(prefab);
            RemoveSpawnedItem(prefab.GetComponent<AssetLibraryObject>().spawnerUsername, prefab.GetInstanceID());
        }

        private GameObject InstantiateAssetLibraryObject(PrefabSpawnRequest args)
        {
            var prefab = AssetLibrary.Assets[args.assetID].gameObject;
            var instance = Instantiate(prefab, args.targetPosition, args.targetRotation);

            var assetLibraryObject = instance.GetComponent<AssetLibraryObject>();
            assetLibraryObject.assetID = args.assetID;
            assetLibraryObject.isPlaced = true;
            assetLibraryObject.AssignSpawnerUsername(args.spawnerUsername);

            return instance;
        }

        private void RegisterSpawnedItem(string username, int assetID)
        {
            if (!userSpawnedItems.ContainsKey(username))
            {
                userSpawnedItems[username] = new List<int>();
            }

            userSpawnedItems[username].Add(assetID);
        }

        private void RemoveSpawnedItem(string username, int assetID)
        {
            if (userSpawnedItems.ContainsKey(username))
            {
                userSpawnedItems[username].Remove(assetID);

                if (userSpawnedItems[username].Count == 0)
                {
                    userSpawnedItems.Remove(username);
                }
            }
            else
            {
                Debug.LogWarning($"User {username} has not spawned any items or does not exist.");
            }
        }

        private void HandleRaycastPlacement(GameObject prefab)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, Mathf.Infinity, raycastLayerMask))
            {
                prefab.transform.position = hit.point;
                HandlePlacementBlocked(hit);
            }
        }

        private void HandlePlacementBlocked(RaycastHit hitInfo)
        {
            placementBlocked = hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("SpawnArea") || currentPlacementTestPrefab.collidingObjects.Count > 0;
        }

        private void HandlePrefabRotation(GameObject prefab)
        {
            var mouseScroll = Input.GetAxis("Mouse ScrollWheel");

            if (Mathf.Abs(mouseScroll) > Mathf.Epsilon)
            {
                var rotationSpeed = 100.0f;
                var rotationAmount = mouseScroll * rotationSpeed;
                prefab.transform.Rotate(Vector3.up * rotationAmount, Space.World);
            }
        }

        private void HandlePrefabPlacementConfirmation(GameObject prefab)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (AssetLibraryUIManager.Instance.cursorOnWindow)
                {
                    Destroy(prefab);
                    isPlacingPrefab = false;
                    AssetLibraryUIManager.Instance.ResetTooltips();
                    return;
                }
                if (placementBlocked) return;
                var assetObject = prefab.GetComponent<AssetLibraryObject>();
                if (assetObject == null) return;
                //if (!assetObject.GetCanBePlaced()) return;
                isPlacingPrefab = false;
                SimplePlayerMovement.Instance.BlockCameraZoom(false);
                AssetLibraryUIManager.Instance.ResetTooltips();
                var assetID = prefab.GetComponent<AssetLibraryObject>().assetID;
                RequestSpawnPrefab(prefab.transform.position, prefab.transform.rotation, assetID);
                Destroy(prefab);
                currentPlacementTestPrefab = null;
            }
        }

        private void HandlePrefabPlacementAbort(GameObject prefab)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SimplePlayerMovement.Instance.BlockCameraZoom(false);
                Destroy(prefab);
                isPlacingPrefab = false;
                AssetLibraryUIManager.Instance.ResetTooltips();
            }
        }

        private bool HasRemovalRights(string spawnerUsername)
        {
            var username = MainManager.Instance.UserProfileSettings.username;
            var role = MainManager.Instance.UserProfileSettings.role;

            switch (role)
            {
                case "ROLE_ADMIN":
                    return true;
                    break;
                case "ROLE_PROFESSOR":
                    return true;
                    break;
                case "ROLE_USER":
                    if (spawnerUsername == username)
                    {
                        return true;
                    }
                    break;
            }

            return false;
        }

        private bool HasPlacementRights()
        {
            return MainManager.Instance.UserProfileSettings.role is "ROLE_ADMIN" or "ROLE_PROFESSOR" or "ROLE_USER";
        }

        private void OnSpawnPlacementTestPrefab(object obj)
        {
            var assetPrefab = obj as GameObject;
            var instantiatedObject = Instantiate(assetPrefab);
            Debug.Log("Instantiated Object: " + instantiatedObject.layer.ToString());
            if (instantiatedObject.layer == LayerMask.NameToLayer("TableLayer"))
            {
                instantiatedObject.layer = LayerMask.NameToLayer("AssetLibraryPrefab");
                Debug.Log("Instantiated Object Layer set to AssetLibraryPrefab");
            }
            currentPlacementTestPrefab = instantiatedObject.GetComponent<AssetLibraryObject>();
            currentPlacementTestPrefab.SetAsTestSpawnObject(true);
            isPlacingPrefab = true;
            if (currentPlacementTestPrefab != null)
            {
                currentPlacementTestPrefab.assetID = AssetLibraryManager.Instance.AssetLibrary.Assets.IndexOf(assetPrefab.GetComponent<AssetLibraryObject>());

                var boxCollider = instantiatedObject.gameObject.GetComponent<BoxCollider>();
                var meshCollider = instantiatedObject.gameObject.GetComponent<MeshCollider>();
                if (boxCollider != null)
                {
                    boxCollider.excludeLayers = LayerMask.GetMask("UserAvatarLayer");
                }
                else if (meshCollider != null)
                {
                    meshCollider.excludeLayers = LayerMask.GetMask("UserAvatarLayer");
                }
                StartCoroutine(AssetLibraryManager.Instance.RaycastPlacement(instantiatedObject));
                SimplePlayerMovement.Instance.BlockCameraZoom(true);
            }
        }
        #endregion
    }
}
