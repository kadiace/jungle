using UnityEngine;

public class rlacjfghks95_CameraController : MonoBehaviour
{
    [SerializeField] private Transform parentObject;
    [SerializeField] private Transform rotationAxis;

    private const float OrbitSensitivity = 0.15f;
    private const float MinPitch = -30f;
    private const float MaxPitch = 70f;
    private const int WallLayer = 6;
    private const float CollisionRadius = 0.25f;
    private const float WallPadding = 0.1f;
    private const float DistanceLerpSpeed = 2f;

    private float _yaw;
    private float _pitch;
    private float _distance = 10f;
    private float _targetDistance = 10f;
    private bool _isRotationAxisFollowEnabled = true;

    public float Distance { get { return _distance; } set { _distance = value; _targetDistance = value; } }

    public Quaternion AimRotation => Quaternion.Euler(_pitch, _yaw, 0f);

    public Vector3 ForwardOnPlane
    {
        get
        {
            Vector3 forward = AimRotation * Vector3.forward;
            forward.y = 0f;
            return forward.normalized;
        }
    }

    public Vector3 RightOnPlane
    {
        get
        {
            Vector3 right = AimRotation * Vector3.right;
            right.y = 0f;
            return right.normalized;
        }
    }

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = NormalizePitch(angles.x);
    }

    private void LateUpdate()
    {
        Vector2 look = rlacjfghks95_Managers.Input.ReadLook();
        _yaw += look.x * OrbitSensitivity;
        _pitch = Mathf.Clamp(_pitch - look.y * OrbitSensitivity, MinPitch, MaxPitch);
        _distance = Mathf.Lerp(_distance, _targetDistance, DistanceLerpSpeed * Time.deltaTime);

        Quaternion rotation = AimRotation;
        Vector3 targetPosition = parentObject.position;
        Vector3 cameraDirection = rotation * Vector3.back;
        float cameraDistance = ResolveCameraDistance(targetPosition, cameraDirection);
        transform.position = targetPosition + cameraDirection * cameraDistance;
        transform.rotation = rotation;

        if (_isRotationAxisFollowEnabled)
            rotationAxis.rotation = rotation;
    }

    public void SetRotationAxisFollowEnabled(bool isEnabled)
    {
        _isRotationAxisFollowEnabled = isEnabled;

        if (isEnabled)
            rotationAxis.rotation = AimRotation;
    }

    public void SetTargetDistance(float distance)
    {
        _targetDistance = distance;
    }

    public Vector3 ReadMoveDirection(Vector2 move)
    {
        Vector3 direction = RightOnPlane * move.x + ForwardOnPlane * move.y;

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        return direction;
    }

    private float NormalizePitch(float pitch)
    {
        if (pitch > 180f)
            pitch -= 360f;

        return Mathf.Clamp(pitch, MinPitch, MaxPitch);
    }

    private float ResolveCameraDistance(Vector3 targetPosition, Vector3 cameraDirection)
    {
        int wallMask = 1 << WallLayer;
        if (Physics.SphereCast(targetPosition, CollisionRadius, cameraDirection, out RaycastHit hit, _distance, wallMask, QueryTriggerInteraction.Ignore))
            return Mathf.Max(0f, hit.distance - WallPadding);

        return _distance;
    }
}
