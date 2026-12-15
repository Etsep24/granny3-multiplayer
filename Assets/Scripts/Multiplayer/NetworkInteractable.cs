using Unity.Netcode;
using UnityEngine;

namespace Granny3.Multiplayer
{
    /// <summary>
    /// Generic network synchronization component for doors, keys, items, hiding spots, and puzzles.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkInteractable : NetworkBehaviour
    {
        [Header("State")]
        public NetworkVariable<bool> IsActivated = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public NetworkVariable<bool> IsPickedUp = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public NetworkVariable<ulong> HolderClientId = new NetworkVariable<ulong>(
            ulong.MaxValue, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        [Header("Optional Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip interactClip;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            IsActivated.OnValueChanged += OnActivatedChanged;
            IsPickedUp.OnValueChanged += OnPickedUpChanged;
            ApplyVisualState();
        }

        public override void OnNetworkDespawn()
        {
            IsActivated.OnValueChanged -= OnActivatedChanged;
            IsPickedUp.OnValueChanged -= OnPickedUpChanged;
            base.OnNetworkDespawn();
        }

        [ServerRpc(RequireOwnership = false)]
        public void RequestToggleServerRpc(ServerRpcParams rpcParams = default)
        {
            IsActivated.Value = !IsActivated.Value;
            PlayInteractAudioClientRpc();
        }

        [ServerRpc(RequireOwnership = false)]
        public void RequestPickupServerRpc(ServerRpcParams rpcParams = default)
        {
            if (IsPickedUp.Value) return;
            IsPickedUp.Value = true;
            HolderClientId.Value = rpcParams.Receive.SenderClientId;
            PlayInteractAudioClientRpc();
        }

        [ServerRpc(RequireOwnership = false)]
        public void RequestDropServerRpc(Vector3 dropPosition, ServerRpcParams rpcParams = default)
        {
            if (!IsPickedUp.Value) return;
            if (HolderClientId.Value != rpcParams.Receive.SenderClientId) return;

            transform.position = dropPosition;
            IsPickedUp.Value = false;
            HolderClientId.Value = ulong.MaxValue;
        }

        [ClientRpc]
        private void PlayInteractAudioClientRpc()
        {
            if (audioSource != null && interactClip != null)
            {
                audioSource.PlayOneShot(interactClip);
            }
        }

        private void OnActivatedChanged(bool oldVal, bool newVal) => ApplyVisualState();
        private void OnPickedUpChanged(bool oldVal, bool newVal) => ApplyVisualState();

        private void ApplyVisualState()
        {
            // Hide world mesh when picked up by a player
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = !IsPickedUp.Value;
            }
        }
    }
}
