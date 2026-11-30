using System;
using System.Collections.Generic;
using UnityEngine;

namespace VastMetaverseTools.Networking
{
    public class NetworkSyncedObject : MonoBehaviour
    {
        [SerializeField] private bool _syncTransform;
        // TODO: Not implemented yet
        [SerializeField] private bool _syncRigidbody;
        [SerializeField] private bool _syncAnimator;

        public bool SyncTransform => _syncTransform;
        public bool SyncRigidbody => _syncRigidbody;
        public bool SyncAnimator => _syncAnimator;

        public bool IsOwner { get; private set; } = true;
        public bool IsNetworked { get; private set; }
        public bool IsLocked { get; private set; }
        public bool IsLockedByLocal { get; private set; }

        private readonly Dictionary<string, string> _syncedState = new Dictionary<string, string>();
        public IReadOnlyDictionary<string, string> SyncedState => _syncedState;

        public event Action<NetworkSyncedObject> OnOwnershipRequested;
        public event Action<NetworkSyncedObject, string, string> OnStateSyncRequested;
        public event Action<NetworkSyncedObject, string, string> OnEventBroadcastRequested;
        public event Action<NetworkSyncedObject> OnLockRequested;
        public event Action<NetworkSyncedObject> OnUnlockRequested;

        public event Action<string, string> OnStateChanged;
        public event Action<string, string> OnEventReceived;
        public event Action<bool, bool> OnLockStateChanged;

        public void TakeOwnership()
        {
            if (!IsNetworked)
            {
                IsOwner = true;
                return;
            }
            OnOwnershipRequested?.Invoke(this);
        }

        public void SetNetworkState(bool isNetworked, bool isOwner)
        {
            IsNetworked = isNetworked;
            IsOwner = isOwner;
        }

        public void SetInitialState(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (!_syncedState.ContainsKey(key))
            {
                _syncedState[key] = value ?? string.Empty;
            }
        }

        public void SetSyncedState(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            string normalized = value ?? string.Empty;

            if (!IsNetworked || OnStateSyncRequested == null)
            {
                ApplySyncedState(key, normalized);
                return;
            }

            OnStateSyncRequested.Invoke(this, key, normalized);
        }

        public void BroadcastEvent(string eventName, string payload = "")
        {
            if (string.IsNullOrEmpty(eventName)) return;
            string normalized = payload ?? string.Empty;

            if (!IsNetworked || OnEventBroadcastRequested == null)
            {
                ApplyReceivedEvent(eventName, normalized);
                return;
            }

            OnEventBroadcastRequested.Invoke(this, eventName, normalized);
        }

        public void ApplySyncedState(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            string normalized = value ?? string.Empty;
            _syncedState[key] = normalized;
            OnStateChanged?.Invoke(key, normalized);
        }

        public void ApplyReceivedEvent(string eventName, string payload)
        {
            if (string.IsNullOrEmpty(eventName)) return;
            OnEventReceived?.Invoke(eventName, payload ?? string.Empty);
        }

        public bool TryGetSyncedState(string key, out string value)
        {
            return _syncedState.TryGetValue(key, out value);
        }

        public void RequestLock()
        {
            if (!IsNetworked || OnLockRequested == null)
            {
                ApplyLockState(true, true);
                return;
            }

            OnLockRequested.Invoke(this);
        }

        public void ReleaseLock()
        {
            if (!IsNetworked || OnUnlockRequested == null)
            {
                ApplyLockState(false, false);
                return;
            }

            OnUnlockRequested.Invoke(this);
        }

        public void ApplyLockState(bool isLocked, bool isLockedByLocal)
        {
            bool changed = IsLocked != isLocked || IsLockedByLocal != isLockedByLocal;
            IsLocked = isLocked;
            IsLockedByLocal = isLocked && isLockedByLocal;
            if (changed)
            {
                OnLockStateChanged?.Invoke(IsLocked, IsLockedByLocal);
            }
        }
    }
}