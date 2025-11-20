using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinning : MonoBehaviour
{
    public float SpinningSpeed = 150;
    float angle;
    void Update()
    {
        angle += Time.deltaTime * SpinningSpeed;
        if (angle > 360)
        {
            angle = angle - 360;
        }
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
