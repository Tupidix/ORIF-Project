using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the authored dialog in front of the player, preserving its content and dimensions.</summary>
public sealed class TrollyRecoveryNotice : MonoBehaviour
{
    private GameObject _displayRoot;
    private Graphic[] _graphics;
    private RectTransform _visibleAnchor;
    private Vector3 _viewOffset;
    private float _hideAt;

    public void Initialize(GameObject dialog, Vector3 viewOffset)
    {
        if (_displayRoot != null || dialog == null) return;
        // Use the scene object itself: retain its parent, scale and child layout.
        _displayRoot = dialog;
        NoticeForeground.Apply(dialog);
        _graphics = dialog.GetComponentsInChildren<Graphic>(true);
        _visibleAnchor = _graphics.Length > 0 ? _graphics[0].rectTransform : null;
        _viewOffset = viewOffset;
        _displayRoot.SetActive(false);
    }

    public void Show()
    {
        if (_displayRoot != null)
        {
            _displayRoot.SetActive(true);
            _hideAt = Time.time + 4f;
            UpdatePose();
        }
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayNotificationSound();
    }

    private void LateUpdate()
    {
        if (_displayRoot == null || !_displayRoot.activeSelf) return;
        if (Time.time >= _hideAt)
            _displayRoot.SetActive(false);
        else
            UpdatePose();
    }

    private void UpdatePose()
    {
        Camera camera = Camera.main;
        if (camera == null) return;
        UpdateOrientation(camera);
        // Anchor the visible box in camera space, accounting for the authored canvas's offset pivot.
        Vector3 current = _visibleAnchor != null
            ? _visibleAnchor.TransformPoint(_visibleAnchor.rect.center)
            : _displayRoot.transform.position;
        Vector3 target = camera.transform.TransformPoint(_viewOffset);
        _displayRoot.transform.position += target - current;
    }

    private void UpdateOrientation(Camera camera)
    {
        if (_graphics != null)
        {
            // The authored root/canvas pivots need not coincide with the visible dialog.
            // Rotate the actual graphics in place, not the distant root or empty canvas.
            foreach (Graphic graphic in _graphics)
            {
                if (graphic == null) continue;
                graphic.transform.rotation = camera.transform.rotation;
            }
        }
    }

    private void OnDestroy()
    {
        if (_displayRoot != null)
            _displayRoot.SetActive(false);
    }
}
