using UnityEngine;

/// <summary>Controls tray visibility and hand following; TrayCollider manages carried objects.</summary>
public sealed class TrayController
{
    private readonly GameObject _tray;
    private readonly HandInteractionController _hands;
    private readonly Vector3 _localCenter;
    private readonly TrayCollider _carriedObjects;
    private readonly float _forwardOffset;
    private bool _isOpen;

    public TrayController(GameObject tray, HandInteractionController hands, float forwardOffset)
    {
        _tray = tray;
        _hands = hands;
        _forwardOffset = forwardOffset;
        _carriedObjects = tray.GetComponent<TrayCollider>();
        BoxCollider surface = tray.GetComponent<BoxCollider>();
        _localCenter = surface != null ? surface.center : Vector3.zero;
    }

    public void Open()
    {
        _hands.EnableLeftDirectInteractor();
        _isOpen = true;
        UpdatePose();
    }

    public void Close()
    {
        _isOpen = false;
        _hands.SetLeftHandVisible(true);
        _tray.SetActive(false);
    }

    public void HandlePalmGestureEnded()
    {
        Close();
    }

    public void UpdatePose()
    {
        if (!_isOpen) return;
        if (!_hands.TryGetLeftPalmPose(out Pose hand))
        {
            // Inventory contents are hidden and retained together with the tray.
            Close();
            return;
        }
        _tray.transform.rotation = hand.rotation * Quaternion.Euler(90, 0, 0);
        // Align the tray surface center to the palm, accounting for its actual scaled pivot.
        _tray.transform.position = hand.position + hand.rotation * (Vector3.forward * _forwardOffset)
            - _tray.transform.TransformVector(_localCenter);
        _carriedObjects.MoveCarriedObjectsWithTray();
        _hands.SetLeftHandVisible(false);
        _tray.SetActive(true);
    }

    public void ClearCarriedObjects()
    {
        _carriedObjects.ClearAllReferences();
    }

    public bool TryStore(UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable item)
        => _isOpen && _carriedObjects.TryStore(item);

    public void ReleaseObject(GameObject item) => _carriedObjects.ReleaseObject(item);

    public bool Contains(GameObject item) => _carriedObjects.Contains(item);
}
