using System;
using System.Collections;
using System.Collections.Generic;
using _Colab.Scripts.AssetLibrary;
using UnityEngine;

/// <summary>
/// Spawns a circle of tables with chairs or simply with chairs.
/// </summary>
public class CircleRS : MonoBehaviour
{
    private bool chairsOnly = false;
    [Header("Maximum Amount")]
    [SerializeField, Min(0)] private int maxAmount = 10;
    private int RoomScenarioID;

    [SerializeField] private GameObject StuhlPrefab;
    [SerializeField] private GameObject TischPrefab;
    private int StuhlAssetID;
    private int TischAssetID;

    void Start()
    {
        StuhlAssetID = GetAssetIDFromGameObject(StuhlPrefab);
        TischAssetID = GetAssetIDFromGameObject(TischPrefab);
    }

    public int GetAssetIDFromGameObject(GameObject go)
    {
        for (int i = 0; i < AssetLibraryManager.Instance.AssetLibrary.Assets.Count; i++)
        {
            if (AssetLibraryManager.Instance.AssetLibrary.Assets[i].gameObject.name == go.name)
            {
                return i;
            }
        }

        return -1; // not found
    }


    public void setRoomScenarioID(int id)
    {
        RoomScenarioID = id;
    }

    /// <summary>
    /// Creates a circle of objects.
    /// </summary>
    public void CreateCircleRoomScenario(int num = 0)
    {
        DestroyCurrentScenario();

        if (num > maxAmount)
        {
            num = maxAmount;
        }
        float radius;
        float angle = 90.0f; // The starting angle at which the first object is spawned. Angle is changed with every object-spawn to the angle of the next object (subtracted by step)
                             // float step = fullCircle == false ? 180.0f / num : 360.0f / num;  // Uses 360° divided by the amount of objects for a full circle and 180° divided by the amount for a half circle
        float step = 360.0f / num;

        /*  Set the correct radius for either chairsOnly mode or table mode
         *  These three hard-coded values were determined via placement testing and are optimal for getting the right radius that ensures enough space between objects.
         *  However, a user may wish to increase the radius manually to have the objects be further apart.
         *  This should be kept in mind when it comes to implementing this roomScenario in Eduversum.
         */
        if (chairsOnly)
        {
            radius = num * 0.3f;
        }
        else
        {
            radius = num * 0.42f;
        }


        for (int i = 0; i < num; i++)
        {
            float x = Mathf.Cos(angle * (Mathf.PI / 180));
            float y = Mathf.Sin(angle * (Mathf.PI / 180));

            Vector3 spawnPos = new Vector3(x, 0, y) * radius + transform.position;

            Vector3 directionToCenter = (transform.position - spawnPos).normalized;
            Quaternion rotationToCenter = Quaternion.LookRotation(directionToCenter);

            if (chairsOnly)
            {
                RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, rotationToCenter);
            }
            else
            {
                Quaternion tableRotation = Quaternion.Euler(0, -angle, 0);
                RoomScenario.Instance.SpawnPrefab(RoomScenarioID, TischAssetID, spawnPos, tableRotation);

                Vector3 chairOffset = Quaternion.Euler(0, -angle, 0) * new Vector3(1, 0, 0);
                Vector3 chairPos = spawnPos + chairOffset;

                Quaternion chairRotation = Quaternion.LookRotation(transform.position - chairPos);
                RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, chairPos, chairRotation);
            }


            angle -= step;

        }
    }

    /// <summary>
    /// Destroy the current circleRoomScenario constellation.
    /// </summary>
    public void DestroyCurrentScenario()
    {
        RoomScenario.Instance.RequestDespawnScenario(RoomScenarioID);
    }

    public void SetChairsOnly(bool state)
    {
        chairsOnly = state;
    }
}
