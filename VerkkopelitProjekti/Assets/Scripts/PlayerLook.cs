using UnityEngine;
using Unity.Netcode;

public class PlayerLook : NetworkBehaviour
{
    public float mouseSensitivity = 2f;

    private Camera playerCamera;
    private float xRotation = 0f;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (!IsOwner || playerCamera == null) return;
        PlayerHealth health = GetComponent<PlayerHealth>();

        //kursorin vapauttaminen kierrosten v‰liss‰
        if (health != null)
        {
            if (health.gameOver.Value)
            {
                // Kierros p‰‰ttynyt: vapautetaan hiiri
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                return;
            }
            else
            {
                // Kierros k‰ynniss‰: lukitaan hiiri
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}