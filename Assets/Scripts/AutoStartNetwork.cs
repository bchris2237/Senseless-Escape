using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

/// <summary>
/// Automatically starts the network when the scene loads so a player spawns
/// without needing a menu flow yet.
///
/// Single instance (Play button): becomes Host.
/// Second instance (Multiplayer Play Mode): port is already taken, so it
/// automatically falls back to Client and joins the running host.
/// </summary>
public class AutoStartNetwork : MonoBehaviour
{
    void Start()
    {
        NetworkManager netManager = NetworkManager.Singleton;
        if (netManager == null)
        {
            Debug.LogError("AutoStartNetwork: no NetworkManager in the scene!");
            return;
        }

        if (netManager.IsServer || netManager.IsClient) return; // already running

        UnityTransport transport = netManager.GetComponent<UnityTransport>();

        // Become Host unless another instance already owns the port
        if (transport != null && PortIsInUse(transport.ConnectionData.Port))
        {
            Debug.Log("AutoStartNetwork: port in use - joining as Client instead of hosting");
            netManager.StartClient();
        }
        else
        {
            if (!netManager.StartHost())
            {
                Debug.LogError("AutoStartNetwork: failed to start Host - falling back to Client");
                netManager.StartClient();
            }
        }
    }

    private static bool PortIsInUse(int port)
    {
        try
        {
            var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, port);
            listener.Start();
            listener.Stop();
            return false; // we could bind it, so it was free
        }
        catch (System.Net.Sockets.SocketException)
        {
            return true; // somebody else already has it
        }
    }
}
