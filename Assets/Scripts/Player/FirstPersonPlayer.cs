using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonPlayer : MonoBehaviour
{
    [SerializeField] private Transform viewCamera;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField] private float gravity = -18f;
    [SerializeField] private float maxLookAngle = 80f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float pitch;
    private float verticalVelocity;

    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void SetLookInput(Vector2 value) => lookInput = value;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (viewCamera == null && Camera.main != null) viewCamera = Camera.main.transform;
    }

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        lookInput = Input.GetMouseButton(1)
            ? new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"))
            : Vector2.zero;
#endif
        if (viewCamera != null)
        {
            transform.Rotate(Vector3.up * lookInput.x * lookSensitivity);
            pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, -maxLookAngle, maxLookAngle);
            viewCamera.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}