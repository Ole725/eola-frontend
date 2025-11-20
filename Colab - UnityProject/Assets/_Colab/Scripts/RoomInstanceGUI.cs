using UnityEngine;
using UnityEngine.UI;

namespace _Colab.Scripts
{
    public class RoomInstanceGUI : MonoBehaviour
    {
        [Header("GUI Elements")] public Image image;

        public Toggle toggleButton;
        public Text roomName;
        public Text playerCount;

        [Header("Diagnostics - Do Not Modify")]
        public ServerSelectionPanel serverSelectionPanel;

        private readonly uint roomNetAssetId;
        private Room room;

        public void Awake()
        {
            serverSelectionPanel = FindObjectOfType<ServerSelectionPanel>();
            toggleButton.onValueChanged.AddListener(delegate { OnToggleClicked(); });

            if (roomName == null) roomName = transform.Find("Name").GetComponent<Text>();

            if (playerCount == null) playerCount = transform.Find("Players").GetComponent<Text>();
        }

        public void OnToggleClicked()
        {
            if (toggleButton.isOn) serverSelectionPanel.SelectRoom(room);
        }

        public void SetRoomInfo(Room room,Room currentRoom)
        {
            this.room = room;
            roomName.text = room.RoomName;
            playerCount.text = room.Players.Count + " / " + Config.Instance.NetworkSettings.maxPlayers;


            if (currentRoom != null)
                image.color = currentRoom.RoomName == this.room.RoomName
                    ? new Color(0.09803922f, 0.5294118f, 0.7294118f, 1f)
                    : new Color(1f, 1f, 1f, 1f);
            else
                image.color = new Color(1f, 1f, 1f, 1f);
        }
    }
}