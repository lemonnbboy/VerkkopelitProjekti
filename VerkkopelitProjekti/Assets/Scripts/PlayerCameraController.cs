using UnityEngine;
using Unity.Netcode;

public class PlayerCameraController : NetworkBehaviour
{
    private Camera playerCamera;
    private AudioListener audioListener;

    // haetaan kamera ja poistetaan aluksi käytöstä
    void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>();
        audioListener = GetComponentInChildren<AudioListener>();

        playerCamera.enabled = false;
        audioListener.enabled = false;
    }

    // aktivoidaan kamera omalle pelaajalle
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            playerCamera.enabled = true;
            audioListener.enabled = true;
        }
    }
}