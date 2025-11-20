using System.Collections.Generic;
using Mirror;
using UnityEngine;
namespace _Colab.Scripts.AssetLibrary
{

    public struct ScenarioSpawnRequest : NetworkMessage
    {
        public int scenarioID;
        public int assetID;
        public Vector3 position;
        public Quaternion rotation;
    }

    public struct ScenarioDespawnRequest : NetworkMessage
    {
        public int scenarioID;
    }
    public struct ScenarioCheckRequest : NetworkMessage
    {
        public int scenarioID;
    }
    public struct ScenarioCheckResponse : NetworkMessage
    {
        public int scenarioID;
        public bool exists;
    }



    public class RoomScenario : MonoBehaviour
    {
        public static RoomScenario Instance;
        [SerializeField] public AssetLibrary AssetLibrary;
        private readonly Dictionary<int, List<GameObject>> scenarioPrefabs = new();
        public Dictionary<int, bool> scenarioExistence = new();

        private void Awake()
        {
            Instance = this;
            NetworkServer.RegisterHandler<ScenarioSpawnRequest>(OnScenarioSpawnRequestReceived);
            NetworkServer.RegisterHandler<ScenarioDespawnRequest>(OnScenarioDespawnRequestReceived);
        }


        public void RequestSpawnInScenario(int scenarioID, int assetID, Vector3 position, Quaternion rotation)
        {
            NetworkClient.Send(new ScenarioSpawnRequest
            {
                scenarioID = scenarioID,
                assetID = assetID,
                position = position,
                rotation = rotation
            });
        }

        public void RequestDespawnScenario(int scenarioID)
        {
            if (NetworkServer.active && !NetworkClient.active)
            {
                Debug.Log("[Server] Directly despawning scenario {scenarioID}");
                ServerDespawnScenario(scenarioID);
                return;
            }
            Debug.Log($"[Client] Requesting despawn for scenario ID: {scenarioID}");
            NetworkClient.Send(new ScenarioDespawnRequest
            {
                scenarioID = scenarioID
            });
        }
        private void ServerDespawnScenario(int scenarioID)
        {
            if (!scenarioPrefabs.TryGetValue(scenarioID, out var prefabList)) return;

            foreach (var obj in prefabList)
            {
                if (obj != null && obj.TryGetComponent(out NetworkIdentity identity))
                {
                    NetworkServer.Destroy(identity.gameObject);
                }
            }
            scenarioPrefabs.Remove(scenarioID);
            Debug.Log($"[Server] Destroyed all objects for scenario ID: {scenarioID}");
        }

        private void OnScenarioSpawnRequestReceived(NetworkConnectionToClient conn, ScenarioSpawnRequest msg)
        {
            GameObject prefab = AssetLibrary.Assets[msg.assetID].gameObject;
            GameObject instance = Instantiate(prefab, msg.position, msg.rotation);

            if (!scenarioPrefabs.ContainsKey(msg.scenarioID))
            {
                scenarioPrefabs[msg.scenarioID] = new List<GameObject>();
            }

            scenarioPrefabs[msg.scenarioID].Add(instance);
            NetworkServer.Spawn(instance);
        }
        private void OnScenarioDespawnRequestReceived(NetworkConnectionToClient conn, ScenarioDespawnRequest msg)
        {
            if (!scenarioPrefabs.TryGetValue(msg.scenarioID, out var prefabList)) return;

            foreach (var obj in prefabList)
            {
                if (obj != null && obj.TryGetComponent(out NetworkIdentity identity))
                {
                    NetworkServer.Destroy(identity.gameObject);
                }
            }

            scenarioPrefabs.Remove(msg.scenarioID);
            Debug.Log($"[Client] Destroyed all objects for scenario ID: {msg.scenarioID}");
        }
        /// <summary>
        /// Instantiate the first object in a room scenario. 
        /// This function is needed when there is not an already existent desk by which the new desks position can be set.
        /// </summary> roomScenarioTransform.position
        public void SpawnPrefab(int scenarioID, int assetID, Vector3 position, Quaternion rotation)
        {
            if (NetworkServer.active && !NetworkClient.active)
            {
                ServerSpawnPrefab(scenarioID, assetID, position, rotation);
            }
            else
            {
                RequestSpawnInScenario(scenarioID, assetID, position, rotation);
            }
        }

        private void ServerSpawnPrefab(int scenarioID, int assetID, Vector3 position, Quaternion rotation)
        {
            GameObject prefab = AssetLibrary.Assets[assetID].gameObject;
            GameObject instance = Instantiate(prefab, position, rotation);

            if (!scenarioPrefabs.ContainsKey(scenarioID))
            {
                scenarioPrefabs[scenarioID] = new List<GameObject>();
            }

            scenarioPrefabs[scenarioID].Add(instance);
            NetworkServer.Spawn(instance);
        }

        /// <summary>
        /// Instantiate an object as a child of the roomScenario
        /// and set its local position in dependence of another desk object in the room scenario with a certain offset.
        /// </summary>
        protected GameObject SpawnPrefabWithReference(GameObject spawnObject, Transform parentRoomScenario, Transform referenceObject, Vector3 localPositionOffset)
        {
            GameObject newObject = Instantiate(spawnObject, referenceObject.position, referenceObject.rotation, parentRoomScenario);
            newObject.transform.localPosition = referenceObject.localPosition + localPositionOffset;

            return newObject;
        }

        /// <summary>
        /// Instantiate a chair object as a child of the respective desk object
        /// and change its local position and its rotation by certain offsets.
        /// </summary>
        protected GameObject SpawnChairToDesk(GameObject spawnObject, Transform referenceDesk, Vector3 localPositionOffset, Quaternion rotationOffset)
        {
            GameObject newChair = Instantiate(spawnObject, referenceDesk.transform.position, referenceDesk.transform.rotation, referenceDesk);
            newChair.transform.localPosition += localPositionOffset;
            newChair.transform.rotation *= rotationOffset;

            return newChair;
        }

        
    }
}