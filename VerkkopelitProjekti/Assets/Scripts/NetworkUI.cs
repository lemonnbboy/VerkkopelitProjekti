using UnityEngine;
using Unity.Netcode;

public class NetworkUI : MonoBehaviour
{
    // piirret‰‰n Host ja Client painikkeet
    void OnGUI()
    {
        // tarkistetaan network manager
        if (NetworkManager.Singleton == null) return;

        if (!NetworkManager.Singleton.IsClient &&
            !NetworkManager.Singleton.IsServer)
        {
            // host
            if (GUI.Button(new Rect(10, 10, 150, 40), "Start Host"))
            {
                NetworkManager.Singleton.StartHost();
            }

            // client
            if (GUI.Button(new Rect(10, 60, 150, 40), "Start Client"))
            {
                NetworkManager.Singleton.StartClient();
            }
        }
    }
}