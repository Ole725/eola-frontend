using _Colab.Scripts.AssetLibrary;
using UnityEngine;

public class UShapeRS : MonoBehaviour
{
    private int Row = 0;
    private int Columen = 0;

    [Header("Desk Maximum Dimensions")]
    [SerializeField] private int MaxRow = 5;
    [SerializeField] private int MaxColumen = 5;

    [SerializeField] private Vector3 deskOffset = new Vector3(2.5f, 0, 2.5f);
    [SerializeField] private Vector3 chairtableOffset = new Vector3(1, 0, 0);
    [SerializeField] private Vector3 MainchairRotation = new Vector3(0, 0, 0);

    [Header("Chaironly Maximum Dimensions")]
    [SerializeField] private int MaxChairOnlyRow = 5;
    [SerializeField] private int MaxChairOnlyColumen = 5;

    [SerializeField] private Vector3 chairOnlyOffset = new Vector3(1.5f, 0, 1.5f);

    [SerializeField] private bool chairsOnly = false;
    [SerializeField] private bool updowndirection = false;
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
    private void CreateRoomScenario()
    {
        DestroyCurrentScenario();
        Quaternion spawnRot = transform.rotation;
        Vector3 origin = transform.position;

        if (chairsOnly)
        {
            spawnDesksAndChairs(chairOnlyOffset);
        }
        else
        {
            spawnDesksAndChairs(deskOffset);
        }

    }
    private int anzahlp = 0;
    private void spawnDesksAndChairs(Vector3 offset)
    {
        Quaternion spawnRot = transform.rotation;
        Vector3 origin = transform.position;
        if (updowndirection)
        {
            origin += new Vector3(0, 0, -Columen * (offset.z / 2));
        }
        else
        {
            origin += new Vector3(-Columen * (offset.x / 2), 0, 0);
        }


        for (int i = 0; i < Columen; i++)
        {
            Vector3 spawnPos;
            if (updowndirection)
            {
                spawnPos = new Vector3(0, 0, i * offset.z) + origin;
            }
            else
            {
                spawnPos = new Vector3(i * offset.x, 0, 0) + origin;
            }

            RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, spawnRot * Quaternion.Euler(MainchairRotation));
            spawnDesk(spawnPos, spawnRot * Quaternion.Euler(MainchairRotation));
        }


        for (int i = 0; i < Row; i++)
        {
            Vector3 spawnPos;
            if (updowndirection)
            {
                spawnPos = new Vector3((i + 1) * offset.x, 0, -offset.z) + origin;
            }
            else
            {
                spawnPos = new Vector3(-offset.x, 0, (i + 1) * offset.z) + origin;
            }
            spawnRot = transform.rotation * Quaternion.Euler(0, 90, 0);
            // Vector3 spawnPos = new Vector3(-offset.x, 0, (i + 1) * offset.z) + origin;
            RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, spawnRot);
            spawnDesk(spawnPos, spawnRot);

            spawnRot = transform.rotation * Quaternion.Euler(0, -90, 0);
            if (updowndirection)
                spawnPos = new Vector3((i + 1) * offset.x, 0, Columen * offset.z) + origin;
            else
                spawnPos = new Vector3(Columen * offset.x, 0, (i + 1) * offset.z) + origin;

            if (i + 1 != Row || !istGerade)
            {
                RoomScenario.Instance.SpawnPrefab(RoomScenarioID, StuhlAssetID, spawnPos, spawnRot);
                spawnDesk(spawnPos, spawnRot);
            }
        }
    }
    private void spawnDesk(Vector3 spawnPos, Quaternion spawnRot)
    {
        Quaternion tablerotation = spawnRot * Quaternion.Euler(0, 90, 0);
        if (!chairsOnly)
        {
            Vector3 tableOffset = tablerotation * chairtableOffset;
            Vector3 tablePos = spawnPos - tableOffset;
            RoomScenario.Instance.SpawnPrefab(RoomScenarioID, TischAssetID, tablePos, tablerotation);
        }
    }
    public void DestroyCurrentScenario()
    {
        RoomScenario.Instance.RequestDespawnScenario(RoomScenarioID);
    }
    public void SetChairsOnly(bool state)
    {
        chairsOnly = state;
        Row = 0;
        Columen = 0;
    }
    bool istGerade = false;
    public void creatNewScenario(int anzahl)
    {
        if (anzahl % 2 == 0)
        {
            istGerade = true;
        }
        else
        {
            istGerade = false;
        }

        Columen = 1 + (anzahl / 6);
        if (Columen % 2 == 0)
        {
            istGerade = !istGerade;
        }

        int restchair = anzahl - Columen;

        Row = (restchair / 2) + (restchair % 2);

        CreateRoomScenario();
    }
}
