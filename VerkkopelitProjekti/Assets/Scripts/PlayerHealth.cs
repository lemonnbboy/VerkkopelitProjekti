using UnityEngine;
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    // pelaajan el‰m‰t
    public int maxHealth = 100;

    // pelaajan nykyinen el‰m‰ ja synkronointi
    public NetworkVariable<int> currentHealth =
        new NetworkVariable<int>(100);

    // kertoo onko peli p‰‰ttynyt
    public NetworkVariable<bool> gameOver =
        new NetworkVariable<bool>(false);

    // kertoo pelin voittajan
    private NetworkVariable<bool> isWinner =
        new NetworkVariable<bool>(false);


    // k‰sitell‰‰n pelaajan vanhinko
    public void TakeDamage(int damage)
    {
        // palvelimelle m‰‰r‰‰misoikeus
        if (!IsServer) return;
        if (currentHealth.Value <= 0) return;
        if (gameOver.Value) return;

        // v‰hent‰‰ HP:ta, estet‰‰n HP:n meno alle nollan
        currentHealth.Value -= damage;
        currentHealth.Value = Mathf.Max(currentHealth.Value, 0);

        Debug.Log($"{gameObject.name} HP: {currentHealth.Value}");

        // pelaajan kuolema, kun HP on 0
        if (currentHealth.Value <= 0)
        {
            Die();
        }
    }

    // tarkistetaan j‰ljell‰ olevat pelaajat
    void Die()
    {
        Debug.Log($"{gameObject.name} died!");

        // haetaan kaikki pelaajat
        PlayerHealth[] players = FindObjectsByType<PlayerHealth>(
            FindObjectsSortMode.None
        );

        int aliveCount = 0;
        PlayerHealth lastAlive = null;

        // lasketaan peliss‰ j‰ljlell‰ olevat pelaajat
        foreach (PlayerHealth player in players)
        {
            if (!player.IsSpawned) continue;

            if (player.currentHealth.Value > 0)
            {
                aliveCount++;
                lastAlive = player;
            }
        }

        // peli p‰‰ttyy, kun j‰ljell‰ on vain yksi pelaaja
        if (aliveCount == 1 && lastAlive != null)
        {
            foreach (PlayerHealth player in players)
            {
                if (!player.IsSpawned) continue;

                // p‰ivitet‰‰n tila ja kierroksen voittaja
                player.gameOver.Value = true;
                player.isWinner.Value = player == lastAlive;
            }

            Debug.Log("Game Over! Winner: " + lastAlive.OwnerClientId);
        }
    }

    // h‰viˆ tai voitto ilmoitus pelaajalle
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