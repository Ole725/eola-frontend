using _Colab.Scripts.UniNet;
using UnityEngine;
public class RoomScenatioPrefabManager : MonoBehaviour
{
    [HideInInspector] public RoomScenarioForm currentformType;
    [Header("Default Settings")]
    [SerializeField] public RoomScenarioForm defaultFormType;
    [SerializeField] private int defaultSeatingCount = 5;

    [Header("RoomScenario")]
    [SerializeField] private StandardRowsRS standardRowsRS;
    [SerializeField] private UShapeRS uShapeRS;
    [SerializeField] private CircleRS circleRS;

    [Header("RoomScenario ID")]
    [SerializeField] private RoomScenarioID RoomScenarioID;

     private bool isServer = false;
    
    void Start()
    {
        currentformType = RoomScenarioForm.Defult;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.NetworkEvent, HandleNetworkEvent);
    }
    private void HandleNetworkEvent(object args)
    {
        var netArgs = (NetworkEventArgs)args;
        if (netArgs.networkEventType == NetworkEventType.OnStartServer)
        {
            isServer = true;
            SetForm(defaultFormType);
        }
        else if (netArgs.networkEventType == NetworkEventType.OnStartClient)
        {
            isServer = false;
            SetForm(defaultFormType);
        }
        

    }

    public void SetForm(RoomScenarioForm form)
    {
        if (form == currentformType)
        {
            return;
        }

        switch (form)
        {
            case RoomScenarioForm.ColumnRow:
                standardRowsRS.setRoomScenarioID((int)RoomScenarioID);
                if (isServer)
                {
                    standardRowsRS.creatNewScenario(defaultSeatingCount);
                }
                break;
            case RoomScenarioForm.U_Form:
                uShapeRS.setRoomScenarioID((int)RoomScenarioID);
                if (isServer)
                {
                    uShapeRS.creatNewScenario(defaultSeatingCount);
                }
                break;
            case RoomScenarioForm.O_Form:
                circleRS.setRoomScenarioID((int)RoomScenarioID);
                if (isServer)
                {
                    circleRS.CreateCircleRoomScenario(defaultSeatingCount);
                }
                break;
        }
        currentformType = form;
    }

}
