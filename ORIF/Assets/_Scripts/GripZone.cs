using UnityEngine;

/// <summary>Local-space forbidden grip volume, independent of physics colliders.</summary>
[DisallowMultipleComponent]
[AddComponentMenu("ORIF/Forbidden Grip Zone")]
public sealed class GripZone : MonoBehaviour
{
    [Header("Forbidden grip area")]
    [Tooltip("Center of the forbidden area in the object's local space.")]
    [SerializeField] private Vector3 _center;
    [Tooltip("Size of the forbidden area. Points outside this box are allowed.")]
    [SerializeField] private Vector3 _size = new Vector3(0.03f, 0.055f, 0.025f);

    public bool Contains(Vector3 worldPoint)
    {
        return new Bounds(_center, _size).Contains(transform.InverseTransformPoint(worldPoint));
    }

    private void OnValidate()
    {
        _size = new Vector3(Mathf.Abs(_size.x), Mathf.Abs(_size.y), Mathf.Abs(_size.z));
    }

    private void OnDrawGizmosSelected()
    {
        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.2f);
        Gizmos.DrawCube(_center, _size);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_center, _size);
        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}
