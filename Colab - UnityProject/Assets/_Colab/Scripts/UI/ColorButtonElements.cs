using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ColorButtonElements : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Button button;
    [SerializeField] private Image buttonOutlineImage;
    [SerializeField] private Image buttonIcon;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private List<PanelID> buttonPanelIDs;


    private bool isSelected = false;

    void Awake()
    {
        button = GetComponent<Button>();
        buttonOutlineImage.color = new Color(0f, 0f, 0f, 0f);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, OnOpenUIPanel);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIPanel, OnCloseUIPanel);
    }

    private void OnOpenUIPanel(object obj)
    {
        if(obj is OpenPanelEventArgs args)
        {
            if (buttonPanelIDs.Contains(args.PanelID))
            {
                Debug.Log("Open UI Window called for" + gameObject.name);
                isSelected = true;
                ChangeIconAndTextColor(button.colors.pressedColor);
                buttonOutlineImage.color = button.colors.pressedColor;
            } else if (args.PanelID == PanelID.None)
            {
                Deselect();
            }
        }
    }

    private void OnCloseUIPanel(object obj)
    {
        if(obj is ClosePanelEventArgs args)
        {
            Debug.Log("Close UI Panel called for ID: " + args.PanelID);
            if (buttonPanelIDs.Contains(args.PanelID))
            {
                Debug.Log("Close UI Window called for Button Object" + gameObject.name);
                isSelected = false;
                ChangeIconAndTextColor(Color.black);
                buttonOutlineImage.color = new Color(0f,0f,0f,0f);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
        {
            ChangeIconAndTextColor(button.colors.highlightedColor);
            buttonOutlineImage.color = button.colors.highlightedColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
        {
            ChangeIconAndTextColor(Color.black);
            buttonOutlineImage.color = new Color(0f,0f,0f,0f);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        ChangeIconAndTextColor(button.colors.pressedColor);
        buttonOutlineImage.color = button.colors.pressedColor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Handle release if needed
    }

    private void ChangeIconAndTextColor(Color color)
    {
        buttonIcon.color = color;
        buttonText.color = color;
    }

    // public void OnSelect(BaseEventData eventData)
    // {
    //     isSelected = true;
    //     ChangeIconAndTextColor(button.colors.pressedColor);
    // }
    //
    // public void OnDeselect(BaseEventData eventData)
    // {
    //     isSelected = false;
    //     ChangeIconAndTextColor(Color.black);
    // }

    public void Deselect()
    {
        isSelected = false;
        ChangeIconAndTextColor(Color.black);
        buttonOutlineImage.color = new Color(0f,0f,0f,0f);
        if(EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private void OnDisable()
    {
        Deselect();
    }
}
