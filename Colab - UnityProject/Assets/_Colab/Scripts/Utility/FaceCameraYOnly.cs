using TMPro;
using UnityEngine;

namespace _Colab.Scripts.Utility
{
    [RequireComponent(typeof(TextMeshPro))]
    public class FaceCameraYOnly : MonoBehaviour
    {
        private Camera mainCamera;

        private void Start()
        {
            // Cache reference to the main camera
            mainCamera = Camera.main;
        }

        private void LateUpdate()
        {
            FaceCamera();
        }

        void FaceCamera()
        {
            // Calculate direction from text to camera
            Vector3 directionToCamera = mainCamera.transform.position - transform.position;

            // Set y component to 0 to ensure only Y-axis rotation
            directionToCamera.y = 0;

            // Make the text face the camera. Using Quaternion.LookRotation will give us the rotation
            // where the z-axis (forward) of the text object is facing the camera.
            transform.rotation = Quaternion.LookRotation(directionToCamera);
        }
    }
}