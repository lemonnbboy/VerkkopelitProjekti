using UnityEngine;
using Unity.Netcode;

public class PlayerSpawner : MonoBehaviour
{
    // pelaajien aloituspaikat
    public Transform spawnPoint1;
    public Transform spawnPoint2;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }

    // sijoitetaan pelaaja oikeaan aloituspaikkaan
    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        var player = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;

        if (player == null) return;

        Transform spawnPoint = clientId == NetworkManager.ServerClientId
            ? spawnPoint1
            : spawnPoint2;

        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
    }

    // "new game" nappula Hostille
    private void OnGUI()
    {
        if (NetworkManager.Singleton == null ||
            !NetworkManager.Singleton.IsHost)
            return;

        PlayerHealth[] players = FindObjectsByType<PlayerHealth>(
            FindObjectsSortMode.None
        );

        // painike on aktiivinen vain kun peli on p‰‰ttynyt
        bool roundOver = false;

        foreach (PlayerHealth player in players)
        {
            if (player.IsSpawned && player.gameOver.Value)
            {
                roundOver = true;
                break;
            }
        }

        if (!roundOver) return;

        if (GUI.Button(
            new Rect(Screen.width / 2f - 75, Screen.height / 2f + 60, 150, 45),
            "New Game"))
        {
            StartNewRound(players);
        }
    }

    // uuden pelin aloittaminen 
    private void StartNewRound(PlayerHealth[] players)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        foreach (PlayerHealth player in players)
        {
            if (!player.IsSpawned) continue;

            // valitaan aloituspaikat
            Transform spawnPoint =
                player.OwnerClientId == NetworkManager.ServerClientId
                ? spawnPoint1
                : spawnPoint2;

            // Palautetaan pelaaja aloituspaikkaan
            player.transform.position = spawnPoint.position;
            player.transform.rotation = spawnPoint.rotation;

            // Palautetaan HP ja kierroksen tila
            player.ResetForNewRound();
        }
    }
}