using Unity.Netcode;
using UnityEngine;

namespace Granny3.Multiplayer
{
    /// <summary>
    /// Synchronizes enemy (Granny, Grandpa, Alligator, Slender) transforms from Server (Host) to Clients.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkEnemySync : NetworkBehaviour
    {
        [SerializeField] private float interpolationSpeed = 12f;

        private readonly NetworkVariable<Vector3> _netPosition = new NetworkVariable<Vector3>(
            default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<Quaternion> _netRotation = new NetworkVariable<Quaternion>(
            Quaternion.identity, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (!IsServer)
            {
                // Disable local AI scripts on clients so only the Host drives enemy AI
                foreach (var mb in GetComponents<MonoBehaviour>())
                {
                    if (mb != this && mb.GetType().Name.StartsWith("AI_"))
                    {
                        mb.enabled = false;
                    }
                }
            }
        }

        private void Update()
        {
            if (!IsSpawned) return;

            if (IsServer)
            {
                _netPosition.Value = transform.position;
                _netRotation.Value = transform.rotation;
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, _netPosition.Value, Time.deltaTime * interpolationSpeed);
                transform.rotation = Quaternion.Slerp(transform.rotation, _netRotation.Value, Time.deltaTime * interpolationSpeed);
            }
        }
    }
}
