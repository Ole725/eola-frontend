using System.Collections.Generic;
using System.Linq;
using _Colab.Scripts.UniNet;
using Mirror;
using UnityEngine;
using UnityEngine.UI;
using _Colab.Scripts.UI;

namespace _Colab.Scripts
{
    public class ServerSelectionPanel : UIPanel
    {
        public static ServerSelectionPanel Inst;

        [Header("GUI References")] public GameObject matchList;

        public GameObject matchGUIPrefab;
        public ToggleGroup toggleGroup;

        public Button joinButton;

        private readonly Dictionary<Room,RoomInstanceGUI> roomInstanceGUIs = new();

        private Room selectedRoom;



        protected override void Awake()
        {
            base.Awake();
            Inst = this;
            joinButton.onClick.AddListener(OnJoinButtonClicked);
        }

        private void OnEnable()
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.ServerRoomListUpdated, HandleServerRoomListUpdatedEvent);
        }

        private void OnDisable()
        {
            joinButton.onClick.RemoveAllListeners();
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.ServerRoomListUpdated, HandleServerRoomListUpdatedEvent);
        }

        private void HandleServerRoomListUpdatedEvent(object obj)
        {
            if (!isActiveAndEnabled) return;
            CreateRoomInstanceGuIs(((Dictionary<string, Room>)obj).Values.ToList());
        }



        private void OnJoinButtonClicked()
        {
            RoomManager.Instance.SelectRoom(selectedRoom.RoomName);

            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                new OpenPanelEventArgs(PanelID.None, null, true));
            
            if(!UIGameplayHUD.Instance.Active){
                UIGameplayHUD.Instance.Activate();
            }
        }

        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);
            joinButton.interactable = selectedRoom != null;
            CreateRoomInstanceGuIs(RoomManager.Instance.GetAvailableRooms());
        }

        private void CreateRoomInstanceGuIs(List<Room> availableRooms)
        {
            Debug.Log("CreateRoomInstanceGuIs: " + availableRooms.Count);
            if (availableRooms == null)
            {
                Debug.LogError("No available rooms found");
                return;
            }
            Room currentRoom = RoomManager.Instance.CurrentRoom();
            foreach (var room in availableRooms)
            {
                if(!roomInstanceGUIs.ContainsKey(room))
                {
                    var newRoomInstance = Instantiate(matchGUIPrefab, Vector3.zero, Quaternion.identity).GetComponent<RoomInstanceGUI>();
                    newRoomInstance.transform.SetParent(matchList.transform, false);
                    roomInstanceGUIs.Add(room, newRoomInstance);
                }

                roomInstanceGUIs[room].SetRoomInfo(room, currentRoom);


                var toggle = roomInstanceGUIs[room].GetComponent<Toggle>();

                if (room != null)
                {
                    //set toggle interactable if room net full
                    var roomNotFull = room.Players.Count < Config.Instance.NetworkSettings.maxPlayers;

                    toggle.interactable = roomNotFull;
                }
                toggle.group = toggleGroup;
            }
        }

        public void SelectRoom(Room room)
        {
            selectedRoom = room;
            joinButton.interactable = selectedRoom != null;
        }
    }
}