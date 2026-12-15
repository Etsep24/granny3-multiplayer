using UnityEngine;
using Unity.Netcode;

public class MultiplayerPlayerMarker : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log(IsOwner
            ? "[NEX-MP] Yerel oyuncu olustu."
            : "[NEX-MP] Uzak oyuncu goruldu.");
    }
}
