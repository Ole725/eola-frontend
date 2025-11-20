using UnityEngine;

/// <summary>
/// This class is used to outline players when the mouse hovers over them.
/// </summary>
public class PlayerOutlineController : MonoBehaviour
{
    [SerializeField] LayerMask objectLayerMask;

    float raycastDistance = 250f;
    float playerTagYOffset = .3f;
    Color outlineColor = new(0f, 1f, 0.85f, 1f);
    float outlineWidth = 3f;
    GameObject currentSelectedPlayer;
    bool localPlayerSpawned = false;


    void Awake()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, HandleLocalPlayerObjectSpawnedEvent);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, HandleLocalPlayerObjectDestroyedEvent);
    }

    void Update()
    {
        if (Camera.main && localPlayerSpawned)
        {
            HandleMouseHover();
            HandleOnTalking();
        }
    }
    private void HandleMouseHover()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, objectLayerMask))
        {
            if (!currentSelectedPlayer && !IsLocalPlayer(hit.collider.gameObject))
            {
                currentSelectedPlayer = hit.collider.gameObject;
                AddPlayerOutline(currentSelectedPlayer);
                ShowPlayerTag(currentSelectedPlayer);
            }
        }
        else
        {
            if (!currentSelectedPlayerIsTalking())
            {
                HidePlayerTag(currentSelectedPlayer);
                RemovePlayerOutline(currentSelectedPlayer);
            }
            if (currentSelectedPlayer) currentSelectedPlayer = null;
        }
    }
    private void HandleOnTalking()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in players)
        {
            PlayerComponent playerComponent = player.GetComponent<PlayerComponent>();
            if (playerComponent.IsTalking)
            {
                AddPlayerOutline(player);
                ShowPlayerTag(player);
            }
            else
            {
                if (currentSelectedPlayer != player)
                {
                    HidePlayerTag(player);
                    RemovePlayerOutline(player);
                }
            }
        }
    }

    private bool currentSelectedPlayerIsTalking()
    {
        if (currentSelectedPlayer != null)
        {
            PlayerComponent playerComponent = currentSelectedPlayer.GetComponent<PlayerComponent>();
            if (playerComponent.IsTalking)
            {
                return true;
            }
        }
        return false;
    }


    private bool IsLocalPlayer(GameObject hitObject)
    {
        return hitObject.GetComponent<PlayerComponent>().isLocalPlayer;
    }

    private void AddPlayerOutline(GameObject player)
    {
        if (player != null)
        {
            Outline outlineComp = player.GetComponent<Outline>();
            if(outlineComp == null) outlineComp = player.AddComponent<Outline>();
            if (!outlineComp) return;
            outlineComp.OutlineMode = Outline.Mode.OutlineVisible;
            outlineComp.OutlineColor = outlineColor;
            outlineComp.OutlineWidth = outlineWidth;
        }
    }

    private void RemovePlayerOutline(GameObject player)
    {
        if (player != null)
        {
            Outline outlineComp = player.GetComponent<Outline>();
            Destroy(outlineComp);
        }
    }

    private void ShowPlayerTag(GameObject player)
    {
        if (player != null)
        {
            PlayerComponent playerComp = player.GetComponent<PlayerComponent>();
            if (playerComp.IsTalking)
            {
                playerComp.usernameText.text = playerComp.username + " <sprite=\"Free Flat Volume 2 Icon\" index=0>";
            }
            else playerComp.usernameText.text = playerComp.username;

            if(playerComp.playerRole == "ROLE_ADMIN" || playerComp.playerRole == "ROLE_PROFESSOR")
            {
                playerComp.usernameText.text = "<b><color=#FF69B4>Host:</color></b> "+ playerComp.usernameText.text;
            }

            var playerTagParent = playerComp.usernameText.transform.parent;
            playerTagParent.position = FindHighestYVert(player);
            playerTagParent.GetComponent<CanvasGroup>().alpha = 1;

        }
    }

    private void HidePlayerTag(GameObject player)
    {
        if (player != null)
        {
            PlayerComponent playerComp = player.GetComponent<PlayerComponent>();
            playerComp.usernameText.transform.parent.GetComponent<CanvasGroup>().alpha = 0;
        }
    }

    private void HandleLocalPlayerObjectSpawnedEvent(object obj)
    {
        localPlayerSpawned = true; 
    }

    private void HandleLocalPlayerObjectDestroyedEvent(object obj)
    {
        localPlayerSpawned = false;
    }

    private Vector3 FindHighestYVert(GameObject player)
    {
        if (player != null)
        {
            SkinnedMeshRenderer targetMesh = player.GetComponentInChildren<SkinnedMeshRenderer>();
            var maxBounds = targetMesh.sharedMesh.bounds.max;
            Matrix4x4 localToWorld = targetMesh.transform.localToWorldMatrix;
            Vector3 targetLocation = localToWorld.MultiplyPoint3x4(maxBounds);
            targetLocation.x = player.transform.position.x;
            targetLocation.z = player.transform.position.z;
            targetLocation.y += playerTagYOffset;
            return targetLocation;
        }
        return Vector3.zero;
    }
}
