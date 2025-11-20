using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class sitzPlanerController : MonoBehaviour
{
    [Header("Slider")]
    [SerializeField] private Slider valueSlider;

    [Header("Button and Toggles")]
    [SerializeField] private Button createNewCircleButton;
    [SerializeField] private Button fertigButton;
    [SerializeField] private Toggle chairsOnlyToggle;


    [Header("RoomScenario")]
    [SerializeField] public CircleRS circleRoomScenario;
    [SerializeField] public UShapeRS uShapeRoomScenario;
    [SerializeField] public StandardRowsRS standardRowsRoomScenario;

    [SerializeField] UIRoomScenarioFormSelect formSelect;
    [SerializeField] RoomScenatioPrefabManager RoomScenatioPrefabManager;

    void Awake()
    {
        RemoveListeners();
        AddListeners();
    }

    private void AddListeners()
    {
        createNewCircleButton.onClick.AddListener(CreatNew);
        fertigButton.onClick.AddListener(closePanel);
        chairsOnlyToggle.onValueChanged.AddListener(ToggleWithTable);
        ToggleWithTable(chairsOnlyToggle.isOn);
    }

    private void RemoveListeners()
    {
        createNewCircleButton.onClick.RemoveAllListeners();
        chairsOnlyToggle.onValueChanged.RemoveAllListeners();
    }

    private void CreatNew()
    {
        if (RoomScenatioPrefabManager.currentformType == RoomScenarioForm.O_Form)
        {
            circleRoomScenario.CreateCircleRoomScenario((int)valueSlider.value);
        }
        else if (RoomScenatioPrefabManager.currentformType == RoomScenarioForm.U_Form)
        {
            uShapeRoomScenario.creatNewScenario((int)valueSlider.value);
        }
        else if (RoomScenatioPrefabManager.currentformType == RoomScenarioForm.ColumnRow)
        {
            standardRowsRoomScenario.creatNewScenario((int)valueSlider.value);
        }
        else
        {
            Debug.LogError("Unknown Room Scenario Form Type");
        }

    }

    private void ToggleWithTable(bool state)
    {
        circleRoomScenario.SetChairsOnly(!state);
        uShapeRoomScenario.SetChairsOnly(!state);
        standardRowsRoomScenario.SetChairsOnly(!state);
    }
    private void closePanel()
    {
        formSelect.ClosebuttonOnClick();
    }
}
