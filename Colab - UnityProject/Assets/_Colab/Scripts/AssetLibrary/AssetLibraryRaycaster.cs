using System;
using _Colab.Scripts.UI;
using UnityEngine;

namespace _Colab.Scripts.AssetLibrary
{
    /// <summary>
    /// Class handling the Raycasting for the Asset Library.
    /// </summary>
    public class AssetLibraryRaycaster : MonoBehaviour
    {
        /// <summary>
        /// Layermask for detecting AssetLibraryObjects
        /// </summary>
        public LayerMask assetLibraryLayerMask;

        /// <summary>
        /// Layermask used to detect general Objects in the World.
        /// </summary>
        public LayerMask defaultLayerMask;

        /// <summary>
        /// Event invoked when an object is hit by the raycast.
        /// </summary>
        public static Action<GameObject> OnObjectHit;

        private float raycastDistance = 500f;
        private bool LocalPlayerSpawned = false;


        private void Awake()
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, HandleLocalPlayerObjectSpawnedEvent);
        }

        private void Update()
        {
            if (LocalPlayerSpawned && UIPanelManager.Instance.openPanels.Count == 0)
            {
                if(GameStateManager.Instance.CurrentState == GameState.BuildMode)
                {
                    CheckRaycastHitWithCursor(assetLibraryLayerMask);

                } else if (GameStateManager.Instance.CurrentState == GameState.Normal)
                {
                    CheckRaycastHitWithCursor(defaultLayerMask);
                }
            }
        }


        private void HandleLocalPlayerObjectSpawnedEvent(object obj)
        {
            LocalPlayerSpawned = true;
        }

        private void CheckRaycastHitWithCursor(LayerMask layerMask)
        {
            if (Camera.main)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, layerMask))
                {
                    OnObjectHit?.Invoke(hit.collider.gameObject);
                }
            }
        }
    }
}