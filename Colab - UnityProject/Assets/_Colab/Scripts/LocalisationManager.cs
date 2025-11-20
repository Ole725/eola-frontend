using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LocalisationManager
{
    public Action LocalizationChanged;

    private static LocalisationManager _Instance;

    public static LocalisationManager Instance
    {
        get
        {

            if (_Instance == null)
            {
                _Instance = new LocalisationManager();
                _Instance.Initialize();
            }
            return _Instance;
        }
    }



    void Initialize()
    {
       
    }
}
