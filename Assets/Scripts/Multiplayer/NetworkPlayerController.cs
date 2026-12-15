using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Granny3.Multiplayer
{
    /// <summary>
    /// Bridges Granny 3's modular player scripts (MobileFPS, PlayerMovement, PlayerLook, PlayerCrouch,
    /// PlayerInteraction, PlayerStatus) with Unity Netcode for GameObjects.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkPlayerController : NetworkBehaviour
    {
        [Header("Player Components")]
        [SerializeField] private MobileFPS mobileFps;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerCrouch playerCrouch;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private PlayerStatus playerStatus;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioListener audioListener;

        [Header("Remote Visuals")]
        [SerializeField] private GameObject remoteAvatarRoot;
        [SerializeField] private float interpolationSpeed = 16f;

        private readonly NetworkVariable<Vector3> _netPosition = new NetworkVariable<Vector3>(
            default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        private readonly NetworkVariable<float> _netYaw = new NetworkVariable<float>(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        private readonly NetworkVariable<float> _netPitch = new NetworkVariable<float>(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        private readonly NetworkVariable<bool> _netCrouched = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        private readonly NetworkVariable<bool> _netIsDead = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        private readonly NetworkVariable<FixedString64Bytes> _netPlayerName = new NetworkVariable<FixedString64Bytes>(
            "Oyuncu", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        private TextMesh _nameTag;

        private void Awake()
        {
            CacheComponents();
        }

        private void CacheComponents()
        {
            if (mobileFps == null) mobileFps = GetComponent<MobileFPS>();
            if (playerMovement == null) playerMovement = GetComponent<PlayerMovement>();
            if (playerLook == null) playerLook = GetComponent<PlayerLook>();
            if (playerCrouch == null) playerCrouch = GetComponent<PlayerCrouch>();
            if (playerInteraction == null) playerInteraction = GetComponent<PlayerInteraction>();
            if (playerStatus == null) playerStatus = GetComponent<PlayerStatus>();
            if (characterController == null) characterController = GetComponent<CharacterController>();
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
            if (audioListener == null) audioListener = GetComponentInChildren<AudioListener>(true);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            CacheComponents();

            if (IsOwner)
            {
                ConfigureLocalPlayer();
                if (MultiplayerManager.Instance != null)
                {
                    _netPlayerName.Value = new FixedString64Bytes(MultiplayerManager.Instance.LocalPlayerName);
                }
            }
            else
            {
                ConfigureRemotePlayer();
                EnsureRemoteAvatar();
                _netPlayerName.OnValueChanged += OnNameChanged;
                UpdateNameTag(_netPlayerName.Value.ToString());
            }
        }

        public override void OnNetworkDespawn()
        {
            _netPlayerName.OnValueChanged -= OnNameChanged;
            base.OnNetworkDespawn();
        }

        private void ConfigureLocalPlayer()
        {
            if (playerCamera != null) playerCamera.enabled = true;
            if (audioListener != null) audioListener.enabled = true;
            if (mobileFps != null) mobileFps.enabled = true;
            if (playerMovement != null) playerMovement.enabled = true;
            if (playerLook != null) playerLook.enabled = true;
            if (playerCrouch != null) playerCrouch.enabled = true;
            if (playerInteraction != null) playerInteraction.enabled = true;
            if (characterController != null) characterController.enabled = true;
            if (remoteAvatarRoot != null) remoteAvatarRoot.SetActive(false);
        }

        private void ConfigureRemotePlayer()
        {
            if (playerCamera != null) playerCamera.enabled = false;
            if (audioListener != null) audioListener.enabled = false;
            if (mobileFps != null) mobileFps.enabled = false;
            if (playerMovement != null) playerMovement.enabled = false;
            if (playerLook != null) playerLook.enabled = false;
            if (playerCrouch != null) playerCrouch.enabled = false;
            if (playerInteraction != null) playerInteraction.enabled = false;
            if (characterController != null) characterController.enabled = false;
            if (remoteAvatarRoot != null) remoteAvatarRoot.SetActive(true);
        }

        private void EnsureRemoteAvatar()
        {
            if (remoteAvatarRoot == null)
            {
                remoteAvatarRoot = new GameObject("RemoteAvatar");
                remoteAvatarRoot.transform.SetParent(transform, false);

                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "BodyMesh";
                body.transform.SetParent(remoteAvatarRoot.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                body.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
                var col = body.GetComponent<Collider>();
                if (col != null) Destroy(col);

                var renderer = body.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = new Color(0.25f, 0.7f, 0.85f, 1f);
                }
            }

            if (_nameTag == null)
            {
                GameObject tagObj = new GameObject("NameTag");
                tagObj.transform.SetParent(remoteAvatarRoot.transform, false);
                tagObj.transform.localPosition = new Vector3(0f, 2.1f, 0f);
                _nameTag = tagObj.AddComponent<TextMesh>();
                _nameTag.alignment = TextAlignment.Center;
                _nameTag.anchor = TextAnchor.MiddleCenter;
                _nameTag.characterSize = 0.08f;
                _nameTag.fontSize = 36;
                _nameTag.color = Color.white;
            }
        }

        private void OnNameChanged(FixedString64Bytes oldVal, FixedString64Bytes newVal)
        {
            UpdateNameTag(newVal.ToString());
        }

        private void UpdateNameTag(string playerName)
        {
            if (_nameTag != null)
                _nameTag.text = playerName;
        }

        private void Update()
        {
            if (!IsSpawned) return;

            if (IsOwner)
            {
                _netPosition.Value = transform.position;
                _netYaw.Value = transform.eulerAngles.y;
                if (playerLook != null) _netPitch.Value = playerLook.CurrentPitch;
                if (playerCrouch != null) _netCrouched.Value = playerCrouch.IsCrouched;
                if (playerStatus != null) _netIsDead.Value = playerStatus.Killed;
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, _netPosition.Value, Time.deltaTime * interpolationSpeed);
                Quaternion targetRot = Quaternion.Euler(0f, _netYaw.Value, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * interpolationSpeed);

                if (remoteAvatarRoot != null)
                {
                    float targetScaleY = _netCrouched.Value ? 0.55f : 1f;
                    Vector3 scale = remoteAvatarRoot.transform.localScale;
                    scale.y = Mathf.Lerp(scale.y, targetScaleY, Time.deltaTime * 10f);
                    remoteAvatarRoot.transform.localScale = scale;
                    remoteAvatarRoot.SetActive(!_netIsDead.Value);
                }

                if (_nameTag != null && Camera.main != null)
                {
                    _nameTag.transform.LookAt(Camera.main.transform);
                    _nameTag.transform.Rotate(0f, 180f, 0f);
                }
            }
        }
    }
}
