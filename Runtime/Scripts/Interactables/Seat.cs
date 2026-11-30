using UnityEngine;
using VastMetaverseTools.Networking;
using VastMetaverseTools.Player;

namespace VastMetaverseTools.Interactables
{
    [RequireComponent(typeof(NetworkSyncedObject))]
    public class Seat : Interactable, IOverrideInteractor
    {
        [SerializeField] private float _seatedPlayerOffset;

        private NetworkSyncedObject _syncedObject;
        private GameObject _seatedLocalPlayer;

        public string PrimaryInteractText => "Stand up";
        public string SecondaryInteractText => null;
        public override bool CanInteract => base.CanInteract && (_syncedObject == null || !_syncedObject.IsLocked);

        private void Awake()
        {
            if (!TryGetComponent(out _syncedObject))
            {
                _syncedObject = gameObject.AddComponent<NetworkSyncedObject>();
            }
            _syncedObject.OnLockStateChanged += HandleLockStateChanged;
        }

        private void Start()
        {
            if (_interactText == "Interact") _interactText = "Sit";
        }

        public override void Interact(GameObject player)
        {
            if (!CanInteract) return;

            base.Interact(player);
            if (player.TryGetComponent(out PlayerController controller) && player.TryGetComponent(out PlayerInteractor interactor))
            {
                _seatedLocalPlayer = player;
                controller.LockEverything(true);
                controller.TeleportTo(transform.position + Vector3.up * _seatedPlayerOffset, transform.rotation);
                interactor.SetOverrideInteractor(this, true);
                if (player.GetComponentInChildren<PlayerAnimationController>(true) is PlayerAnimationController animator) animator.SetSeated(true);

                _syncedObject.RequestLock();
            }
        }

        public bool OnPrimaryInteract(GameObject player)
        {
            StandUpPlayer(player);
            _seatedLocalPlayer = null;
            if (_syncedObject != null) _syncedObject.ReleaseLock();
            return true;
        }

        public bool OnSecondaryInteract(GameObject player)
        {
            return false;
        }

        private void HandleLockStateChanged(bool isLocked, bool isLockedByLocal)
        {
            // Handle two players on a seat
            if (isLocked && !isLockedByLocal && _seatedLocalPlayer != null)
            {
                GameObject player = _seatedLocalPlayer;
                _seatedLocalPlayer = null;
                StandUpPlayer(player);
            }
        }

        private void StandUpPlayer(GameObject player)
        {
            if (player == null) return;
            if (player.TryGetComponent(out PlayerController controller) && player.TryGetComponent(out PlayerInteractor interactor))
            {
                controller.LockEverything(false);
                controller.TeleportTo(transform.position + Vector3.up * 0.1f, transform.rotation);
                interactor.SetOverrideInteractor(this, false);
                if (player.GetComponentInChildren<PlayerAnimationController>(true) is PlayerAnimationController animator) animator.SetSeated(false);
            }
        }

        private void OnDestroy()
        {
            if (_syncedObject != null)
            {
                _syncedObject.OnLockStateChanged -= HandleLockStateChanged;
            }
        }

#if UNITY_EDITOR
        protected override void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.2f);

            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * VerticalOffset, 0.1f);
        }
        protected override void OnDrawGizmosSelected()
        {
        }
#endif
    }
}
