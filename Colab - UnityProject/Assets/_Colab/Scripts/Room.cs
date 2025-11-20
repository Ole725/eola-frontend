using System.Collections.Generic;
using _Colab.Scripts.UniNet;
using Mirror;
using UnityEngine;

namespace _Colab.Scripts
{
    public class Room : MonoBehaviour
    {
        [Header("Setup")] [SerializeField] private List<NetworkStartPosition> spawnPoints = new();

        [Header("Debug")] [SerializeField] private string roomName;

        [SerializeField] private GameObject roomObjects;

        public List<int> players;

        public List<int> Players
        {
            get => players;
            set => players = value;
        }

        public List<NetworkStartPosition> SpawnPoints => spawnPoints;

        public string RoomName => roomName;

        private void Start()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.RegisterRoom, this);
        }



        /// <summary>
        ///     Get a random spawn point from the list of spawn points assigned in Editor.
        /// </summary>
        /// <returns></returns>
        public Transform GetRandomSpawnPoint()
        {
            return spawnPoints[Random.Range(0, spawnPoints.Count)].transform;
        }


        /// <summary>
        ///     Enable or Disable Room Objects
        /// </summary>
        /// <param name="enable"></param>
        public void EnableRoomObjects(bool enable)
        {
            roomObjects.SetActive(enable);
        }
    }
}