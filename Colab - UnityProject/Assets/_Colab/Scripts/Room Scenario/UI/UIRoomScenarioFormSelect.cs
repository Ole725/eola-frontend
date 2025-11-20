using _Colab.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIRoomScenarioFormSelect : MonoBehaviour
{
    [SerializeField] private GameObject LiveCamera;
    [Header("Control Panel")]
    [SerializeField] private GameObject controlPanel;
    [Header("Buttons")]
    [SerializeField] private Button CloseButton;

    [SerializeField] private Toggle Reihe;
    [SerializeField] private Toggle u_Form;
    [SerializeField] private Toggle o_Form;


    [Header("prefab Manager")]
    [SerializeField] private RoomScenatioPrefabManager RoomScenatioPrefabManager;




    void Start()
    {
        setListener();
    }
    void Awake()
    {
        FormSelect(RoomScenatioPrefabManager.currentformType);
        Reihe.isOn = RoomScenatioPrefabManager.currentformType == RoomScenarioForm.ColumnRow;
        u_Form.isOn = RoomScenatioPrefabManager.currentformType == RoomScenarioForm.U_Form;
        o_Form.isOn = RoomScenatioPrefabManager.currentformType == RoomScenarioForm.O_Form;
        setTextColor();

    }

    private void setListener()
    {
        Reihe.onValueChanged.AddListener(ReiheOnValueChanged);
        u_Form.onValueChanged.AddListener(U_FormOnValueChanged);
        o_Form.onValueChanged.AddListener(O_FormOnValueChanged);
        CloseButton.onClick.AddListener(ClosebuttonOnClick);
    }
    private void ReiheOnValueChanged(bool value)
    {
        if (value)
        {
            RoomScenatioPrefabManager.SetForm(RoomScenarioForm.ColumnRow);

            u_Form.onValueChanged.RemoveListener(U_FormOnValueChanged);
            o_Form.onValueChanged.RemoveListener(O_FormOnValueChanged);

            u_Form.isOn = false;
            o_Form.isOn = false;

            u_Form.onValueChanged.AddListener(U_FormOnValueChanged);
            o_Form.onValueChanged.AddListener(O_FormOnValueChanged);
        }
        else
        {
            Reihe.isOn = true;
        }
        setTextColor();

    }
    private void U_FormOnValueChanged(bool value)
    {
        if (value)
        {
            RoomScenatioPrefabManager.SetForm(RoomScenarioForm.U_Form);

            Reihe.onValueChanged.RemoveListener(ReiheOnValueChanged);
            o_Form.onValueChanged.RemoveListener(O_FormOnValueChanged);

            Reihe.isOn = false;
            o_Form.isOn = false;

            Reihe.onValueChanged.AddListener(ReiheOnValueChanged);
            o_Form.onValueChanged.AddListener(O_FormOnValueChanged);
        }
        else
        {
            u_Form.isOn = true;
        }
        setTextColor();

    }
    private void O_FormOnValueChanged(bool value)
    {
        if (value)
        {
            RoomScenatioPrefabManager.SetForm(RoomScenarioForm.O_Form);

            Reihe.onValueChanged.RemoveListener(ReiheOnValueChanged);
            u_Form.onValueChanged.RemoveListener(U_FormOnValueChanged);

            Reihe.isOn = false;
            u_Form.isOn = false;

            Reihe.onValueChanged.AddListener(ReiheOnValueChanged);
            u_Form.onValueChanged.AddListener(U_FormOnValueChanged);
        }
        else
        {
            o_Form.isOn = true;
        }
        setTextColor();
    }

    private void FormSelect(RoomScenarioForm form)
    {
        RoomScenatioPrefabManager.SetForm(form);
        Reihe.isOn = form == RoomScenarioForm.ColumnRow;
        u_Form.isOn = form == RoomScenarioForm.U_Form;
        o_Form.isOn = form == RoomScenarioForm.O_Form;
    }

    public void ClosebuttonOnClick()
    {
        controlPanel.SetActive(false);
        LiveCamera.SetActive(false);
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Normal);
    }

    private void setTextColor()
    {
        Color32 textColor = new Color32(137, 186, 22, 255);
        Reihe.GetComponentInChildren<Text>().color = Reihe.isOn ? textColor : Color.black;
        u_Form.GetComponentInChildren<Text>().color = u_Form.isOn ? textColor : Color.black;
        o_Form.GetComponentInChildren<Text>().color = o_Form.isOn ? textColor : Color.black;
    }
}
