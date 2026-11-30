using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using VastMetaverseTools.Networking;

namespace VastMetaverseTools.Player
{
    // Hides the local player's model when zoomed in close (e.g. first-person), so you
    // never see inside it. Its shadow stays, so the player still feels present.
    public class HideWhenCameraClose : MonoBehaviour
    {
        [Tooltip("Hide the model when the camera zoom is below this value.")]
        [SerializeField] private float _hideDistance = 0.8f;
        [Tooltip("Show it again once the camera zoom is above this value. Keep it a bit bigger than Hide Distance so it doesn't flicker.")]
        [SerializeField] private float _showDistance = 1.0f;
        [Tooltip("Fallback chest height used only if no PlayerController is found.")]
        [SerializeField] private float _centerHeight = 1.0f;

        private readonly List<Renderer> _renderers = new List<Renderer>();
        private readonly Dictionary<Renderer, ShadowCastingMode> _originalShadows = new Dictionary<Renderer, ShadowCastingMode>();
        private NetworkSyncedObject _syncObject;
        private PlayerController _playerController;
        private bool _hidden;

        private void Awake()
        {
            _syncObject = GetComponent<NetworkSyncedObject>();
            _playerController = GetComponent<PlayerController>();
        }

        private void LateUpdate()
        {
            // Only hide your own character, never other players'.
            if (_syncObject != null && !_syncObject.IsOwner) return;

            float zoom;
            if (_playerController != null)
            {
                zoom = _playerController.CurrentZoom;
            }
            else
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                zoom = Vector3.Distance(cam.transform.position, transform.position + Vector3.up * _centerHeight);
            }

            if (!_hidden && zoom < _hideDistance) _hidden = true;
            else if (_hidden && zoom > _showDistance) _hidden = false;

            // Re-collect every frame so it keeps working after switching avatars.
            GetComponentsInChildren(true, _renderers);
            foreach (Renderer r in _renderers)
            {
                if (!_originalShadows.ContainsKey(r)) _originalShadows[r] = r.shadowCastingMode;
                r.shadowCastingMode = _hidden ? ShadowCastingMode.ShadowsOnly : _originalShadows[r];
            }
        }
    }
}