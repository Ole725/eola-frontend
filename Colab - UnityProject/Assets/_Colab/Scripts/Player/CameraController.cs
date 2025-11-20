using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private LayerMask cameraColliderMask;
    [SerializeField] private float tiltMax = 75f;                       // The maximum value of the x axis rotation of the pivot.
    [SerializeField] private float tiltMin = 45f;                       // The minimum value of the x axis rotation of the pivot.

    [SerializeField] private float zoomMaxZPos = -0.5f;                       // The maximum value of the x axis rotation of the pivot.
    [SerializeField] private float zoomMinZPos = -10;                       // The minimum value of the x axis rotation of the pivot.

    [SerializeField] private float offsetLength = 0.5f;                       // The minimum value of the x axis rotation of the pivot.


    public Transform Cam; // the transform of the camera
    public Transform Pivot; // the point at which the camera pivots around

    public Vector3 camTargetPos { get; private set; }
    public Quaternion pivotTargetRot { get; private set; }
    public Quaternion transformTargetRot { get; private set; }

    /// <summary>
    /// The rig's y axis rotation.
    /// </summary>
    public float lookAngle { get; private set; }

    /// <summary>
    /// The pivot's x axis rotation.
    /// </summary>
    public float tiltAngle { get; private set; }


    [SerializeField] private float moveSpeed = 1f;                      // How fast the rig will move to keep up with the target's position.
    [Range(0f, 10f)]
    [SerializeField] public float turnSpeedModifier = 1.5f;   // How fast the rig will rotate from user input.

    [Range(0f, 10f)]
    [SerializeField] public float zoomSpeedModifier = 3f;   // How fast the zoom will change from user input.

    [SerializeField] private float smoothing = 10f;   // Smoothing for the lerps.

    private Transform Target;


    private void Awake()
    {
        camTargetPos = Cam.localPosition;
    }

    private void Update()
    {
        if (Target != null)
        {
            FollowTarget(Target.position, Time.deltaTime,smoothing);
            HandleCameraRotation(Time.deltaTime,smoothing);
            HandleCameraZoom(Time.deltaTime, smoothing, offsetLength);
        }
    }


    #region Public Functions
    /// <summary>
    /// Sets the target of the camera.
    /// </summary>
    /// <param name="target"></param>
    public void SetTarget(Transform target)
    {
        Target = target;
    }

    /// <summary>
    /// Returns the current rotation of the camera.
    /// </summary>
    /// <returns></returns>
    public Quaternion GetCameraTargetRotation()
    {
        return transformTargetRot;
    }

    /// <summary>
    /// Handels the Look Input for the Camera
    /// </summary>
    /// <param name="InputVector"></param>
    public void HandleLookInput(Vector2 InputVector)
    {

        tiltAngle = Pivot.localRotation.eulerAngles.x - InputVector.y * turnSpeedModifier;
        tiltAngle = (tiltAngle > 180) ? tiltAngle - 360 : tiltAngle;
        tiltAngle = Mathf.Clamp(tiltAngle, -tiltMin, tiltMax);

        pivotTargetRot = Quaternion.Euler(tiltAngle, Pivot.localRotation.eulerAngles.y, Pivot.localRotation.eulerAngles.z);


        lookAngle = transform.rotation.eulerAngles.y + InputVector.x * turnSpeedModifier;
        if (lookAngle < -360)
        {
            lookAngle = lookAngle + 360;
        }
        else if (lookAngle > 360)
        {
            lookAngle = lookAngle - 360;
        }
        transformTargetRot = Quaternion.Euler(transform.rotation.eulerAngles.x, lookAngle, transform.rotation.eulerAngles.z);
    }

    /// <summary>
    /// Handels the Zoom Input for the Camera.
    /// </summary>
    /// <param name="delta"></param>
    public void HandleZoomInput(float delta)
    {
        camTargetPos = new Vector3(camTargetPos.x, camTargetPos.y, Mathf.Clamp(camTargetPos.z + (delta * Time.deltaTime * zoomSpeedModifier), zoomMinZPos, zoomMaxZPos));
    }
    #endregion

    #region Private Functions
        private void HandleCameraRotation(float deltaTime,float smoothing)
    {
        Pivot.localRotation = Quaternion.Slerp(Pivot.localRotation, pivotTargetRot, smoothing * deltaTime);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, transformTargetRot, smoothing * deltaTime);
    }
    private void HandleCameraZoom(float deltaTime, float smoothing, float offset)
    {
        Vector3 camTargetWorldPos = Pivot.TransformPoint(camTargetPos);
        Vector3 dir = (Target.transform.position + Vector3.up) - camTargetWorldPos;
        RaycastHit[] hits = Physics.RaycastAll(camTargetWorldPos, dir.normalized, dir.magnitude,cameraColliderMask);
        Vector3 closestHit = Vector3.zero;
        int closestHitIndex = -1;

        if (hits.Length > 1)
        {
            closestHitIndex = -1;
            closestHit = Vector3.zero;

            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];

                if (hit.transform == Target.transform)
                    continue;

                if (hit.transform.CompareTag("IgnoreCameraCollision"))
                    continue;

                float distanceToTarget = Vector3.Distance(Target.transform.position, hit.point);
                if (closestHit == Vector3.zero || distanceToTarget < Vector3.Distance(Target.transform.position, closestHit))
                {
                    closestHit = hit.point;
                    closestHitIndex = i;
                }
            }

            // 🔐 Nur verschieben, wenn ein gültiger, NICHT ignorierter Treffer gefunden wurde
            if (closestHitIndex >= 0)
            {
                Vector3 scaledHitNormal = hits[closestHitIndex].normal * offset;
                Vector3 newCamPosition = closestHit - scaledHitNormal;

                Cam.transform.localPosition = Vector3.Lerp(
                    Cam.transform.localPosition,
                    Pivot.InverseTransformPoint(newCamPosition),
                    smoothing * deltaTime
                );
            }
            else
            {
                // Keine echte Kollision → Kamera bleibt auf ihrer normalen Position
                Cam.transform.localPosition = Vector3.Lerp(Cam.transform.localPosition, camTargetPos, smoothing * deltaTime);
            }
        }
        else
        {
            Cam.transform.localPosition = Vector3.Lerp(Cam.transform.localPosition, camTargetPos, smoothing * deltaTime);
        }
    }
    private void FollowTarget(Vector3 TargetPosition, float deltaTime, float smoothing)
    {
        transform.position = Vector3.Lerp(transform.position, TargetPosition, deltaTime * smoothing);
    }
    #endregion
}
