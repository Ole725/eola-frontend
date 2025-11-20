using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
// using Mirror;

public class TriggerDoor : MonoBehaviour
{
    private Animator _doorAnimator; // Reference to the Animator component on the door
    private AudioSource audio;

    // Start is called before the first frame update
    void Awake()
    {
        _doorAnimator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();

    }

 
    private void OnTriggerEnter(Collider other)
    {
        // if (!isServer) return; // Ensure only the server handles logic
        // if (!other.CompareTag("Player")) return;
        // Debug.Log("Door Collide!");
        // playersInTrigger++;
        // if (playersInTrigger == 1)
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetTrigger("Open");
            audio.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // if (!isServer) return;
        // if (!other.CompareTag("Player")) return;

        // playersInTrigger--;
        // if (playersInTrigger == 0)
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetTrigger("Closed");
            audio.Play();
        }
    }
}
