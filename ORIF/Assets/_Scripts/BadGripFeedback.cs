using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays authored grip warnings in camera space without changing their content or scale.</summary>
public sealed class BadGripFeedback : MonoBehaviour
{
    private GameObject _cutlery;
    private GameObject _glasses;
    private Graphic[] _graphics;
    private RectTransform _anchor;
    private float _hideAt;
    private float _nextNotice;

    public void Initialize()
    {
        // Include inactive dialogs; resolve within this scene rather than across unrelated scenes.
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == "BadGripCutlery") _cutlery = child.gameObject;
            if (child.name == "BadGripGlasses") _glasses = child.gameObject;
        }
        if (_cutlery != null)
        {
            _graphics = _cutlery.GetComponentsInChildren<Graphic>(true);
            if (_graphics.Length > 0) _anchor = _graphics[0].rectTransform;
        }
        NoticeForeground.Apply(_cutlery);
        NoticeForeground.Apply(_glasses);
        Hide();
    }

    public void ShowCutlery()
    {
        if (Time.unscaledTime < _nextNotice) return;
        _nextNotice = Time.unscaledTime + 4f;
        _hideAt = _nextNotice;
        if (_cutlery != null) _cutlery.SetActive(true);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayFailureSound();
        UpdatePose();
    }

    private void LateUpdate()
    {
        if (_cutlery == null || !_cutlery.activeSelf) return;
        if (Time.unscaledTime >= _hideAt) Hide();
        else UpdatePose();
    }

    private void UpdatePose()
    {
        Camera camera = Camera.main;
        if (camera == null || _cutlery == null) return;
        if (_graphics != null)
            foreach (Graphic graphic in _graphics)
                if (graphic != null) graphic.transform.rotation = camera.transform.rotation;
        Vector3 center = _anchor != null
            ? _anchor.TransformPoint(_anchor.rect.center) : _cutlery.transform.position;
        _cutlery.transform.position += camera.transform.TransformPoint(new Vector3(0, -0.15f, 1.5f)) - center;
    }

    public void Hide()
    {
        if (_cutlery != null) _cutlery.SetActive(false);
        if (_glasses != null) _glasses.SetActive(false);
    }

    private void OnDisable() => Hide();
}
