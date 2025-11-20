using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DigitalClock : MonoBehaviour
{
    private TextMeshProUGUI textClock;
    
    void Start()
    {
        textClock = GetComponent<TextMeshProUGUI>();
        // Debug.Log(textClock);
    }

    // Update is called once per frame
    void Update()
    {
        DateTime time=DateTime.Now;
        string hour = LeadingZero(time.Hour);
        string minute = LeadingZero(time.Minute);
        // Debug.Log(hour + ":" + minute);
        textClock.text = hour + ":" + minute;
    }

    string LeadingZero(int n){
        return n.ToString().PadLeft(2,'0');
    }
}
