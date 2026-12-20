using UnityEngine;
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    public int maxHealth = 100;

    public NetworkVariable<int> currentHealth =
        new NetworkVariable<int>(100);

    public NetworkVariable<bool> gameOver =
        new NetworkVariable<bool>(false);

    private NetworkVariable<bool> isWinner =
        new NetworkVariable<bool>(false);

    public void TakeDamage(int damage)
    {
        if (!IsServer) return;
        if (currentHealth.Value <= 0) return;
        if (gameOver.Value) return;

        currentHealth.Value -= damage;
        currentHealth.Value = Mathf.Max(currentHealth.Value, 0);

        Debug.Log($"{gameObject.name} HP: {currentHealth.Value}");

        if (currentHealth.Value <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{gameObject.name} died!");

        PlayerHealth[] players = FindObjectsByType<PlayerHealth>(
            FindObjectsSortMode.None
        );

        int aliveCount = 0;
        PlayerHealth lastAlive = null;

        foreach (PlayerHealth player in players)
        {
            if (!player.IsSpawned) continue;

            if (player.currentHealth.Value > 0)
            {
                aliveCount++;
                lastAlive = player;
            }
        }

        if (aliveCount == 1 && lastAlive != null)
        {
            foreach (PlayerHealth player in players)
            {
                if (!player.IsSpawned) continue;

                player.gameOver.Value = true;
                player.isWinner.Value = player == lastAlive;
            }

            Debug.Log("Game Over! Winner: " + lastAlive.OwnerClientId);
        }
    }

    void OnGUI()
    {
        if (!IsOwner || !IsSpawned) return;
        if (!gameOver.Value) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 50;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = isWinner.Value ? Color.green : Color.red;

        string message = isWinner.Value ? "YOU WIN!" : "YOU LOSE!";

        GUI.Label(
            new Rect(0, Screen.height / 2f - 50, Screen.width, 100),
            message,
            style
        );
    }

    //palautetaan pelaajien tilat kun uusi peli aloitetaan
    public void ResetForNewRound()
    {
        if (!IsServer) return;

        currentHealth.Value = maxHealth;
        gameOver.Value = false;
        isWinner.Value = false;
    }
}