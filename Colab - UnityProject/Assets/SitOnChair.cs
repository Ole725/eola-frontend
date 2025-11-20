using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class SitOnChair : NetworkBehaviour
{
    ColabNetworkAnimator colabNetworkAnimator;
    CharacterController characterController;
    public GameObject targetChair;
    public GameObject clickedChair;
    public bool chairClicked = false;
    ChairClickHandler chairClickHandler;


    void Start()
    {
        colabNetworkAnimator = GetComponent<ColabNetworkAnimator>();
        characterController = GetComponent<CharacterController>();
    }


    void Update()
    {
        if(isLocalPlayer)
            clickOnChair();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Chair"))
        {
            if(!colabNetworkAnimator.issitting){
            ChairClickHandler chair = other.gameObject.GetComponent<ChairClickHandler>();
            chair.canSit = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Chair"))
        {
            ChairClickHandler chair = other.gameObject.GetComponent<ChairClickHandler>();
            chair.canSit = false;
            chair.DisplayMouseTooltip(false);
        }

    }



    // Method to handle chair click events
    public void clickOnChair()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("Chair") && !colabNetworkAnimator.issitting)
            {
                targetChair = hit.collider.gameObject;
                chairClickHandler = targetChair.GetComponent<ChairClickHandler>();
                if (chairClickHandler.canSit)
                {
                    chairClickHandler.DisplayMouseTooltip(true);
                }

                if (Input.GetMouseButtonDown(0) && chairClickHandler.canSit)
                {
                    clickedChair = targetChair;
                    chairClicked = true;
                }

            }
            else
            {
                if (targetChair != null)
                {
                    chairClickHandler.DisplayMouseTooltip(false);
                }

            }
        }
    }
}