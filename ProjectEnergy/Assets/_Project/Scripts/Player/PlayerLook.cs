
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform playerCamera;

    [Header("Sensitivity")]
    [SerializeField] private float sensitivity = 0.1f;

    private float verticalRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {

        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (Mouse.current == null) return;

        Vector2 mouseInput = Mouse.current.delta.ReadValue();

        float mouseX = mouseInput.x * sensitivity;
        float mouseY = mouseInput.y * sensitivity;

        // Rotación horizontal del jugador.
        transform.Rotate(Vector3.up * mouseX);

        // Rotación vertical de la cámara.
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -85f, 85f);

        playerCamera.localRotation =
            Quaternion.Euler(verticalRotation, 0f, 0f);
    }
}
