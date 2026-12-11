using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using System.Collections.Generic;

/// <summary>Routes a spawned object's XR events to the manager of its actual game session.</summary>
public sealed class CutleryInteractionBinding : MonoBehaviour
{
    private GameManager _manager;
    private XRGrabInteractable _interactable;
    private XRSelectFilterDelegate _gripFilter;
    private readonly HashSet<IXRSelectInteractor> _refusedHands = new HashSet<IXRSelectInteractor>();

    public void Initialize(GameManager manager, XRGrabInteractable interactable)
    {
        Unsubscribe();
        _manager = manager;
        _interactable = interactable;
        DisableLegacyCallbacks(interactable.selectEntered, nameof(GameManager.HandleGrapEvent));
        DisableLegacyCallbacks(interactable.selectExited, nameof(GameManager.HandleReleaseEvent));
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
        var zone = interactable.GetComponent<GripZone>();
        if (zone != null)
        {
            _gripFilter = new XRSelectFilterDelegate((hand, item) =>
            {
                if (_manager == null || !_manager.RequiresCorrectGrip ||
                    hand.IsSelecting(item)) return true;
                // A refused pinch remains refused until the player actually releases it.
                if (_refusedHands.Contains(hand)) return false;
                // Missing tracking must never become an authorization to grab.
                if (!_manager.TryGetGripPosition(hand.transform, out Vector3 pinch)) return false;
                // Fingers can be outside the object while XR snaps a forbidden part to the hand.
                bool valid = TryGetContactPoint(pinch, out Vector3 pinchContact) &&
                    !zone.Contains(pinchContact) && IsAttachmentAllowed(hand, zone);
                if (!valid && hand.isSelectActive)
                {
                    _refusedHands.Add(hand);
                    _manager.NotifyBadGrip();
                }
                return valid;
            });
            interactable.selectFilters.Add(_gripFilter);
        }
    }

    private bool IsAttachmentAllowed(IXRSelectInteractor hand, GripZone zone)
    {
        if (hand is XRRayInteractor ray)
        {
            if (!ray.TryGetCurrent3DRaycastHit(out RaycastHit hit) ||
                hit.collider == null || !_interactable.colliders.Contains(hit.collider) ||
                zone.Contains(hit.point)) return false;
        }

        // Match XRGrabInteractable's dynamic attach calculation before selection occurs.
        Transform attach = _interactable.useDynamicAttach && _interactable.matchAttachPosition
            ? hand.GetAttachTransform(_interactable)
            : _interactable.attachTransform != null ? _interactable.attachTransform : _interactable.transform;
        if (attach == null) return false;
        Vector3 point = attach.position;
        if (_interactable.useDynamicAttach && _interactable.matchAttachPosition &&
            _interactable.snapToColliderVolume && !TryGetContactPoint(point, out point)) return false;
        return !zone.Contains(point);
    }

    private bool TryGetContactPoint(Vector3 position, out Vector3 point)
    {
        point = default;
        float closest = float.PositiveInfinity;
        bool found = false;
        foreach (Collider collider in _interactable.colliders)
        {
            if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy) continue;
            Vector3 candidate = collider.ClosestPoint(position);
            float distance = (candidate - position).sqrMagnitude;
            if (distance >= closest) continue;
            closest = distance;
            point = candidate;
            found = true;
        }
        return found;
    }

    private static void DisableLegacyCallbacks(UnityEventBase evt, string methodName)
    {
        for (int i = 0; i < evt.GetPersistentEventCount(); i++)
        {
            if (evt.GetPersistentTarget(i) is GameManager && evt.GetPersistentMethodName(i) == methodName)
                evt.SetPersistentListenerState(i, UnityEventCallState.Off);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (_manager != null)
        {
            _manager.ReleaseTrayItem(_interactable.gameObject);
            _manager.HandleGrapEvent(_interactable.gameObject.tag);
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        // Destruction/disable during cleanup is not a player placement.
        if (!args.isCanceled && _manager != null)
        {
            if (_manager.TryStoreTrayItem(_interactable)) return;
            _manager.HandleReleasedItem(_interactable.gameObject);
        }
    }

    private void Unsubscribe()
    {
        _refusedHands.Clear();
        if (_interactable == null) return;
        if (_gripFilter != null)
        {
            _interactable.selectFilters.Remove(_gripFilter);
            _gripFilter = null;
        }
        _interactable.selectEntered.RemoveListener(OnGrab);
        _interactable.selectExited.RemoveListener(OnRelease);
    }

    private void OnDestroy() => Unsubscribe();

    private void Update()
    {
        // Poll independently: XR need not evaluate the filter while the fingers are released.
        _refusedHands.RemoveWhere(hand => hand == null || hand.transform == null || !hand.isSelectActive);
    }

    private void OnDisable() => _refusedHands.Clear();
}
