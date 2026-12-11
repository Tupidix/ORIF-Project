using UnityEngine;

/// <summary>Local-space volume describing an allowed grip, independent of physics colliders.</summary>
[DisallowMultipleComponent]
public sealed class GripZone : MonoBehaviour
{
    [SerializeField] private Vector3 _center;
    [SerializeField] private Vector3 _size = new Vector3(0.04f, 0.08f, 0.04f);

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
        Gizmos.color = new Color(0.2f, 1f, 0.3f, 0.2f);
        Gizmos.DrawCube(_center, _size);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_center, _size);
        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}
