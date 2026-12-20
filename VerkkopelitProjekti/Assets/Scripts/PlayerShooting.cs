using UnityEngine;
using Unity.Netcode;

public class PlayerShooting : NetworkBehaviour
{
    public float shootingRange = 100f;
    public int damage = 25;

    private Camera playerCamera;
    private PlayerHealth playerHealth;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (!IsOwner || playerCamera == null) return;

        // Kuollut pelaaja ei voi ampua
        if (playerHealth == null ||
     playerHealth.currentHealth.Value <= 0 ||
     playerHealth.gameOver.Value)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;

        ShootRpc(origin, direction);
    }

    [Rpc(SendTo.Server)]
    void ShootRpc(Vector3 origin, Vector3 direction)
    {
        if (!IsSpawned || !IsServer) return;

        // Palvelin estää kuolleen pelaajan laukaukset
        PlayerHealth shooterHealth = GetComponent<PlayerHealth>();

        if (shooterHealth == null ||
            shooterHealth.currentHealth.Value <= 0 ||
            shooterHealth.gameOver.Value)
            return;

        if (direction.sqrMagnitude < 0.001f) return;

        // Tarkistetaan, osuuko laukaus johonkin
        if (Physics.Raycast(origin, direction.normalized,
            out RaycastHit hit, shootingRange))
        {
            PlayerHealth target = hit.collider.GetComponentInParent<PlayerHealth>();

            if (target != null && target != shooterHealth)
            {
                target.TakeDamage(damage);

                Debug.Log("Hit player! HP: " + target.currentHealth.Value);
            }
        }
    }

    void OnGUI()
    {
        if (!IsOwner || !IsSpawned) return;

        // Tähtäin piilotetaan kuolleelta pelaajalta
        if (playerHealth == null || playerHealth.currentHealth.Value <= 0)
            return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 28;
        style.normal.textColor = Color.red;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(Screen.width / 2f - 15, Screen.height / 2f - 15, 30, 30),
            "+",
            style
        );
    }
}
