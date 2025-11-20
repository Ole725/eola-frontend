using _Colab.Scripts.AssetLibrary;
using UnityEngine;

public class StandardRowsRS : MonoBehaviour
{

    private int row = 0;
    private int column = 0;
    [SerializeField] private int MaxColumen = 5;

    [Header("Desk Maximum Dimensions")]
    [SerializeField] private Vector3 deskOffset = new Vector3(0, 0, 0);
    [SerializeField] private Vector3 tablerotationOffset = new Vector3(0, -90, 0);
    [SerializeField] private Vector3 chairtableOffset = new Vector3(1, 0, 0);


    [Header("Chaironly Maximum Dimensions")]
    [SerializeField] private int MaxChairOnlyColumen = 5;
    [SerializeField] private Vector3 chairOnlyOffset = new Vector3(0, 0, 0);


    private bool chairsOnly = false;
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
    public void DestroyCurrentScenario()
    {
        RoomScenario.Instance.RequestDespawnScenario(RoomScenarioID);
    }

    private void CreateRoomScenario(int count)
    {
        DestroyCurrentScenario();

        row = 0;
        column = 0;
        int columnRest = 0;

        int max = chairsOnly ? MaxChairOnlyColumen : MaxColumen;
        if (count > max)
        {
            column = max;
            columnRest = count % max;
            row = (count / max) + 1;
        }
        else
        {
            column = count;
            columnRest = count % max == 0 ? max : count % max;
        }

        if (row == 0)
        {
            row = 1;
        }
        if (tablerotationOffset.y == -90)
        {
            for (int j = 0; j < row; j++)
            {

                for (int i = 0; i < column; i++)
                {

                    Quaternion spawnRot = transform.rotation;

                    if (chairsOnly)
                    {
                        Vector3 spawnPos = new Vector3(j * chairOnlyOffset.x, 0, -i * chairOnlyOffset.z) + transform.position;
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, spawnRot);
                    }
                    else
                    {
                        Vector3 spawnPos = new Vector3(j * deskOffset.x, 0, -i * deskOffset.z) + transform.position;
                        Quaternion tableRotation = transform.rotation * Quaternion.Euler(tablerotationOffset);
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, TischAssetID, spawnPos, tableRotation);

                        Vector3 chairOffset = Quaternion.Euler(0, -90, 0) * chairtableOffset;
                        Vector3 chairPos = spawnPos - chairOffset;
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, chairPos, spawnRot);
                    }
                }

                if (j + 2 == row)
                {
                    column = columnRest;
                }
            }
        }
        else
        {
            for (int i = 0; i < row; i++)
            {

                for (int j = 0; j < column; j++)
                {

                    Quaternion spawnRot = transform.rotation;

                    if (chairsOnly)
                    {
                        Vector3 spawnPos = new Vector3(j * chairOnlyOffset.x, 0, -i * chairOnlyOffset.z) + transform.position;
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, spawnRot);
                    }
                    else
                    {
                        Vector3 spawnPos = new Vector3(j * deskOffset.x, 0, -i * deskOffset.z) + transform.position;
                        Quaternion tableRotation = transform.rotation * Quaternion.Euler(tablerotationOffset);
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, TischAssetID, spawnPos, tableRotation);

                        Vector3 chairOffset = Quaternion.Euler(0, -90, 0) * chairtableOffset;
                        Vector3 chairPos = spawnPos - chairOffset;
                        RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, chairPos, spawnRot);
                    }
                }

                if (i + 2 == row)
                {
                    column = columnRest;
                }
            }
        }
    }
    public void SetChairsOnly(bool state)
    {
        chairsOnly = state;
        row = 0;
        column = 0;
    }

    public void creatNewScenario(int count)
    {
        CreateRoomScenario(count);
    }
}